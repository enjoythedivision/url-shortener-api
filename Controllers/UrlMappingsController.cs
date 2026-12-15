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
                ShortUrl = Request.Scheme + "://" + Request.Host + "/" + urlMapping.Code
            };
        }

        [HttpPost]
        public async Task<IActionResult> Shorten(ShortenRequest shortenRequest)
        {
            const int maxAttempts = 3;
            string newCode = "";
            var urlMapping = await _context.UrlMappings
                .FirstOrDefaultAsync(x => x.OriginalUrl == shortenRequest.OriginalUrl);

            if (urlMapping is not null)
            {
                return Ok(CreateResponse(urlMapping));
            }

            if (shortenRequest.CustomCode is not null)
            {
                newCode = shortenRequest.CustomCode;
            } else
            {
                newCode = GenerateCode();
            }

            urlMapping = new UrlMapping
            {
                OriginalUrl = shortenRequest.OriginalUrl,
                Code = newCode,
            };

            _context.UrlMappings.Add(urlMapping);

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    await _context.SaveChangesAsync();
                    break;
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException is SqlException sqlError &&
                        sqlError.Number == 2601 &&
                        attempt < maxAttempts)
                    {
                        if (shortenRequest.CustomCode is not null)
                        {
                            return Conflict(new { message = "Custom code already exists." });
                        }
                        urlMapping.Code = GenerateCode();
                        continue;
                    }

                    throw;
                }
            }

            var response = CreateResponse(urlMapping);

            return CreatedAtAction(
                nameof(RedirectToOriginal),
                new { code = urlMapping.Code },
                response);
        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> RedirectToOriginal(string code)
        {
            var urlMapping = await _context.UrlMappings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Code == code);

            if (urlMapping is null)
            {
                return NotFound();
            }

            return Redirect(urlMapping.OriginalUrl);
        }
    }
}
