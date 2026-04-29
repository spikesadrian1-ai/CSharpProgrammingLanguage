using System.Collections.Generic;
using System.Linq;

namespace Patterns.Structural.Decorator
{
    public class BookDetails
    {
        readonly PriceLine priceLine;
        public BookDetails(PriceLine priceLine)
        {
            this.priceLine = priceLine;
        }


        private List<PriceLine> CalculatePriceLines(Money originalPrice)
        {
            List<PriceLine> priceLines = new()
            {
                new("Original Price", originalPrice)
            };
            
            priceLines.AddRange(Discount
            .GetDiscountAmounts(originalPrice)
            .Select(a =>
            {
                return new PriceLine(
                    //a.Label,
                    //a.Amount
                    );
            }));

            if (priceLines.Count > 1)
            {
                //PriceLine finalPrice =
                //    new("Final Price", originalPrice - priceLines.Skip(1).Sum(selector: line => line.Amount));
                //priceLines.Add(finalPrice);
            }
            
            return priceLines;

        }
        


    }
}
