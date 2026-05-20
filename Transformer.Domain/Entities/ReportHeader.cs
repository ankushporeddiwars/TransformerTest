using System;

namespace Transformer.Domain.Entities
{
    public class ReportHeader
    {
        public int Id { get; set; }

        // Report Header panel
        public string? CompanyName { get; set; }
        public string? CompanyAddress { get; set; }
        public string? CompanyPhone { get; set; }
        public string? CompanyEmail { get; set; }
        public string? DocumentNo { get; set; }
        public string? RevisionNo { get; set; }
        public string? Division { get; set; }
        public string? ReportTitle { get; set; }
        public string? ReportSubtitle { get; set; }
        public string? SalesOrderNo { get; set; }
        public string? SerialNo { get; set; }
        public string? RefStandard { get; set; }
        public string? ReportDate { get; set; }
        public bool IsJobRating { get; set; }

        // Logo 1
        public string? Logo1Path { get; set; }
        public byte[]? Logo1Data { get; set; }
        public bool ShowCertNo { get; set; }
        public string? CertNo { get; set; }
        public decimal? Logo1MarginLeft { get; set; }
        public decimal? Logo1MarginTop { get; set; }

        // Logo 2
        public string? Logo2Path { get; set; }
        public byte[]? Logo2Data { get; set; }
        public bool ShowTagLine { get; set; }
        public string? TagLine { get; set; }
        public decimal? Logo2MarginLeft { get; set; }
        public decimal? Logo2MarginTop { get; set; }

        // Report Footer panel
        public bool ShowReportFooter { get; set; }
        public bool ShowWitnessedBy { get; set; }
        public string? WitnessedBy { get; set; }
        public bool ShowCol1_1 { get; set; }
        public string? TestedBy { get; set; }
        public bool ShowCol1_2 { get; set; }
        public string? Col1_2 { get; set; }
        public bool ShowCol3 { get; set; }
        public string? ReviewedBy { get; set; }
        public bool ShowCol4 { get; set; }
        public string? HOL { get; set; }
        public string? PageNo { get; set; }
        public bool IsPageFormat123 { get; set; }
        public bool ShowWitnessDesignation { get; set; }

        // Misc
        public bool ShowReportHeader { get; set; }
        public bool ShowLogo { get; set; }
        public bool ShowDate { get; set; }
        public bool ShowPageNumber { get; set; }
        public string? FooterText { get; set; }
        public string? AuthSignatureTitle { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ReportHeader()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
