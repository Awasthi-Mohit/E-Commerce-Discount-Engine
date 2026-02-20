using E_Commerce_Discount_Engine.IRepository;
using E_Commerce_Discount_Engine.Models;

namespace E_Commerce_Discount_Engine.Repository
{
    public class BogoDiscount : IDiscount
    {
        public decimal CalculateDiscount(List<Cratitems> items)
        {
            decimal discount = 0;

            foreach (var item in items)
            {
                if (item.Quantity >= 2)
                {
                    discount += item.Price; 
                }
            }

            return discount;
        }
    }
}
