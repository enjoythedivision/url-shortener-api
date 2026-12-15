using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortenerApi.Data;
using UrlShortenerApi.DTOs;
using UrlShortenerApi.Models;
using Microsoft.Data.SqlClient;

namespace UrlShortenerApi.Controllers
{
    [Route("shorten")]
    [ApiController]
    public class UrlMappingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UrlMappingsController(AppDbContext context)
        {
            _context = context;
        }

        private static string GenerateCode()
        {
            const string characters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

            string code = "";

            for (int i = 0; i < 6; i++)
            {
                int index = Random.Shared.Next(characters.Length);
                code += characters[index];
            }

            return code;
        }

        private ShortenResponse CreateResponse(UrlMapping urlMapping)
        {
            return new ShortenResponse
            {
                OriginalUrl = urlMapping.OriginalUrl,
                ShortUrl = $"{Request.Scheme}://{Request.Host}/{urlMapping.Code}"
            };
        }

        [HttpPost]
        public async Task<IActionResult> Shorten(ShortenRequest shortenRequest)
        {
            const int maxAttempts = 3;
            var urlMapping = await _context.UrlMappings
                .FirstOrDefaultAsync(x => x.OriginalUrl == shortenRequest.OriginalUrl &&
                    (shortenRequest.CustomCode == null || x.Code == shortenRequest.CustomCode));

            if (urlMapping is not null)
            {
                return Ok(CreateResponse(urlMapping));
            }

            urlMapping = new UrlMapping
            {
                OriginalUrl = shortenRequest.OriginalUrl,
                Code = shortenRequest.CustomCode ?? GenerateCode(),
            };

            _context.UrlMappings.Add(urlMapping);

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    await _context.SaveChangesAsync();
                    break;
                }
                catch (DbUpdateException ex) when (
                    ex.InnerException is SqlException { Number: 2601 } && attempt < maxAttempts)
                {
                    if (shortenRequest.CustomCode is not null)
                    {
                        return Conflict(new { message = "Custom code already exists." });
                    }

                    urlMapping.Code = GenerateCode();
                }
            }

            return CreatedAtAction(
                nameof(RedirectToOriginal),
                new { code = urlMapping.Code },
                CreateResponse(urlMapping));
        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> RedirectToOriginal(string code)
        {
            var urlMapping = await _context.UrlMappings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Code == code);

            return urlMapping is null ? NotFound() : Redirect(urlMapping.OriginalUrl);
        }
    }
}