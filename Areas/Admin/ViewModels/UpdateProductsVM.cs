namespace SIXTEEN_CLOTHING.Areas.Admin.ViewModels
{
    public class UpdateProductsVM
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
