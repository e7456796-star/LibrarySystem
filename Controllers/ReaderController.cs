using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    public class ReaderController
    {
        private BindingList<Reader> readers;
        private DataService dataService;
        private int nextId;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public ReaderController(DataService dataService)
        {
            this.dataService = dataService;
            readers = new BindingList<Reader>();
        }

        public BindingList<Reader> Readers => readers;

        public void LoadData()
        {
            try
            {
                var loaded = dataService.LoadReaders();
                readers.Clear();
                foreach (var reader in loaded)
                {
                    readers.Add(reader);
                }
                nextId = readers.Any() ? readers.Max(r => r.Id) + 1 : 1;
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка загрузки читателей", ex);
                throw;
            }
        }

        public void AddReader(Reader reader)
        {
            CallCounter.Increment("ReaderController.AddReader");
            reader.Id = nextId++;
            reader.RegistrationDate = DateTime.Now;
            readers.Add(reader);
            SaveData();
            OnDataChanged();
            OnStatusChanged($"Добавлен читатель: {reader.FullName}");
        }

        public void UpdateReader(Reader reader)
        {
            CallCounter.Increment("ReaderController.UpdateReader");
            var index = readers.ToList().FindIndex(r => r.Id == reader.Id);
            if (index >= 0)
            {
                readers[index] = reader;
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Обновлен читатель: {reader.FullName}");
            }
        }

        public void DeleteReader(int id)
        {
            CallCounter.Increment("ReaderController.DeleteReader");
            var reader = readers.FirstOrDefault(r => r.Id == id);
            if (reader != null)
            {
                readers.Remove(reader);
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Удален читатель: {reader.FullName}");
            }
        }

        public List<Reader> SearchReaders(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return readers.ToList();

            searchText = searchText.ToLower();
            return readers.Where(r =>
                r.FirstName.ToLower().Contains(searchText) ||
                r.LastName.ToLower().Contains(searchText) ||
                r.MiddleName.ToLower().Contains(searchText) ||
                r.Phone.Contains(searchText) ||
                r.Email.ToLower().Contains(searchText)).ToList();
        }

        public Reader GetReader(int id)
        {
            return readers.FirstOrDefault(r => r.Id == id);
        }

        private void SaveData()
        {
            try
            {
                dataService.SaveReaders(readers.ToList());
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка сохранения читателей", ex);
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