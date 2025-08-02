using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_1_8.Inheritance
{
    //X,Y
    //My Fun()
    // Product()
    //ToString()
    internal class Child:Parent
    {
        #region Properties
        public int Z { get; set; }

        #endregion
        //So By Default Constructor Of Child Chain Parent Empty Paramterless Constructor 
        #region Constructor
        //public Child (int x, int y, int z)
        //{
        //    X = x;
        //    Y = y;
        //    Z = z;
        //}
         public Child( int x , int y , int z):base(x,y)
        {
            Z = z;
        }

        public override string ToString()
        {
            return $"X:{X},Y:{Y},Z:{Z}";
        }

        public override int product()
        {
            return base.product()*Z;
        }

        public new void MyFun()
        {
            Console.WriteLine("I am Child ");
        }

        #endregion
    }
}
