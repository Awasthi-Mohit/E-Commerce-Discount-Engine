namespace E_Commerce_Discount_Engine.Models
{
    public class CartViewModel
    {
        public List<Cratitems> Items { get; set; } = new();

        public decimal SubTotal { get; set; }
        public decimal FinalTotal { get; set; }
    }
}
