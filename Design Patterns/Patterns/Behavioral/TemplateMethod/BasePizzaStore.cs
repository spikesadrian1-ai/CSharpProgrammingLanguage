using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Behavioral.TemplateMethod
{
    public abstract class BasePizzaStore
    {
        protected IPizza PizzaForDelivery;

        public IPizza CreatePizzaForDelivery()
        {
            TakeOrder();
            ProcessPayment();
            MakePizza();
            CookPizza();
            DeliverPizza();
            return PizzaForDelivery;
        }

        // COULD BE VIRTUAL
        public abstract void TakeOrder();
        public abstract void MakePizza();
        public abstract void CookPizza();

        // GOING TO HAVE SOMETHINGS THAT WONT CHANGE WITH THE PROCESS
        internal void ProcessPayment() 
        {
            // 
        }

        internal void DeliverPizza()
        {
            // 
        }

        internal void Bake(/*List<string> ingredients*/) {
            
        }

    }
}
