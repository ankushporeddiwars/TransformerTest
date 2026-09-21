using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("torder_TAT")]
    public class TOrderTAT
    {
        [Key]
        public int Id { get; set; }
        public int?     MainID          { get; set; }
        public string?  Srno            { get; set; }
        public string?  Lot             { get; set; }
        public string?  WoId            { get; set; }       // wo_id = ReportNo
        public string?  SampleCode      { get; set; }
        public string?  SampleRemark    { get; set; }
        public string?  SampleRemark2   { get; set; }
        public DateTime? FromTestDate   { get; set; }
        public DateTime? ToTestDate     { get; set; }
        public DateTime? WoIdate        { get; set; }       // wo_idate = IssueDate
        public DateTime? WoIssueDate    { get; set; }
        public string?  ApprovedBy      { get; set; }
        public string?  ApprovedByDesg  { get; set; }
        public string?  TestedBy        { get; set; }
        public string?  TestedByDesg    { get; set; }
        public string?  WitnessBy       { get; set; }
        public string?  WitnessByDesg   { get; set; }
        public string?  HeadOfLab       { get; set; }
        public string?  HeadOfLabDesg   { get; set; }
        public string?  WitnessName1    { get; set; }
        public string?  WitnessDesg1    { get; set; }
        public string?  WitnessName2    { get; set; }
        public string?  WitnessDesg2    { get; set; }
        public string?  WitnessName3    { get; set; }
        public string?  WitnessDesg3    { get; set; }
        public string?  WitnessName4    { get; set; }
        public string?  WitnessDesg4    { get; set; }
        public string?  CustAddr        { get; set; }
        public string?  Note1           { get; set; }
        public string?  Note2           { get; set; }
        public string?  Note3           { get; set; }
        public string?  Note4           { get; set; }
        public string?  Note5           { get; set; }
    }
}
