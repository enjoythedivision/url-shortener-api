using Microsoft.AspNetCore.Mvc;
using UrlShortenerApi.DTOs;
using UrlShortenerApi.Models;
using UrlShortenerApi.Services;

namespace UrlShortenerApi.Controllers
{
    [Route("shorten")]
    [ApiController]
    public class UrlMappingsController : ControllerBase
    {
        private readonly IUrlShortenerService _service;

        public UrlMappingsController(IUrlShortenerService service)
        {
            _service = service;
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
            if (shortenRequest.ExpiresAt is not null && shortenRequest.ExpiresAt <= DateTime.UtcNow)
            {
                    return BadRequest("Invalid expiration date.");
            }
            
            var (mapping, isCreated) = await _service.ShortenAsync(shortenRequest);
            if (mapping is null) return Conflict();
            var response = CreateResponse(mapping);
            return isCreated
                ? CreatedAtAction(nameof(GetByCode), new { code = mapping.Code }, response)
                : Ok(response);
        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var urlMapping = await _service.GetByCodeAsync(code);
            if (urlMapping is null) return NotFound();
            return Redirect(urlMapping.OriginalUrl);
        }
    }
}
