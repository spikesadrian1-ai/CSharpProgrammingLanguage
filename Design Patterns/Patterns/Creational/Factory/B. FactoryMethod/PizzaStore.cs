using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Creational.Factory.B._FactoryMethod
{
    public abstract class PizzaStore
    {
        /*  
         
         */
        public IPizza OrderPizza(IList<string> ingredients) 
        {
            IPizza pizza = CreatePizza(ingredients);
            pizza.Bake();
            pizza.Cut();
            pizza.Box();

            return pizza;
        }

        public abstract IPizza CreatePizza(IList<string> ingredients);

    }   
     //public class NewYorkPizza : PizzaStore
        //{
        //    private IList<string> ingredients;

        //    public NewYorkPizza(IList<string> ingredients)
        //    {
        //        this.ingredients = ingredients;
        //    }

        //    public override IPizza CreatePizza(IList<string> ingredients)
        //    {
        //        return new NewYorkPizza(ingredients);
        //    }
        //}
}
