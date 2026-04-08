using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020532.BusinessLayers;
using SV22T1020532.Models.DataDictionary;
using SV22T1020532.Models.Partner;
using SV22T1020532.Models.Sales;
using System.Net;
using System.Threading.Tasks;

namespace SV22T1020532.Shop.Controllers
{
    [Authorize] // Đảm bảo người dùng đã đăng nhập mới có thể truy cập các hành động trong controller này
    public class OrderController : Controller
    {
        /// <summary>
        /// Hiển thị danh sách đơn hàng của người dùng
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IActionResult Index(int userId)
        {
            return View();
        }

        /// <summary>
        /// Hiển thị lịch sử mua hàng (đơn hàng đã hoàn thành, bị từ chối, bị hủy) của người dùng
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IActionResult> History(int page = 1)
        {
            int userId = int.Parse(User.GetUserData().UserId);
            var input = new OrderSearchInput()
            {
                Status = 0,
                DateFrom = null,
                DateTo = null,
                Page = page,
                PageSize = 8,
                SearchValue = ""
            };

            var data = await SalesDataService.ListOrdersByUserAsync(input, userId);
            return View(data);
        }

        /// <summary>
        /// Hiển thị trang theo dõi đơn (đang xử lý, đã được chấp nhận, đang giao, ...)
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public async Task<IActionResult> Tracking(int page = 1)
        {
            int userId = int.Parse(User.GetUserData().UserId);
            var input = new OrderSearchInput()
            {
                Page = page,
                PageSize = 8,
            };

            var data = await SalesDataService.ListTrackingOrdersAsync(input, userId);
            return View(data);
        }

        /// <summary>
        /// Tạo mới đơn hàng dựa trên giỏ hàng của người dùng
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var cart = ShoppingCartService.GetShoppingCart();
            var provinces = await SelectListHelper.ProvincesAsync();
            ViewBag.Provinces = provinces;

            return View(cart);
        }

        /// <summary>
        /// Tạo đơn hàng mới dựa trên giỏ hàng của người dùngs
        /// </summary>
        /// <param name="Address"></param>
        /// <param name="Province"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create(string Address = "", string Province = "")
        {
            var cart = ShoppingCartService.GetShoppingCart();
            var userId = int.Parse(User.GetUserData().UserId);
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            //Tạo đơn hàng mới
            var order = new Order()
            {
                CustomerID = userId,
                DeliveryProvince = Province,
                DeliveryAddress = Address
            };

            int orderID = await SalesDataService.AddOrderAsync(order);

            //Bổ sung chi tiết cho đơn hàng
            foreach (var item in cart)
            {
                item.OrderID = orderID;
                await SalesDataService.AddDetailAsync(item);
            }
            //Tạo đơn (thêm vào order và orderDetail rồi thì xóa giỏ)
            ShoppingCartService.ClearCart();

            // Gán thông báo thành công
            TempData["SuccessMessage"] = "Chúc mừng! Đơn hàng của bạn đã được đặt thành công.";

            return RedirectToAction("Tracking");
        }

 
        /// <summary>
        /// Xem chi tiết một đơn hàng
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<IActionResult> Detail(int id)
        {
            //Xử lý thêm
            int userId = int.Parse(User.GetUserData().UserId);

            var order = await SalesDataService.GetOrderAsync(id);

            //// CHECK QUAN TRỌNG
            if (order == null || order.CustomerID != userId)
            {
                return RedirectToAction("History", "Order"); // hoặc NotFound()
            }

            var model = await SalesDataService.GetOrderAsync(id);
            var listDetails = await SalesDataService.ListDetailsAsync(id);
            ViewBag.OrderDetails = listDetails;

            return View(model);
        }
    }
}
