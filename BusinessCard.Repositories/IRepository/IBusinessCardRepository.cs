using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessCard.Domain.Entities;

namespace BusinessCard.Repository.Interfaces
{
    public interface IBusinessCardRepository
    {
        Task<IEnumerable<BusinessCards>> GetAllAsync();
        Task<BusinessCards?> GetByIdAsync(int id);
        Task AddAsync(BusinessCards entity);
        Task UpdateAsync(BusinessCards entity);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
