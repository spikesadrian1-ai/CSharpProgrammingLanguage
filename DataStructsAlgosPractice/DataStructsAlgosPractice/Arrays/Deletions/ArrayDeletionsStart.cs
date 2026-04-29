using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructsAlgosPractice.Arrays
{
    public class ArrayDeletionsStart
    {
        public void ADS()
        {
            // CREATE ARRAY
            int[] intArray = new int[9];
            // FIND LENGTH
            int length = 0;
            // ITERATES OVER THE ARRAY
            for (int i = 0; i < 6; i++)
            {
                intArray[length] = i;
                length++;
            }
            //
            for (int i = 1; i < length; i++)
            {
                intArray[i - 1] = intArray[i];
            }
            // SHORTENS VISIBLE ARRAY
            length--;

            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(intArray[i]);
            }
        }
    }
}
