using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface ITrtHeaderRepository
    {
        Task<TrtHeader?> GetBySerialNoAndKeyAsync(string serialNo, string llKey);
        Task<IEnumerable<TrtHeader>> GetAllBySerialNoAsync(string serialNo);
        Task<TrtHeader> AddAsync(TrtHeader header);
        Task UpdateAsync(TrtHeader header);
        Task DeleteAsync(int id);
        Task<bool> UpdateImageAsync(string serialNo, string llKey, string fileName, byte[] imageData);
        Task<(string? FileName, byte[]? ImageData)> GetImageAsync(string serialNo, string llKey);
    }
}
