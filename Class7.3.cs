using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract7._3
{
    class Class7<T> where T : IComparable<T>
    {
        public T Value { get; set; }

        public Class7(T value)
        {
            Value = value;
        }

        public T min(T a, T b)
        {
            return a.CompareTo(b) < 0 ? a : b;
        }
    }
}
