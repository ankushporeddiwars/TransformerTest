using System;
using System.Collections.Generic;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public sealed class ExportColumnDefinition
    {
        public string PropertyName { get; }
        public string DisplayLabel  { get; }
        public string? SubGroup { get; }

        public ExportColumnDefinition(string propertyName, string displayLabel, string? subGroup = null)
        {
            PropertyName = propertyName;
            DisplayLabel  = displayLabel;
            SubGroup      = subGroup;
        }
    }

    public sealed class ExportTestTypeDefinition
    {
        public string Key         { get; }
        public string DisplayName { get; }
        public string SectionName { get; }
        public Type   EntityType  { get; }
        public IReadOnlyList<ExportColumnDefinition> Columns { get; }
        public int?   PercentageFilter { get; }

        public ExportTestTypeDefinition(
            string key, string displayName, string sectionName,
            Type entityType, IReadOnlyList<ExportColumnDefinition> columns,
            int? percentageFilter = null)
        {
            Key              = key;
            DisplayName      = displayName;
            SectionName      = sectionName;
            EntityType       = entityType;
            Columns          = columns;
            PercentageFilter = percentageFilter;
        }
    }

    public static class ExportColumnCatalog
    {
        public static readonly IReadOnlyList<ExportTestTypeDefinition> TestTypes =
            new List<ExportTestTypeDefinition>
        {
            // ── Winding Resistance ────────────────────────────────────────────
            new("WindingResistance", "Winding Resistance", "WINDING RESISTANCE",
                typeof(WindingResistanceTest), new List<ExportColumnDefinition>
            {
                new("Temperature", "Avg.Oil Temp. °C"),
                new("HV_1U",       "U-V",               "H.V (Ω)"),
                new("HV_1V",       "V-W",               "H.V (Ω)"),
                new("HV_1W",       "W-U",               "H.V (Ω)"),
                new("hvavg",       "AVG RESIS.",         "H.V (Ω)"),
                new("hv75",        "PHASE RESIS @75°C",  "H.V (Ω)"),
                new("LV_1U",       "U-N",               "L.V (mΩ)"),
                new("LV_1V",       "V-N",               "L.V (mΩ)"),
                new("LV_1W",       "W-N",               "L.V (mΩ)"),
                new("lvavg",       "AVG RESIS.",         "L.V (mΩ)"),
                new("lv75",        "PHASE RESIS @75°C",  "L.V (mΩ)"),
            }),

            // ── Voltage Ratio ─────────────────────────────────────────────────
            new("VoltageRatio", "Voltage Ratio", "VOLTAGE RATIO",
                typeof(VoltageRatioTest), new List<ExportColumnDefinition>
            {
                new("UV",             "U-V / U-N"),
                new("VW",             "V-W / V-N"),
                new("WU",             "W-U / W-N"),
                new("VectorDetected", "Remark"),
            }),

            // ── Insulation Resistance ─────────────────────────────────────────
            new("Insulation", "Insulation Resistance", "INSULATION RESISTANCE",
                typeof(InsulationTest), new List<ExportColumnDefinition>
            {
                new("HVE",  "HV/E (MΩ)"),
                new("LVE",  "LV/E (MΩ)"),
                new("HVLV", "HV/LV (MΩ)"),
            }),

            // ── No Load Loss ──────────────────────────────────────────────────
            new("NoLoadLoss", "No Load Loss", "NO LOAD LOSS",
                typeof(NoLoadLossTest), new List<ExportColumnDefinition>
            {
                new("Vms",       "Vrms (V)"),
                new("VMean",     "Vmean (V)"),
                new("IAvg",      "Meas.curr.(A)/(mA)"),
                new("Frequency", "Test Frequency (Hz)"),
                new("Losses",    "Pm (W)"),
                new("PCorr",     "Pc(W)"),
            }),

            // ── Load Loss — 50 % ──────────────────────────────────────────────
            new("LoadLoss", "Load Loss (50%)", "LOAD LOSS",
                typeof(LoadLossTest), new List<ExportColumnDefinition>
            {
                new("Temprature", "Avg.Oil Temp. °C"),
                new("Freq",       "Test Frequency",       "50%"),
                new("V",          "Meas. Volt (V)",       "50%"),
                new("I3",         "Meas. Curr (A)",       "50%"),
                new("WAmb",       "Pm (W)",               "50%"),
                new("LL1At75",    "Load Loss @75°C (W)",  "50%"),
                new("Zamb",       "%Z @75°C",             "50%"),
            }, percentageFilter: 0),

            // ── Load Loss — 100 % ─────────────────────────────────────────────
            new("LoadLoss100", "Load Loss (100%)", "LOAD LOSS",
                typeof(LoadLossTest), new List<ExportColumnDefinition>
            {
                new("Freq",       "Test Frequency",       "100%"),
                new("VoltsAt100", "Meas. Volt (V)",       "100%"),
                new("I3",         "Meas. Curr (A)",       "100%"),
                new("WAmb",       "Pm (W)",               "100%"),
                new("LL2At75",    "Load Loss @75°C (W)",  "100%"),
                new("Z75",        "%Z @75°C",             "100%"),
            }, percentageFilter: 1),

            // ── Induced Over Voltage ──────────────────────────────────────────
            new("InducedOverVoltage", "Induced Over Voltage", "IOVT (Remark)",
                typeof(InducedOverVoltageTest), new List<ExportColumnDefinition>
            {
                new("Result",  "Result"),
                new("Remark",  "Remark"),
            }),

            // ── High Voltage ──────────────────────────────────────────────────
            new("HighVoltage", "High Voltage", "HV (Remark)",
                typeof(HighVoltageTest), new List<ExportColumnDefinition>
            {
                new("Passed",  "Passed"),
                new("Remarks", "Remarks"),
            }),
        };
    }
}
