using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transformer.Domain.Entities
{
    public class DesignDataEntity
    {
        [Key]
        public int DesignId { get; set; }
        public string? TemplateName { get; set; }
        public DateOnly CreatedDate { get; set; }
        public int Type { get; set; }
        public int ReferenceStandard { get; set; }
        public int Rating { get; set; }
        public string? StarRating { get; set; }
        public decimal Frequency { get; set; }
        public int Phase { get; set; }
        public int? Winding { get; set; }
        public int Vector { get; set; }
        public int Cooling { get; set; }
        public int WindingPrimary { get; set; }
        public int WindingSecondary { get; set; }
        public string? PrimaryOne { get; set; }
        public string? PrimaryTwo { get; set; }
        public string? PrimaryThree { get; set; }
        public string? PrimaryFour { get; set; }
        public string? SecondaryOne { get; set; }
        public string? SecondaryTwo { get; set; }
        public string? SecondaryFour { get; set; }
        public string? SecondaryThree { get; set; }
        public int? Root { get; set; }
        public int? WindingMaterial { get; set; }
        public decimal KVA { get; set; }
        public decimal PrimaryVoltage { get; set; }
        public decimal PrimaryCurrent { get; set; }
        public decimal SecondaryKVA { get; set; }
        public decimal SecondaryVoltage { get; set; }
        public decimal SecondaryCurrent { get; set; }
        public string TempRise { get; set; }
        public int? RefTemprature { get; set; }
        public string TemperatureWinding { get; set; }
        public string OilQuantity { get; set; }
        public int? TapChanger { get; set; }
        public int? TapProvided { get; set; }
        public int? WindingVariation { get; set; }
        public string Voltage { get; set; }
        public string? VoltageTo { get; set; }
        public string VoltageIn { get; set; }
        public string VoltageSteps { get; set; }



        //Section 3

        // Winding Resistance - Design Values
        public int? HV_Unit { get; set; }
        public int? LV_Unit { get; set; }
        public string? HV_1U { get; set; }
        public string? HV_1V { get; set; }
        public string? HV_1W { get; set; }
        public string? LV_1U { get; set; }
        public string? LV_1V { get; set; }
        public string? LV_1W { get; set; }
        public int HV_TestCurrent { get; set; }
        public int LV_TestCurrent { get; set; }
        public string ResistanceType { get; set; }

        //Voltage Ratio
        public string? AcceptanceCriteriavoltageRatio { get; set; }
        public bool? VectorVoltageRatio { get; set; }
        public int? VectorSingle { get; set; }
        //Insulation Resistance
        public int? InsulationTime { get; set; }
        public int? HvtoE { get; set; }
        public int? LVtoE { get; set; }
        public int? HVtoLV { get; set; }

        // Acceptance Limits
        public string? HV_AcceptanceLimit { get; set; }
        public string? AcceptanceTolerence { get; set; }
        //No Load Loss
        public string? NoLoadLoass { get; set; }
        public string? NoLoadCurrent { get; set; }
        public int? PTRatio { get; set; }
        public int? CTRatio { get; set; }
        public string? NllA { get; set; }
        public string? NllB { get; set; }
        public string? NllC { get; set; }
        public string? NllEnergised { get; set; }
        public bool NllCT { get; set; }

        //Load Loss
        public int? CalculationMethod { get; set; }
        public string? LLTrip_U { get; set; }
        public string? LLTrip_V { get; set; }
        public string? LLTrip_W { get; set; }
        public decimal? GuaranteedLoadLoss50 { get; set; }
        public decimal? GuaranteedLoadLoss100 { get; set; }
        public decimal? GuaranteedImpedence { get; set; }
        public decimal? TolerenceImpedence { get; set; }
        public int? PTRatioLoadLoss { get; set; }
        public int? CTRatioLoadLoss { get; set; }
        public bool TotalLossCheckBox100 { get; set; }
        public bool TotalLossCheckBox75 { get; set; }

        //IOVT
        public decimal? FrqIOVT { get; set; }
        public decimal? Time { get; set; }
        public int? CTRatioIOVT { get; set; }
        public int? PTRatioIOVT { get; set; }
        public int? TimeVoltageTest { get; set; }
        public decimal? HV_IOVT { get; set; }
        public decimal? LV_IOVT { get; set; }

        //Notes

        public string Notes { get; set; }

        public DateTime? ModifiedDate { get; set; }

        // TemplateMaster fields
        public string? Booster { get; set; }
        public string? Nomnl2 { get; set; }

        public string? lblPrim      { get; set; }
        public string? lblSecondary { get; set; }

        public DesignDataEntity()
        {
            CreatedDate = DateOnly.FromDateTime(DateTime.Now);
        }
    }
}
