using UrlShortenerApi.DTOs;
using UrlShortenerApi.Models;

namespace UrlShortenerApi.Services
{
    public class UrlShortenerService : IUrlShortenerService
    {
        public Task<UrlMapping?> GetByCodeAsync(string code)
        {
            throw new NotImplementedException();
        }

        public Task<(UrlMapping? mapping, bool isCreated)> ShortenAsync(ShortenRequest request)
        {
            throw new NotImplementedException();
        }
    }
}