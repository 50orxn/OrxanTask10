using DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class LoanService
    {
        private readonly BookRepository _bookRepo = new BookRepository();
        private readonly MemberRepository _memberRepo = new MemberRepository();
        private readonly LoanRepository _loanRepo = new LoanRepository();

        public List<Book> GetAllBooks() => _bookRepo.GetAllWithStatus();

        public List<Member> GetAllMembers() => _memberRepo.GetAll();

        public void BorrowBook(int bookId, int memberId)
        {
            if (_loanRepo.IsBookCurrentlyLoaned(bookId))
            {
                throw new InvalidOperationException("Bu kitab artıq icarədədir və hələ qaytarılmayıb.");
            }

            int activeLoans = _loanRepo.GetActiveLoanCountByMember(memberId);
            if (activeLoans >= 3)
            {
                throw new InvalidOperationException("Üzv eyni anda maksimum 3 kitab icarəyə götürə bilər.");
            }

            _loanRepo.AddLoan(bookId, memberId);
        }

        public void ReturnBook(int bookId)
        {
            if (!_loanRepo.IsBookCurrentlyLoaned(bookId))
            {
                throw new InvalidOperationException("Bu kitab hazırda icarədə deyil.");
            }

            _loanRepo.ReturnBook(bookId);
        }
    }
}
