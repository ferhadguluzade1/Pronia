using Microsoft.EntityFrameworkCore;

namespace Pronia.DAL
{
    public class ProniaDb:DbContext
    {
        public int Id { get; set; }
        public string ImgUrl { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Rate { get; set; }
        public ProniaDb(DbContextOptions<ProniaDb> options) : base(options) { }
    }
}
