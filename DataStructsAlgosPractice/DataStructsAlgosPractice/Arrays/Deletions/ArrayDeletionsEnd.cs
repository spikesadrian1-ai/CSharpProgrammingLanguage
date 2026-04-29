using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructsAlgosPractice.Arrays
{
    public class ArrayDeletionsEnd
    {
        public void ADE() 
        {        
            // CREATE ARRAY
            int[] intArray = new int[9];
            // FIND LENGTH
            int length = 0;
            //
            for (int i = 0; i < 6; i++)
		    {
                intArray[length] = i;
                length++;
		    }
            // SHORTENS VISIBLE ARRAY
            length--;
            //
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(intArray[i]);
            }
        }
    }
}
