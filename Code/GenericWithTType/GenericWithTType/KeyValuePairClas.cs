using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericWithTType
{
    internal class KeyValuePairClas<TKey, TValue>
    {
        public TKey Key {  get; set; }

        public TValue Value { get; set; }

        public Tuple<TKey,TValue> method1()
        {
            return new Tuple<TKey,TValue>(Key, Value);
        }

    }
}
