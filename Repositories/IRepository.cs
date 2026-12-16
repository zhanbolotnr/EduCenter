using EduCenter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduCenter.Repositories
{
    public interface IRepository<T> where T : class, IEntity
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);    // присваивает Id и сохраняет файл
        Task UpdateAsync(T entity);    // NotFoundException, если Id нет
        Task DeleteAsync(int id);      // NotFoundException, если Id нет
    }
}
