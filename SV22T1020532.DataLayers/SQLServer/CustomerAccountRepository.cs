using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020532.DataLayers.Interfaces;
using SV22T1020532.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020532.DataLayers.SQLServer
{
    public class CustomerAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Contructor
        /// </summary>
        /// <param name="connectionString"></param>
        public CustomerAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Kiểm tra thông tin đăng nhập của Khách hàng
        /// (Trả về thông tin tài khoản nếu hợp lệ, ngược lại trả về null)
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            var account = await connection.QueryFirstOrDefaultAsync<UserAccount>(
                @"SELECT 
                CAST(CustomerID AS NVARCHAR(50)) AS UserId,
                Email AS UserName,
                CASE 
                    WHEN ContactName IS NOT NULL AND ContactName <> '' 
                        THEN ContactName 
                    ELSE CustomerName 
                END AS DisplayName,
                Email
          FROM Customers
          WHERE Email = @userName
                AND Password = @password
                AND IsLocked = 0",
                new { userName, password });

            return account;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            int rows1 = await connection.ExecuteAsync(
                @"UPDATE Customers
                  SET Password = @password
                  WHERE CustomerID = @userId",
                new { userId, password });

            return (rows1) > 0;
        }
    }
}
