using Pronia.Models.Base;

namespace Pronia.Models
{
    public class Image : BaseEntity
    {
        public string Url { get; set; }
        public bool IsPrimary { get; set; } = false;
        public int ProductId { get; set; }
        public Product product { get; set; }
    }
}
