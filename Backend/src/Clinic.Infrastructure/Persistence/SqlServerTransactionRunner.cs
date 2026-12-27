using Clinic.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Infrastructure.Persistence;

/// <summary>
/// Transaction + SQL Server application lock (sp_getapplock). The lock is owned by the transaction and is
/// released automatically on commit or rollback. Requests for the same key wait for each other (up to 10 s).
/// The unique index on Appointments stays as a second line of defense.
/// </summary>
public sealed class SqlServerTransactionRunner(AppDbContext db) : ITransactionRunner
{
    public async Task<T> RunAsync<T>(string lockKey, Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // sp_getapplock returns >= 0 on success, < 0 on timeout/error.
        var codes = await db.Database.SqlQuery<int>($@"
            DECLARE @r int;
            EXEC @r = sp_getapplock @Resource = {lockKey}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
            SELECT @r AS [Value];").ToListAsync(cancellationToken);

        if (codes.Single() < 0)
            throw new InvalidOperationException("The clinic is busy right now. Please try again in a moment.");

        var result = await work(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}