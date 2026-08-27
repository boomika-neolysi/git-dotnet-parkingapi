// ==================================================
// Interfaces/ITicketService.cs 
// ==================================================
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Ticket;

namespace ParkingAPI.Interfaces;

public interface ITicketService
{
    // Core Entry/Exit methods
    Task<BaseResponse<EntryTicketResponseDto>> EntryTicketAsync(EntryTicketRequestDto request, int userId);
    Task<BaseResponse<ExitTicketResponseDto>> ExitTicketAsync(ExitTicketRequestDto request, int userId);
    
    // CRUD operations - FULL RESPONSE with TicketResponseDto
    Task<BaseResponse<TicketResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<TicketResponseDto>>> GetAllAsync(TicketQueryParameters parameters);  // CHANGED: Returns TicketResponseDto
    Task<BaseResponse<TicketResponseDto>> UpdateAsync(TicketUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // Search methods - FULL RESPONSE
    Task<BaseResponse<List<TicketResponseDto>>> SearchTicketsAsync(TicketSearchDto searchDto, bool includeDeleted = false);  // CHANGED
    Task<BaseResponse<List<TicketResponseDto>>> GetByVehicleIdAsync(int vehicleId, bool includeDeleted = false);  // CHANGED
    Task<BaseResponse<List<TicketResponseDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false);  // CHANGED
    Task<BaseResponse<List<TicketResponseDto>>> GetActiveTicketsAsync();  // CHANGED
    
    // Utilities
    Task<bool> IsVehicleInParkingAsync(string vehicleNo);
}