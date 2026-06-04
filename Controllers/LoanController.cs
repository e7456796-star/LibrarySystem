using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    public class LoanController
    {
        private BindingList<Loan> loans;
        private DataService dataService;
        private BookController bookController;
        private ReaderController readerController;
        private int nextId;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public LoanController(DataService dataService, BookController bookController, ReaderController readerController)
        {
            this.dataService = dataService;
            this.bookController = bookController;
            this.readerController = readerController;
            loans = new BindingList<Loan>();
        }

        public BindingList<Loan> Loans => loans;

        public void LoadData()
        {
            try
            {
                var loaded = dataService.LoadLoans();
                loans.Clear();
                foreach (var loan in loaded)
                {
                    loans.Add(loan);
                }
                nextId = loans.Any() ? loans.Max(l => l.Id) + 1 : 1;
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка загрузки выдач", ex);
                throw;
            }
        }

        public bool IssueBook(int bookId, int readerId, int daysToReturn = 14)
        {
            var book = bookController.Books.FirstOrDefault(b => b.Id == bookId);
            var reader = readerController.Readers.FirstOrDefault(r => r.Id == readerId);

            if (book == null)
            {
                OnStatusChanged("Книга не найдена");
                return false;
            }

            if (reader == null)
            {
                OnStatusChanged("Читатель не найден");
                return false;
            }

            if (!bookController.CanLoanBook(bookId))
            {
                OnStatusChanged("Нет доступных экземпляров книги");
                return false;
            }

            if (reader.TotalDebt > 0)
            {
                var result = MessageBox.Show(
                    $"У читателя есть задолженность {reader.TotalDebt:C}. Продолжить?",
                    "Предупреждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                    return false;
            }

            var loan = new Loan
            {
                Id = nextId++,
                BookId = bookId,
                ReaderId = readerId,
                LoanDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(daysToReturn),
                IsReturned = false,
                Fine = 0
            };

            loans.Add(loan);
            bookController.LoanBook(bookId);
            SaveData();
            OnDataChanged();
            OnStatusChanged($"Книга '{book.Title}' выдана читателю {reader.FullName} до {loan.DueDate:dd.MM.yyyy}");
            return true;
        }

        public bool ReturnBook(int loanId)
        {
            var loan = loans.FirstOrDefault(l => l.Id == loanId);
            if (loan == null || loan.IsReturned)
                return false;

            loan.ReturnDate = DateTime.Now;
            loan.IsReturned = true;
            loan.Fine = loan.CalculateFine();

            bookController.ReturnBook(loan.BookId);

            if (loan.Fine > 0)
            {
                var reader = readerController.Readers.FirstOrDefault(r => r.Id == loan.ReaderId);
                if (reader != null)
                {
                    reader.TotalDebt += loan.Fine;
                    readerController.UpdateReader(reader);
                }
                OnStatusChanged($"Книга возвращена. Штраф: {loan.Fine:C}");
            }
            else
            {
                OnStatusChanged("Книга возвращена");
            }

            SaveData();
            OnDataChanged();
            return true;
        }

        public void UpdateLoan(Loan updatedLoan)
        {
            var existingLoan = loans.FirstOrDefault(l => l.Id == updatedLoan.Id);
            if (existingLoan != null)
            {
                bool wasReturned = existingLoan.IsReturned;
                int oldBookId = existingLoan.BookId;

                existingLoan.BookId = updatedLoan.BookId;
                existingLoan.ReaderId = updatedLoan.ReaderId;
                existingLoan.LoanDate = updatedLoan.LoanDate;
                existingLoan.DueDate = updatedLoan.DueDate;
                existingLoan.ReturnDate = updatedLoan.ReturnDate;
                existingLoan.IsReturned = updatedLoan.IsReturned;
                existingLoan.Fine = updatedLoan.Fine;
                existingLoan.Notes = updatedLoan.Notes;

                if (wasReturned != updatedLoan.IsReturned)
                {
                    if (updatedLoan.IsReturned)
                        bookController.ReturnBook(updatedLoan.BookId);
                    else
                        bookController.LoanBook(updatedLoan.BookId);
                }
                else if (oldBookId != updatedLoan.BookId)
                {
                    bookController.ReturnBook(oldBookId);
                    bookController.LoanBook(updatedLoan.BookId);
                }

                SaveData();
                OnDataChanged();
                OnStatusChanged($"Обновлена выдача ID: {updatedLoan.Id}");
            }
        }

        public List<Loan> GetActiveLoans()
        {
            return loans.Where(l => !l.IsReturned).ToList();
        }

        public List<Loan> GetOverdueLoans()
        {
            return loans.Where(l => !l.IsReturned && l.IsOverdue).ToList();
        }

        public List<Loan> GetReaderLoans(int readerId)
        {
            return loans.Where(l => l.ReaderId == readerId).ToList();
        }

        public List<(Book Book, int Count)> GetMostPopularBooks(int top = 10)
        {
            return loans.Where(l => l.IsReturned)
                .GroupBy(l => l.BookId)
                .Select(g => new { BookId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .Join(bookController.Books, x => x.BookId, b => b.Id, (x, b) => (b, x.Count))
                .ToList();
        }

        private void SaveData()
        {
            try
            {
                dataService.SaveLoans(loans.ToList());
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка сохранения выдач", ex);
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