namespace Patterns.Structural.Decorator
{
    public class PriceLine
    {
        //public object Label { get; internal set; }
        public string V { get; }
        public Money OriginalPrice { get; }

        //public object Amount;
        public decimal Amount { get; internal set; }
        public string Label { get; internal set; }


        public PriceLine(
            string label
            , decimal amount
            //, string v
            //, Money originalPrice
            )
        {
            this.Label = label;
            this.Amount = amount;
            //this.V = v;
            //this.OriginalPrice = originalPrice;
        }

        public PriceLine(string v, Money originalPrice)
        {
            V = v;
            OriginalPrice = originalPrice;
        }

        public PriceLine()
        {
        }
    }
}