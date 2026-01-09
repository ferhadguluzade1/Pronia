using Pronia.Models.Base;

namespace Pronia.Models
{
    public class Review : BaseEntity
    {
        public string ClientName { get; set; }
        public string Comment { get; set; }
    }
}
