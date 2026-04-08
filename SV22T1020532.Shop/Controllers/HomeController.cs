using Microsoft.AspNetCore.Mvc;
using SV22T1020532.BusinessLayers;
using SV22T1020532.Models.Catalog;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SV22T1020532.Shop.Controllers
{
    public class HomeController : Controller
    {

        public async Task<IActionResult> Index()
        {
            var input = new ProductSearchInput()
            {
                CategoryID = 0,
                Page = 1,
                PageSize = 4,
                
            };
            var data = await CatalogDataService.ListProductsAsync(input);

            return View(data);
        }
    }
}
