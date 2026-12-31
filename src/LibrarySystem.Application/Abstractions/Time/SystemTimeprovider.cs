using LibrarySystem.Application.Abstractions.Time;

namespace LibrarySystem.Infrastructure.Time;

public sealed class SystemTimeProvider : ITimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}