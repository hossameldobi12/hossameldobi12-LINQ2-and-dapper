
namespace ConsoleApp1;

public static class Records
{
    public sealed record StudentUpdate(
        int ExcelRowNumber,
        string StudentNumber,
        decimal? CurrentGpa,
        string? EmergencyContactPhone,
        bool HasInvalidGpa
    );

    public sealed record StudentProfileGpa(
        string StudentNumber,
        decimal? CurrentGpa
    );

    public sealed record StudentProfileUpdate(
        string StudentNumber,
        decimal? CurrentGpa,
        string? EmergencyContactPhone
    );
}
