using Microsoft.AspNetCore.Mvc;
using SV22T1020532.BusinessLayers;
using SV22T1020532.Models.Catalog;
using SV22T1020532.Models.Common;
using System.Threading.Tasks;

namespace SV22T1020532.Shop.Controllers
{
    public class ProductController : Controller
    {

        /// <summary>
        /// Tìm kiếm, hiển thị danh sách Mặt hàng
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index(int categoryId = 0, decimal minPrice = 0, decimal maxPrice = 0, string searchValue = "", int page = 1)
        {
            var input = new ProductSearchInput()
            {
                Page = page,
                PageSize = 8,
                SearchValue = searchValue ?? "",
                MaxPrice = maxPrice,
                MinPrice = minPrice,
                CategoryID = categoryId,
                SupplierID = 0
            };

            var result = await CatalogDataService.ListProductsAsync(input);

            return View(result);
        }

        /// <summary>
        /// Chi tiết Sản phẩm
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Detail(int id)
        {
            var data = await CatalogDataService.GetProductAsync(id);
            if (data == null)
            {
                return RedirectToAction("Index");
            }

            if (data.ProductDescription == "") data.ProductDescription = data.ProductName;

            return View(data);
        }
    }
}
