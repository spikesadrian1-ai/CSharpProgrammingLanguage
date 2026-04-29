using Patterns.Behavioral.TemplateMethod;
using Patterns.Creational.Factory.B._FactoryMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Creational.Factory
{
    public class ChicagoPizza : PizzaStore
    {
        public ChicagoPizza(IList<string> ingredients)
        {
            Ingredients = ingredients;
        }

        public IList<string> Ingredients { get; }

        public override IPizza CreatePizza(IList<string> ingredients) => (IPizza)new ChicagoPizza(ingredients);
        
        //{
        //    ChicagoPizza chicagoPizza = new(ingredients);
        //    chicagoPizza.CreatePizza(ingredients);
        //    return CreatePizza(ingredients);

        //}

        //chicagoPizza.OrderPizza(ingredients);
        //return (IPizza)(CreatePizza(ingredients) as IList<string>);
        //_ = chicagoPizza.CreatePizza(ingredients);
        //chicagoPizza.Ingredients.Add(t);

        //NewYorkStylePizzaStore newYorkStylePizzaStore = new NewYorkStylePizzaStore();
        //newYorkStylePizzaStore.TakeOrder();
        //newYorkStylePizzaStore.ProcessPayment();
        //newYorkStylePizzaStore.CreatePizzaForDelivery();
        //newYorkStylePizzaStore.MakePizza();
        //newYorkStylePizzaStore.CookPizza();
        //newYorkStylePizzaStore.DeliverPizza();

        //return (IPizza)new ChicagoPizza(ingredients);


    }
}
