using System;

namespace Transformer.Domain.Entities
{
    public class TransformerTest
    {
        public int Id { get; set; }
        public string? TemplateName { get; set; }
        public decimal TransfomerQty { get; set; }
        public string Make { get; set; }
        public string PoNumber { get; set; }
        public DateOnly PODate { get; set; }
        public DateOnly TestDate { get; set; }
        public DateOnly CreatedDate { get; set; }
        public string DesignData { get; set; }
        public string Conditions { get; set; }
        public string ReviewedBy { get; set; }
        public bool Efficiency { get; set; }
        public bool TotalLoss { get; set; }
        public bool SerialNumber { get; set; }

        //============================================
        public string Type { get; set; }
        public string ReferenceStandard { get; set; }
        public int Rating { get; set; }
        public string StarRating { get; set; }
        public decimal Frequency { get; set; }
        public int Phase { get; set; }
        public string? Winding { get; set; }
        public string Vector { get; set; }
        public string Cooling { get; set; }
        public string WindingPrimary { get; set; }
        public string WindingSecondary { get; set; }
        public decimal? PrimaryOne { get; set; }
        public decimal? PrimaryTwo { get; set; }
        public decimal? PrimaryThree { get; set; }
        public decimal? PrimaryFour { get; set; }
        public decimal? SecondaryOne { get; set; }
        public decimal? SecondaryTwo { get; set; }
        public decimal? SecondaryFour { get; set; }
        public decimal? SecondaryThree { get; set; }
        public string? Root { get; set; }
        public string? WindingMaterial { get; set; }
        public decimal KVA { get; set; }
        public decimal PrimaryVoltage { get; set; }
        public decimal PrimaryCurrent { get; set; }
        public decimal SecondaryKVA { get; set; }
        public decimal SecondaryVoltage { get; set; }
        public decimal SecondaryCurrent { get; set; }
        public string TempRise { get; set; }
        public string? RefTemprature { get; set; }
        public string TemperatureWinding { get; set; }
        public string OilQuantity { get; set; }
        public string? TapChanger { get; set; }
        public string? TapProvided { get; set; }
        public string? WindingVariation { get; set; }
        public string Voltage { get; set; }
        public string? VoltageTo { get; set; }
        public string VoltageIn { get; set; }
        public string VoltageSteps { get; set; }



        //Section 3

        // Winding Resistance - Design Values
        public string? HV_Unit { get; set; }
        public string? LV_Unit { get; set; }
        public decimal? HV_1U { get; set; }
        public decimal? HV_1V { get; set; }
        public decimal? HV_1W { get; set; }
        public decimal? LV_1U { get; set; }
        public decimal? LV_1V { get; set; }
        public decimal? LV_1W { get; set; }
        public string HV_TestCurrent { get; set; }
        public string LV_TestCurrent { get; set; }
        public string ResistanceType { get; set; }

        //Voltage Ratio
        public decimal? AcceptanceCriteriavoltageRatio { get; set; }
        //Insulation Resistance
        public decimal? InsulationTime { get; set; }

        // Acceptance Limits
        public decimal? HV_AcceptanceLimit { get; set; }
        public decimal? AcceptanceTolerence { get; set; }
        //No Load Loss
        public decimal? NoLoadLoass { get; set; }
        public decimal? NoLoadCurrent { get; set; }
        public string? PTRatio { get; set; }
        public string? CTRatio { get; set; }

        //Load Loss
        public decimal? GuaranteedLoadLoss50 { get; set; }
        public decimal? GuaranteedLoadLoss100 { get; set; }
        public decimal? GuaranteedImpedence { get; set; }
        public decimal? TolerenceImpedence { get; set; }
        public string? PTRatioLoadLoss { get; set; }
        public string? CTRatioLoadLoss { get; set; }
        public bool TotalLossCheckBox100 { get; set; }
        public bool TotalLossCheckBox75 { get; set; }

        //IOVT
        public decimal? FrqIOVT { get; set; }
        public decimal? Time { get; set; }
        public string? CTRatioIOVT { get; set; }
        public string? PTRatioIOVT { get; set; }
        public string? TimeVoltageTest { get; set; }
        public decimal? HV_IOVT { get; set; }
        public decimal? LV_IOVT { get; set; }

        //Notes

        public string Notes { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public TransformerTest()
        {
            CreatedDate = DateOnly.FromDateTime(DateTime.Now);
        }
    }
}
