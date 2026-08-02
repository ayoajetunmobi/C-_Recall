using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CsharpPracticals
{
    // note interface can implemet multiple interfaces eg interface IPointy : IComparable, IEnumerable
    public interface IPointy
    {
        public int Add_Bonus(int bonus)
        {
            return bonus * 5;
        }
    }

    public class OOPconcept
    {
        // The hidden int backing field is set to zero!
        public int NumberOfCars { get; set; }
        private static string LateBindings = "ready to be used";

        // public int NumberOfCars { get; set; } = 1;
        //These setters enable a property to have its value set
        //during initialization, but after construction is complete on the object,
        //the property becomes read-only.
       
	  public int X { get; init; }
	    
       	  public void DisplayBindStatus()
          {
             Console.WriteLine("{0}", LateBindings);
          }

         public override decimal CalculatePow(decimal number, decimal power)
         {
             decimal result = Math.Pow(number,power);
	     Console.WriteLine("The power is: {0}",result)
         }
    }

    class STAFF(string name, string position, bool canaccesspay = false)
    {
        public string  NAME { get; set; } = name;
        public string POSITION { get; set; } = position;

        protected bool _ACCESS = canaccesspay;
        protected static double _commision_on_sales = 0.20;
    }

    class MANAGER(string name, string position, bool canaccesspay = true)
        :  STAFF(name, position, canaccesspay), IPointy
    {
        public double Check_commission()
        {
            if (_ACCESS)
            {
                return _commision_on_sales;
            }
            return 0;
        }
     
    }

    class Students(string name, int age ,string class_, string school)
    {
        public string Name { get; set; } = name;
        public string CLASS { get; set; } = class_;

        public int AGE
        {
            get => age;
            set
            {
                if (value <= 15)
                {
                    age = value;
                }
                else
                {
                    age = 0;
                }
            }

        }
        public string SCHOOL { get; set; } = school;
    }

    public class Employee
    {
        // 1. Mark as virtual so children can override it
        public virtual decimal CalculateBonus(decimal sales)
        {
            return sales * 0.05m; // Standard 5% bonus
        }
    }

    public class Manager : Employee
    {
        // 2. Now you CAN use the override keyword
        public override decimal CalculateBonus(decimal sales)
        {
            return sales * 0.15m; // Managers get 15% instead
        }
    }
}

// eg oof inheritance
//class MiniVan : Car
//{
//}


// The MiniVan class cannot be extended!
//sealed class MiniVan : Car
//{
//}
