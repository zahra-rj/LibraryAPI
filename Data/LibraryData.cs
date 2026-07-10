using LibraryAPI.Models;

namespace LibraryAPI.Data
{
    public class LibraryData
    {
        public static List<Book> Books { get; set; } = new()
        {
            new Book {Id=1, Title = "Algorithm",Author="Ranjbar",PublishYear=2020 },
            new Book {Id=2, Title = "ketab", Author = "Setareh", ISBN = "222", PublishYear = 2021 },
            new Book { Id = 3, Title = "text", Author = "martin", ISBN = "333", PublishYear = 2019 }
        };

        public static List<Member> Members { get; set; } = new()
        {
            new Member {Id=1,Name="Ali", Email= "ali@test.com", JoinDate=DateTime.Parse("2024-06-15") },
            new Member {Id=2,Name = "سارا رضایی", Email = "sara@test.com", JoinDate = DateTime.Parse("2024-06-10") }

        };

        public static List<Loan> Loans { get; set; } = new();


    }
}
