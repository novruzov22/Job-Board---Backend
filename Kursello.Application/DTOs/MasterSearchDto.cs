namespace Kursello.Application.DTOs
{
    public class MasterSearchDto
    {
        public string? Specialization { get; set; }
        public string? Name { get; set; }
        public decimal? MinRating { get; set; }
        public int? MinExperience { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}