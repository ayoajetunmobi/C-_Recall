using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;


namespace NEWTESTPROJ
{
   public class LateBind()
   {
        public static Assembly? ClassAssem = null;
        public void CreatingLateBinds()
        {
            var  a = Assembly.LoadFrom("CsharpPracticals");
            if(a != null)
            {
                try
                {
                    // get metadata type for the OOpconcent
                    Type? OOPconcept = a.GetType("CsharpPracticals.OOPconcept");

                    // Create a OOPconcept instance on the fly.
                    if (OOPconcept != null)
                    {
                        dynamic? obj = Activator.CreateInstance(OOPconcept);
                        //object? obj = Activator.CreateInstance(OOPconcept);
                        Console.WriteLine("Created a - {0} - using late binding!", obj);

                        //// Get info for method
                        //MethodInfo? me = OOPconcept.GetMethod("DisplayBindStatus");
                        //MethodInfo? pow = OOPconcept.GetMethod("CalculatePow");

                        //// Invoke method ('null' for no parameters).
                        //me?.Invoke(obj, null);
                        //pow?.Invoke(obj, new object[] { 4, 2 });

                        // using the dynamic keyword you can call methods without specifying MethodInfo
                        obj?.DisplayBindStatus();
                        obj?.CalculatePow(3, 6);
                    }

                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            }
        }
   }
}
