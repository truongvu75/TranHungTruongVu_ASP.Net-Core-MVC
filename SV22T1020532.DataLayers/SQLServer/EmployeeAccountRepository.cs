using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020532.DataLayers.Interfaces;
using SV22T1020532.Models.HR;
using SV22T1020532.Models.Security;

namespace SV22T1020532.DataLayers.SQLServer
{
    /// <summary>
    /// Cài đặt các phép xử lý dữ liệu liên quan đến tài khoản người dùng
    /// </summary>
    public class EmployeeAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public EmployeeAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Kiểm tra thông tin đăng nhập của người dùng
        /// </summary>
        /// <param name="userName">Tên đăng nhập</param>
        /// <param name="password">Mật khẩu</param>
        /// <returns>
        /// Trả về thông tin tài khoản nếu đăng nhập hợp lệ,
        /// ngược lại trả về null
        /// </returns>
        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            var account = await connection.QueryFirstOrDefaultAsync<UserAccount>(
                @"SELECT 
                        CAST(EmployeeID AS NVARCHAR(50)) AS UserId,
                        Email AS UserName,
                        FullName AS DisplayName,
                        Email,
                        Photo,
                        RoleNames
                  FROM Employees
                  WHERE Email = @userName
                        AND Password = @password
                        AND IsWorking = 1",
                new { userName, password });

            return account;
        }

        /// <summary>
        /// Đổi mật khẩu của tài khoản
        /// </summary>
        /// <param name="userName">Tên đăng nhập</param>
        /// <param name="password">Mật khẩu mới</param>
        /// <returns>true nếu đổi mật khẩu thành công</returns>
        public async Task<bool> ChangePasswordAsync(int userId, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            int rows1 = await connection.ExecuteAsync(
                @"UPDATE Employees
                  SET Password = @password
                  WHERE EmployeeID = @userId",
                new { userId, password });

            return (rows1) > 0;
        }
    }
}