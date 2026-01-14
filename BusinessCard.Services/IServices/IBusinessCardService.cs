using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessCard.Services.DTOs;
using Microsoft.AspNetCore.Http;

namespace BusinessCard.Services.IServices
{
    public interface IBusinessCardService
    {
        Task<IEnumerable<BusinessCardDetailDto>> GetAllAsync();
        Task<BusinessCardDetailDto?> GetByIdAsync(int id);
        Task<BusinessCardDetailDto> AddAsync(BusinessCardDetailDto businessCard); 
        Task<BusinessCardDetailDto> UpdateAsync(BusinessCardDetailDto businessCard); 
        Task DeleteAsync(int id);
        Task<IEnumerable<BusinessCardDetailDto>> FilterAsync(string? name, string? gender, string? email, string? phone);
        
    }
}