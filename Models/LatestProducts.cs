using SIXTEEN_CLOTHING.Models.Base;
namespace SIXTEEN_CLOTHING.Models
{
    public class LatestProducts:BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Image {  get; set; }

    }
}
