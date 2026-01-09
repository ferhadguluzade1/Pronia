using Pronia.Models.Base;

namespace Pronia.Models
{
    public class Product : BaseEntity
    {
        public string ImgUrl { get; set; }
        public string PlantName { get; set; }
        public decimal Price { get; set; }
        public decimal Rate { get; set; }
    }
}
