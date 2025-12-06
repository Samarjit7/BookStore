using System;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Fiction", Slug = "fiction" },
            new Category { Id = 2, Name = "Dystopian", Slug = "dystopian" },
            new Category { Id = 3, Name = "Romance", Slug = "romance" },
            new Category { Id = 4, Name = "Fantasy", Slug = "fantasy" },
            new Category { Id = 5, Name = "Non-Fiction", Slug = "non-fiction" },
            new Category { Id = 6, Name = "Science Fiction", Slug = "science-fiction" },
            new Category { Id = 7, Name = "Post-Apocalyptic", Slug = "post-apocalyptic" },
            new Category { Id = 8, Name = "Memoir", Slug = "memoir" },
            new Category { Id = 9, Name = "Adventure", Slug = "adventure" },
            new Category { Id = 10, Name = "Historical Fiction", Slug = "historical-fiction" },
            new Category { Id = 11, Name = "Technology", Slug = "technology" },
            new Category { Id = 12, Name = "Mystery", Slug = "mystery" },
            new Category { Id = 13, Name = "Science", Slug = "science" },
            new Category { Id = 14, Name = "Thriller", Slug = "thriller" },
            new Category { Id = 15, Name = "Psychological", Slug = "psychological" },
            new Category { Id = 16, Name = "Drama", Slug = "drama" },
            new Category { Id = 17, Name = "Sci-Fi", Slug = "sci-fi" },
            new Category { Id = 18, Name = "Detective", Slug = "detective" },
            new Category { Id = 19, Name = "Biography", Slug = "biography" },
            new Category { Id = 20, Name = "Philosophy", Slug = "philosophy" },
            new Category { Id = 21, Name = "Children", Slug = "children" },
            new Category { Id = 22, Name = "Poetry", Slug = "poetry" },
            new Category { Id = 23, Name = "Horror", Slug = "horror" },
            new Category { Id = 99, Name = "Uncategorized", Slug = "uncategorized" }
        );

        // Identity for Books table has been reset to 100 so that user-added books start at Id=101
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", CategoryId = 1, YearPublished = 1925, Description = "A classic tale of wealth and love in the Jazz Age." },
            new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", CategoryId = 1, YearPublished = 1960, Description = "An iconic story of racial injustice and moral growth." },
            new Book { Id = 3, Title = "1984", Author = "George Orwell", CategoryId = 2, YearPublished = 1949, Description = "A chilling vision of a totalitarian future." },
            new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", CategoryId = 3, YearPublished = 1813, Description = "A witty romance about social class and true love." },
            new Book { Id = 5, Title = "The Hobbit", Author = "J.R.R. Tolkien", CategoryId = 4, YearPublished = 1937, Description = "An adventurous quest through Middle-earth." },
            new Book { Id = 6, Title = "Sapiens", Author = "Yuval Noah Harari", CategoryId = 5, YearPublished = 2011, Description = "A brief history of humankind from the Stone Age to modern times." },
            new Book { Id = 7, Title = "The Catcher in the Rye", Author = "J.D. Salinger", CategoryId = 1, YearPublished = 1951, Description = "A teenage protagonist's struggle with alienation and identity." },
            new Book { Id = 8, Title = "Dune", Author = "Frank Herbert", CategoryId = 6, YearPublished = 1965, Description = "An epic space opera set on a desert planet." },
            new Book { Id = 9, Title = "The Road", Author = "Cormac McCarthy", CategoryId = 7, YearPublished = 2006, Description = "A haunting journey through a barren world." },
            new Book { Id = 10, Title = "Educated", Author = "Tara Westover", CategoryId = 8, YearPublished = 2018, Description = "An inspiring memoir about education and family." },
            new Book { Id = 11, Title = "The Silent Forest", Author = "A. K. Sharma", CategoryId = 9, YearPublished = 2012, Description = "A thrilling story set deep in a mystical forest." },
            new Book { Id = 12, Title = "Shadows of Time", Author = "R. Das", CategoryId = 4, YearPublished = 2015, Description = "A tale of time travel and destiny." },
            new Book { Id = 13, Title = "The Last Kingdom", Author = "S. Mukherjee", CategoryId = 10, YearPublished = 2018, Description = "A gripping saga of kingdoms and warfare." },
            new Book { Id = 14, Title = "Coding the Future", Author = "Priya Sen", CategoryId = 11, YearPublished = 2020, Description = "An introduction to modern software development." },
            new Book { Id = 15, Title = "Mystery at Dawn", Author = "John Parker", CategoryId = 12, YearPublished = 2010, Description = "A detective uncovers a shocking conspiracy." },
            new Book { Id = 16, Title = "Ocean Dreams", Author = "L. Fernandes", CategoryId = 3, YearPublished = 2016, Description = "A heartfelt love story near the sea." },
            new Book { Id = 17, Title = "Breaking Gravity", Author = "Dr. Meera Rao", CategoryId = 13, YearPublished = 2019, Description = "A scientific journey into space exploration." },
            new Book { Id = 18, Title = "Desert Storm", Author = "Amit Verma", CategoryId = 14, YearPublished = 2014, Description = "A high-paced thriller set in a desert city." },
            new Book { Id = 19, Title = "Mind Games", Author = "K. Banerjee", CategoryId = 15, YearPublished = 2017, Description = "Exploring the depths of the human mind." },
            new Book { Id = 20, Title = "Waves of Destiny", Author = "M. Roy", CategoryId = 16, YearPublished = 2011, Description = "A powerful drama about family and fate." },
            new Book { Id = 21, Title = "Infinite Horizons", Author = "George Taylor", CategoryId = 17, YearPublished = 2022, Description = "A futuristic world with limitless possibilities." },
            new Book { Id = 22, Title = "The Hidden Truth", Author = "Ananya Gupta", CategoryId = 18, YearPublished = 2013, Description = "A detective uncovers a decades-old secret." },
            new Book { Id = 23, Title = "The Diary of a Young Girl", Author = "Anne Frank", CategoryId = 19, YearPublished = 1947, Description = "The wartime diary of Anne Frank, offering a poignant glimpse into her life in hiding." },
            new Book { Id = 24, Title = "Dracula", Author = "Bram Stoker", CategoryId = 23, YearPublished = 1897, Description = "A gothic horror novel introducing Count Dracula and shaping vampire lore." }
        );

        // modelBuilder.Entity<Customer>().HasData(
        //     new Customer
        //     {
        //         Id = 1,
        //         Name = "Guest User 1",
        //         Email = "guest1@example.com",
        //         DateOfBirth = new DateOnly(2000, 10, 18)
        //     },
        //     new Customer
        //     {
        //         Id = 2,
        //         Name = "Guest User 2",
        //         Email = "guest2@example.com",
        //         DateOfBirth = new DateOnly(1999, 10, 9)
        //     },
        //     new Customer
        //     {
        //         Id = 3,
        //         Name = "Admin",
        //         Email = "admin@example.com",
        //         DateOfBirth = new DateOnly(1992, 2, 25)
        //     }
        // );


    }
}
