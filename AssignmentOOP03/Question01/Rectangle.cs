using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOOP03.Question01
{
    internal class Rectangle : IRectangle
    {
        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }
        public double Length { get; set; }
        public double Width { get; set; }

        public double Area => Length * Width;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape : Rectangle\nWidth : {Width}\nLength : {Length}\nArea : {Area:F2}");
        }
    }
}
