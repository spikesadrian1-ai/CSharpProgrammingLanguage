using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Creational.Factory.C._AbstractFactory
{
    public class NewYorkPizzaStoreWithAbstractFactory : PizzaStoreWithAbstractFactory
    {
        public NewYorkPizzaStoreWithAbstractFactory(IPizzaFactory pizzaFactory) : base(pizzaFactory)
        {

        }

        //public NewYorkPizzaStoreWithAbstractFactory() : this(new NewYorkPizzaFactory())
        //{ }
    }
}
