using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface IDTScannerRepository
    {
        Task<TblScanner> GetByIdAsync(int id);

        Task<IEnumerable<TblScanner>> GetAllAsync();
        Task<TblScanner> AddAsync(TblScanner dTScanner);

        Task UpdateAsync(TblScanner dTScanner);

        Task DeleteAsync(int id);
    }
}
