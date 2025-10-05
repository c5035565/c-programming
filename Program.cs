// See https://aka.ms/new-console-template for more information
using System.ComponentModel.Design;
using System.Diagnostics.Tracing;

Console.Write("Please enter the first number: ");
int num1 = Convert.ToInt32(Console.ReadLine()); 

Console.Write("Please enter the second number: ");
int num2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Please enter the third number: ");
int num3 = Convert.ToInt32(Console.ReadLine()); 

Console.WriteLine("Thank you! \nStats \n========");

string evenNumbers = "";  //store even numbers in an empty string
string oddNumbers = ""; // store odd numbers in an empty string 
string greaterThan10 = ""; // store numbers greater than 10 in an empty string

if (num1 % 2 == 0) {
    evenNumbers += num1 + " "; // concatenate even number to the string and the " " is for space
} else {
    oddNumbers += num1 + " ";
}

if (num2 % 2 == 0) {
    evenNumbers += num2 + " ";
} else {
    oddNumbers += num2 + " ";
}

if (num3 % 2 == 0) {
    evenNumbers += num3 + " "; 
} else {
    oddNumbers += num3 + " ";
}

if (num1 > 10)
{
    greaterThan10 += num1 + "";

} 
if (num2 > 10)
{
    greaterThan10 += num2 + " ";
}
if (num3 > 10)
{
    greaterThan10 += num2 + " ";
}



Console.WriteLine("Even numbers: " + evenNumbers);
Console.WriteLine("Odd numbers: " + oddNumbers);
Console.WriteLine("Numbers greater than 10 " + greaterThan10);





