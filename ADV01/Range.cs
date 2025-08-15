using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ADV01
{
    //Q1: create a generic Range<T> class that represents a range of values from a
    //minimum value to a maximum value.The range should support basic
    //operations such as checking if a value is within the range and determining the length of the range.
    public class Range<T> where T : IComparable<T>
    {
        public T MinValue { get; }
        public T MaxValue { get; }

        public Range (T minValue, T maxValue)
        {
            MinValue = minValue;
            MaxValue = maxValue;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(MinValue) >= 0 && value.CompareTo(MaxValue) <=0;
        }

        public int lengh()
        {
            dynamic min = MinValue;
            dynamic max = MaxValue;
            return max - min;
        }


        //Q2: You are given an ArrayList containing a sequence of elements.
        //try to reverse the order of elements in the ArrayList in-place(in the same arrayList) without using the built-in Reverse.
        //Implement a function that takes the ArrayList as input and modifies it to have the reversed order of elements.

        public static class ArrayListHelper
        {
            public static void ReverseArrayListInPlace(ArrayList list)
            {
                int left = 0;
                int right = list.Count - 1;
                while (left < right) 
                {
                    object temp = list[left];
                    list[left] = list[right];
                    list[right] = temp;
                    left++;
                    right--;
                }
            }

        }


        //Q3: You are given a list of integers. Your task is to find and return a new list
        //containing only the even numbers from the given list.
        public class ListOperation
        {
            public List<int> FindEvenNumbers(List<int> list)
            {
                List<int> evenNumbers = new List<int>();
                foreach (int i in list)
                {
                    if (i % 2 == 0)
                    {
                        evenNumbers.Add(i);
                    }
                }
                return evenNumbers;
            }
        }
    }
}
