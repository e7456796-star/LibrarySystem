using System;
using System.Text.Json.Serialization;

namespace LibrarySystem.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal Fine { get; set; }
        public bool IsReturned { get; set; }
        public string Notes { get; set; }

        [JsonIgnore]
        public bool IsOverdue => !IsReturned && DateTime.Today > DueDate;

        [JsonIgnore]
        public int DaysOverdue
        {
            get
            {
                if (!IsOverdue) return 0;
                return (DateTime.Today - DueDate).Days;
            }
        }

        public decimal CalculateFine()
        {
            if (IsReturned) return Fine;
            if (!IsOverdue) return 0;
            return DaysOverdue * 10;
        }
    }
}