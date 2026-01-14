using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessCard.API.Context;
using BusinessCard.Domain.Entities;
using BusinessCard.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BusinessCard.Repository
{
    public class BusinessCardRepository : IBusinessCardRepository
    {
        private readonly BusinessCardDbContext _context;

        public BusinessCardRepository(BusinessCardDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BusinessCards>> GetAllAsync()
        {
            return await _context.BusinessCards.ToListAsync();
        }

        public async Task<BusinessCards?> GetByIdAsync(int id)
        {
            return await _context.BusinessCards.FindAsync(id);
        }

        public async Task AddAsync(BusinessCards entity)
        {
            
           
            await _context.BusinessCards.AddAsync(entity);
        }

        public async Task UpdateAsync(BusinessCards entity)
        {
            _context.BusinessCards.Update(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.BusinessCards.FindAsync(id);
            if (entity != null)
                _context.BusinessCards.Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
