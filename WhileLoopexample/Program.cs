using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhileLoopexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*//if you want to excute  same statement multiple  times we can go for loops.instead of writing same statement multiple times
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            Console.WriteLine("hai");
            */

            Console.WriteLine("hai");//if you want to excute this statement multiple times we can go for loops concept.
                                     // string a= "hello";

            /*
             Syntax: -
            Initialization;
            While (condition)
            {
            Statements;
            Increment /decrement;
            }
            */

            long i = 1; //Initialization;
            while (i <= 1000000000000000)//here it will check the condition.if it true it will go inside while loop
            {
                Console.WriteLine("hai");
                //Console.WriteLine(i);// Statements;
                i++;//Increment the i value;//it means i=i+1
                //here ++   is increment the value
                //here -- is decrement the value
            }
            Console.ReadLine();



        }
}
}
