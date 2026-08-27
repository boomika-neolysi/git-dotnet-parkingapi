namespace ParkingAPI.DTOs.Ticket;

public class TicketDashboardDto
{
    public int TotalTicketsToday { get; set; }
    public int ActiveTickets { get; set; }
    public int ExitedTicketsToday { get; set; }
    public decimal TotalRevenueToday { get; set; }
    public List<TicketSummaryDto> RecentTickets { get; set; } = new();
    public Dictionary<string, int> ZoneOccupancy { get; set; } = new();
}