using CsharpPracticals;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Collections.ObjectModel;
using System.Collections.Specialized;



// *********** Understanding the Structure (struct) *************
// Now that you understand the role of enumeration types, let’s examine the use of .NET Core structures (or
// simply structs). Structure types are well suited for modeling mathematical, geometrical, and other “atomic”
// entities in your application

PointStruct point = new(2, 3);
point.Increment();
Console.WriteLine("struct data incremented results {0}", point.Display());

//********* struct limitations

//They cannot be assigned to a variable of type object or dynamic, and they cannot be
//an interface type.
//• They cannot implement interfaces.
//• They cannot be used as a property of a non-ref struct.
//• They cannot be used in async methods, iterators, lambda expressions, or local functions.

Console.WriteLine("Hello, World!");
string dReplace = "hello world hello";
Console.WriteLine(" something will be replaces {0}", dReplace.Replace("hello", "replaced"));

// thus all escape characters are displayed. //Whitespace is preserved with verbatim strings
Console.WriteLine(@"C:\MyApp\bin\Debug");

// C# language does provide for implicitly typing local variables using the var keyword. The var
//keyword can be used in place of specifying a specific data type (such as int, bool, or string). 

Console.WriteLine("getting the type of a variable eg dReplace is a {0}", dReplace.GetType().Name);
int[] myInts = new int[3];
myInts[0] = 1;

// Array initialization syntax using the new keyword.
string[] stringArray = new string[]{ "one", "two", "three" };


// Array initialization syntax without using the new keyword.
bool[] boolArray = { false, false, true };
Console.WriteLine("boolArray has {0} elements", boolArray.Length);


Range r = 0..2; //the end of the range is exclusive
foreach (var itm in stringArray[r])
{
    // Print a name
    Console.Write(itm + ", ");
}
Console.WriteLine("\n");

// To prevent this type of mistake, add the static modifier to the local function. This prevents the local function from accessing the
// parent method variables directly, and this causes the compiler exception CS8421, 



// (None)    - If a value type parameter is not marked with a modifier, it is assumed to be passed by value,
// meaning the called method receives a copy of the original data. Reference types without a
// modifier are passed in by reference.

// out - Output parameters must be assigned by the method being called and, therefore, are passed by
// reference. If the called method fails to assign output parameters, you are issued a compiler error.

// ref - The value is initially assigned by the caller and may be optionally modified by the called
// method (as the data is also passed by reference). No compiler error is generated if the called
// method fails to assign a ref parameter.

// in - New in C# 7.2, the in modifier indicates that a ref parameter is read-only by the called method.

// params - This parameter modifier allows you to send in a variable number of arguments as a single
// logical parameter. A method can have only a single params modifier, and it must be the
// final parameter of the method. You might not need to use the params modifier all too often;
// however, be aware that numerous methods within the base class libraries do make use of this C# language feature.

// This only gets the value for a, and ignores the other two parameters
// FillTheseValues(out int a, out _, out _);

//Like other modern object-oriented languages, C# allows a method to be overloaded. Simply put, when you
//define a set of identically named methods that differ by the number (or type) of parameters, the method in
//question is said to be overloaded.

//public static class AddOperations
//{
//    // Overloaded Add() method.
//    public static int Add(int x, int y)
//    {
//        return x + y;
//    }
//    public static double Add(double x, double y)
//    {
//        return x + y;
//    }
//    public static long Add(long x, long y)
//    {
//        return x + y;
//    }
//}


//null - coalescing assignment operator (??=). This operator assigns the left-hand side to the
//right-hand side only if the left-hand side is null.

int? nullableInt = null;
nullableInt ??= 12;
Console.WriteLine(nullableInt);


//Note Boxing occurs when a value type is stored as a reference variable (stored on the heap), and unboxing
//is when the value type is returned to a value type variable (stored on the stack). Boxing and unboxing and their
//performance implications are covered in depth in Chapter 10


// **************** static ***************
// Simply put, a static constructor is a special constructor that is an ideal place to initialize the values of
// static data when the value is not known at compile time (e.g., you need to read in the value from an external
// file, read in the value from a database, generate a random number, or whatnot). If you were to rerun the
// previous code, you would find the output you expect. Note that the message “In static constructor !” prints
// only one time, as the CoreCLR calls all static constructors before the first use (and never calls them again for
// that instance of the application).


//Here are a few points of interest regarding static constructors:
//• A given class may define only a single static constructor.In other words, the static
//constructor cannot be overloaded.
//• A static constructor does not take an access modifier and cannot take any
//parameters.
//• A static constructor executes exactly one time, regardless of how many objects of the
//type are created.
//• The runtime invokes the static constructor when it creates an instance of the class or
//before accessing the first static member invoked by the caller.
//• The static constructor executes before any instance-level constructors
//It is also possible to apply the static keyword directly on the class level. When a class has been defined as
//static, it is not creatable using the new keyword, and it can contain only members or data fields marked with
//the static keyword




// ***************** OOP PILLARS
// C# Access Modifier          May Be Applied To   Meaning in Life
// public Types                Public items have no access restrictions. A public member can be accessed
//                            from an object, as well as any derived class. A public type can be accessed
//                            from other external assemblies.
// private Type members        Private items can be accessed only by the class (or structure) that defines the item.
// protected Type members      Protected items can be used by the class that defines it and any child class.
//                            They cannot be accessed from outside the inheritance chain.
// internal Types              Internal items are accessible only within the current assembly. Other
//                            assemblies can be explicitly granted permission to see the internal items.
// protected internal Type     When the protected and internal keywords are combined on an item,the item is 
//                            accessible within the defining assembly, within the defining class, and by derived 
//                            classes inside or outside of the defining assembly.
// private protected           When the private and protected keywords are combined on an item, the
// (new 7.2)                   item is accessible within the defining class and by derived classes in thesame 
//                            assembly.

OOPconcept cl = new OOPconcept()
{
    NumberOfCars = 10
};

Console.WriteLine("number of cars is {0}", cl.NumberOfCars);

MANAGER manager = new("captain", "director");
Console.WriteLine("{0}",manager.Check_commission());

// The is keword and not keywords used to measure relationship

// if (emp is SalesPerson s)
// if (emp is not Manager and not SalesPerson)


// ToString()   This method returns a string representation of this object, using the
//              <namespace>.< type name > format(termed the fully qualified name).This method
//              will often be overridden by a subclass to return a tokenized string of name-value
//              pairs that represent the object’s internal state, rather than its fully qualified name.
// GetType()    This method returns a Type object that fully describes the object you are currently
//              referencing. In short, this is a runtime type identification (RTTI) method available to
//              all objects (discussed in greater detail in Chapter 17).
// MemberwiseClone()   This method exists to return a member-by-member copy of the current object,
//                      which is often used when cloning an object (see Chapter 8).

try { } 
catch (Exception e) { Console.WriteLine(e.Message,e.StackTrace,e.Source); }


// multiple try and catch

// try
//{
//    // Trip Arg out of range exception.
//    myCar.Accelerate(-10);
//}
//catch (CarIsDeadException e)
//{
//    Console.WriteLine(e.Message);
//}
//catch (ArgumentOutOfRangeException e)
//{
//    Console.WriteLine(e.Message);
//}



// ************ GENERICS LIST ************
List<Students> student = new List<Students>();
student.Add(new Students("ajetunmobi", 15, "year1", "LASU"));
student.Add(new Students("tayo", 18, "year1", "LASUCOM"));
student.Add(new Students("chief", 20, "ss2", "kings college"));
student.Add(new Students("seyi", 24, "year1", "UNILAG"));
student.Add(new Students("tope", 26, "year2", "UK"));
student.Add(new Students("musty", 26, "year4", "UNILAG"));
student.Add(new Students("dan", 44, "year4", "UNICAL"));

var students_list_one = student.Find(elements => elements.SCHOOL == "UNICAL");
List<Students> students_list = student.FindAll(elements => elements.SCHOOL == "UNILAG");

student.ForEach(stud=>stud.Name.ToUpper());

foreach (Students tee in students_list)
{
    Console.WriteLine("name of sudent is {0} and age is {1}", tee.Name, tee.AGE);
}

Console.WriteLine("if not null, name will be {0}",students_list_one?.Name);


// ************ GENERICS Stacks ************
// The Stack<T> class represents a collection that maintains items using a last-in, first -out manner.As you
// might expect, Stack<T> defines members named Push() and Pop() to place items onto or remove items
// from the stack.

Stack<Students> stackOfPeople = new();
stackOfPeople.Push(new Students("Homer", 47, "Simpson", "class1"));
stackOfPeople.Push(new Students("Marge", 45, "Simpson", "class2"));
stackOfPeople.Push(new Students("Lisa", 9, "Simpson", "class3"));

Console.WriteLine("last person at the top of the stack {0}", stackOfPeople.Peek().Name);
stackOfPeople.Pop();
Console.WriteLine("new stack data at the top is {0}",stackOfPeople.Peek().Name);

// ************** GENERICS Queue **************
// Queues are containers that ensure items are accessed in a first-in, first-out manner.
// Dequeue() - Removes and returns the object at the beginning of the Queue<T>
// Enqueue() - Adds an object to the end of the Queue<T>
// Peek() - Returns the object at the beginning of the Queue<T> without
// removing it

Queue<Students> peopleQ = new();
peopleQ.Enqueue(new Students("Maze", 32, "Simpson", "class1"));
peopleQ.Enqueue(new Students("Lisa", 9, "Simpson", "class3"));
peopleQ.Enqueue(new Students("godrish", 29, "Simpson", "class3"));


// remove from queue
Console.WriteLine("first person at the top of the queue {0}", peopleQ.Peek().Name);
Console.WriteLine("\n");
peopleQ.Dequeue();
Console.WriteLine("new person at top of the queue {0}", peopleQ.Peek().Name);

// PriorityQueue<TElement, TPriority>
// higher set numbers get dequeued last as the have higher priority
PriorityQueue<Students, int> peoplePrio = new();
peoplePrio.Enqueue(new Students("Maze", 32, "Simpson", "class1"), 1);


// Working with the Dictionary<TKey, TValue> Class
// Populate using Add() method
Dictionary<string, Students> peopleDict = new Dictionary<string, Students>();
peopleDict.Add("Homer", new Students("Maze", 32, "Simpson", "class1"));

// Get Homer.
Students homer = peopleDict["Homer"];


// ************ Working with ObservableCollection<T> *********************
//What makes the ObservableCollection<T> class unique is that this class supports
//an event named CollectionChanged. This event will fire whenever a new item is inserted, a current item is
//removed(or relocated), or the entire collection is modified.

ObservableCollection<Students> observ_student = new ObservableCollection<Students>();

static void people_CollectionChanged(object? sender,
        System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
{
    // What was the action that caused the event?
    Console.WriteLine("Action for this event: {0}", e.Action);
    // They removed something.
    if (e.Action == NotifyCollectionChangedAction.Remove)
    {
        Console.WriteLine("Here are the OLD items:");
        if(e.OldItems != null)
        {
            foreach (Students p in e.OldItems)
            {
                Console.WriteLine(p.Name);
            }
        }
        Console.WriteLine();
    }
    if (e.Action == NotifyCollectionChangedAction.Add)
    {
        // Now show the NEW items that were inserted.
        Console.WriteLine("Here are the NEW items:");
        if(e.NewItems != null)
        {
            foreach (Students p in e.NewItems)
            {
                Console.WriteLine(p.Name);
            }
        }
    }
}
// Wire up the CollectionChanged event.
observ_student.CollectionChanged += people_CollectionChanged;

observ_student.Add(new Students("ajetunmobi", 15, "year1", "LASU"));
observ_student.Add(new Students("tayo", 18, "year1", "LASUCOM"));
observ_student.Add(new Students("chief", 20, "ss2", "kings college"));
observ_student.RemoveAt(observ_student.Count-1);


// This method will swap any structure, but not classes.
//static void Swap<T>(ref T a, ref T b) where T : struct
//{
//    ...
//}

// this is an indexer it overides the first data created you can add data as a indexer event generic list givs you this out of the box
student[0] = new Students("tayo", 18, "year1", "LASUCOM");

// using string
//myPeopleStrings["Homer"] = new Person("Homer", "Simpson", 40);

//foreach (var item in student)
//{
//    Console.WriteLine();
//    Console.WriteLine("name");
//    Console.WriteLine(item.Name);
//}

Console.WriteLine("press any key to continue ....");
Console.ReadKey();






//  ******** ENUM ***********
//an enum is a custom data type of name-value pairs.

enum EmpTypeEnum : byte
{
    Manager = 10,
    Grunt = 1,
    Contractor = 100,
    // VicePresident = 999 -delete byte default is int32
}