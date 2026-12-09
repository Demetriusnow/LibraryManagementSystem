using Library.Core.Entities;

namespace Library.Core.Interfaces;

public interface IReaderService
{
    Task<IReadOnlyCollection<Reader>> GetReadersAsync();

    Task<Reader?> GetReaderByIdAsync(int readerId);

    Task<Reader> AddReaderAsync(string fullName, string email);

    Task<Reader?> UpdateReaderAsync(int readerId, string fullName, string email);

    Task<bool> DeleteReaderAsync(int readerId);
}
