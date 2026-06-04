using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    public class AuthController
    {
        private List<User> users;
        private DataService dataService;
        private User currentUser;

        public AuthController(DataService dataService)
        {
            this.dataService = dataService;
            LoadUsers();
        }

        public User CurrentUser => currentUser;
        public bool IsAuthenticated => currentUser != null;
        public bool IsAdmin => currentUser?.Role == UserRole.Admin;
        public bool IsLibrarian => currentUser?.Role == UserRole.Librarian || IsAdmin;

        private void LoadUsers()
        {
            users = dataService.LoadUsers();

            if (users == null || users.Count == 0)
            {
                CreateDefaultUsers();
            }

            System.Diagnostics.Debug.WriteLine($"Загружено пользователей: {users.Count}");
            foreach (var u in users)
            {
                System.Diagnostics.Debug.WriteLine($"User: {u.Login}, Role: {u.Role}, Active: {u.IsActive}");
            }
        }

        private void CreateDefaultUsers()
        {
            users = new List<User>();

            // Администратор
            users.Add(new User
            {
                Id = 1,
                Login = "admin",
                PasswordHash = HashPassword("admin123"),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            // Библиотекарь
            users.Add(new User
            {
                Id = 2,
                Login = "librarian",
                PasswordHash = HashPassword("lib123"),
                Role = UserRole.Librarian,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            // Читатель
            users.Add(new User
            {
                Id = 3,
                Login = "reader",
                PasswordHash = HashPassword("reader123"),
                Role = UserRole.Reader,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            SaveUsers();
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

        private bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }

        public User Login(string login, string password)
        {
            // Поиск пользователя
            var user = users.FirstOrDefault(u =>
                u.Login.ToLower() == login.ToLower() && u.IsActive);

            if (user == null)
            {
                return null;
            }

            // Проверка пароля
            if (VerifyPassword(password, user.PasswordHash))
            {
                currentUser = user;
                user.LastLogin = DateTime.Now;
                SaveUsers();
                return user;
            }

            return null;
        }

        public void Logout()
        {
            currentUser = null;
        }

        private void SaveUsers()
        {
            dataService.SaveUsers(users);
        }

        // Для отладки - получить список логинов
        public List<string> GetUserLogins()
        {
            return users.Select(u => u.Login).ToList();
        }
    }
}