namespace Clinic.Application.Abstractions;

/// <summary>
/// Runs work inside ONE database transaction while holding an exclusive named lock.
/// Everything that books, cancels or changes an appointment of the same doctor on the same day
/// uses the same lock key, so two requests can never change that doctor-day at the same time.
/// Commits when the work returns (even a business failure, so partial cleanup is kept);
/// rolls back if the work throws.
/// Implemented in Infrastructure (SQL Server application lock).
/// </summary>
public interface ITransactionRunner
{
    Task<T> RunAsync<T>(string lockKey, Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken = default);
}