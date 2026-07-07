using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.ViewModels
{
    public class SearchBookViewModel
    {
        public string? Keyword { get; set; }
        public int? GenreId { get; set; }
        public decimal? MinPrice { get; set; }

        public List<SelectListItem> GenreOptions { get; set; } = new();

        public List<BookListItemViewModel> Results { get; set; } = new();
    }
}
