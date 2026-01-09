using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericWithTType
{
    internal class StudentGeneric<T>
    {
        public T id { get; set; }

        public T method1()
        {
            return id;
        }
    }
}
