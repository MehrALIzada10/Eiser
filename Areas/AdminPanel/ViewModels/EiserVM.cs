namespace eiser.Areas.AdminPanel.ViewModels
{
    public class EiserVM
    {
        public string Name { get; set; }
        public string Price { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
