using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class BookRepository
    {
        public List<Book> GetAllWithStatus()
        {
            var list = new List<Book>();
            string query = @"
                SELECT b.BookId, b.Title, b.ISBN, b.AuthorId, a.FullName AS AuthorName, l.LoanId AS ActiveLoanId
                FROM Books b
                INNER JOIN Authors a ON b.AuthorId = a.AuthorId
                LEFT JOIN Loans l ON b.BookId = l.BookId AND l.ReturnDate IS NULL";

            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bool isActive = reader["ActiveLoanId"] != DBNull.Value;
                        list.Add(new Book
                        {
                            BookId = (int)reader["BookId"],
                            Title = reader["Title"].ToString(),
                            ISBN = reader["ISBN"].ToString(),
                            AuthorId = (int)reader["AuthorId"],
                            AuthorName = reader["AuthorName"].ToString(),
                            IsAvailable = !isActive,
                            ActiveLoanId = isActive ? (int?)reader["ActiveLoanId"] : null
                        });
                    }
                }
            }
            return list;
        }
    }
}
