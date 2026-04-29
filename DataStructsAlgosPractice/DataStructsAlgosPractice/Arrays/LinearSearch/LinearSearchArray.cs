using System;

namespace DataStructsAlgosPractice.Arrays.LinearSearch
{
    public class LinearSearchArray
    {
        public readonly int[] array = new int[] { 1, 2, 3, 4, 5 };

        public bool LSA(int[] array, int UserInput){
            for (int i = 0; i < array.Length; i++){
                if (array[i] == UserInput) {
                    return true;
                }
            }

            Console.WriteLine(LSA(array, 0));

            return false;
        }
    }   
}
