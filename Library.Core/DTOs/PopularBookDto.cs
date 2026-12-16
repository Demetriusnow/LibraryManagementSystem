namespace Library.Core.DTOs;

public sealed record PopularBookDto(
    int Id,
    string Title,
    string ISBN,
    string Category,
    int PublishedYear,
    int AuthorId,
    string AuthorName,
    int LoanCount);
