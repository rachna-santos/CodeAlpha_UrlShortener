using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Model
{
    public class UrlMapping
    {
        [Key]
        public int Id { get; set; }
        public string ShortCode { get; set; }
        public string LongUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
