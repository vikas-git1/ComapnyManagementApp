
using AutoMapper;
using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Models;
using CompanyManagement.Api.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CompanyManagement.Api.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;

        public CompanyService(
            ICompanyRepository repo,
            IMapper mapper,
            IWebHostEnvironment environment)
        {
            _repo = repo;
            _mapper = mapper;
            _environment = environment;
        }

        // GET ALL COMPANIES
        public async Task<List<CompanyDto>> GetAllCompaniesAsync()
        {
            var companies = await _repo.GetAllCompaniesAsync();

            return _mapper.Map<List<CompanyDto>>(companies);
        }

        // GET COMPANY BY ID
        public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
        {
            var company = await _repo.GetCompanyByIdAsync(id);

            return company == null
                ? null
                : _mapper.Map<CompanyDto>(company);
        }

        // CREATE COMPANY WITH LOGO AND BACKGROUND IMAGE
        public async Task<CompanyDto> CreateCompanyAsync(
            CreateCompanyDto dto)
        {
            var company = _mapper.Map<Company>(dto);

            ValidateImage(dto.Logo);
            ValidateImage(dto.BackgroundImage);

            var savedFiles = new List<string>();

            try
            {
                if (dto.Logo != null)
                {
                    company.LogoUrl = await SaveImageAsync(dto.Logo);
                    savedFiles.Add(company.LogoUrl);
                }

                if (dto.BackgroundImage != null)
                {
                    company.BackgroundImageUrl =
                        await SaveImageAsync(dto.BackgroundImage);

                    savedFiles.Add(company.BackgroundImageUrl);
                }

                var createdCompany =
                    await _repo.CreateCompanyAsync(company);

                return _mapper.Map<CompanyDto>(createdCompany);
            }
            catch
            {
                foreach (var fileUrl in savedFiles)
                {
                    TryDeleteImage(fileUrl);
                }

                throw;
            }
        }

        // UPDATE COMPANY WITH OPTIONAL IMAGE REPLACEMENT
        public async Task<CompanyDto?> UpdateCompanyAsync(
            int id,
            UpdateCompanyDto dto)
        {
            // Step 1: Get existing company
            var existingCompany =
                await _repo.GetCompanyByIdAsync(id);

            if (existingCompany == null)
            {
                return null;
            }

            var oldLogoUrl = existingCompany.LogoUrl;
            var oldBackgroundImageUrl = existingCompany.BackgroundImageUrl;

            // Step 2: Validate newly uploaded images
            ValidateImage(dto.Logo);
            ValidateImage(dto.BackgroundImage);

            // Step 3: Map updated text fields
            var company = _mapper.Map<Company>(dto);

            // Preserve existing image paths by default
            company.LogoUrl = existingCompany.LogoUrl;
            company.BackgroundImageUrl =
                existingCompany.BackgroundImageUrl;

            var savedFiles = new List<string>();

            try
            {
                // Step 4: Save new logo if uploaded
                if (dto.Logo != null)
                {
                    company.LogoUrl =
                        await SaveImageAsync(dto.Logo);

                    savedFiles.Add(company.LogoUrl);
                }

                // Step 5: Save new background if uploaded
                if (dto.BackgroundImage != null)
                {
                    company.BackgroundImageUrl =
                        await SaveImageAsync(dto.BackgroundImage);

                    savedFiles.Add(company.BackgroundImageUrl);
                }

                // Step 6: Update database
                var updatedCompany =
                    await _repo.UpdateCompanyAsync(id, company);

                if (updatedCompany == null)
                {
                    foreach (var fileUrl in savedFiles)
                    {
                        TryDeleteImage(fileUrl);
                    }

                    return null;
                }

            }
            catch
            {
                // Remove newly uploaded files if database update fails
                foreach (var fileUrl in savedFiles)
                {
                    TryDeleteImage(fileUrl);
                }

                throw;
            }

            // Step 7: Delete old images only after database update succeeds
            if (dto.Logo != null)
            {
                TryDeleteImage(oldLogoUrl);
            }

            if (dto.BackgroundImage != null)
            {
                TryDeleteImage(oldBackgroundImageUrl);
            }

            // Step 8: Return updated company
            var result = await _repo.GetCompanyByIdAsync(id);

            return result == null
                ? null
                : _mapper.Map<CompanyDto>(result);
        }

        // DELETE COMPANY
        public async Task<bool> DeleteCompanyAsync(int id)
        {
            return await _repo.DeleteCompanyAsync(id);
        }

        // VALIDATE IMAGE
        private void ValidateImage(IFormFile? file)
        {
            if (file == null)
                return;

            if (file.Length == 0)
            {
                throw new ArgumentException(
                    "Uploaded image cannot be empty."
                );
            }

            const long maxFileSize = 5 * 1024 * 1024;

            if (file.Length > maxFileSize)
            {
                throw new ArgumentException(
                    "Image size cannot exceed 5 MB."
                );
            }

            var allowedExtensions = new[]
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Only JPG, JPEG, PNG and WEBP images are allowed."
                );
            }
        }

        // SAVE IMAGE TO WWWROOT
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadPath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "companies"
            );

            Directory.CreateDirectory(uploadPath);

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            var fileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(uploadPath, fileName);

            await using (var stream = new FileStream(
                filePath,
                FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/companies/{fileName}";
        }

        // DELETE IMAGE FILE SAFELY
        private void TryDeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            var fileName = Path.GetFileName(imageUrl);

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "companies",
                fileName
            );

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (IOException)
            {
                // Keep the database update successful if file cleanup fails.
            }
            catch (UnauthorizedAccessException)
            {
                // Keep the database update successful if file cleanup fails.
            }
        }

        public async Task<bool> Hello()
        {
            return true;
        }
    }
}
