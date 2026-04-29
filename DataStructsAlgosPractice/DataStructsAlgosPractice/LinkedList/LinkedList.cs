using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructsAlgosPractice.LinkedList
{
    public class LinkedList
    {
        public Node First { get; set; }
        
        public void InsertFirst(int data) {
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
