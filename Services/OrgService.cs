using AutoMapper;
using Microsoft.AspNetCore.Http;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Org;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class OrgService : IOrgService
{
    private readonly IOrgRepository _orgRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IMapper _mapper;

    public OrgService(
        IOrgRepository orgRepository, 
        IFileStorageService fileStorageService,
        IMapper mapper)
    {
        _orgRepository = orgRepository;
        _fileStorageService = fileStorageService;
        _mapper = mapper;
    }

    public async Task<BaseResponse<OrgResponseDto>> GetByIdAsync(int id)
    {
        var org = await _orgRepository.GetByIdAsync(id);
        if (org == null)
            return BaseResponse<OrgResponseDto>.Fail($"Organization with ID {id} not found.");
        
        var response = _mapper.Map<OrgResponseDto>(org);
        
        // FIXED: Check for null or empty before calling GetFileUrl
        if (!string.IsNullOrWhiteSpace(org.Logo))
        {
            response.Logo = _fileStorageService.GetFileUrl(org.Logo);
        }
        
        return BaseResponse<OrgResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<OrgResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var orgs = await _orgRepository.GetPagedAsync(parameters);
        
        var dtos = _mapper.Map<List<OrgResponseDto>>(orgs.Items);
        
        // FIXED: Safe logo URL assignment with null check
        for (int i = 0; i < dtos.Count; i++)
        {
            if (!string.IsNullOrWhiteSpace(orgs.Items[i]?.Logo))
            {
                dtos[i].Logo = _fileStorageService.GetFileUrl(orgs.Items[i].Logo!);
            }
        }
        
        var result = new PaginatedResult<OrgResponseDto>
        {
            Items = dtos,
            TotalCount = orgs.TotalCount,
            PageNumber = orgs.PageNumber,
            PageSize = orgs.PageSize
        };
        
        return BaseResponse<PaginatedResult<OrgResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<OrgResponseDto>> CreateAsync(OrgCreateDto createDto)
    {
        if (!await _orgRepository.IsNameUniqueAsync(createDto.Name))
            return BaseResponse<OrgResponseDto>.Fail($"Organization name '{createDto.Name}' already exists.");
        
        var org = _mapper.Map<Org>(createDto);
        org.CreatedDate = DateTime.UtcNow;
        org.ModifiedDate = DateTime.UtcNow;
        org.IsActive = true;
        org.IsDeleted = false;
        
        await _orgRepository.AddAsync(org);
        
        var response = _mapper.Map<OrgResponseDto>(org);
        return BaseResponse<OrgResponseDto>.Ok(response, "Organization created successfully.");
    }

    public async Task<BaseResponse<OrgResponseDto>> UpdateAsync(OrgUpdateDto updateDto)
    {
        var org = await _orgRepository.GetByIdAsync(updateDto.Id, true, true);
        if (org == null)
            return BaseResponse<OrgResponseDto>.Fail($"Organization with ID {updateDto.Id} not found.");
        
        // Handle logo upload if new file is provided
        if (updateDto.LogoFile != null && updateDto.LogoFile.Length > 0)
        {
            // Delete old logo if exists
            if (!string.IsNullOrWhiteSpace(org.Logo))
            {
                await _fileStorageService.DeleteFileAsync(org.Logo);
            }
            
            // Save new logo
            var logoPath = await _fileStorageService.SaveFileAsync(updateDto.LogoFile, "logos");
            org.Logo = logoPath;
        }
        else if (updateDto.Logo == "null" || updateDto.Logo == "")
        {
            // Remove logo if explicitly set to empty
            if (!string.IsNullOrWhiteSpace(org.Logo))
            {
                await _fileStorageService.DeleteFileAsync(org.Logo);
            }
            org.Logo = null;
        }
        
        if (!string.IsNullOrEmpty(updateDto.Name) && updateDto.Name != org.Name)
        {
            if (!await _orgRepository.IsNameUniqueAsync(updateDto.Name, updateDto.Id))
                return BaseResponse<OrgResponseDto>.Fail($"Organization name '{updateDto.Name}' already exists.");
            org.Name = updateDto.Name;
        }
        
        org.Mobile = updateDto.Mobile ?? org.Mobile;
        org.Email = updateDto.Email ?? org.Email;
        org.Status = updateDto.Status ?? org.Status;
        org.RefLocationId = updateDto.RefLocationId ?? org.RefLocationId;
        org.RefHoldingId = updateDto.RefHoldingId ?? org.RefHoldingId;
        org.RefRlPlanTypeId = updateDto.RefRlPlanTypeId ?? org.RefRlPlanTypeId;
        org.IsActive = updateDto.IsActive ?? org.IsActive;
        org.ModifiedDate = DateTime.UtcNow;
        
        await _orgRepository.UpdateAsync(org);
        
        var response = _mapper.Map<OrgResponseDto>(org);
        
        // FIXED: Safe logo URL assignment
        if (!string.IsNullOrWhiteSpace(org.Logo))
        {
            response.Logo = _fileStorageService.GetFileUrl(org.Logo);
        }
        
        return BaseResponse<OrgResponseDto>.Ok(response, "Organization updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var org = await _orgRepository.GetByIdAsync(id, true, true);
        if (org == null)
            return BaseResponse<bool>.Fail($"Organization with ID {id} not found.");
        
        await _orgRepository.SoftDeleteAsync(org);
        return BaseResponse<bool>.Ok(true, "Organization soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var org = await _orgRepository.GetByIdAsync(id, true, true);
        if (org == null)
            return BaseResponse<bool>.Fail($"Organization with ID {id} not found.");
        
        await _orgRepository.RestoreAsync(org);
        return BaseResponse<bool>.Ok(true, "Organization restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var org = await _orgRepository.GetByIdAsync(id, true, true);
            if (org != null)
                await _orgRepository.SoftDeleteAsync(org);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} organizations soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var org = await _orgRepository.GetByIdAsync(id, true, true);
            if (org != null)
                await _orgRepository.RestoreAsync(org);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} organizations restored successfully.");
    }

    #region Logo Methods

    public async Task<BaseResponse<OrgLogoResponseDto>> UploadLogoAsync(int id, IFormFile file)
    {
        var org = await _orgRepository.GetByIdAsync(id, true, true);
        if (org == null)
            return BaseResponse<OrgLogoResponseDto>.Fail($"Organization with ID {id} not found.");

        if (file == null || file.Length == 0)
            return BaseResponse<OrgLogoResponseDto>.Fail("No file provided.");

        if (!_fileStorageService.IsValidImage(file))
            return BaseResponse<OrgLogoResponseDto>.Fail("Invalid file. Please upload an image (jpg, png, gif, webp) under 5MB.");

        // Delete old logo if exists
        if (!string.IsNullOrWhiteSpace(org.Logo))
        {
            await _fileStorageService.DeleteFileAsync(org.Logo);
        }

        // Save new logo
        var logoPath = await _fileStorageService.SaveFileAsync(file, "logos");
        org.Logo = logoPath;
        org.ModifiedDate = DateTime.UtcNow;
        
        await _orgRepository.UpdateAsync(org);

        var response = new OrgLogoResponseDto
        {
            Id = org.Id,
            LogoUrl = _fileStorageService.GetFileUrl(logoPath),
            FileName = file.FileName,
            FileSize = file.Length
        };

        return BaseResponse<OrgLogoResponseDto>.Ok(response, "Logo uploaded successfully.");
    }

    public async Task<BaseResponse<OrgLogoResponseDto>> GetLogoAsync(int id)
    {
        var org = await _orgRepository.GetByIdAsync(id, true, true);
        if (org == null)
            return BaseResponse<OrgLogoResponseDto>.Fail($"Organization with ID {id} not found.");

        if (string.IsNullOrWhiteSpace(org.Logo))
            return BaseResponse<OrgLogoResponseDto>.Fail("No logo found for this organization.");

        var response = new OrgLogoResponseDto
        {
            Id = org.Id,
            LogoUrl = _fileStorageService.GetFileUrl(org.Logo)
        };

        return BaseResponse<OrgLogoResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<bool>> DeleteLogoAsync(int id)
    {
        var org = await _orgRepository.GetByIdAsync(id, true, true);
        if (org == null)
            return BaseResponse<bool>.Fail($"Organization with ID {id} not found.");

        if (string.IsNullOrWhiteSpace(org.Logo))
            return BaseResponse<bool>.Fail("No logo found for this organization.");

        // Delete file from storage
        await _fileStorageService.DeleteFileAsync(org.Logo);
        
        // Remove reference from database
        org.Logo = null;
        org.ModifiedDate = DateTime.UtcNow;
        await _orgRepository.UpdateAsync(org);

        return BaseResponse<bool>.Ok(true, "Logo deleted successfully.");
    }

    #endregion
}