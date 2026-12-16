namespace Library.Core.DTOs;

/// <summary>Catalog book details with its total number of loans.</summary>
/// <param name="Id">Book identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="ISBN">Book ISBN.</param>
/// <param name="Category">Catalog category.</param>
/// <param name="PublishedYear">Publication year.</param>
/// <param name="AuthorId">Author identifier.</param>
/// <param name="AuthorName">Author name.</param>
/// <param name="LoanCount">Number of recorded loans.</param>
public sealed record PopularBookDto(
    int Id,
    string Title,
    string ISBN,
    string Category,
    int PublishedYear,
    int AuthorId,
    string AuthorName,
    int LoanCount);
