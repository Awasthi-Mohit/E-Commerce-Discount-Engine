using E_Commerce_Discount_Engine.Models;

namespace E_Commerce_Discount_Engine.IRepository
{
    public interface IDiscount
    {
        decimal CalculateDiscount(List<Cratitems> items);

    }
}
