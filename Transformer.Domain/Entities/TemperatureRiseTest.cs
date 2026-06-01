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

        [StringLength(50)]
        public string? SelectedPhase { get; set; }

        [StringLength(50)]
        public string? SelectedWinding { get; set; }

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

        // For "D" (shutdown/downrated) rows: raw text stored in AVGA_3 cell (e.g. "D/HV/R Shut Down HV R 25.30A")
        // Used to restore the merge-cell winding label on load. Null for normal "B"/"C" rows.
        [StringLength(200)]
        public string? WindingLabel { get; set; }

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

        // OTI / WTI gauge readings (VB: wo1..wo7 in trt_detail)
        [Column(TypeName = "decimal(18,4)")]
        public decimal? OtiReading1 { get; set; }      // wo1 → OT1_15

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WtiReading1 { get; set; }      // wo2 → WTI1_16

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WtiReading2 { get; set; }      // wo3 → WTI2_17

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WtiReading3 { get; set; }      // wo4 → WTI3_18

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WtiReading4 { get; set; }      // wo5 → WTI4_19

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WtiReading5 { get; set; }      // wo6 → WTI5_20

        [Column(TypeName = "decimal(18,4)")]
        public decimal? WtiReading6 { get; set; }      // wo7 → WTI6_21 (position 26)

        // Vrms + CT1/2/3 + W1/2/3 wattmeter readings
        [Column(TypeName = "decimal(18,4)")]
        public decimal? Vrms { get; set; }             // Vrms_21 (position 27)

        [Column(TypeName = "decimal(18,4)")]
        public decimal? Ct1 { get; set; }              // ct1_22

        [Column(TypeName = "decimal(18,4)")]
        public decimal? Ct2 { get; set; }              // ct2_23

        [Column(TypeName = "decimal(18,4)")]
        public decimal? Ct3 { get; set; }              // ct3_24

        [Column(TypeName = "decimal(18,4)")]
        public decimal? W1 { get; set; }               // w1_25

        [Column(TypeName = "decimal(18,4)")]
        public decimal? W2 { get; set; }               // w2_26

        [Column(TypeName = "decimal(18,4)")]
        public decimal? W3 { get; set; }               // w3_27

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("TemperatureRiseTestId")]
        public virtual TemperatureRiseTest TemperatureRiseTest { get; set; } = null!;
    }
}