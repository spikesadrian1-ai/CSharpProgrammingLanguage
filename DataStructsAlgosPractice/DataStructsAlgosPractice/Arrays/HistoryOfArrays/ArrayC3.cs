using System;
using System.Collections.Generic;
using System.Linq;

namespace DataStructsAlgosPractice.Arrays.HistoryOfArrays
{
    // C# 3.0 - C# ADDS LINQ BUT FUNCTIONAL C# NEEDED TO GET BETTER AT FUNCTIONAL PROGRAMMING
    public class ArrayC3
    {
        // SINCE WE ARE CREATING A LOT MORE FIRST CLASS FUNCTIONS CREATING A DELEGATE BECAME UNWANTED
        //delegate bool Predicate<T>(T value); 
        // C# WANTED TO BE MORE LIKE FUNCTIONAL LANGUAGES 

        public void C3()
        {
            // DEFINE THE ARRAY
            int[] array = { 3, 9, 5, 13, 12, 30 };
            ///
            ///int[] query = (int[])Filter(array, delegate (int x) { return x > 5; });
            /// OR
            ///var query = Filter(array, delegate (int x) => { return x > 5; }); // C#3.0 FEATURE 'VAR' 
            /// OR
            ///var query = Filter(array, x => x > 5); // C#3.0 LAMDA EXPRESSIONS FEATURE WITH NO 'TYPES'
            ///var query = Filter(Filter(array, x => x > 5), x => x % 3 == 0); // DEEMED TOO MESSY?!?
            /// SO
            ///var query = array.Filter( x => x > 5).Filter( x => x % 3 == 0); // SEE 'this'
            /// OR
            ///var query = array
            ///    .Where(x => x > 5) // CHANGE FILTER TO USING LINQ SYNTAX
            ///    .Where(x => x % 3 == 0); 
            ///    .Select(x => new { x, y = x*x });
            /// OR
            var query =
                from x in array
                where x > 5
                //select new { x, y = x*x };
                // CONVERT TO TUPLE
                select (x, y: x * x);

            // DISPLAY VALUES THAT MEET REQUIREMENTS 
            foreach (var value in query) { Console.WriteLine(value); }
            // OR
            // USE INLINE ( SEE BELOW ) 
            //foreach (var value in from x in array
            //                      where x > 5
            //                      select new { x, y = x * x }) { Console.WriteLine(value); } //// OR Console.WriteLine(value: value)
        }

        //static IEnumerable<T> Filter<T>(IEnumerable<T> src, Predicate<T> predicate) // USES DELEGATE
        //static IEnumerable<T> Filter<T>(IEnumerable<T> src, Func<T, bool> predicate) // C# 3.0 INTRO TO 'FUNC<T> ++'
        //static IEnumerable<T> Filter<T>(this IEnumerable<T> src, Func<T, bool> predicate) // 'this' was added to clear up query
        //{
        //    // SRC = INT[] ARRAY
        //    foreach (var value in src) { if (predicate(value)) yield return value; }

        //}
    }
}
