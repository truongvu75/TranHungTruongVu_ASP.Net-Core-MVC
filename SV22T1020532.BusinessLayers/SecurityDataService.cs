using SV22T1020532.DataLayers.Interfaces;
using SV22T1020532.DataLayers.SQLServer;
using SV22T1020532.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020532.BusinessLayers
{
    public static class SecurityDataService
    {
        private static readonly IUserAccountRepository employeeAccountDB;
        private static readonly IUserAccountRepository customerAccountDB;


        static SecurityDataService()
        {
            employeeAccountDB = new EmployeeAccountRepository(Configuration.ConnectionString);
            customerAccountDB = new CustomerAccountRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Kiểm tra đăng nhập của người dùng, nếu thành công trả về thông tin tài khoản, ngược lại trả về null
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<UserAccount?> AuthenticateEmployeeAsync(string userName, string password)
        {
            return await employeeAccountDB.AuthenticateAsync(userName, password);
        }

        /// <summary>
        /// Thay đổi mật khẩu tài khoản nhân viên
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public static async Task<bool> ChangePasswordEmployeeAsync(int userId, string newPassword)
        {
            return await employeeAccountDB.ChangePasswordAsync(userId, newPassword);
        }

        /// <summary>
        /// Kiểm tra đăng nhập của khách hàng, nếu thành công trả về thông tin tài khoản, ngược lại trả về null
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<UserAccount?> AuthenticateCustomerAsync(string userName, string password)
        {
            return await customerAccountDB.AuthenticateAsync(userName, password);
        }

        /// <summary>
        /// Thay đổi mật khẩu tài khoản khách hàng
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public static async Task<bool> ChangePasswordCustomerAsync(int userId, string newPassword)
        {
            return await customerAccountDB.ChangePasswordAsync(userId, newPassword);
        }

    }
}
