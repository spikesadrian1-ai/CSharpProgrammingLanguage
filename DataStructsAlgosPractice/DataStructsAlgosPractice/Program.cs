using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DataStructsAlgosPractice.Arrays.HistoryOfArrays;
using DataStructsAlgosPractice.LinkedList;

namespace DataStructsAlgosPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            #region ARRAY IN C#1
            // DEFINE THE ARRAY
            int[] arrayC1 = { 3, 9, 5, 13, 12, 30 };

            /// EMPTY ARRAY
            int[]/*[]*/ EmArray = { };

            // ARRAY QUERY WITH FILTERING OF ARRAY VIA BOOL (TRUE/FALSE)
            int[]/*[]*/ queryC1 = Filter(arrayC1, GreaterThanFive);

            // DISPLAY VALUES THAT MEET REQUIREMENTS 
            foreach (int valueC1 in queryC1) { Console.WriteLine($"C#1 =  {valueC1}"); }
            #endregion ARRAY IN C#1

            #region ARRAY IN C#2

            /// ARRAY QUERY WITH FILTERING OF ARRAY VIA BOOL (TRUE/FALSE)
            int[] query = (int[])Filter(arrayC1, GreaterThanFive); // WILL NEED TO BE EXPLICITLY CAST '(int[])'
            /// OR REPLACE BOOL 'GreaterThanFive' WITH AN ANONYMOUS DELEGATE 
            int[] queryC2 = (int[])Filter(arrayC1, delegate (int ALL) { return ALL > 5; });

            /// DISPLAY VALUES THAT MEET REQUIREMENTS 
            foreach (int valueC2 in queryC2) { Console.WriteLine($"C#2 = {valueC2}"); }
            #endregion ARRAY IN C#2

            #region ARRAY IN C#3

            var queryC3 =
                from ALL in arrayC1
                where ALL > 5
                
                //select new { ALL, y = ALL*ALL };
                // CONVERT TO TUPLE
                select (ALL, LEFTOVER: ALL * ALL);

            // DISPLAY VALUES THAT MEET REQUIREMENTS 
            foreach (var valueC3 in queryC3) {
                Console.WriteLine($"C#3 = {valueC3}"); 
            }

            Console.WriteLine(arrayC1);
            #endregion ARRAY IN C#3
                        
            Node nodeA = new Node
            {
                Data = 354
            };
            Node nodeB = new Node
            {
                Data = 654654
            };
            Node nodeC = new Node
            {
                Data = 96646
            };
            Node nodeD = new Node
            {
                Data = 126546
            };

            nodeA.Next = nodeB;
            nodeB.Next = nodeC;
            nodeC.Next = nodeD;
            nodeD.Next = null;
        }

        #region ARRAY IN C#1
        static bool GreaterThanFive(int ALL) { return ALL < 5; }
        delegate bool Predicate(int valueC1);
        //delegate bool Predicate(int valueC4);

        private static int[]/*[]*/ Filter(int[] arrayC1, Predicate predicate)
        {
            // CREATE NEW ARRAYLIST 'DST'
            ArrayList dst = new ArrayList();
            ArrayList empty = new ArrayList();

            // SRC = INT[] ARRAY
            foreach (int valueC1 in arrayC1) { if (predicate(valueC1)) dst.Add(valueC1); }
            int[] result = new int[dst.Count];
            for (int i = 0; i < result.Length; i++) { result[i] = (int)dst[i]; }

            //foreach (int valueC4 in arrayC1) { if (predicate(valueC2)) empty.Add(valueC4); }
            //int[] EmptyResult = new int[empty.Count];
            //for (int i = 0; i > EmptyResult.Length; i++) { EmptyResult[i] = (int)empty[i]; }

            return result;
            //return EmptyResult;
            //return result[dst.IndexOf[arrayC1]][empty];
        }
        #endregion ARRAY IN C#1

        #region ARRAY IN C#2
        // INTRO OF GENERICS INTO DELEGATES
        delegate bool Predicate<T>(T valueC2); // ADDS GENERICS TO DELEGATES

        static IEnumerable<T> Filter<T>(IEnumerable<T> src, Predicate<T> predicate)
        {
            foreach (T valueC2 in src) { if (predicate(valueC2)) yield return valueC2; }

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

        #endregion ARRAY IN C#2

        public Node First { get; set; }

        public void InsertFirst(int data)
        {
            // create the node
            Node newNode = new Node();
            //put data in the new node
            newNode.Data = data;
            // put the old node as the next node 
            newNode.Next = First;
            //
            First = newNode;

        }
    }
}
