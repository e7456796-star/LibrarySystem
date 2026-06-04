using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    public class BookController
    {
        private BindingList<Book> books;
        private DataService dataService;
        private int nextId;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public BookController(DataService dataService)
        {
            this.dataService = dataService;
            books = new BindingList<Book>();
        }

        public BindingList<Book> Books => books;

        public void LoadData()
        {
            try
            {
                var loaded = dataService.LoadBooks();
                books.Clear();
                foreach (var book in loaded)
                {
                    books.Add(book);
                }
                nextId = books.Any() ? books.Max(b => b.Id) + 1 : 1;
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка загрузки книг", ex);
                throw;
            }
        }

        public void AddBook(Book book)
        {
            CallCounter.Increment("BookController.AddBook");
            book.Id = nextId++;
            book.AddedDate = DateTime.Now;
            books.Add(book);
            SaveData();
            OnDataChanged();
            OnStatusChanged($"Добавлена книга: {book.Title}");
        }

        public void UpdateBook(Book book)
        {
            CallCounter.Increment("BookController.UpdateBook");
            var index = books.ToList().FindIndex(b => b.Id == book.Id);
            if (index >= 0)
            {
                books[index] = book;
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Обновлена книга: {book.Title}");
            }
        }

        public void DeleteBook(int id)
        {
            CallCounter.Increment("BookController.DeleteBook");
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                books.Remove(book);
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Удалена книга: {book.Title}");
            }
        }

        public List<Book> SearchBooks(string searchText, Genre? genre = null, bool? availableOnly = null)
        {
            var query = books.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();
                query = query.Where(b =>
                    b.Title.ToLower().Contains(searchText) ||
                    b.Author.ToLower().Contains(searchText) ||
                    b.ISBN.Contains(searchText));
            }

            if (genre.HasValue)
            {
                query = query.Where(b => b.Genre == genre.Value);
            }

            if (availableOnly.HasValue && availableOnly.Value)
            {
                query = query.Where(b => b.IsAvailable);
            }

            return query.ToList();
        }

        public bool CanLoanBook(int bookId)
        {
            var book = books.FirstOrDefault(b => b.Id == bookId);
            return book != null && book.AvailableCopies > 0;
        }

        public void LoanBook(int bookId)
        {
            var book = books.FirstOrDefault(b => b.Id == bookId);
            if (book != null && book.AvailableCopies > 0)
            {
                book.AvailableCopies--;
                if (book.AvailableCopies == 0)
                {
                    book.Status = BookStatus.Loaned;
                }
                SaveData();
                OnDataChanged();
            }
        }

        public void ReturnBook(int bookId)
        {
            var book = books.FirstOrDefault(b => b.Id == bookId);
            if (book != null)
            {
                book.AvailableCopies++;
                if (book.AvailableCopies > 0)
                {
                    book.Status = BookStatus.Available;
                }
                SaveData();
                OnDataChanged();
            }
        }

        public Book GetBook(int id)
        {
            return books.FirstOrDefault(b => b.Id == id);
        }

        private void SaveData()
        {
            try
            {
                dataService.SaveBooks(books.ToList());
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка сохранения книг", ex);
                OnStatusChanged($"Ошибка сохранения: {ex.Message}");
            }
        }

        protected virtual void OnDataChanged()
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnStatusChanged(string message)
        {
            StatusChanged?.Invoke(this, message);
            Logger.LogInfo(message);
        }
    }
}