using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020532.BusinessLayers;
using SV22T1020532.Models.Catalog;
using System;
using System.Reflection;
using System.Threading.Tasks;

namespace SV22T1020532.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến Mặt hàng
    /// </summary>
    [Authorize]
    public class ProductController : Controller
    {
        private const string PRODUCT_SEARCH = "ProductSearch";

        /// <summary>
        /// Tìm kiếm và hiển thị danh sách Mặt hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH);

            if (input == null)
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = "",
                    MaxPrice = 0,
                    MinPrice = 0,
                    CategoryID = 0,
                    SupplierID = 0
                };

            return View(input);
        }

        /// <summary>
        /// Tim kiem va hien thi ket qua
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(PRODUCT_SEARCH, input);

            return View(result);
        }

        /// <summary>
        /// Bổ sung Mặt hàng mới vào hệ thống
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung Mặt hàng";
            //ViewBag.Suppliers = await SelectListHelper.Suppliers();
            //ViewBag.Categories = await SelectListHelper.Categories();
            var model = new Product()
            {
                ProductID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Cập nhật Mặt hàng và các thông tin liên quan của Mặt hàng(thuộc tính, hình ảnh)
        /// </summary>
        /// <param name="id">Mã mặt hàng cần cập nhật</param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin Mặt hàng";
            //ViewBag.Suppliers = await SelectListHelper.Suppliers();
            //ViewBag.Categories = await SelectListHelper.Categories();
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public async Task<IActionResult> SaveData(Product data, IFormFile? Photo)
        {
            ViewBag.Title = data.ProductID == 0 ? "Bổ sung Mặt hàng" : "Cập nhật thông tin Mặt hàng";

            try
            {
                //Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(data.ProductName))
                    ModelState.AddModelError(nameof(data.ProductName), "Vui lòng nhập tên mặt hàng");
                if (data.CategoryID <= 0)
                    ModelState.AddModelError(nameof(data.CategoryID), "Vui lòng chọn loại hàng");
                if (data.SupplierID <= 0)
                    ModelState.AddModelError(nameof(data.SupplierID), "Vui lòng chọn nhà cung cấp");
                if (string.IsNullOrWhiteSpace(data.Unit))
                    ModelState.AddModelError(nameof(data.Unit), "Vui lòng nhập đơn vị tính");
                if (data.Price <= 0)
                    ModelState.AddModelError(nameof(data.Price), "Vui lòng nhập giá bán");

                if (!ModelState.IsValid)
                {
                    return View("Edit", data);
                }


                //Xử lý upload ảnh
                if (Photo != null)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(Photo.FileName)}";
                    var filePath = Path.Combine(ApplicationContext.WWWRootPath, "images/products", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Photo.CopyToAsync(stream);
                    }
                    data.Photo = fileName;
                }

                if (data.ProductID == 0)
                {
                    await CatalogDataService.AddProductAsync(data);
                }
                else
                {
                    await CatalogDataService.UpdateProductAsync(data);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Hệ thống tạm thời đang bận, vui lòng thử lại sau");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xóa Mặt hàng khỏi hệ thống
        /// </summary>
        /// <param name="id">Mã mặt hàng cần xóa</param>
        /// <returns></returns>
        public async Task<IActionResult> Delete(int id)
        {
            var model = await CatalogDataService.GetProductAsync(id);

            if (Request.Method == "POST")
            {
                await CatalogDataService.DeletePhotoAndAttributeProductAsync(id);
                await CatalogDataService.DeleteProductAsync(id);

                return RedirectToAction("Index");
            }

            if (model == null)
                return RedirectToAction("Index");

            //
            ViewBag.CanDelete = !(await CatalogDataService.IsUsedProductAsync(id));

            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }

        /// <summary>
        /// Hiển thị danh sách thuộc tính của Mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần lấy thuộc tính</param>
        /// <returns></returns>
        public async Task<IActionResult> ListAttributes(int productId)
        {
            var data = await CatalogDataService.ListAttributesAsync(productId);
            ViewBag.ProductID = productId;

            return PartialView(data);
        }

        /// <summary>
        /// Bổ sung thuộc tính mới cho Mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần bổ sung thuộc tính</param>
        /// <returns></returns>
        public IActionResult CreateAttribute(int id)
        {
            ViewBag.Title = "Bổ sung thuộc tính";
            var model = new ProductAttribute()
            {
                AttributeID = 0,
                ProductID = id,
                AttributeName = "",
                AttributeValue = "",
                DisplayOrder = 1
            };
            return View("EditAttribute", model);
        }

        /// <summary>
        /// Cập nhật thuộc tính của Mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng có thuộc tính cần cập nhật</param>
        /// <param name="attributeId">Mã thuộc tính cần cập nhật</param>
        /// <returns></returns>
        public async Task<IActionResult> EditAttribute(int id, int attributeId)
        {
            ViewBag.Title = "Cập nhật thuộc tính của Mặt hàng";
            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null)
                return RedirectToAction("Edit", new { id });

            return View(model);
        }

        /// <summary>
        /// Lưu thuộc tính của sản phẩm
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            ViewBag.Title = data.AttributeID == 0 ? "Bổ sung thuộc tính" : "Cập nhật thuộc tính";

            //TODO : Kiểm tra tính hợp lệ của dữ liệu và thông báo lỗi nếu dl không hợp lệ

            //sử dụng ModeState để kiểm soát thông báo lỗi và gửi thông báo lỗi cho view
            if (string.IsNullOrWhiteSpace(data.AttributeName))
                ModelState.AddModelError(nameof(data.AttributeName), "Vui lòng nhập tên thuộc tính");

            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                ModelState.AddModelError(nameof(data.AttributeValue), "Vui lòng nhập giá trị thuộc tính");

            if (data.DisplayOrder <= 0)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Vui lòng nhập thứ tự hiển thị");

            if (!ModelState.IsValid)
            {
                return View("EditAttribute", data);
            }

            if (data.AttributeID == 0)
                await CatalogDataService.AddAttributeAsync(data);
            else
                await CatalogDataService.UpdateAttributeAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        /// <summary>
        /// Xóa thuộc tính của Mặt hàng khỏi hệ thống
        /// </summary>
        /// <param name="id">Mã mặt hàng có thuộc tính cần xóa</param>
        /// <param name="attributeId">Mã thuộc tính cần xóa</param>
        /// <returns></returns>
        public async Task<IActionResult> DeleteAttribute(int id, long attributeId)
        {
            ViewBag.Title = "Xóa thuộc tính";
            await CatalogDataService.DeleteAttributeAsync(attributeId);
            return RedirectToAction("Edit", new { id }); // Sau khi xóa thuộc tính, quay về trang cập nhật thông tin Mặt hàng
        }

        /// <summary>
        /// Hiển thị danh sách hình ảnh của Mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần lấy danh sách ảnh</param>
        /// <returns></returns>
        public async Task<IActionResult> ListPhotos(int productId)
        {
            ViewBag.Title = "Hình ảnh sản phẩm";
            ViewBag.ProductID = productId;

            var model = await CatalogDataService.ListPhotosAsync(productId);
            return View(model);
        }

        /// <summary>
        /// Bổ sung hình ảnh mới cho Mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng</param>
        /// <returns></returns>
        public IActionResult CreatePhoto(int id)
        {
            ViewBag.Title = "Bổ sung ảnh";
            var model = new ProductPhoto()
            {
                PhotoID = 0,
                ProductID = id,
                Photo = "",
                Description = "",
                DisplayOrder = 1,
                IsHidden = false
            };
            return View("EditPhoto", model);
        }

        /// <summary>
        /// Cập nhật hình ảnh của Mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng có ảnh cần cập nhật</param>
        /// <param name="photoId">Mã ảnh cần cập nhật</param>
        /// <returns></returns>
        public async Task<IActionResult> EditPhoto(int id, long photoId)
        {
            ViewBag.Title = "Cập nhật ảnh";
            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null)
                return RedirectToAction("Edit", new { id });

            return View(model);
        }

        /// <summary>
        /// Lưu ảnh của một sản phẩm
        /// </summary>
        /// <param name="data"></param>
        /// <param name="uploadPhoto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = data.PhotoID == 0 ? "Bổ sung ảnh" : "Cập nhật ảnh";

            //TODO : Kiểm tra tính hợp lệ của dữ liệu và thông báo lỗi nếu dl không hợp lệ

            if (data.ProductID <= 0)
                ModelState.AddModelError(nameof(data.ProductID), "Mặt hàng chưa được lưu. Vui lòng lưu mặt hàng trước khi bổ sung ảnh.");

            if (data.DisplayOrder <= 0)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Vui lòng nhập thứ tự hiển thị");

            if (string.IsNullOrWhiteSpace(data.Description))
                data.Description = "";

            if (uploadPhoto != null && uploadPhoto.Length > 0)
            {
                string extension = Path.GetExtension(uploadPhoto.FileName);
                string fileName = $"{Guid.NewGuid()}{extension}";
                string folder = Path.Combine(ApplicationContext.WWWRootPath, "images", "products");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await uploadPhoto.CopyToAsync(stream);
                }

                data.Photo = fileName;
            }

            if (data.PhotoID == 0 && string.IsNullOrWhiteSpace(data.Photo))
                ModelState.AddModelError(nameof(data.Photo), "Vui lòng chọn ảnh");

            if (!ModelState.IsValid)
            {
                return View("EditPhoto", data);
            }

            if (data.PhotoID == 0)
                await CatalogDataService.AddPhotoAsync(data);
            else
                await CatalogDataService.UpdatePhotoAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        /// <summary>
        /// Xóa ảnh của mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng có ảnh cần xóa</param>
        /// <param name="photoId">Mã ảnh cần xóa</param>
        /// <returns></returns>
        public async Task<IActionResult> DeletePhoto(int id, long photoId)
        {
            await CatalogDataService.DeletePhotoAsync(photoId);
            return RedirectToAction("Edit", new { id }); // Sau khi xóa ảnh, quay về trang cập nhật thông tin Mặt hàng
        }
    }
}
