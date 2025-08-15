using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV01
{
    public class FixedSizeList<T>
    {
        private T[] Value;
        private int Count;
        private readonly int Capacity;

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException("Capacity must be a positive number.");
            }

            Capacity = capacity;
            Value = new T[Capacity];
            Count = 0;
        }

        public void Add(T value)
        {
            if (Count >= Capacity)
            {
                throw (new ArgumentException("The list is already fuu. cannot add moer elements");
            }

            Value[Count] = value;
            Count++;
        }

        public T Get(int index)
        {
            if(index <0 ||  index >= Count)
            {
                throw new IndexOutOfRangeException("invalid index. Index must be within the bounds of the list.");
            }
            return Value[index];
        }
        
    
    }
    


}
