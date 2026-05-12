using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("trt_header")]
    public class TrtHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("trsrno")]   [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("wind_supp")][StringLength(50)]  public string? WindSupp { get; set; }
        [Column("wind_short_cir")][StringLength(50)] public string? WindShortCir { get; set; }
        [Column("cool_type")][StringLength(50)]  public string? CoolType { get; set; }
        [Column("rcurr")]    [StringLength(50)]  public string? RCurr { get; set; }
        [Column("mnll")]     [StringLength(50)]  public string? Mnll { get; set; }
        [Column("mll")]      [StringLength(50)]  public string? Mll { get; set; }
        [Column("tll")]      [StringLength(50)]  public string? Tll { get; set; }
        [Column("tcp")]      [StringLength(50)]  public string? Tcp { get; set; }
        [Column("ptr")]      [StringLength(50)]  public string? Ptr { get; set; }
        [Column("ctr")]      [StringLength(50)]  public string? Ctr { get; set; }
        [Column("int1")]     [StringLength(50)]  public string? Int1 { get; set; }
        [Column("sym_gv")]   [StringLength(50)]  public string? SymGv { get; set; }
        [Column("gv_rating")][StringLength(50)]  public string? GvRating { get; set; }
        [Column("ll_key")]   [StringLength(50)]  public string? LlKey { get; set; }
        [Column("wlflag")]                       public float?  WlFlag { get; set; }
        [Column("factor")]                       public double? Factor { get; set; }
        [Column("wo")]                           public float?  Wo { get; set; }
        [Column("wh1")]      [StringLength(50)]  public string? Wh1 { get; set; }
        [Column("wh2")]      [StringLength(50)]  public string? Wh2 { get; set; }
        [Column("wh3")]      [StringLength(50)]  public string? Wh3 { get; set; }
        [Column("wh4")]      [StringLength(50)]  public string? Wh4 { get; set; }
        [Column("cool_flag")][StringLength(50)]  public string? CoolFlag { get; set; }
        [Column("tfrq")]                         public float?  TFrq { get; set; }
        [Column("totr")]     [StringLength(50)]  public string? Totr { get; set; }
        [Column("mwtr")]     [StringLength(50)]  public string? Mwtr { get; set; }
        [Column("hstr")]     [StringLength(50)]  public string? Hstr { get; set; }
        [Column("cool")]     [StringLength(50)]  public string? Cool { get; set; }
        [Column("rating")]   [StringLength(50)]  public string? Rating { get; set; }
        [Column("hflag")]                        public float?  HFlag { get; set; }
        [Column("testdate")]                     public DateTime? TestDate { get; set; }
        [Column("otres")]    [StringLength(50)]  public string? OtRes { get; set; }
        [Column("otres1")]   [StringLength(50)]  public string? OtRes1 { get; set; }
        [Column("wtres")]    [StringLength(50)]  public string? WtRes { get; set; }
        [Column("wtres1")]   [StringLength(50)]  public string? WtRes1 { get; set; }
        [Column("hotres")]   [StringLength(50)]  public string? HotRes { get; set; }
        [Column("hotres1")]  [StringLength(50)]  public string? HotRes1 { get; set; }
        [Column("dry")]      [StringLength(10)]  public string? Dry { get; set; }
        [Column("otres2")]   [StringLength(50)]  public string? OtRes2 { get; set; }
        [Column("wtres2")]   [StringLength(50)]  public string? WtRes2 { get; set; }
        [Column("hotres2")]  [StringLength(50)]  public string? HotRes2 { get; set; }
        [Column("dual")]     [StringLength(50)]  public string? Dual { get; set; }
        [Column("ptrctrpa")]                     public bool?   PtrCtrPa { get; set; }
        [Column("w2meter")]                      public bool?   W2Meter { get; set; }
        [Column("hsfact")]                       public double? HsFact { get; set; }
        [Column("shutdown1")][StringLength(150)] public string? Shutdown1 { get; set; }
        [Column("shutdown2")][StringLength(150)] public string? Shutdown2 { get; set; }
        [Column("shutdown3")][StringLength(150)] public string? Shutdown3 { get; set; }
        [Column("coolerbit")]                    public bool?   CoolerBit { get; set; }
        [Column("wtype")]    [StringLength(20)]  public string? WType { get; set; }
        [Column("ptrctrflag")]                   public bool?   PtrCtrFlag { get; set; }
        [Column("ChkT4")]                        public bool?   ChkT4 { get; set; }
        [Column("Radiators")]                    public int?    Radiators { get; set; }
        [Column("Fans")]                         public int?    Fans { get; set; }
        [Column("tapdesg")]  [StringLength(50)]  public string? TapDesg { get; set; }
        [Column("txtfiber")]                     public int?    TxtFiber { get; set; }
        [Column("Chkfiberoptics")]               public bool?   ChkFiberOptics { get; set; }
        [Column("fo1")]      [StringLength(100)] public string? Fo1 { get; set; }
        [Column("fo2")]      [StringLength(100)] public string? Fo2 { get; set; }
        [Column("fo3")]      [StringLength(100)] public string? Fo3 { get; set; }
        [Column("fo4")]      [StringLength(100)] public string? Fo4 { get; set; }
        [Column("fo5")]      [StringLength(100)] public string? Fo5 { get; set; }
        [Column("fo6")]      [StringLength(100)] public string? Fo6 { get; set; }
        [Column("fo7")]      [StringLength(100)] public string? Fo7 { get; set; }
        [Column("fo8")]      [StringLength(100)] public string? Fo8 { get; set; }
        [Column("FODetails")]                    public string? FoDetails { get; set; }
        [Column("YrlyAvgTmp")]                   public float?  YrlyAvgTmp { get; set; }
        [Column("ChkMA")]                        public bool?   ChkMa { get; set; }
        [Column("txtMB")]                        public int?    TxtMb { get; set; }
        [Column("txtCB")]                        public int?    TxtCb { get; set; }
        [Column("water")]                        public bool?   Water { get; set; }
        [Column("HVRatedVolt")]                  public double? HvRatedVolt { get; set; }
        [Column("FileName")] [StringLength(50)]  public string? FileName { get; set; }
        [Column("UploadedImage")]                public byte[]? UploadedImage { get; set; }
        [Column("TestPassedCheck")]              public bool?   TestPassedCheck { get; set; }
        [Column("AcceptanceCriteria")][StringLength(50)] public string? AcceptanceCriteria { get; set; }
        [Column("AcceptanceCheck")]              public bool?   AcceptanceCheck { get; set; }
        [Column("rcurr1")]   [StringLength(100)] public string? RCurr1 { get; set; }
        [Column("rcurr2")]   [StringLength(100)] public string? RCurr2 { get; set; }
        [Column("rvol1")]    [StringLength(100)] public string? RVol1 { get; set; }
        [Column("rvol2")]    [StringLength(100)] public string? RVol2 { get; set; }
        [Column("chkTopOil2")]                   public bool?   ChkTopOil2 { get; set; }
        [Column("chkTopOil3")]                   public bool?   ChkTopOil3 { get; set; }
        [Column("chkNoCooler")]                  public bool?   ChkNoCooler { get; set; }
        [Column("CoolerCount")]                  public int?    CoolerCount { get; set; }
    }
}
