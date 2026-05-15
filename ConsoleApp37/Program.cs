using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp37
{
    class employee
    {
        int eid;
        string ename;
        double esal;

        public employee()
        {
            eid = 1;
            ename = "james";
            esal = 30000;
        }
        public employee(int eid, string ename, double esal)
        {
            eid = eid;
            ename = ename;
            esal = esal;

        }
        public void displayemployee()
        {
            Console.WriteLine("employee id is" + eid);
            Console.WriteLine("employee ename is" + ename);
            Console.WriteLine("employee esal" + esal);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            employee e = new employee();
            e.displayemployee();
            employee emp = new employee(125,"james",30000);
            emp.displayemployee();
        }
    }
}
