namespace LibrarySystem.Application.Abstractions.Time;

public interface ITimeProvider
{
    DateTime UtcNow { get; }
}