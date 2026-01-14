using System;
using System.Collections.Generic;

namespace BusinessCard.Services.DTOs
{
    public class BusinessCardDetailDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public int? Age { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool IsVIP { get; set; } = false; 
        public List<string>? Tags { get; set; } 
    }
}