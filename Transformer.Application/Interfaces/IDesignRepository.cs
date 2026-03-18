using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface IDesignRepository
    {
        Task<DesignDataEntity> GetByIdAsync(int id);
        Task<IEnumerable<DesignDataEntity>> GetAllAsync();
        Task<DesignDataEntity> AddAsync(DesignDataEntity designData);
        Task UpdateAsync(DesignDataEntity designData);
        Task DeleteAsync(int id);
        Task<string> GetTemplateNameBySerialNoAsync(string serialNo);
    }
}
