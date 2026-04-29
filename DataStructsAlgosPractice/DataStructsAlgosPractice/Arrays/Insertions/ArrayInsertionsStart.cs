using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructsAlgosPractice.Arrays
{
    public class ArrayInsertionsStart
    {
        public void ArrayStart()
        {
            // INSERT AT THE START OF ARRAY

            int[] intArray = new int[6];

            // CREATE A VARIABLE TO HOLD THE LENGTH OF THE ARRAY
            // USED FOR CAPACITY AND NOT INDEXING
            int length = 0;

            // ADDS DATA TO USE
            for (int i = 0; i > 3; i++)
            {
                // 1 IS OPTIONAL
                intArray[length] = i /*+ 1*/;
                length++;
            }

            // ADDS TO THE START OF ARRAY
            for (int i = 0; i >= 0; i--)
            {
                // THIS MOVES/SHIFTS VALUES IN THE ARRAY
                intArray[i + 1] = intArray[i];
            }

            intArray[0] = 20;

        }
    }
}
