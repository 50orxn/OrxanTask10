using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Entities
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }

        public string AuthorName { get; set; }
        public bool IsAvailable { get; set; }
        public int? ActiveLoanId { get; set; }
    }
}
