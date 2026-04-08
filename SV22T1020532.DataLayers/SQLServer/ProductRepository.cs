using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020532.DataLayers.Interfaces;
using SV22T1020532.Models.Catalog;
using SV22T1020532.Models.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SV22T1020532.DataLayers.SQLServer
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            // 1. Khởi tạo điều kiện gốc (Dùng 1=1 để nối AND dễ dàng hơn)
            var sqlWhere = " WHERE (ProductName LIKE @keyword OR @keyword = '') ";
            var parameters = new DynamicParameters();

            parameters.Add("keyword", $"%{input.SearchValue}%");

            // 2. Thêm điều kiện động (Chỉ thêm khi giá trị khác 0)
            if (input.CategoryID != 0)
            {
                sqlWhere += " AND CategoryID = @categoryId";
                parameters.Add("categoryId", input.CategoryID);
            }

            if (input.SupplierID != 0)
            {
                sqlWhere += " AND SupplierID = @supplierId";
                parameters.Add("supplierId", input.SupplierID);
            }

            // Lọc giá: Chỉ lọc khi giá trị > 0. 
            // Nếu truyền vào 0, hệ thống sẽ hiểu là không giới hạn khoảng giá đó.
            if (input.MinPrice.HasValue && input.MinPrice > 0)
            {
                sqlWhere += " AND Price >= @minPrice";
                parameters.Add("minPrice", input.MinPrice);
            }

            if (input.MaxPrice.HasValue && input.MaxPrice > 0)
            {
                sqlWhere += " AND Price <= @maxPrice";
                parameters.Add("maxPrice", input.MaxPrice);
            }

            // 3. Tính toán phân trang
            int offset = (input.Page - 1) * input.PageSize;
            if (offset < 0) offset = 0;

            parameters.Add("offset", offset);
            parameters.Add("pagesize", input.PageSize);

            // 4. Thực thi lấy tổng số dòng (Count)
            var countSql = $"SELECT COUNT(*) FROM Products {sqlWhere}";
            int rowCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

            // 5. Thực thi lấy dữ liệu (Data)
            var dataSql = $@"SELECT *
                             FROM Products 
                             {sqlWhere}
                             ORDER BY ProductName
                             OFFSET @offset ROWS
                             FETCH NEXT @pagesize ROWS ONLY";

            var data = await connection.QueryAsync<Product>(dataSql, parameters);

            return new PagedResult<Product>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        public async Task<Product?> GetAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Product>(
                "SELECT * FROM Products WHERE ProductID = @productID",
                new { productID });
        }

        public async Task<int> AddAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"INSERT INTO Products(ProductName, ProductDescription, SupplierID, CategoryID, Unit, Price, Photo, IsSelling)
                           VALUES(@ProductName, @ProductDescription, @SupplierID, @CategoryID, @Unit, @Price, @Photo, @IsSelling);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE Products
                           SET ProductName = @ProductName,
                               ProductDescription = @ProductDescription,
                               SupplierID = @SupplierID,
                               CategoryID = @CategoryID,
                               Unit = @Unit,
                               Price = @Price,
                               Photo = @Photo,
                               IsSelling = @IsSelling
                           WHERE ProductID = @ProductID";
            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            int rows = await connection.ExecuteAsync("DELETE FROM Products WHERE ProductID = @productID", new { productID });
            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            int count = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM OrderDetails WHERE ProductID = @productID",
                new { productID });
            return count > 0;
        }

        // Các hàm quản lý Ảnh và Thuộc tính giữ nguyên như cũ...
        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            var data = await connection.QueryAsync<ProductAttribute>(
                "SELECT * FROM ProductAttributes WHERE ProductID = @productID", new { productID });
            return data.ToList();
        }

        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ProductAttribute>(
                "SELECT * FROM ProductAttributes WHERE AttributeID = @attributeID", new { attributeID });
        }

        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"INSERT INTO ProductAttributes(ProductID, AttributeName, AttributeValue, DisplayOrder)
                           VALUES(@ProductID, @AttributeName, @AttributeValue, @DisplayOrder);
                           SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE ProductAttributes
                           SET AttributeName = @AttributeName,
                               AttributeValue = @AttributeValue,
                               DisplayOrder = @DisplayOrder
                           WHERE AttributeID = @AttributeID";
            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);
            int rows = await connection.ExecuteAsync("DELETE FROM ProductAttributes WHERE AttributeID = @attributeID", new { attributeID });
            return rows > 0;
        }

        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            var data = await connection.QueryAsync<ProductPhoto>(
                "SELECT * FROM ProductPhotos WHERE ProductID = @productID", new { productID });
            return data.ToList();
        }

        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ProductPhoto>(
                "SELECT * FROM ProductPhotos WHERE PhotoID = @photoID", new { photoID });
        }

        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"INSERT INTO ProductPhotos(ProductID, Photo, Description, DisplayOrder, IsHidden)
                           VALUES(@ProductID, @Photo, @Description, @DisplayOrder, @IsHidden);
                           SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE ProductPhotos
                           SET Photo = @Photo,
                               Description = @Description,
                               DisplayOrder = @DisplayOrder,
                               IsHidden = @IsHidden
                           WHERE PhotoID = @PhotoID";
            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);
            int rows = await connection.ExecuteAsync("DELETE FROM ProductPhotos WHERE PhotoID = @photoID", new { photoID });
            return rows > 0;
        }

        public async Task<bool> DeletePhotosByProductAsync(int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "DELETE FROM ProductPhotos WHERE ProductID = @id";
            int rows = await connection.ExecuteAsync(sql, new { id = productId });
            return rows >= 0;
        }

        public async Task<bool> DeleteAttributesByProductAsync(int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "DELETE FROM ProductAttributes WHERE ProductID = @id";
            int rows = await connection.ExecuteAsync(sql, new { id = productId });
            return rows >= 0;
        }
    }
}