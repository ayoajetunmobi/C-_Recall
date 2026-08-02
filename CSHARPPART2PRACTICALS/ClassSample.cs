using System;
using System.Collections.Generic;
using System.Text;

namespace CSHARP_PART2_PRACTICALS
{
    // instantiate the delegate type 
    public delegate double DelegateExample(int val1, int val2);

    // ++++++++++++++++++ working with Delegate Types
    // A delegate is a type-safe object that points to another method (or possibly a list of methods)
    // in the application, which can be invoked later. 

    // The address of the method on which it makes calls The parameters (if any) of this method.
    // The return type (if any) of this method

    class ClassSample
    {
        Sample2 dataclass = new Sample2();
        public static double Exponents(int num, int pow) {
            return Math.Pow(num,pow);
        }
        // instantiate and add a new method to the delegate type
        public DelegateExample? delinstance;
        public event DelegateExample? tryevent;

        // generic event Handler
        public event EventHandler<AnonymousDelClass>? AnonymusFunc;
        public void invokeAnonymousFunc()
        {
            AnonymousDelClass exm = new AnonymousDelClass(10, 30);

            AnonymusFunc?.Invoke(this,exm);
        }

        public double Init_call_delegate(int val1, int val2)
        {
            // adding multiple functions to the delegate
            delinstance += Exponents;
            delinstance += dataclass.Nroot;

            // delinstance -= dataclass.Nroot; remove a function

            // calling the delicate type to execute all functions
            return delinstance.Invoke(val1, val2);
        }

        // running and getting all delgate results
        public void Get_delegate_results()
        {
            if(delinstance != null)
            {
                foreach (Delegate items in delinstance.GetInvocationList())
                {
                    // Execute and Store Results
                    var method = (DelegateExample)items;
                    double result = method(10,2);
                }
            }
        }

        // actons delegate save you the stress of defining a new delegate type the example below takes a string, console color and int this type of delegate only returns void
        // Action<string, ConsoleColor, int> actionTarget = DisplayMessage;
        // actionTarget("Action Message!", ConsoleColor.Yellow, 5);


        // This type of delagate defines a function with a return value, the example takes two int and returns an int
        //Func<int, int, int> funcTarget = Add;
        //int result = funcTarget.Invoke(40, 40);

    }
    public class Car(int speed, string name, string type)
    {
        public int Speed { get; set; } = speed;
        public string Name { get; set; } = name;
        public string Type { get; set; } = type;
    }
    
    public class Sample2
    {
        public double Nroot(int val1, int val2)
        {
            return Math.Pow(val1, (1.0 / val2) );
        }
    }

    class AnonymousDelClass(int x, int y)
    {
       public double sum = x + y;
    }
}