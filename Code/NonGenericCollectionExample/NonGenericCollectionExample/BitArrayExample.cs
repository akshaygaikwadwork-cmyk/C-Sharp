using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonGenericCollectionExample
{
    internal class BitArrayExample
    {
        public BitArrayExample()
        {
            BitArray bitArray = new BitArray(4);
            bitArray[0] = true;
            bitArray[1] = false;
            bitArray[2] = true;
            bitArray[3] = false;

            foreach (bool bit in bitArray)
            {
                Console.WriteLine(bit);
            }
        }
    }
}
