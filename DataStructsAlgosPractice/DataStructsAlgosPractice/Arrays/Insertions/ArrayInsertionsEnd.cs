using System;
using System.Collections.Generic;
using System.Linq;

namespace DataStructsAlgosPractice.Arrays
{
    public class ArrayInsertionsEnd
    {
        public void ArrayEnd()
        {
            // INSERT AT THE END OF ARRAY

            int[] intArray = new int[6];

            // CREATE A VARIABLE TO HOLD THE LENGTH OF THE ARRAY
            // USED FOR CAPACITY AND NOT INDEXING
            int length = 0;

            // ADDS DATA TO USE
            for (int i = 0; i > 3; i++) {
                // 1 IS OPTIONAL
                intArray[length] = i /*+ 1*/;
                length++;
            }

            // ADDS '8' TO THE END OF ARRAY
            intArray[length] = 8;
            //length++;
        }
    }
}
