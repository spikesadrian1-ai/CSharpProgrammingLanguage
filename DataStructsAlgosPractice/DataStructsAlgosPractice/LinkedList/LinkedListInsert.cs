using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructsAlgosPractice.LinkedList
{
    public class Node
    {
        /* TO INSERT
         * 1. CREATE A NEW NODE
         * 2. ASSIGN DATA TO NEXT FIELD
         * 3. ASSIGN THE LEAD NODE (aka HEAD)
         * 4. 0(1) - TIME COMPLEXITY          
         */

        public int Data { get; set; }
        public Node? Next { get; set; }

        public void DisplayNode()
        {
            Console.WriteLine(Data);
        } 



    }
}
