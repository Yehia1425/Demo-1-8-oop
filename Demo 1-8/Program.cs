using common;
using Demo_1_8.Inheritance;
using System;

namespace Demo_1_8
{
    internal class Program
    {

        static void Main(string[] args)
        {
            #region Class
            //Car C01;
            ////Declare For Special Variable [Refernce] From type Name 'Car'
            ////C01 is refernce refering to null [Default value of Refernce type]
            ////This refernce 'C01' can refer to object or instance from type 'car' or any type inherit from car 
            ////Clr will allocate '4Bytes' at stack for the Refernce 'C1'

            //C01 = new Car(1, "BMW", 300);
            ////Create object  | Instiate from Class 'Car'
            ////1-Allocate Required number of bytes in heap '16' Bytes
            ////2-Intialize allocated bytes with default value for each datatype [Id = 0 , Model = null , Speed = 0]
            ////3-Call User defined constrcutor if exists
            ////4-Assign address of allocated object in heap to refernce 'C01'


            //Console.WriteLine(C01.ToString());
            #endregion

            #region constrcutor OverLoading
            //Car c1 = new Car(10);
            //Console.WriteLine(c1);
            //Car c2 = new Car(20,"BYD");
            //Console.WriteLine(c2);
            //Car c3 = new Car(30,"BMW",270);
            //Console.WriteLine(c3);
            #endregion

            #region Inheritance
            //Parent parentobj = new Parent(1, 2);
            //parentobj.X = 10;
            //parentobj.Y = 20;
            //Console.WriteLine(parentobj);
            //int result = parentobj.product();//object member method
            //parentobj.MyFun();



            //Child childobj = new Child(1, 2, 3);
            //childobj.X = 10;
            //childobj.Y=20;
            //childobj.Z = 30;
            //Console.WriteLine(childobj);
            //Console.WriteLine(childobj.product());
            //childobj.MyFun();





            #endregion

            #region Access Modifiers
            TypaA typaAobjec = new TypaA();
           // typaAobjec.A = 1; //invalid [private] Accessed only within its scope only
           // typaAobjec.B = 2; //invalid [internal] Accessed only within its scope and outside its scope [Same Project]
           // typaAobjec.C = 3; Valid [public] Accessed only within its scope and outside its scope [Same / different Project]
           // typaAobjec.X = 10; //invalid [private protected] => [private] Accessed only within its scope only
          //  typaAobjec.Y = 20;////invalid [ protected] => [private] Accessed only within its scope only
          //  typaAobjec.Z = 30; //invalid [protected internal] Accessed only within its scope and outside its scope [Same Project]
            #endregion
        }
    }
}
