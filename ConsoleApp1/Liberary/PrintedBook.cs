using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_03.Liberary
{
    internal class PrintedBook:Book
    {
        public int PageCount { get; set; }

        public PrintedBook(string title, string author, string isbn, int pageCount)
            : base(title, author, isbn)
        {
            PageCount = pageCount;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Page Count: {PageCount}");
        }
    }
}
