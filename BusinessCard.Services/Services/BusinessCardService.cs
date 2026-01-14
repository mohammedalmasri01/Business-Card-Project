using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessCard.Domain.Entities;
using BusinessCard.Repository.Interfaces;
using BusinessCard.Services.DTOs;
using BusinessCard.Services.IServices;

namespace BusinessCard.Services.Services
{
    public class BusinessCardService : IBusinessCardService
    {
        private readonly IBusinessCardRepository _repository;

        public BusinessCardService(IBusinessCardRepository repository)
        {
            _repository = repository;
        }

        private int? ComputeAge(DateOnly? dob)
        {
            if (!dob.HasValue) return null;
            var today = DateTime.Today;
            int age = today.Year - dob.Value.Year;
            if (dob.Value.DayOfYear > today.DayOfYear) age--;
            return age;
        }

        public async Task<IEnumerable<BusinessCardDetailDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(b => new BusinessCardDetailDto
            {
                Id = b.Id,
                FullName = b.Name,
                Email = b.Email,
                Phone = b.Phone,
                Address = b.Address,
                Gender = b.Gender,
                Age = ComputeAge(b.DateOfBirth),
                ProfilePictureUrl = b.Photo,
                IsVIP = false,
                Tags = new List<string>()
            });
        }

        public async Task<BusinessCardDetailDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            return new BusinessCardDetailDto
            {
                Id = entity.Id,
                FullName = entity.Name,
                Email = entity.Email,
                Phone = entity.Phone,
                Address = entity.Address,
                Gender = entity.Gender,
                Age = ComputeAge(entity.DateOfBirth),
                ProfilePictureUrl = entity.Photo,
                IsVIP = false,
                Tags = new List<string>()
            };
        }

        public async Task<BusinessCardDetailDto> AddAsync(BusinessCardDetailDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var entity = new BusinessCards
            {
                Name = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Gender = dto.Gender,
                Photo = dto.ProfilePictureUrl,
                DateOfBirth = dto.Age.HasValue ? DateOnly.FromDateTime(DateTime.Today.AddYears(-dto.Age.Value)) : null,
                CreatedAt = DateTime.Now
            };

            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            dto.Id = entity.Id;
            dto.Age = entity.DateOfBirth.HasValue ? DateTime.Today.Year - entity.DateOfBirth.Value.Year : dto.Age;

            return dto;
        }
        public async Task<BusinessCardDetailDto> UpdateAsync(BusinessCardDetailDto dto)
        {
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null) throw new Exception("Business card not found");

            entity.Name = dto.FullName ?? entity.Name;
            entity.Email = dto.Email ?? entity.Email;
            entity.Phone = dto.Phone ?? entity.Phone;
            entity.Address = dto.Address ?? entity.Address;
            entity.Gender = dto.Gender ?? entity.Gender;
            entity.Photo = dto.ProfilePictureUrl ?? entity.Photo;
            if (dto.Age.HasValue)
                entity.DateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddYears(-dto.Age.Value));

            entity.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(entity);
            await _repository.SaveChangesAsync();

            dto.Age = ComputeAge(entity.DateOfBirth);
            return dto;
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
            await _repository.SaveChangesAsync();
        }

        public async Task<IEnumerable<BusinessCardDetailDto>> FilterAsync(string? name, string? gender, string? email, string? phone)
        {
            var all = await _repository.GetAllAsync();
            var filtered = all.Where(b =>
                (string.IsNullOrEmpty(name) || b.Name.Contains(name, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(gender) || b.Gender == gender) &&
                (string.IsNullOrEmpty(email) || b.Email.Contains(email, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(phone) || b.Phone.Contains(phone, StringComparison.OrdinalIgnoreCase))
            );

            return filtered.Select(b => new BusinessCardDetailDto
            {
                Id = b.Id,
                FullName = b.Name,
                Email = b.Email,
                Phone = b.Phone,
                Address = b.Address,
                Gender = b.Gender,
                Age = ComputeAge(b.DateOfBirth),
                ProfilePictureUrl = b.Photo
            });
        }
    }
}
