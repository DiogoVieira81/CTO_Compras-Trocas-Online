namespace Backend.Models.DTOs
{
    public class SearchAdDTO
    {
        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? State { get; set; }
        public string? Location { get; set; }
        public bool? IsTrade { get; set; }

        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}