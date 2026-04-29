using System;
using System.Collections;

namespace DataStructsAlgosPractice.Arrays.HistoryOfArrays
{
    // C# 1.0 - NO PARAMETRIC POLYMORPHISM(FUNCTIONAL) ABILITIES INSIDE OF C# WHICH HAS GONE THE SUBTYPE POLYMORPHISM
    public class ArrayC1
    {
        delegate bool Predicate(int value);

        public void C1()
        {
            // DEFINE THE ARRAY
            int[] array = { 3, 9, 5, 13, 12, 30 };

            // ARRAY QUERY WITH FILTERING OF ARRAY VIA BOOL (TRUE/FALSE)
            int[] query = Filter(array, GreaterThanFive);

            // DISPLAY VALUES THAT MEET REQUIREMENTS 
            foreach (int value in query) { Console.WriteLine(value); }
        }

        // FILTER DEFINITION
        static bool GreaterThanFive(int x) { return x > 5; }

        // FILTER SYNTAX WITH THE USE OF A DELEGATE 'PREDICATE'
        // src = array
        static int[] Filter(int[] src, Predicate predicate)
        {
            // CREATE NEW ARRAYLIST 'DST'
            ArrayList dst = new ArrayList();

            // SRC = INT[] ARRAY
            foreach (int value in src) { if (predicate(value)) dst.Add(value); }
            int[] result = new int[dst.Count];
            for (int i = 0; i < result.Length; i++) { result[i] = (int)dst[i]; }
            return result;
        }
    }
}
