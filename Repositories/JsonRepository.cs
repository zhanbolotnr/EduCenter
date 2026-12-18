using EduCenter.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using EduCenter.Exceptions;

namespace EduCenter.Repositories
{
    public class JsonRepository<T> : IRepository<T> where T : class,
        IEntity
    {
        private readonly string _filePath;

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        public JsonRepository(string filePath)
        {
            _filePath = filePath;
        }

        private async Task<List<T>> LoadAsync()
        {
            if (!File.Exists(_filePath))
                return new List<T>();
                          //если файла нет — вернуть пустой список

            string json = await 
                File.ReadAllTextAsync(_filePath);  
                          //прочитать текст из файла

            return
                JsonSerializer.Deserialize<List<T>>(json, Options)
                ??new List<T>();
                          //превратить текст в список и вернуть
        }
        private async Task SaveAsync(List<T> items)
        {
            Directory.CreateDirectory("data");  // создать папку data
            string json = JsonSerializer.Serialize(items, Options);  //превратить список в текст
            await File.WriteAllTextAsync(_filePath, json);  //записать текст в файл
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await LoadAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            var items = await LoadAsync();
            return items.FirstOrDefault(x => x.Id == id);
        }

        public async Task<T> AddAsync(T entity)
        {
            var items = await LoadAsync();
            entity.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
            items.Add(entity);
            await SaveAsync(items);
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            var items = await LoadAsync();
            int index = items.FindIndex(x => x.Id == entity.Id);
            if (index == -1)
                throw new NotFoundException($"Запись с Id {entity.Id} не найдена");
            items[index] = entity;
            await SaveAsync(items);
        }

        public async Task DeleteAsync(int id)
        {
            var items = await LoadAsync();
            int index = items.FindIndex(x => x.Id == id);
            if (index == -1)
                throw new NotFoundException($"Запись с Id {id} не найдена");
            items.RemoveAt(index);
            await SaveAsync(items);
        }
    }
}
