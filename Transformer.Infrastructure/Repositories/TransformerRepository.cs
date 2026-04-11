using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TransformerRepository : ITransformerRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public TransformerRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TransformerTest> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug($"TransformerRepository: GetByIdAsync ID={id}");
                return await _context.TransformerTests.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetByIdAsync failed for ID {id}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<TransformerTest>> GetAllAsync()
        {
            try
            {
                _logger.LogDebug("TransformerRepository: GetAllAsync");
                return await _context.TransformerTests.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerRepository: GetAllAsync failed", ex);
                throw;
            }
        }

        public async Task<TransformerTest> AddAsync(TransformerTest transformer)
        {
            try
            {
                _logger.LogInfo($"TransformerRepository: Adding transformer Make={transformer.Make}");
                await _context.TransformerTests.AddAsync(transformer);
                await _context.SaveChangesAsync();
                return transformer;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: AddAsync failed for Make={transformer.Make}", ex);
                throw;
            }
        }

        public async Task UpdateAsync(TransformerTest transformer)
        {
            try
            {
                _logger.LogInfo($"TransformerRepository: Updating transformer ID={transformer.Id}");
                var tracked = await _context.TransformerTests.FindAsync(transformer.Id);
                if (tracked == null) return;
                transformer.ModifiedDate = DateTime.Now;
                _context.Entry(tracked).CurrentValues.SetValues(transformer);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: UpdateAsync failed for ID={transformer.Id}", ex);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                _logger.LogInfo($"TransformerRepository: DeleteAsync ID={id}");
                var transformer = await GetByIdAsync(id);
                if (transformer != null)
                {
                    _context.TransformerTests.Remove(transformer);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: DeleteAsync failed for ID={id}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<VoltageVariationResult>> GetVoltageRatioBySerialNoAsync(int serialNo)
        {
            try
            {
                _logger.LogDebug($"TransformerRepository: GetVoltageRatioBySerialNoAsync SerialNo={serialNo}");
                return await _context.Set<VoltageVariationResult>()
                    .FromSqlInterpolated($"SELECT * FROM dbo.voltagevariation({serialNo}) WHERE tapno <> 0")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetVoltageRatioBySerialNoAsync failed for SerialNo={serialNo}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<HeadersForVectorResult>> GetHeadersForVectorAsync(int bulkMainId)
        {
            try
            {
                _logger.LogDebug($"TransformerRepository: GetHeadersForVectorAsync BulkMainId={bulkMainId}");
                return await _context.Set<HeadersForVectorResult>()
                    .FromSqlInterpolated($"SELECT * FROM FunHeadersForVector_TAT({bulkMainId})")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetHeadersForVectorAsync failed for BulkMainId={bulkMainId}", ex);
                throw;
            }
        }
    }
}
