using Patterns.Creational.Factory.B._FactoryMethod;
using Patterns.Creational.Factory.C._AbstractFactory;
using System;
using System.Collections.Generic;

namespace Patterns.Creational.Factory.A._SimpleFactory
{
    public class PizzaType : SimpleFactoryPattern
    {
        protected IPizza PizzaForDelivery;

        public IList<string> ingredients { get; private set; }

        //public PizzaType() { }

        //public PizzaType(string name) { }

        //IPizza GetPizza(string name) {  return null; }
        //IPizza Pizza = PizzaType.CreatePizza(CaliforniaPizza, ingredients);
        //IPizza pizza = CreatePizza(chicagoPizza, ingredients);
        //IPizza pizza = PizzaStore.ReferenceEquals(CreatePizza(CaliforniaPizza, ingredients));

        

        public /*override*/ void CaliforniaPizza()
        {
            /*PizzaType.*/CreatePizza(CaliforniaPizza, ingredients);
            //PizzaType.CreatePizza(GetCaliforniaPizza(), ingredients).Bake();
            PizzaForDelivery.Bake();
            PizzaType.CreatePizza(CaliforniaPizza, ingredients);//.Cut();
            PizzaForDelivery.Cut();
            PizzaType.CreatePizza(CaliforniaPizza, ingredients);//.Box();
            PizzaForDelivery.Box();

        }

        //private PizzaType GetCaliforniaPizza()
        //{
        //    throw new NotImplementedException();
        //}

        //private static object CreatePizza(Action californiaPizza, IList<string> ingredients)
        //{
        //    throw new NotImplementedException();
        //}

        //public /*override*/ void NewYork()
        //{
        //    //PizzaType.CreatePizza(NewYorkPizza, ingredients).Bake();

        //}

        public static object CreatePizza(Action CaliforniaPizza, IList<string> ingredients)
        {
            CaliforniaPizza.Invoke();
            PizzaType.CreatePizza(CaliforniaPizza, ingredients).ToString();
            PizzaType.CreatePizza(CaliforniaPizza, ingredients);
            PizzaStore.ReferenceEquals(CaliforniaPizza, ingredients).ToString();
            PizzaStore.Equals(CaliforniaPizza, ingredients);
            PizzaFactory.ReferenceEquals(CaliforniaPizza, ingredients.GetEnumerator()).ToString();
            //PizzaFactory.ReferenceEquals<CaliforniaPizza>(CaliforniaPizza, ingredients, false);
            //PizzaFactory.ReferenceEquals(CreatePizza(CaliforniaPizza, ingredients));
            
            //pizzaForDelivery.Cut();
            //pizzaForDelivery.Box();

            return CaliforniaPizza;

            //throw new NotImplementedException();
        }

        //public static void CreatePizza(Action CaliforniaPizza, IList<string> ingredients, IPizza pizzaForDelivery)
        //{
        //    CaliforniaPizza.Invoke();
        //    pizzaForDelivery.Bake();
        //    pizzaForDelivery.Cut();
        //    pizzaForDelivery.Box();
        //    //throw new NotImplementedException();
        //}

        public /*override*/ void ChicagoPizza()
        {
            PizzaType.CreatePizza(ChicagoPizza, ingredients);//.Bake();
            PizzaForDelivery.Bake();
            //PizzaType.CreatePizza(ChicagoPizza, ingredients);//.Cut();
            PizzaForDelivery.Cut();
            //PizzaType.CreatePizza(ChicagoPizza, ingredients);//.Box();
            PizzaForDelivery.Box();

            //return ChicagoPizza;

        }

        public static object CreatePizza(NewYorkPizza newYorkPizza, IList<string> ingredients)
        {
            //throw new NotImplementedException();
            //newYorkPizza.OrderPizza(ingredients);
            //newYorkPizza.CreatePizza(ingredients);
            //return newYorkPizza;

            PizzaType.CreatePizza(newYorkPizza, ingredients).ToString();
                
            return newYorkPizza;

        }

        public static object CreatePizza(ChicagoPizza chicagoPizza, IList<string> ingredients)
        {
            //throw new NotImplementedException();
            //chicagoPizza.Ingredients(ingredients);
            //chicagoPizza.OrderPizza(ingredients);
            chicagoPizza.CreatePizza(ingredients);
            //chicagoPizza.Ingredients.Add(chicagoPizza.OrderPizza(ingredients.ToString());
            //ChicagoPizza(ingredients, chicagoPizza);
            //PizzaType.CreatePizza(ChicagoPizza, ingredients);//.Bake();
            //PizzaForDelivery.Bake();
            //PizzaType.CreatePizza(ChicagoPizza, ingredients);//.Cut();
            //PizzaForDelivery.Cut();
            //PizzaType.CreatePizza(ChicagoPizza, ingredients);//.Box();
            //PizzaForDelivery.Box();

            return chicagoPizza;
        }
    }
}