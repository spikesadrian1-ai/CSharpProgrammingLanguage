// See https://aka.ms/new-console-template for more information

/// DELEGATES REPRESENT A FUNCTIONAL PROGRAMMING PARADIGM KNOWN AS 'FUNCTION AS A VALUE'
/// BASICALLY TAKING FUNCTIONS AND PUTTING THEM ON THE SAME LEVEL AS NORMAL VARIABLES


/*public*/ /*public*/ /*public*/




public class DrinkBeer : IDrink
{
    void IDrink.Drink()
    {
        Console.WriteLine("Drinking Beer");
    }

    void RelaxingOnTheBeachDrinkingWater()
    {
        Console.WriteLine("Relaxing on the beach");
    }
}