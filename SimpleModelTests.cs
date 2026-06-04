using System;
using Xunit;
using LibrarySystem.Models;

namespace LibrarySystem.Tests
{
    /// <summary>
    /// Простые тесты для моделей (работают без внешних зависимостей)
    /// </summary>
    public class SimpleModelTests
    {
        // ========== Тесты для Book ==========

        [Fact]
        public void Book_IsAvailable_WhenCopiesExist()
        {
            var book = new Book { AvailableCopies = 5 };
            Assert.True(book.IsAvailable);
        }

        [Fact]
        public void Book_IsNotAvailable_WhenNoCopies()
        {
            var book = new Book { AvailableCopies = 0 };
            Assert.False(book.IsAvailable);
        }

        [Fact]
        public void Book_ToString_ReturnsFormattedString()
        {
            var book = new Book { Title = "Тестовая книга", Author = "Тестовый автор" };
            var result = book.ToString();
            Assert.Contains("Тестовая книга", result);
            Assert.Contains("Тестовый автор", result);
        }

        // ========== Тесты для Loan ==========

        [Fact]
        public void Loan_IsOverdue_WhenDatePassed()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(-5),
                IsReturned = false
            };
            Assert.True(loan.IsOverdue);
        }

        [Fact]
        public void Loan_IsNotOverdue_WhenDateInFuture()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(5),
                IsReturned = false
            };
            Assert.False(loan.IsOverdue);
        }

        [Fact]
        public void Loan_IsNotOverdue_WhenReturned()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(-5),
                IsReturned = true
            };
            Assert.False(loan.IsOverdue);
        }

        [Fact]
        public void Loan_CalculateFine_NoOverdue_ReturnsZero()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(5),
                IsReturned = false
            };
            Assert.Equal(0, loan.CalculateFine());
        }

        [Fact]
        public void Loan_CalculateFine_WithOverdue_ReturnsCorrectAmount()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(-3),
                IsReturned = false
            };
            Assert.Equal(30, loan.CalculateFine()); // 3 дня * 10 рублей
        }

        [Fact]
        public void Loan_DaysOverdue_ReturnsCorrectNumber()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(-7),
                IsReturned = false
            };
            Assert.Equal(7, loan.DaysOverdue);
        }

        [Fact]
        public void Loan_DaysOverdue_WhenNotOverdue_ReturnsZero()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(5),
                IsReturned = false
            };
            Assert.Equal(0, loan.DaysOverdue);
        }

        // ========== Тесты для User ==========

        [Fact]
        public void User_HashPassword_ReturnsHash()
        {
            var hash = User.HashPassword("test123");
            Assert.NotNull(hash);
            Assert.NotEmpty(hash);
        }

        [Fact]
        public void User_CheckPassword_ValidPassword_ReturnsTrue()
        {
            var user = new User { PasswordHash = User.HashPassword("correct") };
            Assert.True(user.CheckPassword("correct"));
        }

        [Fact]
        public void User_CheckPassword_InvalidPassword_ReturnsFalse()
        {
            var user = new User { PasswordHash = User.HashPassword("correct") };
            Assert.False(user.CheckPassword("wrong"));
        }

        [Fact]
        public void User_SamePassword_ProducesSameHash()
        {
            var hash1 = User.HashPassword("samepass");
            var hash2 = User.HashPassword("samepass");
            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void User_DifferentPasswords_ProduceDifferentHashes()
        {
            var hash1 = User.HashPassword("pass1");
            var hash2 = User.HashPassword("pass2");
            Assert.NotEqual(hash1, hash2);
        }

        // ========== Тесты для Reader ==========

        [Fact]
        public void Reader_FullName_WithAllParts_ReturnsCorrect()
        {
            var reader = new Reader
            {
                LastName = "Иванов",
                FirstName = "Иван",
                MiddleName = "Иванович"
            };
            Assert.Equal("Иванов Иван Иванович", reader.FullName);
        }

        [Fact]
        public void Reader_FullName_WithoutMiddleName_ReturnsCorrect()
        {
            var reader = new Reader
            {
                LastName = "Петров",
                FirstName = "Петр"
            };
            Assert.Equal("Петров Петр", reader.FullName);
        }

        [Fact]
        public void Reader_FullName_Empty_ReturnsEmpty()
        {
            var reader = new Reader();
            Assert.Equal("", reader.FullName);
        }

        [Fact]
        public void Reader_IsActive_DefaultTrue()
        {
            var reader = new Reader();
            Assert.True(reader.IsActive);
        }

        [Fact]
        public void Reader_TotalDebt_DefaultZero()
        {
            var reader = new Reader();
            Assert.Equal(0, reader.TotalDebt);
        }

        [Fact]
        public void Reader_Age_CalculatesCorrectly()
        {
            var reader = new Reader
            {
                BirthDate = new DateTime(2000, 1, 1)
            };
            var expectedAge = DateTime.Today.Year - 2000;
            if (DateTime.Today < new DateTime(DateTime.Today.Year, 1, 1))
                expectedAge--;
            Assert.Equal(expectedAge, reader.Age);
        }
    }
}