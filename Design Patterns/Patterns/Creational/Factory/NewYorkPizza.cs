using Patterns.Behavioral.TemplateMethod;
using Patterns.Creational.Factory.A._SimpleFactory;
using Patterns.Creational.Factory.B._FactoryMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Creational.Factory
{
    public class NewYorkPizza : PizzaStore
    {
        //WITH CONSTRUCTOR
        ////public NewYorkPizza(IList<string> ingredients)
        ////{
        ////}

        //WITH PROPERTIES
        ////public NewYorkPizza(IList<string> ingredients)
        ////{
        ////    Ingredients = ingredients;
        ////}

        ////public IList<string> Ingredients { get; }

        //WITH FIELDS
        private IList<string> ingredients;

        public NewYorkPizza(IList<string> ingredients)
        {
            this.ingredients = ingredients;
        }


        //public override IPizza CreatePizza(IList<string> ingredients) => (IPizza)new NewYorkPizza(ingredients);

        public override IPizza CreatePizza(IList<string> ingredients) 
        {
            //NewYorkStylePizzaStore newYorkStylePizzaStore = new NewYorkStylePizzaStore();
            //newYorkStylePizzaStore.TakeOrder();
            //newYorkStylePizzaStore.MakePizza();
            //newYorkStylePizzaStore.CookPizza();
            //newYorkStylePizzaStore.DeliverPizza();
            //newYorkStylePizzaStore.CreatePizzaForDelivery();
            //return CreatePizza(ingredients);

            IPizza NewYorkPizza = OrderPizza(ingredients);
            NewYorkPizza.Bake();
            NewYorkPizza.Cut();
            NewYorkPizza.Box();
            return NewYorkPizza;

            //CreatePizza(ingredients);
            ////return CreatePizza(ingredients.ToList());
            //return CreatePizza(ingredients);

        }

        

    }
}
