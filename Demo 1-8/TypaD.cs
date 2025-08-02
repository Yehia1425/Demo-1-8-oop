using common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Demo_1_8
{
    internal class TypaD:TypaA
    {
        public TypaD()
        {
           // A = 1;//invalid -[Not Inherited] ==> [private]
           // B = 2;// invalid - [Not Inherited] ==> [Internal]
            C =3;//Valid - [Inherited] ==>[Public]
          //  X = 10;// invalid - [Not Inherited] ==>[private protected]
            Y =20; // Valid - [Inherited] ==>[protected]==>[private]
            Z = 30;  // Valid - [Inherited] ==>[protected Internal]==>[private]
        }
    }
}
