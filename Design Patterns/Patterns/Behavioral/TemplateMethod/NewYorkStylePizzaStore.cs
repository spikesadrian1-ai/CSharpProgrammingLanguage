using Patterns.Creational.Factory;
using Patterns.Creational.Factory.A._SimpleFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Behavioral.TemplateMethod
{
    public class NewYorkStylePizzaStore : BasePizzaStore
    {
        readonly NewYorkPizza newYorkPizza;

        readonly List<string> ingredients = new /*List<string>*/();
        public override void TakeOrder()
        {
            ingredients.Add("water");
            //ingredients.Add(ingredients[0]);
            //ingredients.Add($"{ingredients[1]}");
            ingredients.AddRange(ingredients);
            //newYorkPizza.OrderPizza(ingredients);
            //return ingredients;
        
        }

        public override void MakePizza()
        {
            newYorkPizza.CreatePizza(ingredients);
        }

        public override void CookPizza()
        {
            PizzaForDelivery.Bake(/*ingredients*/);
            PizzaForDelivery.Cut();
            PizzaForDelivery.Box();
        }

    }
}
