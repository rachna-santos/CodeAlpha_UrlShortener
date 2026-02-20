using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Model;

namespace UrlShortener.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlController : ControllerBase
    {
        private readonly MyDbContext _context;
        public UrlController(MyDbContext context)
        {
            _context = context;
        }

        [HttpPost("shorten")]
        public async Task<IActionResult> Shorten([FromBody] UrlRequest request)
        {
            // Generate unique short code
            string shortCode;
            do
            {
                shortCode = GenerateShortCode();
            } while (_context.urlMappings.Any(u => u.ShortCode == shortCode));

            // Save to database
            var urlMapping = new UrlMapping
            {
                LongUrl = request.LongUrl,
                ShortCode = shortCode
            };

            _context.urlMappings.Add(urlMapping);
            await _context.SaveChangesAsync();

            var shortUrl = $"{Request.Scheme}://{Request.Host}/{shortCode}";
            return Ok(new { shortUrl });
        }

        [HttpGet("{shortCode}")]
        public async Task<IActionResult> RedirectToLongUrl(string shortCode)
        {
            var mapping = await _context.urlMappings
                .FirstOrDefaultAsync(u => u.ShortCode == shortCode);

            if (mapping == null)
                return NotFound("URL not found");

            return Redirect(mapping.LongUrl);
        }

        private string GenerateShortCode(int length = 6)
        {
            var chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }

    public class UrlRequest
    {
        public string LongUrl { get; set; }
    }
}
