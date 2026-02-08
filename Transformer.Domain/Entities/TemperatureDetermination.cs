using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("TemperatureDeterminations")]
    public class TemperatureDetermination
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TemperatureRiseTestId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Temperature1Header { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Temperature2Header { get; set; }

        [StringLength(200)]
        public string HeaderChange { get; set; } = string.Empty;

        public bool EditPageNumbers { get; set; }

        public int StartPageNumber { get; set; }

        [StringLength(20)]
        public string TotalPageNumbers { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        [ForeignKey("TemperatureRiseTestId")]
        public virtual TemperatureRiseTest TemperatureRiseTest { get; set; } = null!;

        public virtual ICollection<TemperatureDeterminationReading> Readings { get; set; } = new List<TemperatureDeterminationReading>();
    }

    [Table("TemperatureDeterminationReadings")]
    public class TemperatureDeterminationReading
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TemperatureDeterminationId { get; set; }

        [StringLength(50)]
        public string Winding { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,6)")]
        public decimal ColdResistance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ColdTemperature { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal HotResistance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmbientTemperature { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MeanTemperatureRise { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CorrectedTemperatureRise { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? LimitValue { get; set; }

        [StringLength(50)]
        public string Result { get; set; } = string.Empty;

        [StringLength(200)]
        public string Remarks { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("TemperatureDeterminationId")]
        public virtual TemperatureDetermination TemperatureDetermination { get; set; } = null!;
    }
}
