using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("trip_settings")]
    public class TrippingSettings
    {
        [Key]
        public int Id { get; set; }
        public string? Nll_U_Curr    { get; set; }
        public string? Nll_V_Curr    { get; set; }
        public string? Nll_W_Curr    { get; set; }
        public string? Nll_U_Vol     { get; set; }
        public string? Nll_V_Vol     { get; set; }
        public string? Nll_W_Vol     { get; set; }
        public string? Ll_U_Curr     { get; set; }
        public string? Ll_V_Curr     { get; set; }
        public string? LL_W_Curr     { get; set; }
        public string? LL_U_Vol      { get; set; }
        public string? LL_V_Vol      { get; set; }
        public string? LL_W_Vol      { get; set; }
        public string? Iov_U_Vol     { get; set; }
        public string? Iov_V_Vol     { get; set; }
        public string? Iov_W_Vol     { get; set; }
        public string? Hvkv          { get; set; }
        public string? Lvkv          { get; set; }
        public string? Hv_Amp        { get; set; }
        public string? Lv_Amp        { get; set; }
        public string? Iov_U_Curr    { get; set; }
        public string? Iov_V_Curr    { get; set; }
        public string? Iov_W_Curr    { get; set; }
        public string? NLLAvgVolt    { get; set; }
        public bool?   ChkAuto       { get; set; }
        public string? IOVTAvgVolt   { get; set; }
    }
}
