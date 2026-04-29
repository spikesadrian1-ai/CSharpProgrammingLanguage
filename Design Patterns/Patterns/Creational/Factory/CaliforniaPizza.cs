using Patterns.Creational.Factory.B._FactoryMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Creational.Factory
{
    public class CaliforniaPizza : PizzaStore
    {
        public CaliforniaPizza(IList<string> ingredients)
        {
            Ingredients = ingredients;
        }

        public IList<string> Ingredients { get; }

        public override IPizza CreatePizza(IList<string> ingredients)
        {
            CaliforniaPizza californiaPizza = new(ingredients);
            californiaPizza.CreatePizza(ingredients);
            //return (IPizza)(CreatePizza(ingredients) as IList<string>);
            return CreatePizza(ingredients);
        }
    }
}
