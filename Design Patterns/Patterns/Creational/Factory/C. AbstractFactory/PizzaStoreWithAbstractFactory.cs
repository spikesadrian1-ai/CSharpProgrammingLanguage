using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Creational.Factory.C._AbstractFactory
{
    public abstract class PizzaStoreWithAbstractFactory
    {
        private readonly IPizzaFactory _pizzaFactory;

        protected PizzaStoreWithAbstractFactory(IPizzaFactory pizzaFactory) {
            _pizzaFactory = pizzaFactory;
        }

        public IPizza OrderPizza(IList<string> ingredients) 
        {
            IPizza pizza = _pizzaFactory.CreatePizza(ingredients);
            pizza.Bake();
            pizza.Cut();
            pizza.Box();
            return pizza;
        }
    }
}
