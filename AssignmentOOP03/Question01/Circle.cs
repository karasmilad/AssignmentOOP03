using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOOP03.Question01
{
    internal class Circle : ICircle
    {
        public Circle(double redius)
        {
            Redius = redius;
        }
        public double Redius { get; set; }

        public double Area => Redius * Redius * Math.PI;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape : Circle\nRedius : {Redius}\nArea : {Area:F2}");
        }
    }
}
