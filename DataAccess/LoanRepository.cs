using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class LoanRepository
    {
        public bool IsBookCurrentlyLoaned(int bookId)
        {
            string query = "SELECT COUNT(1) FROM Loans WHERE BookId = @BookId AND ReturnDate IS NULL";
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@BookId", bookId);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int GetActiveLoanCountByMember(int memberId)
        {
            string query = "SELECT COUNT(1) FROM Loans WHERE MemberId = @MemberId AND ReturnDate IS NULL";
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MemberId", memberId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void AddLoan(int bookId, int memberId)
        {
            string query = "INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@BookId, @MemberId, @LoanDate, NULL)";
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@BookId", bookId);
                cmd.Parameters.AddWithValue("@MemberId", memberId);
                cmd.Parameters.AddWithValue("@LoanDate", DateTime.Now);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ReturnBook(int bookId)
        {
            string query = "UPDATE Loans SET ReturnDate = @ReturnDate WHERE BookId = @BookId AND ReturnDate IS NULL";
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ReturnDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@BookId", bookId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
