using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructsAlgosPractice.Arrays
{
    public class ArrayDeletionsRandom
    {
        public void ADR()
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
            // MOVES LEFT
            for (int i = 4; i < length; i++)
            {
                intArray[i - 1] = intArray[i];
            }
            // ?
            //intArray[length] = 0; 
            // SHORTENS VISIBLE ARRAY
            length--;

            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(intArray[i]);
            }
        }
    }
}
