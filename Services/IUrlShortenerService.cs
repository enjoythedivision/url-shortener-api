using UrlShortenerApi.DTOs;
using UrlShortenerApi.Models;

namespace UrlShortenerApi.Services
{
    public interface IUrlShortenerService
    {
        Task<(UrlMapping? mapping, bool isCreated)> ShortenAsync(ShortenRequest request);

        Task<UrlMapping?> GetByCodeAsync(string code);
    }
}