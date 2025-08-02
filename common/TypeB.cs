using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common
{
    internal class TypeB:TypaA
    {
        #region WithOut Inheritance
        //public void AccessType()
        //{
        //    TypaA typaAobjec = new TypaA();
        //    //typaAobjec.A = 1; //invalid [private] Accessed only within its scope only
        //    typaAobjec.B = 2; //valid [internal] Accessed only within its scope and outside its scope [Same Project]
        //    typaAobjec.C = 3; //Valid [public] Accessed only within its scope and outside its scope [Same / different Project]
        //                      // typaAobjec.X = 10; //invalid [private protected] => [private] Accessed only within its scope only
        //                      // typaAobjec.Y = 20;////invalid [ protected] => [private] Accessed only within its scope only
        //    typaAobjec.Z = 30; //Valid [protected internal] Accessed only within its scope and outside its scope [Same Project]





        //}
        #endregion

        #region Within Inheritance
        public TypeB()
        {
           // A = 1; //invalid -[Not Inherited] ==> [private]
            B =2; //Valid - [Inherited] ==>[Internal]
            C =3; //Valid - [Inherited] ==>[Public]
            X = 10; // Valid - [Inherited] ==>[private protected]==>[private]
            Y = 20; // Valid - [Inherited] ==>[protected]==>[private]
            Z = 30; // Valid - [Inherited] ==>[protected Internal]==>[Internal]
        }
        #endregion
    }
}
