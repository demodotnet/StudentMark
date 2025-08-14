using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMark
{
    class student
    {
        int sid;
        string sname;
        double totalmarks;
        double avg;
        static string collegename;
        static student()
        {
            collegename = "Sai Universe";
        }
        internal student(int sid,string sname)
        {
            this.sid = sid;
            this.sname = sname;
        }
        internal void CalMarks(double M1, double M2,double M3)
        {
            totalmarks = M1+M2+M3;
            avg = totalmarks / 3;
        }
        internal void Display()
        {
            Console.WriteLine("Student id is " + sid);
            Console.WriteLine("Student name is "+sname);
            Console.WriteLine("Student totalmarks is "+totalmarks);
            Console.WriteLine("Student average is"+avg);
            Console.WriteLine("Stuednt college is "+collegename);

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student obj = new student(101, "Rama");
            obj.CalMarks(90, 91, 95);
            obj.Display();

        }
    }
}
