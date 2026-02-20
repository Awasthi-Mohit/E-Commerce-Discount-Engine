using E_Commerce_Discount_Engine.IRepository;
using E_Commerce_Discount_Engine.Migrations;
using E_Commerce_Discount_Engine.Models;

namespace E_Commerce_Discount_Engine.Repository
{
    public class DiscountEngine
    {
        private readonly IEnumerable<IDiscount> _discounts;

        public DiscountEngine(IEnumerable<IDiscount>  discounts)
        {
                _discounts = discounts;
        }

        public decimal GetFinalTotal(List<Cratitems> items)
        {
            if (items == null || !items.Any())
                return 0;

            var subtotal = items.Sum(x => x.Price * x.Quantity);

            decimal maxDiscount = 0;

            foreach (var discount in _discounts)
            {
                var discountAmount = discount.CalculateDiscount(items);

                if (discountAmount > maxDiscount)
                    maxDiscount = discountAmount;
            }

            return subtotal - maxDiscount;
        }
    }
}
