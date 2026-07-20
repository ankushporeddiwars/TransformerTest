using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Domain.Entities;

namespace Transformer.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public IQueryable<VoltageVariationResult> GetVoltageVariation(string serialNo)
        => FromExpression(() => GetVoltageVariation(serialNo));

        public IQueryable<HeadersForVectorResult> GetHeadersForVector(int bulkMainId)
        => FromExpression(() => GetHeadersForVector(bulkMainId));
        public DbSet<User> Users { get; set; }
        public DbSet<TransformerTest> TransformerTests { get; set; }
        public DbSet<DesignDataEntity> DesignDataEntities { get; set; }
        public DbSet<MasterData> MasterData { get; set; }
        public DbSet<Lot> Lots { get; set; }
        public DbSet<LotTransformer> LotTransformers { get; set; }
        public DbSet<ExportTemplate> ExportTemplates { get; set; }
        
        // Test Entities
        public DbSet<WindingResistanceTest> WindingResistanceTests { get; set; }
        public DbSet<VoltageRatioTest> VoltageRatioTests { get; set; }
        public DbSet<InsulationTest> InsulationTests { get; set; }
        public DbSet<NoLoadLossTest> NoLoadLossTests { get; set; }
        public DbSet<LoadLossTest> LoadLossTests { get; set; }
        public DbSet<InducedOverVoltageTest> InducedOverVoltageTests { get; set; }
        public DbSet<HighVoltageTest> HighVoltageTests { get; set; }
        public DbSet<NLLTestResult> NLLTestResults { get; set; }
        public DbSet<LLTestResult> LLTestResults { get; set; }
        public DbSet<IOVTTestResult> IOVTTestResults { get; set; }
        public DbSet<HVTestResult> HVTestResult { get; set; }
        public DbSet<TemperatureRiseTest> TemperatureRiseTests { get; set; }
        public DbSet<TemperatureRiseTestReading> TemperatureRiseTestReadings { get; set; }
        public DbSet<TrtHeader> TrtHeaders { get; set; }
        public DbSet<ResistanceMeasurement> ResistanceMeasurements { get; set; }
        public DbSet<ResistanceMeasurementReading> ResistanceMeasurementReadings { get; set; }
        public DbSet<TemperatureDetermination> TemperatureDeterminations { get; set; }
        public DbSet<TemperatureDeterminationReading> TemperatureDeterminationReadings { get; set; }

        // Legacy tables (exact names from old VB app — required by RDLS reports)
        public DbSet<TrtDetail> TrtDetails { get; set; }
        public DbSet<TrtDgvHeader> TrtDgvHeaders { get; set; }
        public DbSet<TrtCoolCurve> TrtCoolCurves { get; set; }
        public DbSet<TrtDetailsDet> TrtDetailsDets { get; set; }
        public DbSet<TrtDetailsForReport> TrtDetailsForReports { get; set; }
        public DbSet<TrtImage> TrtImages { get; set; }
        public DbSet<TrtUploadImage> TrtUploadImages { get; set; }
        public DbSet<TrTest> TrTests { get; set; }
        public DbSet<ShrtTrtHeader> ShrtTrtHeaders { get; set; }
        public DbSet<ShrtTrtDetail> ShrtTrtDetails { get; set; }
        public DbSet<TempTrtHeader> TempTrtHeaders { get; set; }
        public DbSet<TempTrtDet> TempTrtDets { get; set; }
        public DbSet<TempTrtDetail> TempTrtDetails { get; set; }
        public DbSet<AllTestDataDto> VWAlltestdata1 { get; set; }

        // System Configuration Entities
        public DbSet<ReportHeader> ReportHeaders { get; set; }
        public DbSet<TrippingSettings> TrippingSettings { get; set; }
        public DbSet<InstrumentSettings> InstrumentSettings { get; set; }
        public DbSet<TblCTPanel> TblCTPanels { get; set; }
        public DbSet<TblScanner> TblScanners { get; set; }
        public DbSet<ConnectionMaster> ConnectionMasters { get; set; }
        public DbSet<VectorMaster> VectorMasters { get; set; }
        public DbSet<TypeMaster> TypeMasters { get; set; }
        public DbSet<PhaseMaster> PhaseMasters { get; set; }
        public DbSet<TblScanner> DScanners { get; set; }
        public DbSet<MetalMaster> MetalMasters { get; set; }
        public DbSet<FaultData> FaultData { get; set; }
        public DbSet<TOrderTAT> TOrderTATs { get; set; }
        public DbSet<OrderSampleDetailTAT> OrderSampleDetails { get; set; }
        public DbSet<OrderTestDetailTAT> OrderTestDetails { get; set; }
        public DbSet<AllTestUploadImageTAT> AllTestUploadImages { get; set; }
        public DbSet<TblChanel> TblChanels { get; set; }
        public DbSet<FreezeData> FreezeData { get; set; }
        public DbSet<GenerateULRno> GenerateULRnos { get; set; }
        public DbSet<GenerateULRnoAuto> GenerateULRnoAutos { get; set; }
        public DbSet<GenerateReportNoAuto> GenerateReportNoAutos { get; set; }

        [DbFunction("voltagevariation_count", "dbo")]
        public static int GetVoltageVariationCount(string serialNo)
        {
            throw new NotSupportedException();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VoltageVariationResult>().HasNoKey().ToView(null);
            modelBuilder.Entity<HeadersForVectorResult>().HasNoKey().ToView(null);
            modelBuilder.Entity<RatedVoltageResult>().HasNoKey().ToView(null);
            modelBuilder.Entity<BulkMainDetailDto>().HasNoKey().ToView(null);
            modelBuilder.Entity<VectorConnectionDto>().HasNoKey().ToView(null);
            modelBuilder.Entity<AllTestDataDto>().HasNoKey().ToView("VWAlltestdata1");

            modelBuilder.HasDbFunction(typeof(AppDbContext).GetMethod(nameof(GetVoltageVariation), new[] { typeof(string) }));
            modelBuilder.HasDbFunction(typeof(AppDbContext).GetMethod(nameof(GetHeadersForVector), new[] { typeof(int) }));
            modelBuilder.HasDbFunction(typeof(AppDbContext).GetMethod(nameof(GetVoltageVariationCount), new[] { typeof(string) }));

            // Configure relationships
            modelBuilder.Entity<WindingResistanceTest>()
                .HasOne(w => w.TransformerTest)
                .WithMany()
                .HasForeignKey(w => w.TransformerTestId);

            modelBuilder.Entity<WindingResistanceTest>()
                .Property(w => w.Tap)
                .HasColumnType("nvarchar(max)");

            modelBuilder.Entity<VoltageRatioTest>()
                .HasOne(v => v.TransformerTest)
                .WithMany()
                .HasForeignKey(v => v.TransformerTestId);

            modelBuilder.Entity<InsulationTest>()
                .HasOne(i => i.TransformerTest)
                .WithMany()
                .HasForeignKey(i => i.TransformerTestId);

            modelBuilder.Entity<NoLoadLossTest>()
                .HasOne(n => n.TransformerTest)
                .WithMany()
                .HasForeignKey(n => n.TransformerTestId);

            modelBuilder.Entity<LoadLossTest>()
                .HasOne(l => l.TransformerTest)
                .WithMany()
                .HasForeignKey(l => l.TransformerTestId);

            modelBuilder.Entity<InducedOverVoltageTest>()
                .HasOne(i => i.TransformerTest)
                .WithMany()
                .HasForeignKey(i => i.TransformerTestId);

            modelBuilder.Entity<HighVoltageTest>()
                .HasOne(h => h.TransformerTest)
                .WithMany()
                .HasForeignKey(h => h.TransformerTestId);

            modelBuilder.Entity<HVTestResult>()
               .HasOne(h => h.TransformerTest)
               .WithMany()
               .HasForeignKey(h => h.TransformerTestID);

            modelBuilder.Entity<TemperatureRiseTest>()
                .HasOne(t => t.TransformerTest)
                .WithMany()
                .HasForeignKey(t => t.TransformerTestId);

            modelBuilder.Entity<TemperatureRiseTestReading>()
                .HasOne(r => r.TemperatureRiseTest)
                .WithMany(t => t.TestReadings)
                .HasForeignKey(r => r.TemperatureRiseTestId);

            modelBuilder.Entity<ResistanceMeasurement>()
                .HasOne(r => r.TemperatureRiseTest)
                .WithMany(t => t.ResistanceMeasurements)
                .HasForeignKey(r => r.TemperatureRiseTestId);

            modelBuilder.Entity<ResistanceMeasurementReading>()
                .HasOne(r => r.ResistanceMeasurement)
                .WithMany(m => m.Readings)
                .HasForeignKey(r => r.ResistanceMeasurementId);

            modelBuilder.Entity<TemperatureDetermination>()
                .HasOne(d => d.TemperatureRiseTest)
                .WithMany(t => t.TemperatureDeterminations)
                .HasForeignKey(d => d.TemperatureRiseTestId);

            modelBuilder.Entity<TemperatureDeterminationReading>()
                .HasOne(r => r.TemperatureDetermination)
                .WithMany(d => d.Readings)
                .HasForeignKey(r => r.TemperatureDeterminationId);

            modelBuilder.Entity<LotTransformer>()
                .HasOne(lt => lt.Lot)
                .WithMany(l => l.LotTransformers)
                .HasForeignKey(lt => lt.LotId);

            modelBuilder.Entity<LotTransformer>()
                .HasOne(lt => lt.TransformerTest)
                .WithMany()
                .HasForeignKey(lt => lt.TransformerTestId);

            modelBuilder.Entity<TblScanner>()
                .HasOne(s => s.Instrument)
                .WithMany(i => i.Scanners)
                .HasForeignKey(s => s.InstrumentID)
                .IsRequired(false);
        }
    }
}
