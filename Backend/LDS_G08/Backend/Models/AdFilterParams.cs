using System;

public class AdFilterParams
{
    public int? CategoryId { get; set; }
    public int? SellerId { get; set; }
    public string? Location { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? InStock { get; set; }
    public bool? IsTrade { get; set; }
    public string? SearchTerm { get; set; }
    public string? State { get; set; }
    public float? MinRating { get; set; }

    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = true;

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}