using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("TemperatureRiseTests")]
    public class TemperatureRiseTest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TransformerTestId { get; set; }

        public int LotId { get; set; }

        [StringLength(50)]
        public string SerialNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TestKey { get; set; } = string.Empty;

        [Required]
        public DateTime TestDate { get; set; }

        [Required]
        [StringLength(50)]
        public string SupplyWinding { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ShortCircuitWinding { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string CoolingType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,4)")]
        public decimal RatedCurrent { get; set; }

        [StringLength(20)]
        public string TapPosition { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,4)")]
        public decimal TopOilRiseLimit { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal WindingRiseLimit { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal HotSpotRiseLimit { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal NoLoadLoss { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal LoadLoss { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal TotalLoss { get; set; }

        [StringLength(50)]
        public string PTRatio { get; set; } = string.Empty;

        [StringLength(50)]
        public string CTRatio { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Frequency { get; set; } = 50;

        [Column(TypeName = "decimal(18,2)")]
        public decimal HotSpotFactor { get; set; } = 1.3m;

        [StringLength(10)]
        public string WiringType { get; set; } = "3P4W";

        public int TestInterval { get; set; } = 30;

        public int CoolerCount { get; set; } = 1;

        public bool HasT4Sensor { get; set; }

        public bool UsePowerAnalyzer { get; set; }

        public bool Use2WattMeter { get; set; }

        public bool HasWaterCooling { get; set; }

        public bool HasNoCooler { get; set; }

        public bool TestPassed { get; set; }

        public bool AcceptanceCheck { get; set; }

        [StringLength(500)]
        public string AcceptanceCriteria { get; set; } = string.Empty;

        [StringLength(100)]
        public string ReferenceStandard { get; set; } = string.Empty;

        [StringLength(20)]
        public string Unit { get; set; } = "Ohms";

        public bool EditPageNumbers { get; set; }

        public int StartPageNumber { get; set; } = 4;

        [StringLength(20)]
        public string TotalPageNumbers { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        [StringLength(100)]
        public string ModifiedBy { get; set; } = string.Empty;

        // Image upload fields
        [StringLength(260)]
        public string? FileName { get; set; }

        public byte[]? UploadedImage { get; set; }

        // Navigation property
        [ForeignKey("TransformerTestId")]
        public virtual TransformerTest TransformerTest { get; set; } = null!;

        public virtual ICollection<TemperatureRiseTestReading> TestReadings { get; set; } = new List<TemperatureRiseTestReading>();
        public virtual ICollection<ResistanceMeasurement> ResistanceMeasurements { get; set; } = new List<ResistanceMeasurement>();
        public virtual ICollection<TemperatureDetermination> TemperatureDeterminations { get; set; } = new List<TemperatureDetermination>();
    }

    [Table("TemperatureRiseTestReadings")]
    public class TemperatureRiseTestReading
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TemperatureRiseTestId { get; set; }

        [Required]
        [StringLength(20)]
        public string ReadingTime { get; set; } = string.Empty;

        [StringLength(50)]
        public string ReadingType { get; set; } = "C"; // C = Continuous, D = Down-rated

        [Column(TypeName = "decimal(18,4)")]
        public decimal PowerKW { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal AverageVoltage { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal AverageCurrent { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Temperature1 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Temperature2 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Temperature3 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? Temperature4 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal AverageTemperature { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal TopOilTemperature { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? TopOilTemperature2 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? TopOilTemperature3 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? AverageTopOilTemperature { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal TopOilRise { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? CoolerInletTemp1 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? CoolerOutletTemp1 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? CoolerInletTemp2 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? CoolerOutletTemp2 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? CoolerInletTemp3 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? CoolerOutletTemp3 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WaterInletTemp1 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WaterOutletTemp1 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WaterInletTemp2 { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WaterOutletTemp2 { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("TemperatureRiseTestId")]
        public virtual TemperatureRiseTest TemperatureRiseTest { get; set; } = null!;
    }
}