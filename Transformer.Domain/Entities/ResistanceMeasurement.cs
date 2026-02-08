using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("ResistanceMeasurements")]
    public class ResistanceMeasurement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TemperatureRiseTestId { get; set; }

        [StringLength(50)]
        public string MeasurementType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,6)")]
        public decimal R0Value { get; set; }

        [StringLength(50)]
        public string ResistanceInterval { get; set; } = string.Empty;

        [StringLength(20)]
        public string Phase { get; set; } = string.Empty;

        [StringLength(50)]
        public string Winding { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,6)")]
        public decimal ResistanceValue { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? CoolResistance1 { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? CoolResistance2 { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? CoolResistance3 { get; set; }

        [StringLength(20)]
        public string TapNumber { get; set; } = string.Empty;

        [StringLength(20)]
        public string Unit { get; set; } = "Ohms";

        public bool CoolResEnabled { get; set; }

        [StringLength(50)]
        public string Channel1 { get; set; } = string.Empty;

        [StringLength(50)]
        public string Channel2 { get; set; } = string.Empty;

        public bool LV1Selected { get; set; } = true;

        public bool LV2Selected { get; set; }

        public bool ChannelEnabled { get; set; }

        [StringLength(20)]
        public string StartTime { get; set; } = string.Empty;

        public bool EditPageNumbers { get; set; }

        public int StartPageNumber { get; set; }

        [StringLength(20)]
        public string TotalPageNumbers { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        [ForeignKey("TemperatureRiseTestId")]
        public virtual TemperatureRiseTest TemperatureRiseTest { get; set; } = null!;

        public virtual ICollection<ResistanceMeasurementReading> Readings { get; set; } = new List<ResistanceMeasurementReading>();
    }

    [Table("ResistanceMeasurementReadings")]
    public class ResistanceMeasurementReading
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ResistanceMeasurementId { get; set; }

        [Required]
        [StringLength(20)]
        public string ReadingTime { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,6)")]
        public decimal ResistanceValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Temperature { get; set; }

        [StringLength(50)]
        public string Remarks { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("ResistanceMeasurementId")]
        public virtual ResistanceMeasurement ResistanceMeasurement { get; set; } = null!;
    }
}
