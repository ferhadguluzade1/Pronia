using Pronia.Models.Base;

namespace Pronia.Models
{
    public class Slider : BaseEntity
    {
        public string ImgUrl { get; set; }
        public decimal DiscountPrice { get; set; }
        public string NewPlantName { get; set; }
        public string Description { get; set; }

    }
}
