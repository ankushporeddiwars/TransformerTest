using System;
using System.Collections.Generic;

namespace Transformer.Domain.Entities
{
    public class InstrumentSettings
    {
        public int Id { get; set; }
        public string InstrumentName { get; set; }
        public string InstrumentType { get; set; }
        public string ConnectionString { get; set; }
        public string ComPort { get; set; }
        public int BaudRate { get; set; }
        public int DataBits { get; set; }
        public string Parity { get; set; }
        public string StopBits { get; set; }
        public int Timeout { get; set; }
        public bool IsEnabled { get; set; }
        public string CalibrationDate { get; set; }
        public string CalibrationDueDate { get; set; }
        public string? MeterSerialNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Navigation
        public ICollection<TblScanner> Scanners { get; set; } = new List<TblScanner>();

        public InstrumentSettings()
        {
            CreatedDate = DateTime.Now;
        }
    }
}