using System;
using System.Collections.Generic;

namespace Patterns.Structural.Decorator
{
    public class RelativeDiscount //: IDiscount
    {
        public decimal Factor { get; }

        public RelativeDiscount(decimal factor)
        {
            if (factor <= 0 || factor > 1)
                throw new ArgumentOutOfRangeException(nameof(factor), "Discount factor must be between 0 and ");

            this.Factor = factor;
        }
         
        //IEnumerable<DiscountApplication> IDiscount.GetDiscountAmounts(Money price) 
        //{
        //    //yield return new($"Discount {this.Factor:P2}", price * this.Factor);
        //}

        public override string ToString() => $"Discount {this.Factor:P2}";
    }
}
