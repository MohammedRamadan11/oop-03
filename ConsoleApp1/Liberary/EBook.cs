using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_03.Liberary
{
    internal class EBook: Book
    {
        public double FileSize { get; set; }

        public EBook(string title, string author, string isbn, double fileSize)
            : base(title, author, isbn)
        {
            FileSize = fileSize;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"File Size: {FileSize} MB");
        }
    }
}
