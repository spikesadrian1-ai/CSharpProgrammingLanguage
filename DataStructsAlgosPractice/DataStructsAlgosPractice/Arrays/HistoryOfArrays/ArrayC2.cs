using System;
//using System.Collections;
using System.Collections.Generic;

namespace DataStructsAlgosPractice.Arrays.HistoryOfArrays
{
    // C# 2.0 - C# ADDS GENERICS
    public class ArrayC2
    {
        // INTRO OF GENERICS INTO DELEGATES
        delegate bool Predicate<T>(T value); // ADDS GENERICS TO DELEGATES

        public void C2() 
        {
            // DEFINE THE ARRAY
            int[] array = { 3, 9, 5, 13, 12, 30 };

            /// ARRAY QUERY WITH FILTERING OF ARRAY VIA BOOL (TRUE/FALSE)
            ///int[] query = (int[])Filter(array, GreaterThanFive); // WILL NEED TO BE EXPLICITLY CAST '(int[])'
            ///
            /// OR REPLACE BOOL 'GreaterThanFive' WITH AN ANONYMOUS DELEGATE 
            int[] query = (int[])Filter(array, delegate (int x) { return x > 5; });

            // DISPLAY VALUES THAT MEET REQUIREMENTS 
            foreach (int value in query) { Console.WriteLine(value); }
        }

        // FILTER DEFINITION
        //static bool GreaterThanFive(int x) { return x > 5; }

        // FILTER SYNTAX WITH THE USE OF A DELEGATE 'PREDICATE'
        //static T[] Filter<T>(T[] src /*array*/, Predicate<T> predicate) 
        // OR
        static IEnumerable<T> Filter<T>(IEnumerable<T> src, Predicate<T> predicate)
        {
            // SRC = INT[] ARRAY
            foreach (T value in src) { if (predicate(value)) yield return value; }

            /// CREATE NEW ARRAYLIST 'DST'
            ///List<T> dst = new List<T>(); // C# 2.0 - WITH THE INTRO OF SYSTEM.COLLECTIONS.GENERIC 'ARRAYLIST' IS NO LONGER NEEDED
            /// SRC = INT[] ARRAY
            ///foreach (T value in src) { if (predicate(value)) dst.Add(value); }
            ///return /*result*/ dst.ToArray(); // C# 2.0 - CAN CALL

            /// CREATE NEW ARRAYLIST 'DST'
            ///List<T> dst = new List<T>(); // C# 2.0 - WITH THE INTRO OF SYSTEM.COLLECTIONS.GENERIC 'ARRAYLIST' IS NO LONGER NEEDED
            /// SRC = INT[] ARRAY
            ///foreach (T value in src) { if (predicate(value)) dst.Add(value); }
            ///
            ///T[] result = new T[dst.Count];
            ///
            ///for (int i = 0; i < result.Length; i++) { result[i] = /*(T)*/dst[i]; } // C# 2.0 - NO NEED TO CAST ANYMORE
            ///
            ///return /*result*/ dst.ToArray(); // C# 2.0 - CAN CALL
        }
    }
}
