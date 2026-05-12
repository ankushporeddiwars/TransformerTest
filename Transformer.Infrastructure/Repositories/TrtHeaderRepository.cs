using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TrtHeaderRepository : ITrtHeaderRepository
    {
        private readonly AppDbContext _context;

        public TrtHeaderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TrtHeader?> GetBySerialNoAndKeyAsync(string serialNo, string llKey)
        {
            return await _context.TrtHeaders
                .FirstOrDefaultAsync(h => h.TrSrNo == serialNo && h.LlKey == llKey);
        }

        public async Task<IEnumerable<TrtHeader>> GetAllBySerialNoAsync(string serialNo)
        {
            return await _context.TrtHeaders
                .Where(h => h.TrSrNo == serialNo)
                .ToListAsync();
        }

        public async Task<TrtHeader> AddAsync(TrtHeader header)
        {
            _context.TrtHeaders.Add(header);
            await _context.SaveChangesAsync();
            return header;
        }

        public async Task UpdateAsync(TrtHeader header)
        {
            _context.Entry(header).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var header = await _context.TrtHeaders.FindAsync(id);
            if (header != null)
            {
                _context.TrtHeaders.Remove(header);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> UpdateImageAsync(string serialNo, string llKey, string fileName, byte[] imageData)
        {
            var header = await GetBySerialNoAndKeyAsync(serialNo, llKey);
            if (header == null) return false;

            header.FileName = fileName;
            header.UploadedImage = imageData;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(string? FileName, byte[]? ImageData)> GetImageAsync(string serialNo, string llKey)
        {
            var result = await _context.TrtHeaders
                .AsNoTracking()
                .Where(h => h.TrSrNo == serialNo && h.LlKey == llKey)
                .Select(h => new { h.FileName, h.UploadedImage })
                .FirstOrDefaultAsync();
            return (result?.FileName, result?.UploadedImage);
        }
    }
}
