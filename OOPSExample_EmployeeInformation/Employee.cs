using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_EmployeeInformation
{
    public class Employee
    {//class curly bracket open
        // (instance variables or non static variables or class variables or class members)
      public   int eno;//variables are declared here.but values are not assigned.
      public string ename;
      public int esal;
//Whenever we required a variable for multiple objects then particular variable wewill declare as instance variable.
        //instnace method  or non static method
        public void getempinfo()
        {
            Console.WriteLine("enter emp no:");
            eno = int.Parse(Console.ReadLine());//values are assigned dynamically from commandprompt.
            Console.WriteLine("enter emp name:");
            ename = Console.ReadLine();
            Console.WriteLine("enter salary:");
            esal = int.Parse(Console.ReadLine());
        }
        public void dispalyempinfo()//this method we written a logic of display the variable data.
        {
            Console.WriteLine("emp no is:" + eno);//here print the eno variable value
            Console.WriteLine("emp name is:" + ename);//here print the ename variable value
            Console.WriteLine("emp salary is:" + esal);//here print the esal variable value
        }
    }//class curly bracket close.
}
