// See https://aka.ms/new-console-template for more information
//.Net C# Developer Test (Internship)
//Attempt all Sections.  Time Allowed: 48 hours


//Create a new C# console application in Visual Studio.
//Write your code in the Program.cs file.
//Complete each task as described below.
//Run your program to ensure it works as expected.
//Submit your completed code within the hour.

//Task 1:
//Declare and initialize the following variables:
//A string variable named name with the value "John Doe"
//An integer variable named age with the value 25
//A boolean variable named isAdmin with the value true
//Print the values of these variables to the console.

//Task 2:
//Write a program that takes an integer input from the user and prints out whether the number is even or odd.
//Use an if-else statement to determine whether the number is even or odd.
//Print "Even" if the number is even, and "Odd" if the number is odd.

//Task 3:
//Write a program that prints out the numbers 1 to 10 using a for loop.
//Use a for loop to iterate from 1 to 10.
//Print each number to the console.

//Task 4: 
//Declare and initialize an integer array with the values 2, 4, 6, 8, 10.
//Print the sum of all elements in the array to the console.
//Use a foreach loop to iterate over the array and print each element to the console.

//Task 5:
//Write a method named Greet that takes a string parameter name and prints out a personalized greeting message.
//The method should print "Hello, !" to the console.
//Call the Greet method from the Main method with the argument "Alice".

static void Main(string[] args)
{
    string name = "Alice";
    Console.WriteLine(Greet(name));
}


//Task 1
string name = "John Doe";

int age = 25;

bool isAdmin = true;

Console.WriteLine(name);
Console.WriteLine(age);
Console.WriteLine(isAdmin);

//Task 2
Console.WriteLine("Please enter a number");
int num = Convert.ToInt32(Console.ReadLine());

if (num % 2 == 0)
{
    Console.WriteLine("Even");
}
else
{
    Console.WriteLine("Odd");
}

//Task 3
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}

//Task 4
int[] evenNumbers = new int[] { 2, 4, 6, 8, 10 };
int sum = 0;

//i
for (int i = 0; i < evenNumbers.Length; i++)
{
    sum += evenNumbers[i];
}
Console.WriteLine(sum);

//ii
foreach (int i in evenNumbers)
{
    Console.WriteLine(i);
}

//Task 5
static string Greet(string name)
{
    return $"Hello, {name}!";
}