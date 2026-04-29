using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    public class DemoCode
    {
        public int GrandParentMethod(int position)
        {
            return ParentMethod(position: position);
        }
        public int ParentMethod(int position)
        {
            return GetNumber(position: position);
        }

        public int GetNumber(int position) {
            int output = 0;
            //try
            //{
                int[] numbers = new int[] { 1, 20,3, 40,5 };
            //return numbers[position];
            output = numbers[position];
            //}
            //catch (Exception ex)
            //{

            //    //throw;
            //    Console.WriteLine(ex.Message);
            //    Console.WriteLine(ex.StackTrace);
            //}

            return output;
        }
    }
}
