
namespace SV22T1020532.Models.Sales
{
    /// <summary>
    /// Thông tin đầy đủ của một đơn hàng có tổng tiền (DTO)
    /// </summary>
    public class OrderWithTotalViewInfo : OrderViewInfo
    {
        /// <summary>
        /// Tổng tiền của hóa đơn
        /// </summary>
        public decimal TotalAmount { get; set; }
    }
}
