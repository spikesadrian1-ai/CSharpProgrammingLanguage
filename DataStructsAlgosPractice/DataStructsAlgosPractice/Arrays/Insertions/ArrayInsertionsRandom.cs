using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructsAlgosPractice.Arrays
{
    public class ArrayInsertionsRandom
    {
        public void ArrayRandom()
        {
            // INSERT ANYWHERE WITHIN THE ARRAY

            int[] intArray = new int[10];

            // CREATE A VARIABLE TO HOLD THE LENGTH OF THE ARRAY
            // USED FOR CAPACITY AND NOT INDEXING
            int length = 0;

            // ADDS DATA TO USE
            for (int i = 0; i < 8; i++)
            {
                // 1 IS OPTIONAL
                intArray[length] = i /*+ 1*/;
                length++;
            }

            // ADDS '8' TO THE END OF ARRAY
            intArray[length] = 8;
            //length++;

            for (int i = 4; i >= 2; i--)
            {
                // SHIFT ELEMENTS TO RIGHT
                intArray[i + 1] = intArray[i];
                // OR LEFT
                //intArray[i - 1] = intArray[i];
            }

            intArray[2] = 8;

            int value = 0;
                        
        }
    }
}
