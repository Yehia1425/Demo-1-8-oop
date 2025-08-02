using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common
{
    internal class TypeC:TypeB
    {
public void TestAccessTypaB()
        {
            TypeB typebObj = new TypeB();
            typebObj.B = 2;  //valid [internal] Accessed only within its scope and outside its scope [Same Project]
            typebObj.C = 3;  //valid
            //typebObj.X = 10; //Invalid [private] Accessed only within its scope only
            //typebObj.Y = 20; //Invalid [private] Accessed only within its scope only
            typebObj.Z = 30; //valid [internal] Accessed only within its scope and outside its scope [Same Project]



        }

    }
}
