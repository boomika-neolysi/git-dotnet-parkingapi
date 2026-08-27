// ==================================================
// DTOs/Reports/ReportDtos.cs 
// ==================================================
namespace ParkingAPI.DTOs.Reports;

// Daily Revenue Report
public class DailyRevenueReportDto
{
    public DateTime Date { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalTransactions { get; set; }
    public Dictionary<string, decimal> RevenueByPaymentMode { get; set; } = new();
    public Dictionary<string, int> TransactionsByPaymentMode { get; set; } = new();
    public decimal CashRevenue { get; set; }
    public decimal CardRevenue { get; set; }
    public decimal UPIRevenue { get; set; }
    public decimal WalletRevenue { get; set; }
    public decimal OtherRevenue { get; set; }
    public int CashTransactions { get; set; }
    public int CardTransactions { get; set; }
    public int UPITransactions { get; set; }
    public int WalletTransactions { get; set; }
    public int OtherTransactions { get; set; }
}

// Operator Performance Report
public class OperatorPerformanceDto
{
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int TotalEntries { get; set; }
    public int TotalExits { get; set; }
    public int TotalTransactions { get; set; }
    public decimal TotalCollection { get; set; }
    public int ManualOverrides { get; set; }
    public double AverageProcessingTime { get; set; }
    public DateTime LastActiveDate { get; set; }
}

public class OperatorPerformanceReportDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<OperatorPerformanceDto> Operators { get; set; } = new();
    public OperatorPerformanceDto? BestPerformer { get; set; }
    public OperatorPerformanceDto? WorstPerformer { get; set; }
    public decimal TotalCollectionAllOperators { get; set; }
    public int TotalTransactionsAllOperators { get; set; }
}

// Vehicle Count Report
public class VehicleCountReportDto
{
    public DateTime Date { get; set; }
    public Dictionary<string, int> VehicleTypeCount { get; set; } = new();
    public int TotalVehicles { get; set; }
    public int CarsCount { get; set; }
    public int BikesCount { get; set; }
    public int BusesCount { get; set; }
    public int TrucksCount { get; set; }
    public int OthersCount { get; set; }
}

public class VehicleCountSummaryDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int TotalVehicles { get; set; }
    public Dictionary<string, int> VehiclesByType { get; set; } = new();
    public Dictionary<string, int> VehiclesByDay { get; set; } = new();
    public Dictionary<int, int> VehiclesByHour { get; set; } = new();
    public List<VehicleCountReportDto> DailyBreakdown { get; set; } = new();
}

// Occupancy Analytics Report
public class OccupancyAnalyticsDto
{
    public DateTime Timestamp { get; set; }
    public int ZoneId { get; set; }
    public string ZoneName { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public int OccupiedSpots { get; set; }
    public int AvailableSpots { get; set; }
    public double OccupancyPercentage { get; set; }
}

public class OccupancyAnalyticsReportDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<OccupancyAnalyticsDto> PeakOccupancyTimes { get; set; } = new();
    public Dictionary<int, double> AverageOccupancyByZone { get; set; } = new();
    public Dictionary<int, double> PeakOccupancyByZone { get; set; } = new();
    public Dictionary<string, double> AverageOccupancyByDayOfWeek { get; set; } = new();
    public Dictionary<int, double> AverageOccupancyByHour { get; set; } = new();
}

// Payment Mode Report
public class PaymentModeReportDto
{
    public string PaymentMode { get; set; } = string.Empty;
    public int TransactionCount { get; set; }
    public decimal TotalAmount { get; set; }
    public double PercentageOfTotal { get; set; }
}

public class PaymentModeSummaryDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal GrandTotal { get; set; }
    public int TotalTransactions { get; set; }
    public List<PaymentModeReportDto> PaymentModes { get; set; } = new();
}

// Vehicle Lifecycle Report
public class VehicleLifecycleDto
{
    public int TicketId { get; set; }
    public string TicketNo { get; set; } = string.Empty;
    public string VehicleNo { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public DateTime? PurchaseValidationTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public decimal? PurchaseAmount { get; set; }
    public decimal? AdjustedAmount { get; set; }
    public decimal? FinalFeePaid { get; set; }
    public string? PurchaseRefNo { get; set; }
    public string Status { get; set; } = string.Empty;
    public TimeSpan? ParkingDuration { get; set; }
    public TimeSpan? TimeFromEntryToValidation { get; set; }
    public TimeSpan? TimeFromValidationToExit { get; set; }
}

// Parking Duration Analysis Report
public class ParkingDurationAnalysisDto
{
    public string DurationRange { get; set; } = string.Empty;
    public int VehicleCount { get; set; }
    public double Percentage { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class ParkingDurationReportDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int TotalVehicles { get; set; }
    public double AverageParkingMinutes { get; set; }
    public TimeSpan AverageParkingDuration { get; set; }
    public TimeSpan MinParkingDuration { get; set; }
    public TimeSpan MaxParkingDuration { get; set; }
    public List<ParkingDurationAnalysisDto> DurationDistribution { get; set; } = new();
}

// Peak Hour Usage Report
public class PeakHourUsageDto
{
    public int Hour { get; set; }
    public string HourRange { get; set; } = string.Empty;
    public int Entries { get; set; }
    public int Exits { get; set; }
    public int ActiveVehicles { get; set; }
    public decimal Revenue { get; set; }
}

public class PeakHourReportDto
{
    public DateTime Date { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public List<PeakHourUsageDto> HourlyBreakdown { get; set; } = new();
    public int PeakEntryHour { get; set; }
    public int PeakExitHour { get; set; }
    public int PeakOccupancyHour { get; set; }
    public decimal PeakRevenueHour { get; set; }
}

public class PeakHourSummaryDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public Dictionary<int, double> AverageEntriesByHour { get; set; } = new();
    public Dictionary<int, double> AverageExitsByHour { get; set; } = new();
    public Dictionary<string, PeakHourUsageDto> PeakHours { get; set; } = new();
    public string BusiestHour { get; set; } = string.Empty;
}

// Capacity Utilization Report
public class CapacityUtilizationDto
{
    public int ZoneId { get; set; }
    public string ZoneName { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public double AverageOccupancy { get; set; }
    public double PeakOccupancy { get; set; }
    public int DaysOver80Percent { get; set; }
    public int DaysUnder30Percent { get; set; }
}

public class CapacityUtilizationReportDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<CapacityUtilizationDto> Zones { get; set; } = new();
    public double OverallUtilization { get; set; }
    public string MostUtilizedZone { get; set; } = string.Empty;
    public string LeastUtilizedZone { get; set; } = string.Empty;
}

// Exception Report
public class ExceptionReportDto
{
    public int Id { get; set; }
    public string ExceptionType { get; set; } = string.Empty; // Overstay, UnpaidExit, ManualOverride
    public string TicketNo { get; set; } = string.Empty;
    public string VehicleNo { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public DateTime ExceptionTime { get; set; }
    public string Details { get; set; } = string.Empty;
    public decimal? ExpectedAmount { get; set; }
    public decimal? ActualAmount { get; set; }
    public string? ProcessedBy { get; set; }
    public string? ResolutionStatus { get; set; }
}

public class ExceptionReportSummaryDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int TotalExceptions { get; set; }
    public int OverstayCount { get; set; }
    public int UnpaidExitCount { get; set; }
    public int ManualOverrideCount { get; set; }
    public decimal TotalRevenueLoss { get; set; }
    public List<ExceptionReportDto> Exceptions { get; set; } = new();
}