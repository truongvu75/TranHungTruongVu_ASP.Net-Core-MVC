using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020532.BusinessLayers;
using SV22T1020532.Models.Catalog;
using SV22T1020532.Models.Sales;
using System.Threading.Tasks;

namespace SV22T1020532.Shop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        /// <summary>
        /// Hiển thị giỏ hàng của người dùng
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IActionResult Index(int userId)
        {
            var cart = ShoppingCartService.GetShoppingCart();
            
            return View(cart);
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng của người dùng
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public async Task<IActionResult> AddToCart(int productId)
        {
            
            //Xử lý dữ liệu đầu vào
            if (productId <= 0) return Json(new ApiResult(0, "Mã sản phẩm không hợp lệ"));

            var product = await CatalogDataService.GetProductAsync(productId);

            if (product == null) return Json(new ApiResult(0, "Sản phẩm không tồn tại"));
            if (!product.IsSelling) return Json(new ApiResult(0, "Sản phẩm không còn bán"));

            ShoppingCartService.AddCartItem(new OrderDetailViewInfo()
            {
                ProductID = productId,
                Quantity = 1,
                SalePrice = product.Price,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "nophoto.png"
            });
            return Json(new ApiResult(1, "Thêm thành công !"));
        }

        /// <summary>
        /// Cập nhật số lượng sản phẩm trong giỏ hàng của người dùng
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="productId"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public IActionResult EditCartItem(int productId)
        {
            var item = ShoppingCartService.GetCartItem(productId);
            return PartialView(item); //View không dùng layout
        }

        /// <summary>
        /// Cập nhật số lượng sản phẩm trong giỏ hàng của người dùng
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        /// <returns></returns>
        public IActionResult UpdateCartItem(int productID, int quantity)
        {
            ShoppingCartService.UpdateCartItem(productID, quantity, 0);
            return Json(new ApiResult(1));
        }
        /// <summary>
        /// Xóa sản phẩm khỏi giỏ hàng của người dùng
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public IActionResult DeleteCartItem(int productId)
        {
            ShoppingCartService.RemoveCartItem(productId);
            return RedirectToAction("Index");
        }

        public IActionResult ClearCart()
        {
            ShoppingCartService.ClearCart();
            return RedirectToAction("Index");
        }
    }
}
