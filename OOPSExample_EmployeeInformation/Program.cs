using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_EmployeeInformation
{
    internal class Program
    {
    //When we run the above program CLR will starts program execution from main method
        static void Main(string[] args)
        {//if you create a object..it will store the data of particular class variables data.
         //we called this obj  is(refrence variable or object name) or employeeclass object or studentclass object)
         // Employee employeeobj=new Employee();
            Employee rama = new Employee();//this is one rama object
            rama.getempinfo();
            rama.dispalyempinfo();
            Employee raju = new Employee();//this is one raju object
            raju.getempinfo();
            raju.dispalyempinfo();
            Employee venkatobj = new Employee();//this is one venakt object
            venkatobj.getempinfo();
            venkatobj.dispalyempinfo();
            Console.WriteLine("==============I am printing Venkat Data start=========");
            Console.WriteLine(venkatobj.eno);
            Console.WriteLine(venkatobj.ename);
            Console.WriteLine(venkatobj.esal);
            Console.WriteLine("==============I am printing Venkat Data ended=========");
            Employee chanduobj = new Employee();//this is one chandu object
            chanduobj.getempinfo();
            chanduobj.dispalyempinfo();
            Console.WriteLine("==============I am printing chandu Data start=========");
            Console.WriteLine(chanduobj.eno);
            Console.WriteLine(chanduobj.ename);
            Console.WriteLine(chanduobj.esal);
            Console.WriteLine("==============I am printing chandu Data ended=========");
            Employee lathaobj = new Employee();//this is one latha object
            lathaobj.getempinfo();//how to call/access the instance method of class is(objectname.methodname)
            lathaobj.dispalyempinfo();
            Console.WriteLine("==============I am printing chandu Data start=========");
            Console.WriteLine(lathaobj.eno);//how to call/access the instance variable of class is (objectname.variablename)
            Console.WriteLine(lathaobj.ename);
            Console.WriteLine(lathaobj.esal);
            Console.WriteLine("==============I am printing chandu Data ended=========");
            //--like this you can store the employee information.each object stores one employee information
            //if you want to store 100 employyes data.you need to create 100 objects.
            Console.ReadLine();

        }
    }
}
