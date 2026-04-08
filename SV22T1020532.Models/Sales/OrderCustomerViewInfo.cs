
namespace SV22T1020532.Models.Sales
{
    public class OrderCustomerViewModel
    {
        public int OrderID { get; set; }          // Mã đơn

        /// <summary>
        /// Ngày đặt hàng
        /// </summary>
        public DateTime OrderDate { get; set; }    // Ngày đặt

        /// <summary>
        /// Tổng tiền
        /// </summary>
        public decimal TotalAmount { get; set; }   // Tổng tiền

        public OrderStatusEnum Status { get; set; }         // Trạng thái (Chờ duyệt, Đã giao, v.v.)

        
    }
}
