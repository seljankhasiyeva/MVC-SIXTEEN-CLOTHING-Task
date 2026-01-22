namespace SIXTEEN_CLOTHING.Areas.Admin.ViewModels
{
    public class CreateProductsVM
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public IFormFile Photo { get; set; }
    }
}
