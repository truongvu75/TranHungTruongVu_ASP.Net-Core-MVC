using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020532.BusinessLayers;
using SV22T1020532.Models.Partner;
using System.Threading.Tasks;

namespace SV22T1020532.Shop.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Hiển thị thông tin tài khoản khách hàng
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Profile()
        {
            int userId = int.Parse(User.GetUserData().UserId);
            var data = await PartnerDataService.GetCustomerAsync(userId);

            return View(data);
        }

        /// <summary>
        /// Đăng nhập
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous] //Cho phép truy cập mà không cần đăng nhập
        public IActionResult Login()
        {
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
            var userAccount = await SecurityDataService.AuthenticateCustomerAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng !");
                return View();
            }

            //Chuẩn bị thông tin mà sẽ ghi lên "giấy chứng nhận", thông tin muốn hiển thị lên
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,

            };


            //Tạo "giấy chứng nhận" (cookie) để ghi nhận rằng người dùng đã đăng nhập thành công
            var principal = userData.CreatePrincipal();

            //Ghi "giấy chứng nhận" vào HttpContext để hệ thống biết rằng người dùng đã đăng nhập thành công
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }


        /// <summary>
        /// Đăng ký tài khoản mới
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]     
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(string fullName, string email, string phone, string address, string password, string confirmPassword)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.FullName = fullName;
                ViewBag.Email = email;
                ViewBag.Phone = phone;
                ViewBag.Address = address;

                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ thông tin");
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.FullName = fullName;
                ViewBag.Email = email;
                ViewBag.Phone = phone;
                ViewBag.Address = address;

                ModelState.AddModelError("Error", "Mật khẩu xác nhận không đúng");
                return View();
            }

            var hashedPassword = CryptHelper.HashMD5(password);
            var result = await PartnerDataService.RegisterCustomerAsync(fullName, email, phone, address, hashedPassword);

            if (!result)
            {
                ViewBag.FullName = fullName;
                ViewBag.Email = email;
                ViewBag.Phone = phone;
                ViewBag.Address = address;

                ModelState.AddModelError("Error", "Email đã tồn tại");
                return View();
            }

            // Đăng ký thành công → chuyển login
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Đăng xuất khỏi hệ thống
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear(); //Xóa dữ liệu trong Session (nếu có)
            await HttpContext.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            var user = User.GetUserData();

            if (user == null || !int.TryParse(user.UserId, out int userId))
                return RedirectToAction("Login");

            if (Request.Method == "POST")
            {
                bool isValid = true;

                // Lấy password từ DB
                var password = await PartnerDataService.GetCurrentPasswordAsync(userId);

                var hashedCurrentPassword = CryptHelper.HashMD5(CurrentPassword.Trim());

                // 1. Check mật khẩu hiện tại
                if (password != hashedCurrentPassword)
                {
                    ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại không đúng.");
                    isValid = false;
                }

                // 2. Check xác nhận mật khẩu
                if (NewPassword != ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Mật khẩu xác nhận không khớp.");
                    isValid = false;
                }

                if (!isValid)
                    return View();

                // 3. Đổi mật khẩu
                var hashedNewPassword = CryptHelper.HashMD5(NewPassword.Trim());

                var result = await SecurityDataService.ChangePasswordCustomerAsync(userId, hashedNewPassword);

                if (result)
                {
                    
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("Error", "Không thể cập nhật mật khẩu vào hệ thống.");
                    return View();
                }
            }

            return View();
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân của khách hàng
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> EditProfile() //Dùng Ajax
        {
            int userId = int.Parse(User.GetUserData().UserId);
            var data = await PartnerDataService.GetCustomerAsync(userId);
            var provinceList = await SelectListHelper.ProvincesAsync();
            ViewBag.ProvinceList = provinceList;

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(Customer data)
        {
            try
            {
                // 1. Kiểm tra dữ liệu đầu vào (Validation)
                if (string.IsNullOrWhiteSpace(data.CustomerName))
                    return Json(new ApiResult(0, "Tên khách hàng không được để trống"));

                // 2. Lấy thông tin User hiện tại (Để đảm bảo tính bảo mật, tránh sửa ID người khác)
                var currentUser = User.GetUserData();
                if (currentUser == null)
                    return Json(new ApiResult(0, "Phiên đăng nhập đã hết hạn"));

                // Gán lại ID từ session/cookie để đảm bảo an toàn
                data.CustomerID = int.Parse(currentUser.UserId);

                data.ContactName = data.CustomerName; // Giả sử ContactName giống CustomerName, nếu có thể tách ra thì nên tách

                // 3. Gọi Service để cập nhật dữ liệu

                bool result = await PartnerDataService.UpdateCustomerAsync(data);

                if (result)
                {
                    return Json(new ApiResult(1, "Cập nhật thông tin cá nhân thành công!"));
                }
                else
                {
                    return Json(new ApiResult(0, "Không thể cập nhật dữ liệu vào hệ thống."));
                }
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần thiết
                return Json(new ApiResult(0, "Hệ thống đang bận! Thử lại sau: "));
            }
        }
    }
}
