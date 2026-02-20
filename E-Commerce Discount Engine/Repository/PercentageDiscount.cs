using E_Commerce_Discount_Engine.IRepository;
using E_Commerce_Discount_Engine.Models;

namespace E_Commerce_Discount_Engine.Repository
{
    public class PercentageDiscount : IDiscount
    {
        public decimal CalculateDiscount(List<Cratitems> items)
        {
            var subtotal = items.Sum(x => x.Price * x.Quantity);

            if (subtotal > 100)
            {
                return subtotal * 0.10m;
            }

            return 0;
        }
    }
}
