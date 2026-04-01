using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace WebApiLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }
        public required string? Title { get; set; } = null;
        public required string? Author { get; set; }
        public DateTime Year { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
    }
}
