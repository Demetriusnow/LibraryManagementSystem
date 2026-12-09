using Library.Core.Entities;
using Library.Core.Interfaces;
using Library.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.DAL.Repositories;

public class EfReaderRepository : IReaderRepository
{
    private readonly LibraryDbContext _dbContext;

    public EfReaderRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<Reader>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Readers
            .AsNoTracking()
            .OrderBy(reader => reader.Id)
            .ToArrayAsync(cancellationToken);
    }

    public Task<Reader?> GetByIdAsync(
        int readerId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Readers
            .AsNoTracking()
            .FirstOrDefaultAsync(reader => reader.Id == readerId, cancellationToken);
    }

    public async Task AddAsync(
        Reader reader,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Readers.AddAsync(reader, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Reader reader,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.Readers
            .FirstOrDefaultAsync(item => item.Id == reader.Id, cancellationToken);

        if (existing is null)
        {
            throw new InvalidOperationException(
                $"Reader with ID {reader.Id} was not found.");
        }

        existing.FullName = reader.FullName;
        existing.Email = reader.Email;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        int readerId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.Readers
            .FirstOrDefaultAsync(reader => reader.Id == readerId, cancellationToken);

        if (existing is null)
        {
            throw new InvalidOperationException(
                $"Reader with ID {readerId} was not found.");
        }

        _dbContext.Readers.Remove(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
