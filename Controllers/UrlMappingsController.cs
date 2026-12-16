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

        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {

        }
    }
}