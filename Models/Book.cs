using System;
using System.Text.Json.Serialization;

namespace LibrarySystem.Models
{
    
    //Статус книги в библиотеке
    public enum BookStatus
    {
        Available,
        Loaned,
        Reserved,
        Lost
    }
    // Жанры книг
    public enum Genre
    {
        Fiction,
        Science,
        History,
        Technology,
        Art,
        Other
    }
    //Модель книги - содержит всю информацию о книге
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int Year { get; set; }
        public Genre Genre { get; set; }
        public string Publisher { get; set; }
        public int Pages { get; set; }
        public string Description { get; set; }
        public BookStatus Status { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public DateTime AddedDate { get; set; }

        [JsonIgnore]
        public bool IsAvailable => AvailableCopies > 0;

        public override string ToString() => $"{Title} - {Author}";
    }
}