namespace CleanArchitecture.Application.Common.Interfaces;

/// <summary>
/// Interface for date/time operations (for testability).
/// </summary>
public interface IDateTimeService
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}
