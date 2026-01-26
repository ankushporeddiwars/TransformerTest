using System;

namespace Transformer.Domain.Entities
{
    public class ReportHeader
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyEmail { get; set; }
        public string ReportTitle { get; set; }
        public string ReportSubtitle { get; set; }
        public bool ShowLogo { get; set; }
        public string LogoPath { get; set; }
        public bool ShowDate { get; set; }
        public bool ShowPageNumber { get; set; }
        public string FooterText { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ReportHeader()
        {
            CreatedDate = DateTime.Now;
        }
    }
}