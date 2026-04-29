using System.Collections.Generic;
using System.Linq;

namespace Patterns.Structural.Decorator
{
    public record NoDiscount : IDiscount
    {
        // NULL OBJECT PATTERN
        //IEnumerable<DiscountApplication> IDiscount.GetDiscountAmounts(Money price) =>
        //    Enumerable.Empty<DiscountApplication>();
        public IEnumerable<DiscountApplication> GetDiscountAmounts(Money price)
        {
            return Enumerable.Empty<DiscountApplication>();
        }
    }
}
