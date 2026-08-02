using CSHARP_PART2_PRACTICALS;

using System.Collections;
using System.Diagnostics;
using static System.Collections.Specialized.BitVector32;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;
// using Microsoft.VisualStudio.Threading;


Console.WriteLine("Hello, World!");
// **************** Understanding the Delegate Type ********************
// call the method for delegate functions

double start(int x, int y) { return x + y + 0.0; };
ClassSample clsmp = new ClassSample();
//clsmp.delinstance += start;


Console.WriteLine("delegate reust for last function: {0}", new ClassSample().Init_call_delegate(81,3));

// NB Given this, it is common practice to declare private delegate member variables.

// ************** Events *****************
clsmp.tryevent += start;

// Anonymous functions directly attached to delegate and can use local variable
// it basically takes the argument e from the agument passed to the class in invokeAnonymousFunc

int counter = 0;
clsmp.AnonymusFunc += delegate (object? sender, AnonymousDelClass e)
{
    counter = counter+1;
    Console.WriteLine("Critical Message from Car: {0}", e.sum);
    Console.WriteLine("\n counter is now : {0}", counter);
};

clsmp.invokeAnonymousFunc();
Console.WriteLine("\n counter is now : {0}", counter);


// Understanding Lambda Expressions

List<object> list = new List<object>();
list.AddRange(new object[] { "first item", 1, 4, 8, 9, "last item" });

List<object> onlyNum = list.FindAll(num => num is not string);
List<object> nums = onlyNum.FindAll((numbers) =>
{
    if(numbers is not string && (int)numbers > 2)
    {
        Console.WriteLine("\n the numers are {0}", numbers);
        return true;
    }
    return false;
});


// Lamdas are a modern replacement for delegate functions
bool overloaded(int x, int y){ Console.WriteLine("overloaded with X: {0}\n Y: {1}",x,y); return false; };
Func<int, int, bool> Dowork = (x, y) =>
{
    double res = x + y;
    if (res > 5)
    {
        Console.WriteLine("original func X: {0}\n Y: {1}", x, y);
        return true;
    }
    return false;
};

Dowork += overloaded;
Dowork(10, 20);

// *************** LINK to OBJECTS **************
// The Language Integrated Query (LINQ) technology set, introduced initially in .NET 3.5, provides a concise,
// symmetrical,and strongly typed manner to access a wide variety of data stores. 


// Applying LINQ Queries to Primitive Arrays
// building INQ query expressions from an array
string[] currentVideoGames = {"Morrowind", "Uncharted 2", "Fallout 3", "Daxter", "System Shock 2"};
// the linq query
IEnumerable<string> subset = from g in currentVideoGames where g.Contains(" ") orderby g select g;

// using the extension method syntax This syntax uses lambda expressions within each method to define the operation.
IEnumerable<string> subsetLambda = currentVideoGames.Where(g => g.Contains(" ")).OrderBy(g => g).Select(g => g);

// Print out the results.
foreach (string s in subset)
{
    Console.WriteLine("Item: {0}", s);
}

int[] numbers = { 10, 20, 30, 40, 1, 2, 3, 8 };
IEnumerable<int> subsetOfNumbers = from i in numbers where i < 10 select i;
numbers.Where(g => g < 10).Select(g=>g);

 List<Car> new_list = new List<Car>()
{
    new Car(10,"Toyota","sport"),
     new Car(20,"Toyota","jeep"),
      new Car(30,"Toyota","truck"),

};
IEnumerable<Car> fileter_cars = new_list.Where(car => car.Speed > 10).Select(car=> car);
IEnumerable<Car> fileter_car_take = new_list.Where(car => car.Speed > 10).Select(car => car).Take(1);

// TakeWhile(x=>x.NumberInStock>20) - take while a condition is met
//  skip - skip first 3 data
// skipwhile - 
// concat - 
// union - method, as you would guess, returns a result set that includes all members of a batch of
//LINQ queries. Like any proper union, you will not find repeating values if a common member appears more
//than once.
// except -  extension method uses the selector to remove the records from the first set where the value of the selector exists in the second set
// except -  extension method uses the selector to remove the records from the first set where the value of the selector exists in the second set
// he IntersectBy() - method will return a result set that contains the common data items in a set of
// containers based on the selector.

// var second = new (string Name, int Age)[] { ("Claire", 30), ("Pat", 30), ("Drew", 33) };
// var result = first.IntersectBy(second.Select(x => x.Age), person => person.Age);

// Distinct - remove duplecate
// DistinctBy() method. This method, like its cousins UnionBy(), IntersectBy(), and ExceptBy(), uses a selector to perform its function. 


// ********* Multithreaded, Parallel, and Async Programming ******************************
static void ExtractExecutingThread()
{
    // Get the thread currentlyexecuting this method.
    Thread currThread = Thread.CurrentThread;
}

//Recall that with.NET Core, there is only a single AppDomain. Even though extra AppDomain’s cannot
//be created, an application’s AppDomain can have numerous threads executing within it at any given time.
AppDomain ad = Thread.GetDomain();

// Obtain the execution context under which the current thread is operating.
ExecutionContext? ctx = Thread.CurrentThread.ExecutionContext;

// Interlocked - This type provides atomic operations for variables that are shared by
//multiple threads.
// Monitor - This type provides the synchronization of threading objects using locks and
//wait / signals.The C# lock keyword uses a Monitor object under the hood.
//Mutex This synchronization primitive can be used for synchronization between
//application domain boundaries.
// ParameterizedThreadStart - This delegate allows a thread to call methods that take any number of
//arguments.
// Semaphore - This type allows you to limit the number of threads that can access a
//resource concurrently.
// Thread - This type represents a thread that executes within the .NET Core Runtime.
//Using this type, you can spawn additional threads in the originating
//AppDomain.
// ThreadPool - This type allows you to interact with the.NET Core Runtime–maintained
//thread pool within a given process.

// ThreadPriority - This enum represents a thread’s priority level (Highest, Normal, etc.).
// ThreadStart - This delegate is used to specify the method to call for a given thread.Unlike
//the ParameterizedThreadStart delegate, targets of ThreadStart must
//always have the same prototype.
// ThreadState - This enum specifies the valid states a thread may take (Running, Aborted,
//etc.).
// Timer - This type provides a mechanism for executing a method at specified
//intervals.
// TimerCallback - This delegate type is used in conjunction with Timer types.



// ********  Opting in to a PLINQ Query  ********** //

int[] list_array = { 1,2,3,4,5,6,7,9};
int[] _list = (from g in list_array.AsParallel() where g > 5 select g).ToArray();

// ********  THE NEW ASYNC AND AWAIT  ************
static async Task<string> DoWorkAsync()
{
    return await Task.Run(() =>
    {
        Thread.Sleep(5_000);
        return "Done with work!";
    });
}

string message = await DoWorkAsync();

// static async Task MethodReturningVoidTaskAsync()
// await Task.WhenAll(Task.Run(()) --- await them all(task) together and return when all of the tasks are completed.

// perfect for async task that do not return any data
var tasks = new List<Task>();
tasks.Add(Task.Run(() =>
{
Thread.Sleep(2_000);
    Console.WriteLine("Done with first task!");
}));
tasks.Add(Task.Run(() =>
{
    Thread.Sleep(1_000);
    Console.WriteLine("Done with second task!");
}));

// you can wait for one to execute or wait for all

await Task.WhenAny(tasks);
// await Task.WhenAll(tasks);

// *********  Calling Async Methods from Synchronous Methods  *************

// JoinableTaskFactory joinableTaskFactory = new JoinableTaskFactory(new JoinableTaskContext());
// string message2 = joinableTaskFactory.Run(async 0 => await DoWorkAsync());

// ************  Cancelling async/await operations with WaitAsync() (New 10.0)  ****************
//New in C# 10.0, async calls can be cancelled with a cancellation token and/or after a time limit has been
//reached by using the WaitAsync() method.

CancellationTokenSource tokenSource = new CancellationTokenSource();
_ = await DoWorkAsync().WaitAsync(TimeSpan.FromSeconds(10));
_ = await DoWorkAsync().WaitAsync(tokenSource.Token);
_ = await DoWorkAsync().WaitAsync(TimeSpan.FromSeconds(10), tokenSource.Token);

// *******  Cancelling async/await operations in Synchronous Calls  ********
// the main difference is the wait 
DoWorkAsync().Wait(10000, tokenSource.Token);

// ************  Asynchronous Streams (New 8.0)  ******************

static async IAsyncEnumerable<int> GenerateSequence()
{
    for (int i = 0; i < 20; i++)
    {
        await Task.Delay(100);
        yield return i;
    }
}

// calling the fuction

await foreach (var number in GenerateSequence())
{
    Console.WriteLine(number);
}

// **************  The Parallel.ForEachAsync() Method (New 10.0)
// await Parallel.ForEachAsync(files, parOpts, async (currentFile, token) => { });

// ******** Building and Configuring Class Libraries **********
// some binding just like .env in python

// install this dependencies
//dotnet add nameofyourproject.csproj package Microsoft.Extensions.Configuration
//dotnet add nameofyourproject.csproj package Microsoft.Extensions.Configuration.Binder
//dotnet add nameofyourproject.csproj package Microsoft.Extensions.Configuration.Json
// This adds a reference for configuration subsystem, the JSON file–based .NET configuration subsystem,
//and the binding extensions for configuration into your project.

// add this to project.csproj file
//< ItemGroup >
//< None Update = "appsettings.json" >
//< CopyToOutputDirectory > Always </ CopyToOutputDirectory >
//</ None >
//</ ItemGroup >

// Finally, update the appsettings.json file to match the following:
//{
//   "CarName": "Suzy"
// working with objects
// "Car": {
//    "Make":"Honda",
//    "Color": "Blue",
//    "PetName":"Dad's Taxi"
// }
//}

//The final step to adding the configuration into your app is to read in the configuration file and get the
// CarName value. Update the Program.cs file to the following:

//using Microsoft.Extensions.Configuration;

// IConfiguration config = new ConfigurationBuilder()
//.SetBasePath(Directory.GetCurrentDirectory())
//.AddJsonFile("appsettings.json", true, true)
//.Build();

//Console.WriteLine($"My car's name is {config["CarName"]}"); -
//access the config in your main() function or program.cs file
// Console.Write($"My car object is a {config["Car:Color"]} ");- access values in class

// or 
// IConfigurationSection section = config.GetSection("Car"); also lookup using GET()
//  var carFromGet2 = config.GetSection(nameof(Car)).Get<Car>();
// Console.Write($"My car object is a {section["Color"]} ");

// ******* BINDING attached config information to a class eg
// create a new class in your project

//public class Car{ public string Make { get; set; } public string Color { get; set; } public string PetName { get; set; }}

//var c = new Car();
//section.Bind(c);
//Console.Write($"My car object is a {c.Color} is now the value in the config");

