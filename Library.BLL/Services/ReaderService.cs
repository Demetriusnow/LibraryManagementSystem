using Library.Core.Entities;
using System.Net.Mail;
using Library.Core.Interfaces;

namespace Library.BLL.Services;

public class ReaderService : IReaderService
{
    private readonly IReaderRepository _readerRepository;

    public ReaderService(IReaderRepository readerRepository)
    {
        _readerRepository = readerRepository;
    }

    public Task<IReadOnlyCollection<Reader>> GetReadersAsync()
    {
        return _readerRepository.GetAllAsync();
    }

    public Task<Reader?> GetReaderByIdAsync(int readerId)
    {
        return _readerRepository.GetByIdAsync(readerId);
    }

    public async Task<Reader> AddReaderAsync(string fullName, string email)
    {
        ValidateReaderDetails(fullName, email);

        var reader = new Reader
        {
            FullName = fullName.Trim(),
            Email = email.Trim()
        };

        await _readerRepository.AddAsync(reader);
        return reader;
    }

    public async Task<Reader> UpdateReaderAsync(int readerId, string fullName, string email)
    {
        ValidateReaderDetails(fullName, email);

        var reader = await _readerRepository.GetByIdAsync(readerId);
        if (reader is null)
        {
            throw new InvalidOperationException($"Reader with ID {readerId} was not found.");
        }

        reader.FullName = fullName.Trim();
        reader.Email = email.Trim();
        await _readerRepository.UpdateAsync(reader);

        return reader;
    }

    public Task DeleteReaderAsync(int readerId)
    {
        return _readerRepository.DeleteAsync(readerId);
    }

    private static void ValidateReaderDetails(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Reader full name is required.", nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Reader email is required.", nameof(email));
        }

        if (!MailAddress.TryCreate(email.Trim(), out _))
        {
            throw new ArgumentException("Reader email must be a valid email address.", nameof(email));
        }
    }
}
