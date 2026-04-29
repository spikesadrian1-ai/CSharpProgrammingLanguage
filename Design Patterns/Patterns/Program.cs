using Patterns.Behavioral.Command;
using Patterns.Behavioral.TemplateMethod;
using Patterns.Creational.Factory;
using Patterns.Creational.Factory.C._AbstractFactory;
using System;
using System.Collections.Generic;
using IPizza = Patterns.Creational.Factory.IPizza;

namespace Patterns
{
    class Program
    {
        //readonly DoSomethingCommand doSomethingCommand;
        //public string t = "Hello AD";
        
        static void Main(string[] args)
        {
            CallControllerFunction();
            Console.WriteLine(newYorkPizza);
        }

        //static NewYorkPizza CallControllerFunction(string t, NewYorkPizza newYorkPizza)
        static NewYorkPizza CallControllerFunction()
        {
            //doSomethingCommand.Execute(string t);
            NewYorkPizzaFactory ny = new NewYorkPizzaFactory();
            //ny.CreatePizza(ingredients)

            NewYorkStylePizzaStore newYorkStylePizzaStore = new ();
            newYorkStylePizzaStore.TakeOrder();
            newYorkStylePizzaStore.ProcessPayment();
            newYorkStylePizzaStore.MakePizza();
            newYorkStylePizzaStore.CookPizza();
            newYorkStylePizzaStore.DeliverPizza();
            newYorkStylePizzaStore.CreatePizzaForDelivery();
            return newYorkPizza;

            //ChicagoPizza chicagoPizza = new (ingredients);
            //chicagoPizza.OrderPizza(ingredients);
            //chicagoPizza.CreatePizza(ingredients);
            //chicagoPizza.Ingredients.Add(t);
            //return chicagoPizza;
        }

        //Behavioral.TemplateMethod.IPizza pizza = new PizzaFactory();
        //ChicagoPizza ChicagoPizza = new ChicagoPizza(ingredients);

        //IPizza cg = ChicagoPizza.OrderPizza(ingredients).ToString();
        //Behavioral.TemplateMethod.IPizza pizza = (Behavioral.TemplateMethod.IPizza)new ChicagoPizza(ingredients);

        NewYorkPizzaFactory ny = new NewYorkPizzaFactory();

        //NewYorkPizza NewYorkPizza = new NewYorkPizza(ingredients);
        
        //NewYorkPizza yorkPizza = new NewYorkPizza(NewYorkPizza.OrderPizza(ingredients));
        NewYorkStylePizzaStore newYorkStylePizzaStore = new NewYorkStylePizzaStore();
        private static readonly IList<string> ingredients;

        public static NewYorkPizza newYorkPizza { get; private set; }
        //private static IList<string> ingredients;
    }
}
