using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_1_8
{
    internal class Car
    {
        #region Attrbuites
        private int id; //4Bytes
        private string? model; //4Bytes
        private double speed ; //8Bytes 

        #endregion

        #region Properties

        public int Id {
            get { return id; }

            set { id = value; }
        }

        public string? Model { 
            get { return model; } 
            set { model = value; } 
        }

        public double Speed { 
            get { return speed; }
            set { speed = value; }
        }
        #endregion

        #region Constructor 

        //Overloading : differnet Signatures -Same Logic - Different Behavior 
        public Car(int id , string? model,double speed )
        {
            this.id = id;
            this.model = model;
            this.speed = speed;
            Console.WriteLine("First constrcutor");
        }

        //Avoid Code Duplication [Behavior]

        public Car (int id , string? model):this(id,model,250)
        {
            //this.id = id;
            //this.model = model;
            //this.speed = 250;
            Console.WriteLine("Second constrcutor");
        }

        public Car(int id):this(id,"Audi")
        {
            //this.id=id;
            //model = "Audi";
            //speed = 250;
            Console.WriteLine("Third constrcutor");
        }



        //Once You Create User-Defined Constructor 
        //Compiler Will No Longer Generate Empty Paramtrless Constructor 

        //Unlike Struct 
        //Compiler Will Always generate Paramtrless Constructor [Default] even that you Create User-Defined once


        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Car Properties:\nid:{id}\nModel:{model}\nSpeed:{speed}  ";
        }
        #endregion
    }
}
