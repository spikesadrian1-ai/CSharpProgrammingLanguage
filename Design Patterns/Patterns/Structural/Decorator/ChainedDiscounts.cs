using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Structural.Decorator
{
    public class ChainedDiscounts : IDiscount
    {
        private IEnumerable<IDiscount> Discounts { get; }

        public ChainedDiscounts(IEnumerable<IDiscount> discounts) =>
            Discounts = discounts.ToList();

        IEnumerable<DiscountApplication> IDiscount.GetDiscountAmounts(Money price)
        {
            //Discounts == ChainedDiscounts( 
            throw new NotImplementedException();
        }
    }
}
