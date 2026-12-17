namespace Library.Core.DTOs;

/// <summary>Aggregated number of books in a catalog category.</summary>
/// <param name="Category">Catalog category name.</param>
/// <param name="Count">Number of books in the category.</param>
public sealed record BookCategoryStatDto(string Category, int Count);
