using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCatalogue
{
    internal class Book
    {
        //public int Id { get; set; }
        public string ISBN { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string Publisher { get; set; }
        public string Author { get; set; }
        public bool isBorrowed { get; set; }
        public bool isReserved { get; set; }
        public DateTime Due { get; set; } = DateTime.MinValue;

        public override string ToString()
        {
            return base.ToString();
        }

        public Book FromString(string line)
        {
            var parts = line.Split('/');
            return new Book
            {
                ISBN = parts[0],
                Title = parts[1],
                Year = int.Parse(parts[2]),
                Publisher = parts[3],
                Author = parts[4],
                isBorrowed = bool.Parse(parts[5]),
                isReserved = bool.Parse(parts[6])
                //Due = DateTime.Parse(parts[8])
            };
        }
    }
}
