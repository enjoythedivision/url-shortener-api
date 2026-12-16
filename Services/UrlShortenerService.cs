using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UrlShortenerApi.Data;
using UrlShortenerApi.DTOs;
using UrlShortenerApi.Models;

namespace UrlShortenerApi.Services
{
    public class UrlShortenerService : IUrlShortenerService
    {
        private readonly AppDbContext _context;
        public UrlShortenerService(AppDbContext context)
        {
            _context = context;
        }

        private static string GenerateCode()
        {
            const string characters =
                "abcdefghijklmnopqrstuvwxyz1234567890";

            string code = "";

            for (int i = 0; i < 6; i++)
            {
                int index = Random.Shared.Next(characters.Length);
                code += characters[index];
            }

            return code;
        }


        public async Task<UrlMapping?> GetByCodeAsync(string code)
        {
            var urlMapping = await _context.UrlMappings.AsNoTracking().FirstOrDefaultAsync(x => x.Code == code);
            return urlMapping;
        }

        public async Task<(UrlMapping? mapping, bool isCreated)> ShortenAsync(ShortenRequest request)
        {
            const int maxAttempts = 3;
            var urlMapping = await _context.UrlMappings.FirstOrDefaultAsync(x => x.OriginalUrl == request.OriginalUrl &&
                            (request.CustomCode == null || x.Code == request.CustomCode) && x.ExpiresAt == request.ExpiresAt);

            if (urlMapping is not null)
            {
                return (urlMapping, false);
            }

            urlMapping = new UrlMapping
            {
                OriginalUrl = request.OriginalUrl,
                Code = request.CustomCode ?? GenerateCode(),
                ExpiresAt = request.ExpiresAt,
            };

            _context.UrlMappings.Add(urlMapping);

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    await _context.SaveChangesAsync();
                    return (urlMapping, true);
                }
                catch (DbUpdateException ex) when (
                    ex.InnerException is SqlException { Number: 2601 })
                {
                    if (request.CustomCode is not null)
                    {
                        return (null, false);
                    }

                    urlMapping.Code = GenerateCode();
                }
            }

            throw new InvalidOperationException($"Couldn't generate a new code after {maxAttempts} attempts.");
        }
    }
}