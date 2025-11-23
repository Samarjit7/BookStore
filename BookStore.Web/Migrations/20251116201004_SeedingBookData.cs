using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookStore.Web.Migrations
{
    /// <inheritdoc />
    public partial class SeedingBookData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "Description", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "F. Scott Fitzgerald", "Fiction", "A classic tale of wealth and love in the Jazz Age.", "The Great Gatsby", 1925 },
                    { 2, "Harper Lee", "Fiction", "An iconic story of racial injustice and moral growth.", "To Kill a Mockingbird", 1960 },
                    { 3, "George Orwell", "Dystopian", "A chilling vision of a totalitarian future.", "1984", 1949 },
                    { 4, "Jane Austen", "Romance", "A witty romance about social class and true love.", "Pride and Prejudice", 1813 },
                    { 5, "J.R.R. Tolkien", "Fantasy", "An adventurous quest through Middle-earth.", "The Hobbit", 1937 },
                    { 6, "Yuval Noah Harari", "Non-Fiction", "A brief history of humankind from the Stone Age to modern times.", "Sapiens", 2011 },
                    { 7, "J.D. Salinger", "Fiction", "A teenage protagonist's struggle with alienation and identity.", "The Catcher in the Rye", 1951 },
                    { 8, "Frank Herbert", "Science Fiction", "An epic space opera set on a desert planet.", "Dune", 1965 },
                    { 9, "Cormac McCarthy", "Post-Apocalyptic", "A haunting journey through a barren world.", "The Road", 2006 },
                    { 10, "Tara Westover", "Memoir", "An inspiring memoir about education and family.", "Educated", 2018 },
                    { 11, "A. K. Sharma", "Adventure", "A thrilling story set deep in a mystical forest.", "The Silent Forest", 2012 },
                    { 12, "R. Das", "Fantasy", "A tale of time travel and destiny.", "Shadows of Time", 2015 },
                    { 13, "S. Mukherjee", "Historical Fiction", "A gripping saga of kingdoms and warfare.", "The Last Kingdom", 2018 },
                    { 14, "Priya Sen", "Technology", "An introduction to modern software development.", "Coding the Future", 2020 },
                    { 15, "John Parker", "Mystery", "A detective uncovers a shocking conspiracy.", "Mystery at Dawn", 2010 },
                    { 16, "L. Fernandes", "Romance", "A heartfelt love story near the sea.", "Ocean Dreams", 2016 },
                    { 17, "Dr. Meera Rao", "Science", "A scientific journey into space exploration.", "Breaking Gravity", 2019 },
                    { 18, "Amit Verma", "Thriller", "A high-paced thriller set in a desert city.", "Desert Storm", 2014 },
                    { 19, "K. Banerjee", "Psychological", "Exploring the depths of the human mind.", "Mind Games", 2017 },
                    { 20, "M. Roy", "Drama", "A powerful drama about family and fate.", "Waves of Destiny", 2011 },
                    { 21, "George Taylor", "Sci-Fi", "A futuristic world with limitless possibilities.", "Infinite Horizons", 2022 },
                    { 22, "Ananya Gupta", "Detective", "A detective uncovers a decades-old secret.", "The Hidden Truth", 2013 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22);
        }
    }
}
