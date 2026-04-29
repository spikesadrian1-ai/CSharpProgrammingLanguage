// See https://aka.ms/new-console-template for more information

/// Type Safe Function Pointer
/// DELEGATES REPRESENT A FUNCTIONAL PROGRAMMING PARADIGM KNOWN AS 'FUNCTION AS A VALUE'
/// BASICALLY TAKING FUNCTIONS AND PUTTING THEM ON THE SAME LEVEL AS NORMAL VARIABLES
/// STACK = valueTypes
/// HEAP = referenceTypes


using System.Diagnostics;
using System.Reflection;

#region Procademy Understanding Deletgates & Events

int addition(int a, int b) => a + b;    //HEAP - MemoryAddress: 0x12356 | STACK - addition: 0x12356

Sum sum = new Sum(addition);    //STACK - Sum: 0.X12356
int result = sum(20, 30);
Console.WriteLine(result);

delegate int Sum(int a, int b);


#endregion Procademy Understanding Deletgates & Events

//#region RawCoding Delegate / Action / Func Eaxmple

//Run(DrinkWater);

//RelaxingOnTheBeach(DrinkWine, DrinkBeer);

/////DrinkBeer();
/////DrinkWater();
/////DrinkWine();
/////RelaxingOnTheBeach(new DrinkWater());

//void DrinkWater() => Console.WriteLine("Drink Water");
//void DrinkWine() => Console.WriteLine("Drink Wine");
//void DrinkBeer() => Console.WriteLine("Drink Beer");

//void RelaxingOnTheBeach(Action drink, Action _drink)
//{
//    Console.WriteLine("before relaxing on the beach with a glass of "/* + _drink?.DynamicInvoke()*/);
//    //if (drink != null)
//    //    drink();
//    drink?.Invoke();
//}

//void Run(DrinkingAction _drink)// or Run(Action _drink) 
//{
//    Console.WriteLine(_drink.DynamicInvoke() + $"Before running" );// {drink.Method};)
//}

//delegate void DrinkingAction();


////void RelaxingOnTheBeach(IDrink drink)
////{
////    Console.WriteLine("Relaxing on the beach");
////    if (drink != null)
////    {
////        drink?.Drink();
////    }
////}

////void RelaxingOnTheBeachDrinkingWine()
////{
////    Console.WriteLine("Relaxing on the beach");
////}

////void RelaxingOnTheBeachDrinkingBeer()
////{
////    Console.WriteLine("Relaxing on the beach");
////}

//#endregion RawCoding Delegate / Action / Func Eaxmple


