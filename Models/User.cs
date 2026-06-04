using System;
using System.Security.Cryptography;
using System.Text;

namespace LibrarySystem.Models
{
    public enum UserRole
    {
        Admin,
        Librarian,
        Reader
    }
    //Модель пользователя для авторизации
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public int? ReaderId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }

        public bool CheckPassword(string password)
        {
            var hash = HashPassword(password);
            return PasswordHash == hash;
        }
        // Хеширование пароля с помощью SHA256
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        // Отладочный метод
        public string GetDebugInfo()
        {
            return $"Login: {Login}, Role: {Role}, Hash: {PasswordHash?.Substring(0, 10)}...";
        }
    }
}