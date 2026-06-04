using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    // Сервис работы с данными - загрузка и сохранение в JSON файл
    public class DataService
    {
        private readonly string dataPath;

        public DataService()
        {
            dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "library_data.json");
            var dir = Path.GetDirectoryName(dataPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }

        public bool HasData()
        {
            return File.Exists(dataPath) && new FileInfo(dataPath).Length > 0;
        }

        public List<Book> LoadBooks()
        {
            var data = LoadAllData();
            return data?.Books ?? new List<Book>();
        }

        public void SaveBooks(List<Book> books)
        {
            var data = LoadAllData();
            data.Books = books;
            SaveAllData(data);
        }

        public List<Reader> LoadReaders()
        {
            var data = LoadAllData();
            return data?.Readers ?? new List<Reader>();
        }

        public void SaveReaders(List<Reader> readers)
        {
            var data = LoadAllData();
            data.Readers = readers;
            SaveAllData(data);
        }

        public List<Loan> LoadLoans()
        {
            var data = LoadAllData();
            return data?.Loans ?? new List<Loan>();
        }

        public void SaveLoans(List<Loan> loans)
        {
            var data = LoadAllData();
            data.Loans = loans;
            SaveAllData(data);
        }

        public List<User> LoadUsers()
        {
            var data = LoadAllData();
            return data?.Users ?? new List<User>();
        }

        public void SaveUsers(List<User> users)
        {
            var data = LoadAllData();
            data.Users = users;
            SaveAllData(data);
        }

        public void InitializeSampleData()
        {
            Logger.LogInfo("Инициализация тестовых данных");
            var data = new LibraryData
            {
                Books = new List<Book>(),
                Readers = new List<Reader>(),
                Loans = new List<Loan>(),
                Users = new List<User>()
            };

            // Книги
            data.Books.Add(new Book
            {
                Id = 1,
                Title = "Война и мир",
                Author = "Лев Толстой",
                ISBN = "978-5-17-118890-9",
                Year = 1869,
                Genre = Genre.Fiction,
                Publisher = "АСТ",
                Pages = 1300,
                Status = BookStatus.Available,
                TotalCopies = 5,
                AvailableCopies = 3,
                AddedDate = DateTime.Now.AddYears(-2)
            });

            data.Books.Add(new Book
            {
                Id = 2,
                Title = "Преступление и наказание",
                Author = "Фёдор Достоевский",
                ISBN = "978-5-17-118891-6",
                Year = 1866,
                Genre = Genre.Fiction,
                Publisher = "Азбука",
                Pages = 672,
                Status = BookStatus.Available,
                TotalCopies = 4,
                AvailableCopies = 2,
                AddedDate = DateTime.Now.AddYears(-1)
            });

            data.Books.Add(new Book
            {
                Id = 3,
                Title = "1984",
                Author = "Джордж Оруэлл",
                ISBN = "978-5-17-118892-3",
                Year = 1949,
                Genre = Genre.Fiction,
                Publisher = "Эксмо",
                Pages = 328,
                Status = BookStatus.Available,
                TotalCopies = 3,
                AvailableCopies = 3,
                AddedDate = DateTime.Now
            });

            // Пользователи
            var adminPassword = HashPassword("admin123");
            var librarianPassword = HashPassword("lib123");
            var readerPassword = HashPassword("reader123");

            System.Diagnostics.Debug.WriteLine($"Admin hash: {adminPassword}");
            System.Diagnostics.Debug.WriteLine($"Librarian hash: {librarianPassword}");
            System.Diagnostics.Debug.WriteLine($"Reader hash: {readerPassword}");

            data.Users.Add(new User
            {
                Id = 1,
                Login = "admin",
                PasswordHash = adminPassword,
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            data.Users.Add(new User
            {
                Id = 2,
                Login = "librarian",
                PasswordHash = librarianPassword,
                Role = UserRole.Librarian,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            data.Users.Add(new User
            {
                Id = 3,
                Login = "reader",
                PasswordHash = readerPassword,
                Role = UserRole.Reader,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            SaveAllData(data);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private LibraryData LoadAllData()
        {
            if (!File.Exists(dataPath))
                return new LibraryData();

            try
            {
                var json = File.ReadAllText(dataPath);
                return JsonSerializer.Deserialize<LibraryData>(json) ?? new LibraryData();
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка загрузки данных", ex);
                return new LibraryData();
            }
        }

        private void SaveAllData(LibraryData data)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(dataPath, json);
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка сохранения данных", ex);
                throw;
            }
        }

        private class LibraryData
        {
            public List<Book> Books { get; set; } = new List<Book>();
            public List<Reader> Readers { get; set; } = new List<Reader>();
            public List<Loan> Loans { get; set; } = new List<Loan>();
            public List<User> Users { get; set; } = new List<User>();
        }
    }
}