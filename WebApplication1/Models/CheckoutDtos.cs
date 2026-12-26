/*
 * Ho ten sinh vien: Vo Minh Quang
 * Mo ta: Cac lop DTO phuc vu nghiep vu thanh toan gio hang POS (Tiet 5)
 */
namespace MiniSupermarket.API.Models
{
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CheckoutRequestDto
    {
        // Tai khoan thu ngan dang dung ca truc
        public string CashierUsername { get; set; } = string.Empty;

        // Ma dinh danh khach hang (trong VoMinhQuang_BachHoaBaTuDb, khach vang lai la CustomerId = 16)
        public int CustomerId { get; set; }

        // Danh sach cac mon hang can thanh toan
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
