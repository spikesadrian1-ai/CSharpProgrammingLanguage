using System.Collections.Generic;

namespace Patterns.Structural.Decorator
{
    public interface IDiscount
    {
        public IEnumerable<DiscountApplication> GetDiscountAmounts(Money price);
        public IDiscount Within(DiscountContext context) => this;

    }

    public record DiscountApplication(string Label, Money Amount);
}
