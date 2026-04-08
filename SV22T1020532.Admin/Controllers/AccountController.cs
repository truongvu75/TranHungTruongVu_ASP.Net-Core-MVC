using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020532.BusinessLayers;
using SV22T1020532.Models.Security;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SV22T1020532.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến tài khoản
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Đăng nhập
        /// </summary>
        /// <returns></returns>

        [HttpGet]
        [AllowAnonymous] //Cho phép truy cập mà không cần đăng nhập
        public IActionResult Login()
        {
            //User.GetUserData();

            return View();
        }

        [HttpPost]
        [AllowAnonymous] //Cho phép truy cập mà không cần đăng nhập
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return View();
            }

            string hashedPassword = CryptHelper.HashMD5(password);

            var userAccount = await SecurityDataService.AuthenticateEmployeeAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng !");
                return View();
            }

            //Thông tin đăng nhập hợp lệ:
            //Chuẩn bị thông tin mà sẽ ghi lên "giấy chứng nhận", thông tin muốn hiển thị lên
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(",").ToList()
            };
            
            

            //Tạo "giấy chứng nhận" (ClaimsPrincipal) dựa vào thông tin trên
            var principal = userData.CreatePrincipal();
            
            //Trao "giấy chứng nhận" cho client
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear(); //Xóa dữ liệu trong Session (nếu có)
            await HttpContext.SignOutAsync();

            return RedirectToAction("Login");

        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            var user = User.GetUserData();

            if (user == null || !int.TryParse(user.UserId, out int userId))
                return RedirectToAction("Login");

            bool isValid = true;

            // Lấy password từ DB
            var password = await HRDataService.GetCurrentPasswordAsync(userId);

            var hashedCurrentPassword = CryptHelper.HashMD5(CurrentPassword.Trim());

            // 1. Check mật khẩu hiện tại
            if (password != hashedCurrentPassword)
            {
                ViewBag.ErrorCurrent = "Mật khẩu hiện tại không đúng.";
                isValid = false;
            }

            // 2. Check xác nhận mật khẩu
            if (NewPassword != ConfirmPassword)
            {
                ViewBag.ErrorConfirm = "Mật khẩu xác nhận không khớp.";
                isValid = false;
            }

            if (!isValid)
                return View();

            // 3. Đổi mật khẩu
            var hashedNewPassword = CryptHelper.HashMD5(NewPassword.Trim());

            var result = await SecurityDataService.ChangePasswordEmployeeAsync(userId, hashedNewPassword);

            if (result)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Đổi mật khẩu thất bại.";
                return View();
            }
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
