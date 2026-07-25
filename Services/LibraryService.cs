using LibraryAPI.Data;
using LibraryAPI.Models;
using LibraryAPI.Models.dto;

namespace LibraryAPI.Services
{
    public class LibraryService
    {
        public async Task<List<Book>> GetAllBooksAsync()
        {
            return LibraryData.Books;
        }

        public async Task<Book> GetBookByIdAsync(int id)
        {
            var book = LibraryData.Books.FirstOrDefault(x => x.Id == id);
            return book;
        }
        public async Task<Book> AddBookAsync(Book bookDto)
        {
            var newId = LibraryData.Books.Any() ? LibraryData.Books.Max(b => b.Id) + 1 : 1;
            var book = new Book
            {
                Id = newId,
                Title = bookDto.Title,
                Author = bookDto.Author,
                ISBN = bookDto.ISBN,
                PublishYear = bookDto.PublishYear,
                IsAvailable = true,
                TotalLoans = 0,
            };

            LibraryData.Books.Add(book);
            return book;
        }
        public async Task<bool> UpdateBookAsync(int id, Book book)
        {
            var bookID = LibraryData.Books.FirstOrDefault(b => b.Id == id);
            if (bookID == null) return false;

            book.Title = book.Title;
            book.Author = book.Author;
            book.ISBN = book.ISBN;
            book.PublishYear = book.PublishYear;
            return true;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = LibraryData.Books.FirstOrDefault(a => a.Id == id);
            if (book == null) return false;

            var hasActiveLoans = LibraryData.Loans.Any(l => l.BookId == book.Id);
            if (hasActiveLoans)
            {
                return false;
            }
            LibraryData.Books.Remove(book);
            return true;

        }


        #region Members

        public async Task<List<Member>> GetAllMemberAsync()
        {
            return LibraryData.Members.ToList();
        }

        public async Task<Member> GetMemberByIdAsync(int id)
        {
            var member = LibraryData.Members.FirstOrDefault(a => a.Id == id);
            return member;
        }

        public async Task<Member> AddMemberAsync(Member member)
        {
            var newId = LibraryData.Members.Any() ? LibraryData.Members.Max(m => m.Id) + 1 : 1;
            var members = new Member
            {
                Id = newId,
                Name = member.Name,
                Email = member.Email,
                JoinDate = member.JoinDate,
                TotalLoans = 0
            };

            return members;
        }

        #endregion

        #region Loans


        public async Task<Loan> CreateLoanAsync(Loan dto)
        {
            var book = LibraryData.Books.FirstOrDefault(m => m.Id == dto.BookId);
            if (book == null) throw new Exception("کتاب یافت نشد");

            var member = LibraryData.Members.FirstOrDefault(m => m.Id == dto.MemberId);
            if (member == null) throw new Exception("عضو پیدا نشد");

            var newId = LibraryData.Loans.Any() ? LibraryData.Loans.Max(l => l.Id) + 1 : 1;

            var loan = new Loan
            {
                Id = newId,
                BookId = book.Id,
                MemberId = member.Id,
                LoanDate = DateTime.Now,
                IsReturned = false
            };

            LibraryData.Loans.Add(loan);
            book.IsAvailable = false;
            book.TotalLoans += 1;
            member.TotalLoans += 1;
            return loan;
            
        }

        public async Task<bool> ReturnLoanAsync(int loanid)
        {
            var loan = LibraryData.Loans.FirstOrDefault(m => m.Id == loanid);
            if (loan == null) return false;

            if (loan.IsReturned)
            
                return false;
            
            loan.IsReturned = true;
            loan.ReturnDate = DateTime.Now;
           var book = LibraryData.Books.FirstOrDefault(b => b.Id == loanid);
            book.IsAvailable = true;

            return true;
        }

        public async Task<List<LoanDetailDTO>> GetActiveLoanAsync()
        {
            var res = LibraryData.Loans.Where(l => !l.IsReturned)
                .Select(l => new LoanDetailDTO
                {
                    LoanId = l.Id,
                    BookTitle = LibraryData.Books.FirstOrDefault(b => b.Id == l.BookId).Title,
                    MemberName = LibraryData.Members.FirstOrDefault(m=> m.Id == l.MemberId).Name,
                    LoanDate= l.LoanDate,
                    ReturnDate = l.ReturnDate,
                    IsReturned = l.IsReturned

                }).ToList();
            return res;
        }


        #endregion


        #region Reports

        public async Task<List<Book>> GetMostPopularBooksAsync(int count)
        {
            var res = LibraryData.Books.OrderByDescending(b => b.TotalLoans).Take(count).ToList();
            return res;
        }

        public async Task<List<Member>> GetMostActiveMembersAsync(int count)
        {

            var res = LibraryData.Members.OrderByDescending(m => m.TotalLoans).Take(count).ToList();
            return res;
        }


        public async Task<Dictionary<string, int>> GetBooksByAuthorCountAsync()
        {
            var res = LibraryData.Books.GroupBy(b => b.Author).ToDictionary(b => b.Key, b => b.Count());
            return res;
        }





        #endregion
    }
}
