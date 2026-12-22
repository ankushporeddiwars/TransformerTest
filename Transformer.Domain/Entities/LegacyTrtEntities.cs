using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    // ──────────────────────────────────────────────────────────────────────────
    // trt_detail  (main TRT readings — read by RDLS reports)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("trt_detail")]
    public class TrtDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]              [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("time1")]               [StringLength(50)]  public string? Time1 { get; set; }
        [Column("current1")]            [StringLength(50)]  public string? Current1 { get; set; }
        [Column("vrms")]                [StringLength(50)]  public string? Vrms { get; set; }
        [Column("ct1")]                 [StringLength(50)]  public string? Ct1 { get; set; }
        [Column("ct2")]                 [StringLength(50)]  public string? Ct2 { get; set; }
        [Column("ct3")]                 [StringLength(50)]  public string? Ct3 { get; set; }
        [Column("w1")]                  [StringLength(50)]  public string? W1 { get; set; }
        [Column("w2")]                  [StringLength(50)]  public string? W2 { get; set; }
        [Column("w3")]                  [StringLength(50)]  public string? W3 { get; set; }
        [Column("mloss")]               [StringLength(50)]  public string? Mloss { get; set; }
        [Column("mvol")]                [StringLength(50)]  public string? Mvol { get; set; }
        [Column("mcurr")]               [StringLength(50)]  public string? Mcurr { get; set; }
        [Column("t1")]                  [StringLength(50)]  public string? T1 { get; set; }
        [Column("t2")]                  [StringLength(50)]  public string? T2 { get; set; }
        [Column("t3")]                  [StringLength(50)]  public string? T3 { get; set; }
        [Column("cool_inlet_temp1")]    [StringLength(50)]  public string? CoolInletTemp1 { get; set; }
        [Column("cool_outlet_temp1")]   [StringLength(50)]  public string? CoolOutletTemp1 { get; set; }
        [Column("cool_inlet_temp2")]    [StringLength(50)]  public string? CoolInletTemp2 { get; set; }
        [Column("cool_outlet_temp2")]   [StringLength(50)]  public string? CoolOutletTemp2 { get; set; }
        [Column("top_oil_temp")]        [StringLength(50)]  public string? TopOilTemp { get; set; }
        [Column("dty")]                 [StringLength(50)]  public string? Dty { get; set; }
        [Column("wo1")]                 [StringLength(50)]  public string? Wo1 { get; set; }
        [Column("wind_supp")]           [StringLength(50)]  public string? WindSupp { get; set; }
        [Column("wind_short_cir")]      [StringLength(50)]  public string? WindShortCir { get; set; }
        [Column("cool_type")]           [StringLength(50)]  public string? CoolType { get; set; }
        [Column("rcurr")]               [StringLength(50)]  public string? RCurr { get; set; }
        [Column("ll_key")]              [StringLength(50)]  public string? LlKey { get; set; }
        [Column("wo2")]                 [StringLength(50)]  public string? Wo2 { get; set; }
        [Column("wo3")]                 [StringLength(50)]  public string? Wo3 { get; set; }
        [Column("wo4")]                 [StringLength(50)]  public string? Wo4 { get; set; }
        [Column("ptype")]               [StringLength(50)]  public string? PType { get; set; }
        [Column("pindex")]                                  public float?  PIndex { get; set; }
        [Column("pkey")]                [StringLength(50)]  public string? PKey { get; set; }
        [Column("wlflag")]                                  public float?  WlFlag { get; set; }
        [Column("testdate")]                                public DateTime? TestDate { get; set; }
        [Column("dry")]                 [StringLength(10)]  public string? Dry { get; set; }
        [Column("dual")]                [StringLength(50)]  public string? Dual { get; set; }
        [Column("t4")]                  [StringLength(50)]  public string? T4 { get; set; }
        [Column("wo5")]                 [StringLength(50)]  public string? Wo5 { get; set; }
        [Column("wo6")]                 [StringLength(50)]  public string? Wo6 { get; set; }
        [Column("fo1")]                 [StringLength(100)] public string? Fo1 { get; set; }
        [Column("fo2")]                 [StringLength(100)] public string? Fo2 { get; set; }
        [Column("fo3")]                 [StringLength(100)] public string? Fo3 { get; set; }
        [Column("fo4")]                 [StringLength(100)] public string? Fo4 { get; set; }
        [Column("fo5")]                 [StringLength(100)] public string? Fo5 { get; set; }
        [Column("fo6")]                 [StringLength(100)] public string? Fo6 { get; set; }
        [Column("fo7")]                 [StringLength(100)] public string? Fo7 { get; set; }
        [Column("fo8")]                 [StringLength(100)] public string? Fo8 { get; set; }
        [Column("fo9")]                 [StringLength(200)] public string? Fo9 { get; set; }
        [Column("fo10")]                [StringLength(200)] public string? Fo10 { get; set; }
        [Column("fo11")]                [StringLength(200)] public string? Fo11 { get; set; }
        [Column("fo12")]                [StringLength(200)] public string? Fo12 { get; set; }
        [Column("fo13")]                [StringLength(200)] public string? Fo13 { get; set; }
        [Column("fo14")]                [StringLength(200)] public string? Fo14 { get; set; }
        [Column("fo15")]                [StringLength(200)] public string? Fo15 { get; set; }
        [Column("fo16")]                [StringLength(200)] public string? Fo16 { get; set; }
        [Column("MB1")]                 [StringLength(100)] public string? MB1 { get; set; }
        [Column("MB2")]                 [StringLength(100)] public string? MB2 { get; set; }
        [Column("CB1")]                 [StringLength(100)] public string? CB1 { get; set; }
        [Column("CB2")]                 [StringLength(100)] public string? CB2 { get; set; }
        [Column("CB3")]                 [StringLength(100)] public string? CB3 { get; set; }
        [Column("w_i1")]                                    public double? WI1 { get; set; }
        [Column("w_i2")]                                    public double? WI2 { get; set; }
        [Column("w_o1")]                                    public double? WO1 { get; set; }
        [Column("w_o2")]                                    public double? WO2 { get; set; }
        [Column("topoil2")]             [StringLength(50)]  public string? TopOil2 { get; set; }
        [Column("topoil3")]             [StringLength(50)]  public string? TopOil3 { get; set; }
        [Column("AvgTopOil")]           [StringLength(50)]  public string? AvgTopOil { get; set; }
        [Column("cool_inlet_temp3")]    [StringLength(100)] public string? CoolInletTemp3 { get; set; }
        [Column("cool_outlet_temp3")]   [StringLength(100)] public string? CoolOutletTemp3 { get; set; }
        [Column("wo7")]                 [StringLength(50)]  public string? Wo7 { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // trt_dgv_header  (column header captions stored per test for RDLS)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("trt_dgv_header")]
    public class TrtDgvHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]      [StringLength(100)] public string? TrSrNo { get; set; }
        [Column("ll_key")]      [StringLength(100)] public string? LlKey { get; set; }
        [Column("Hr")]          [StringLength(100)] public string? Hr { get; set; }
        [Column("kW")]          [StringLength(100)] public string? KW { get; set; }
        [Column("kV")]          [StringLength(100)] public string? KV { get; set; }
        [Column("A")]           [StringLength(100)] public string? A { get; set; }
        [Column("T1")]          [StringLength(100)] public string? T1 { get; set; }
        [Column("T2")]          [StringLength(100)] public string? T2 { get; set; }
        [Column("T3")]          [StringLength(100)] public string? T3 { get; set; }
        [Column("T4")]          [StringLength(100)] public string? T4 { get; set; }
        [Column("Tavg")]        [StringLength(100)] public string? Tavg { get; set; }
        [Column("IL1")]         [StringLength(100)] public string? IL1 { get; set; }
        [Column("OL1")]         [StringLength(100)] public string? OL1 { get; set; }
        [Column("IL2")]         [StringLength(100)] public string? IL2 { get; set; }
        [Column("OL2")]         [StringLength(100)] public string? OL2 { get; set; }
        [Column("TopOil")]      [StringLength(100)] public string? TopOil { get; set; }
        [Column("TopOilRise")]  [StringLength(100)] public string? TopOilRise { get; set; }
        [Column("OT1")]         [StringLength(100)] public string? OT1 { get; set; }
        [Column("WTI1")]        [StringLength(100)] public string? WTI1 { get; set; }
        [Column("WTI2")]        [StringLength(100)] public string? WTI2 { get; set; }
        [Column("WTI3")]        [StringLength(100)] public string? WTI3 { get; set; }
        [Column("WTI4")]        [StringLength(100)] public string? WTI4 { get; set; }
        [Column("WTI5")]        [StringLength(100)] public string? WTI5 { get; set; }
        [Column("Vrms")]        [StringLength(100)] public string? Vrms { get; set; }
        [Column("CT1")]         [StringLength(100)] public string? CT1 { get; set; }
        [Column("CT2")]         [StringLength(100)] public string? CT2 { get; set; }
        [Column("CT3")]         [StringLength(100)] public string? CT3 { get; set; }
        [Column("W1")]          [StringLength(100)] public string? W1 { get; set; }
        [Column("W2")]          [StringLength(100)] public string? W2 { get; set; }
        [Column("W3")]          [StringLength(100)] public string? W3 { get; set; }
        [Column("Blank")]       [StringLength(100)] public string? Blank { get; set; }
        [Column("F1")]          [StringLength(100)] public string? F1 { get; set; }
        [Column("F2")]          [StringLength(100)] public string? F2 { get; set; }
        [Column("F3")]          [StringLength(100)] public string? F3 { get; set; }
        [Column("F4")]          [StringLength(100)] public string? F4 { get; set; }
        [Column("F5")]          [StringLength(100)] public string? F5 { get; set; }
        [Column("F6")]          [StringLength(100)] public string? F6 { get; set; }
        [Column("F7")]          [StringLength(100)] public string? F7 { get; set; }
        [Column("F8")]          [StringLength(100)] public string? F8 { get; set; }
        [Column("F9")]          [StringLength(100)] public string? F9 { get; set; }
        [Column("F10")]         [StringLength(100)] public string? F10 { get; set; }
        [Column("F11")]         [StringLength(100)] public string? F11 { get; set; }
        [Column("F12")]         [StringLength(100)] public string? F12 { get; set; }
        [Column("F13")]         [StringLength(100)] public string? F13 { get; set; }
        [Column("F14")]         [StringLength(100)] public string? F14 { get; set; }
        [Column("F15")]         [StringLength(100)] public string? F15 { get; set; }
        [Column("F16")]         [StringLength(100)] public string? F16 { get; set; }
        [Column("MB1")]         [StringLength(100)] public string? MB1 { get; set; }
        [Column("MB2")]         [StringLength(100)] public string? MB2 { get; set; }
        [Column("CB1")]         [StringLength(100)] public string? CB1 { get; set; }
        [Column("CB2")]         [StringLength(100)] public string? CB2 { get; set; }
        [Column("CB3")]         [StringLength(100)] public string? CB3 { get; set; }
        [Column("WI1")]         [StringLength(100)] public string? WI1 { get; set; }
        [Column("WO1")]         [StringLength(100)] public string? WO1 { get; set; }
        [Column("WI2")]         [StringLength(100)] public string? WI2 { get; set; }
        [Column("WO2")]         [StringLength(100)] public string? WO2 { get; set; }
        [Column("TopOil2")]     [StringLength(100)] public string? TopOil2 { get; set; }
        [Column("AvgTopOil")]   [StringLength(100)] public string? AvgTopOil { get; set; }
        [Column("TopOil3")]     [StringLength(50)]  public string? TopOil3 { get; set; }
        [Column("IL3")]         [StringLength(100)] public string? IL3 { get; set; }
        [Column("Ol3")]         [StringLength(100)] public string? Ol3 { get; set; }
        [Column("WTI6")]        [StringLength(100)] public string? WTI6 { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // trt_cool_curve  (resistance extrapolation data — read by RDLS)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("trt_cool_curve")]
    public class TrtCoolCurve
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]      [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("supp")]        [StringLength(50)]  public string? Supp { get; set; }
        [Column("short")]       [StringLength(50)]  public string? Short { get; set; }
        [Column("cool_type")]   [StringLength(200)] public string? CoolType { get; set; }
        [Column("mcurr")]       [StringLength(50)]  public string? Mcurr { get; set; }
        [Column("tap_pos")]     [StringLength(50)]  public string? TapPos { get; set; }
        [Column("t_loss")]      [StringLength(50)]  public string? TLoss { get; set; }
        [Column("min1")]        [StringLength(50)]  public string? Min1 { get; set; }
        [Column("sec")]         [StringLength(50)]  public string? Sec { get; set; }
        [Column("res")]         [StringLength(200)] public string? Res { get; set; }
        [Column("ex_res")]      [StringLength(200)] public string? ExRes { get; set; }
        [Column("rindex")]                          public float?  RIndex { get; set; }
        [Column("coolc")]       [StringLength(50)]  public string? CoolC { get; set; }
        [Column("tnote")]       [StringLength(250)] public string? TNote { get; set; }
        [Column("testdate")]                        public DateTime? TestDate { get; set; }
        [Column("windres")]     [StringLength(50)]  public string? WindRes { get; set; }
        [Column("windtemp")]    [StringLength(50)]  public string? WindTemp { get; set; }
        [Column("dry")]         [StringLength(10)]  public string? Dry { get; set; }
        [Column("amb")]         [StringLength(50)]  public string? Amb { get; set; }
        [Column("R0")]                              public double? R0 { get; set; }
        [Column("volt")]                            public double? Volt { get; set; }
        [Column("curr")]                            public double? Curr { get; set; }
        [Column("phase")]       [StringLength(50)]  public string? Phase { get; set; }
        [Column("ll_key")]      [StringLength(100)] public string? LlKey { get; set; }
        [Column("cool_unit")]   [StringLength(20)]  public string? CoolUnit { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // trt_details_det  (NLL/LL acceptance details — has native IDENTITY PK)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("trt_details_det")]
    public class TrtDetailsDet
    {
        [Key]
        [Column("ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("srno")]            [StringLength(50)]  public string? SrNo { get; set; }
        [Column("NLL_Measured")]                        public double? NllMeasured { get; set; }
        [Column("NLL_Gtd")]                             public double? NllGtd { get; set; }
        [Column("NLL_Tol")]                             public int?    NllTol { get; set; }
        [Column("NLL_Total")]                           public double? NllTotal { get; set; }
        [Column("NLL_Condition")]   [StringLength(50)]  public string? NllCondition { get; set; }
        [Column("NLL_Check")]                           public bool?   NllCheck { get; set; }
        [Column("LL@75")]                               public double? Ll75 { get; set; }
        [Column("LLGTD@75")]                            public double? LlGtd75 { get; set; }
        [Column("LLGtd_condition")] [StringLength(50)]  public string? LlGtdCondition { get; set; }
        [Column("LL_Tol")]                              public int?    LlTol { get; set; }
        [Column("LL_TR")]                               public double? LlTR { get; set; }
        [Column("ECR_Condition")]   [StringLength(50)]  public string? EcrCondition { get; set; }
        [Column("ECR_Factor")]      [StringLength(50)]  public string? EcrFactor { get; set; }
        [Column("ECR_value")]       [StringLength(50)]  public string? EcrValue { get; set; }
        [Column("LL_Check")]                            public bool?   LlCheck { get; set; }
        [Column("LL_Condition")]    [StringLength(50)]  public string? LlCondition { get; set; }
        [Column("LL_Value")]        [StringLength(50)]  public string? LlValue { get; set; }
        [Column("OverldChk")]                           public bool?   OverldChk { get; set; }
        [Column("Overld_cond")]     [StringLength(50)]  public string? OverldCond { get; set; }
        [Column("Ovrl_fac")]                            public double? OvrlFac { get; set; }
        [Column("Ovrl_value")]                          public double? OvrlValue { get; set; }
        [Column("Loss_Spec_chk")]                       public bool?   LossSpecChk { get; set; }
        [Column("Loss_Spec_value")]                     public double? LossSpecValue { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // trt_details_for_Report  (summary row per test for RDLS report)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("trt_details_for_Report")]
    public class TrtDetailsForReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("srno")]            [StringLength(50)]  public string? SrNo { get; set; }
        [Column("llkey")]           [StringLength(50)]  public string? LlKey { get; set; }
        [Column("kva")]             [StringLength(10)]  public string? Kva { get; set; }
        [Column("prim")]            [StringLength(10)]  public string? Prim { get; set; }
        [Column("sec")]             [StringLength(10)]  public string? Sec { get; set; }
        [Column("tert")]            [StringLength(10)]  public string? Tert { get; set; }
        [Column("topoil")]          [StringLength(10)]  public string? TopOil { get; set; }
        [Column("primWindRise")]     [StringLength(20)]  public string? PrimWindRise { get; set; }
        [Column("secWindRise")]      [StringLength(20)]  public string? SecWindRise { get; set; }
        [Column("tertWindRise")]     [StringLength(20)]  public string? TertWindRise { get; set; }
        [Column("Guarantee")]        [StringLength(20)]  public string? Guarantee { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Trt_image  (cooling-curve graph images — note capital T)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("Trt_image")]
    public class TrtImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]      [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("llkey")]       [StringLength(200)] public string? LlKey { get; set; }
        [Column("image")]                           public byte[]? Image { get; set; }
        [Column("coolc")]       [StringLength(200)] public string? CoolC { get; set; }
        [Column("cool_type")]   [StringLength(200)] public string? CoolType { get; set; }
        [Column("phase")]       [StringLength(150)] public string? Phase { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // trt_UploadImage  (user-uploaded test photos — note capital U)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("trt_UploadImage")]
    public class TrtUploadImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]          [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("llkey")]           [StringLength(50)]  public string? LlKey { get; set; }
        [Column("fileName")]        [StringLength(50)]  public string? FileName { get; set; }
        [Column("AddedDate")]                           public DateTime? AddedDate { get; set; }
        [Column("UploadedImage")]                       public byte[]? UploadedImage { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // trtest  (TRT test tracking index)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("trtest")]
    public class TrTest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("tr_id")]                               public float?  TrId { get; set; }
        [Column("tr_conid")]                            public float?  TrConId { get; set; }
        [Column("tr_index")]                            public float?  TrIndex { get; set; }
        [Column("tr_woid")]     [StringLength(250)]     public string? TrWoId { get; set; }
        [Column("tr_srno")]     [StringLength(50)]      public string? TrSrNo { get; set; }
        [Column("testdate")]                            public DateTime? TestDate { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // shrt_trt_header  (short-run TRT header for RDLS reports)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("shrt_trt_header")]
    public class ShrtTrtHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]              [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("wind_supp")]           [StringLength(50)]  public string? WindSupp { get; set; }
        [Column("wind_short_cir")]      [StringLength(50)]  public string? WindShortCir { get; set; }
        [Column("cool_type")]           [StringLength(50)]  public string? CoolType { get; set; }
        [Column("rcurr")]               [StringLength(50)]  public string? RCurr { get; set; }
        [Column("mnll")]                [StringLength(50)]  public string? Mnll { get; set; }
        [Column("mll")]                 [StringLength(50)]  public string? Mll { get; set; }
        [Column("tll")]                 [StringLength(50)]  public string? Tll { get; set; }
        [Column("tcp")]                 [StringLength(50)]  public string? Tcp { get; set; }
        [Column("ptr")]                 [StringLength(50)]  public string? Ptr { get; set; }
        [Column("ctr")]                 [StringLength(50)]  public string? Ctr { get; set; }
        [Column("int1")]                [StringLength(50)]  public string? Int1 { get; set; }
        [Column("sym_gv")]              [StringLength(50)]  public string? SymGv { get; set; }
        [Column("gv_rating")]           [StringLength(50)]  public string? GvRating { get; set; }
        [Column("ll_key")]              [StringLength(50)]  public string? LlKey { get; set; }
        [Column("wlflag")]                                  public float?  WlFlag { get; set; }
        [Column("factor")]                                  public double? Factor { get; set; }
        [Column("wo")]                                      public float?  Wo { get; set; }
        [Column("wh1")]                 [StringLength(50)]  public string? Wh1 { get; set; }
        [Column("wh2")]                 [StringLength(50)]  public string? Wh2 { get; set; }
        [Column("wh3")]                 [StringLength(50)]  public string? Wh3 { get; set; }
        [Column("wh4")]                 [StringLength(50)]  public string? Wh4 { get; set; }
        [Column("cool_flag")]           [StringLength(50)]  public string? CoolFlag { get; set; }
        [Column("tfrq")]                                    public float?  TFrq { get; set; }
        [Column("totr")]                [StringLength(50)]  public string? Totr { get; set; }
        [Column("mwtr")]                [StringLength(50)]  public string? Mwtr { get; set; }
        [Column("hstr")]                [StringLength(50)]  public string? Hstr { get; set; }
        [Column("cool")]                [StringLength(50)]  public string? Cool { get; set; }
        [Column("rating")]              [StringLength(50)]  public string? Rating { get; set; }
        [Column("hflag")]                                   public float?  HFlag { get; set; }
        [Column("testdate")]                                public DateTime? TestDate { get; set; }
        [Column("otres")]               [StringLength(50)]  public string? OtRes { get; set; }
        [Column("otres1")]              [StringLength(50)]  public string? OtRes1 { get; set; }
        [Column("wtres")]               [StringLength(50)]  public string? WtRes { get; set; }
        [Column("wtres1")]              [StringLength(50)]  public string? WtRes1 { get; set; }
        [Column("hotres")]              [StringLength(50)]  public string? HotRes { get; set; }
        [Column("hotres1")]             [StringLength(50)]  public string? HotRes1 { get; set; }
        [Column("dry")]                 [StringLength(10)]  public string? Dry { get; set; }
        [Column("otres2")]              [StringLength(50)]  public string? OtRes2 { get; set; }
        [Column("wtres2")]              [StringLength(50)]  public string? WtRes2 { get; set; }
        [Column("hotres2")]             [StringLength(50)]  public string? HotRes2 { get; set; }
        [Column("dual")]                [StringLength(50)]  public string? Dual { get; set; }
        [Column("ptrctrpa")]                                public bool?   PtrCtrPa { get; set; }
        [Column("w2meter")]                                 public bool?   W2Meter { get; set; }
        [Column("hsfact")]                                  public double? HsFact { get; set; }
        [Column("shutdown1")]           [StringLength(150)] public string? Shutdown1 { get; set; }
        [Column("shutdown2")]           [StringLength(150)] public string? Shutdown2 { get; set; }
        [Column("shutdown3")]           [StringLength(150)] public string? Shutdown3 { get; set; }
        [Column("coolerbit")]                               public bool?   CoolerBit { get; set; }
        [Column("wtype")]               [StringLength(20)]  public string? WType { get; set; }
        [Column("ptrctrflag")]                              public bool?   PtrCtrFlag { get; set; }
        [Column("ChkT4")]                                   public bool?   ChkT4 { get; set; }
        [Column("Radiators")]                               public int?    Radiators { get; set; }
        [Column("Fans")]                                    public int?    Fans { get; set; }
        [Column("ChkT3")]                                   public bool?   ChkT3 { get; set; }
        [Column("FlagFrm")]             [StringLength(50)]  public string? FlagFrm { get; set; }
        [Column("AcceptanceCheck")]                         public bool?   AcceptanceCheck { get; set; }
        [Column("AcceptanceCriteria")]  [StringLength(50)]  public string? AcceptanceCriteria { get; set; }
        [Column("TestPassedCheck")]                         public bool?   TestPassedCheck { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // shrt_trt_detail  (short-run TRT readings for RDLS reports)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("shrt_trt_detail")]
    public class ShrtTrtDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]              [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("time1")]               [StringLength(50)]  public string? Time1 { get; set; }
        [Column("current1")]            [StringLength(50)]  public string? Current1 { get; set; }
        [Column("vrms")]                [StringLength(50)]  public string? Vrms { get; set; }
        [Column("ct1")]                 [StringLength(50)]  public string? Ct1 { get; set; }
        [Column("ct2")]                 [StringLength(50)]  public string? Ct2 { get; set; }
        [Column("ct3")]                 [StringLength(50)]  public string? Ct3 { get; set; }
        [Column("w1")]                  [StringLength(50)]  public string? W1 { get; set; }
        [Column("w2")]                  [StringLength(50)]  public string? W2 { get; set; }
        [Column("w3")]                  [StringLength(50)]  public string? W3 { get; set; }
        [Column("mloss")]               [StringLength(50)]  public string? Mloss { get; set; }
        [Column("mvol")]                [StringLength(50)]  public string? Mvol { get; set; }
        [Column("mcurr")]               [StringLength(50)]  public string? Mcurr { get; set; }
        [Column("t1")]                  [StringLength(50)]  public string? T1 { get; set; }
        [Column("t2")]                  [StringLength(50)]  public string? T2 { get; set; }
        [Column("t3")]                  [StringLength(50)]  public string? T3 { get; set; }
        [Column("cool_inlet_temp1")]    [StringLength(50)]  public string? CoolInletTemp1 { get; set; }
        [Column("cool_outlet_temp1")]   [StringLength(50)]  public string? CoolOutletTemp1 { get; set; }
        [Column("cool_inlet_temp2")]    [StringLength(50)]  public string? CoolInletTemp2 { get; set; }
        [Column("cool_outlet_temp2")]   [StringLength(50)]  public string? CoolOutletTemp2 { get; set; }
        [Column("top_oil_temp")]        [StringLength(50)]  public string? TopOilTemp { get; set; }
        [Column("dty")]                 [StringLength(50)]  public string? Dty { get; set; }
        [Column("wo1")]                 [StringLength(50)]  public string? Wo1 { get; set; }
        [Column("wind_supp")]           [StringLength(50)]  public string? WindSupp { get; set; }
        [Column("wind_short_cir")]      [StringLength(50)]  public string? WindShortCir { get; set; }
        [Column("cool_type")]           [StringLength(50)]  public string? CoolType { get; set; }
        [Column("rcurr")]               [StringLength(50)]  public string? RCurr { get; set; }
        [Column("ll_key")]              [StringLength(50)]  public string? LlKey { get; set; }
        [Column("wo2")]                 [StringLength(50)]  public string? Wo2 { get; set; }
        [Column("wo3")]                 [StringLength(50)]  public string? Wo3 { get; set; }
        [Column("wo4")]                 [StringLength(50)]  public string? Wo4 { get; set; }
        [Column("ptype")]               [StringLength(50)]  public string? PType { get; set; }
        [Column("pindex")]                                  public float?  PIndex { get; set; }
        [Column("pkey")]                [StringLength(50)]  public string? PKey { get; set; }
        [Column("wlflag")]                                  public float?  WlFlag { get; set; }
        [Column("testdate")]                                public DateTime? TestDate { get; set; }
        [Column("dry")]                 [StringLength(10)]  public string? Dry { get; set; }
        [Column("dual")]                [StringLength(50)]  public string? Dual { get; set; }
        [Column("t4")]                  [StringLength(50)]  public string? T4 { get; set; }
        [Column("wo5")]                 [StringLength(50)]  public string? Wo5 { get; set; }
        [Column("wo6")]                 [StringLength(50)]  public string? Wo6 { get; set; }
        [Column("Bottom")]              [StringLength(50)]  public string? Bottom { get; set; }
        [Column("FlagFrm")]             [StringLength(50)]  public string? FlagFrm { get; set; }
        [Column("tavg")]                                    public double? Tavg { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // temp_trt_header  (temperature-determination header for RDLS reports)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("temp_trt_header")]
    public class TempTrtHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]      [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("supp")]        [StringLength(50)]  public string? Supp { get; set; }
        [Column("short")]       [StringLength(50)]  public string? Short { get; set; }
        [Column("cool_type")]   [StringLength(50)]  public string? CoolType { get; set; }
        [Column("rcurr")]       [StringLength(50)]  public string? RCurr { get; set; }
        [Column("mnll")]        [StringLength(50)]  public string? Mnll { get; set; }
        [Column("mll")]         [StringLength(50)]  public string? Mll { get; set; }
        [Column("tll")]         [StringLength(50)]  public string? Tll { get; set; }
        [Column("tcp")]         [StringLength(50)]  public string? Tcp { get; set; }
        [Column("ptr")]         [StringLength(50)]  public string? Ptr { get; set; }
        [Column("ctr")]         [StringLength(50)]  public string? Ctr { get; set; }
        [Column("int1")]        [StringLength(50)]  public string? Int1 { get; set; }
        [Column("sym_gv")]      [StringLength(50)]  public string? SymGv { get; set; }
        [Column("gv_rating")]   [StringLength(50)]  public string? GvRating { get; set; }
        [Column("ll_key")]      [StringLength(50)]  public string? LlKey { get; set; }
        [Column("wlflag")]                          public float?  WlFlag { get; set; }
        [Column("factor")]                          public double? Factor { get; set; }
        [Column("wo")]                              public float?  Wo { get; set; }
        [Column("ofpg")]        [StringLength(50)]  public string? Ofpg { get; set; }
        [Column("heading")]     [StringLength(50)]  public string? Heading { get; set; }
        [Column("pgno")]        [StringLength(50)]  public string? PgNo { get; set; }
        [Column("temp1")]       [StringLength(50)]  public string? Temp1 { get; set; }
        [Column("mf")]          [StringLength(50)]  public string? Mf { get; set; }
        [Column("cool_flag")]   [StringLength(50)]  public string? CoolFlag { get; set; }
        [Column("totr")]        [StringLength(50)]  public string? Totr { get; set; }
        [Column("mwtr")]        [StringLength(50)]  public string? Mwtr { get; set; }
        [Column("hstr")]        [StringLength(50)]  public string? Hstr { get; set; }
        [Column("h1")]          [StringLength(50)]  public string? H1 { get; set; }
        [Column("h2")]          [StringLength(50)]  public string? H2 { get; set; }
        [Column("h3")]          [StringLength(50)]  public string? H3 { get; set; }
        [Column("h4")]          [StringLength(50)]  public string? H4 { get; set; }
        [Column("h5")]          [StringLength(50)]  public string? H5 { get; set; }
        [Column("h6")]          [StringLength(50)]  public string? H6 { get; set; }
        [Column("h7")]          [StringLength(50)]  public string? H7 { get; set; }
        [Column("h8")]          [StringLength(50)]  public string? H8 { get; set; }
        [Column("h9")]          [StringLength(50)]  public string? H9 { get; set; }
        [Column("h10")]         [StringLength(50)]  public string? H10 { get; set; }
        [Column("h11")]         [StringLength(50)]  public string? H11 { get; set; }
        [Column("testdate")]                        public DateTime? TestDate { get; set; }
        [Column("clause")]      [StringLength(250)] public string? Clause { get; set; }
        [Column("testname")]    [StringLength(50)]  public string? TestName { get; set; }
        [Column("approvename")] [StringLength(50)]  public string? ApproveName { get; set; }
        [Column("cname1")]      [StringLength(50)]  public string? CName1 { get; set; }
        [Column("cname2")]      [StringLength(50)]  public string? CName2 { get; set; }
        [Column("custref")]     [StringLength(200)] public string? CustRef { get; set; }
        [Column("workno")]      [StringLength(250)] public string? WorkNo { get; set; }
        [Column("revno")]       [StringLength(50)]  public string? RevNo { get; set; }
        [Column("Field1")]      [StringLength(50)]  public string? Field1 { get; set; }
        [Column("Field2")]      [StringLength(50)]  public string? Field2 { get; set; }
        [Column("City")]        [StringLength(50)]  public string? City { get; set; }
        [Column("testclause")]  [StringLength(250)] public string? TestClause { get; set; }
        [Column("cname3")]      [StringLength(50)]  public string? CName3 { get; set; }
        [Column("cname4")]      [StringLength(50)]  public string? CName4 { get; set; }
        [Column("dual")]        [StringLength(50)]  public string? Dual { get; set; }
        [Column("logo")]                            public byte[]? Logo { get; set; }
        [Column("nocooler")]                        public bool?   NoCooler { get; set; }
        [Column("Radiators")]                       public int?    Radiators { get; set; }
        [Column("Fans")]                            public int?    Fans { get; set; }
        [Column("tapdesg")]     [StringLength(50)]  public string? TapDesg { get; set; }
        [Column("h12")]         [StringLength(50)]  public string? H12 { get; set; }
        [Column("fiber_flag")]  [StringLength(100)] public string? FiberFlag { get; set; }
        [Column("fo1")]         [StringLength(100)] public string? Fo1 { get; set; }
        [Column("fo2")]         [StringLength(100)] public string? Fo2 { get; set; }
        [Column("fo3")]         [StringLength(100)] public string? Fo3 { get; set; }
        [Column("fo4")]         [StringLength(100)] public string? Fo4 { get; set; }
        [Column("fo5")]         [StringLength(100)] public string? Fo5 { get; set; }
        [Column("fo6")]         [StringLength(100)] public string? Fo6 { get; set; }
        [Column("fo7")]         [StringLength(100)] public string? Fo7 { get; set; }
        [Column("fo8")]         [StringLength(100)] public string? Fo8 { get; set; }
        [Column("txtfo")]                           public float?  TxtFo { get; set; }
        [Column("h13")]         [StringLength(50)]  public string? H13 { get; set; }
        [Column("h14")]         [StringLength(50)]  public string? H14 { get; set; }
        [Column("h15")]         [StringLength(50)]  public string? H15 { get; set; }
        [Column("fo9")]         [StringLength(200)] public string? Fo9 { get; set; }
        [Column("fo10")]        [StringLength(200)] public string? Fo10 { get; set; }
        [Column("fo11")]        [StringLength(200)] public string? Fo11 { get; set; }
        [Column("fo12")]        [StringLength(200)] public string? Fo12 { get; set; }
        [Column("fo13")]        [StringLength(200)] public string? Fo13 { get; set; }
        [Column("fo14")]        [StringLength(200)] public string? Fo14 { get; set; }
        [Column("fo15")]        [StringLength(200)] public string? Fo15 { get; set; }
        [Column("fo16")]        [StringLength(200)] public string? Fo16 { get; set; }
        [Column("YrlyAvgTmp")]                      public float?  YrlyAvgTmp { get; set; }
        [Column("MB1")]         [StringLength(100)] public string? MB1 { get; set; }
        [Column("MB2")]         [StringLength(100)] public string? MB2 { get; set; }
        [Column("CB1")]         [StringLength(100)] public string? CB1 { get; set; }
        [Column("CB2")]         [StringLength(100)] public string? CB2 { get; set; }
        [Column("CB3")]         [StringLength(100)] public string? CB3 { get; set; }
        [Column("w_i1")]        [StringLength(50)]  public string? WI1 { get; set; }
        [Column("w_i2")]        [StringLength(50)]  public string? WI2 { get; set; }
        [Column("w_o1")]        [StringLength(50)]  public string? WO1 { get; set; }
        [Column("w_o2")]        [StringLength(50)]  public string? WO2 { get; set; }
        [Column("rcurr1")]      [StringLength(100)] public string? RCurr1 { get; set; }
        [Column("rcurr2")]      [StringLength(100)] public string? RCurr2 { get; set; }
        [Column("rvol1")]       [StringLength(100)] public string? RVol1 { get; set; }
        [Column("rvol2")]       [StringLength(100)] public string? RVol2 { get; set; }
        [Column("h16")]         [StringLength(50)]  public string? H16 { get; set; }
        [Column("h17")]         [StringLength(50)]  public string? H17 { get; set; }
        [Column("h18")]         [StringLength(50)]  public string? H18 { get; set; }
        [Column("h19")]         [StringLength(100)] public string? H19 { get; set; }
        [Column("h20")]         [StringLength(100)] public string? H20 { get; set; }
        [Column("h155")]        [StringLength(50)]  public string? H155 { get; set; }

        // Winding names (HV, LV, ...) for the Temperature Determination (trt_detHeader) report.
        // Written only by Tab-3 Print; kept separate from h1..h6, which Save fills with
        // Tab-1 reading-grid captions (t1, t2, ...).
        [Column("wind_h1")]     [StringLength(50)]  public string? WindH1 { get; set; }
        [Column("wind_h2")]     [StringLength(50)]  public string? WindH2 { get; set; }
        [Column("wind_h3")]     [StringLength(50)]  public string? WindH3 { get; set; }
        [Column("wind_h4")]     [StringLength(50)]  public string? WindH4 { get; set; }
        [Column("wind_h5")]     [StringLength(50)]  public string? WindH5 { get; set; }
        [Column("wind_h6")]     [StringLength(50)]  public string? WindH6 { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // temp_trt_det  (temperature-determination rows for RDLS reports)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("temp_trt_det")]
    public class TempTrtDet
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]      [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("F1")]          [StringLength(50)]  public string? F1 { get; set; }
        [Column("F2")]          [StringLength(255)] public string? F2 { get; set; }
        [Column("F3")]          [StringLength(50)]  public string? F3 { get; set; }
        [Column("F4")]          [StringLength(50)]  public string? F4 { get; set; }
        [Column("F5")]          [StringLength(50)]  public string? F5 { get; set; }
        [Column("F6")]          [StringLength(50)]  public string? F6 { get; set; }
        [Column("F7")]          [StringLength(50)]  public string? F7 { get; set; }
        [Column("F8")]          [StringLength(50)]  public string? F8 { get; set; }
        [Column("F9")]          [StringLength(50)]  public string? F9 { get; set; }
        [Column("F10")]         [StringLength(50)]  public string? F10 { get; set; }
        [Column("F11")]         [StringLength(50)]  public string? F11 { get; set; }
        [Column("F12")]         [StringLength(50)]  public string? F12 { get; set; }
        [Column("F13")]         [StringLength(50)]  public string? F13 { get; set; }
        [Column("F14")]         [StringLength(50)]  public string? F14 { get; set; }
        [Column("F15")]         [StringLength(50)]  public string? F15 { get; set; }
        [Column("ptype")]       [StringLength(50)]  public string? PType { get; set; }
        [Column("pindex")]                          public float?  PIndex { get; set; }
        [Column("t1")]          [StringLength(50)]  public string? T1 { get; set; }
        [Column("t2")]          [StringLength(50)]  public string? T2 { get; set; }
        [Column("t3")]          [StringLength(50)]  public string? T3 { get; set; }
        [Column("sd")]          [StringLength(50)]  public string? Sd { get; set; }
        [Column("term")]        [StringLength(50)]  public string? Term { get; set; }
        [Column("testdate")]                        public DateTime? TestDate { get; set; }
        [Column("clause")]      [StringLength(250)] public string? Clause { get; set; }
        [Column("testname")]    [StringLength(50)]  public string? TestName { get; set; }
        [Column("approvename")] [StringLength(50)]  public string? ApproveName { get; set; }
        [Column("cname1")]      [StringLength(50)]  public string? CName1 { get; set; }
        [Column("cname2")]      [StringLength(50)]  public string? CName2 { get; set; }
        [Column("custref")]     [StringLength(200)] public string? CustRef { get; set; }
        [Column("workno")]      [StringLength(250)] public string? WorkNo { get; set; }
        [Column("revno")]       [StringLength(50)]  public string? RevNo { get; set; }
        [Column("Field1")]      [StringLength(50)]  public string? Field1 { get; set; }
        [Column("Field2")]      [StringLength(50)]  public string? Field2 { get; set; }
        [Column("City")]        [StringLength(50)]  public string? City { get; set; }
        [Column("testclause")]  [StringLength(250)] public string? TestClause { get; set; }
        [Column("result")]      [StringLength(50)]  public string? Result { get; set; }
        [Column("cname3")]      [StringLength(50)]  public string? CName3 { get; set; }
        [Column("cname4")]      [StringLength(50)]  public string? CName4 { get; set; }
        [Column("logo")]                            public byte[]? Logo { get; set; }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // temp_trt_detail  (extended temperature-determination detail for RDLS)
    // ──────────────────────────────────────────────────────────────────────────
    [Table("temp_trt_detail")]
    public class TempTrtDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("MainId")]                                  public int?    MainId { get; set; }
        [Column("LotId")]                                   public int?    LotId { get; set; }
        [Column("trsrno")]      [StringLength(50)]  public string? TrSrNo { get; set; }
        [Column("F1")]          [StringLength(50)]  public string? F1 { get; set; }
        [Column("F2")]          [StringLength(50)]  public string? F2 { get; set; }
        [Column("F3")]          [StringLength(50)]  public string? F3 { get; set; }
        [Column("F4")]          [StringLength(50)]  public string? F4 { get; set; }
        [Column("F5")]          [StringLength(50)]  public string? F5 { get; set; }
        [Column("F6")]          [StringLength(50)]  public string? F6 { get; set; }
        [Column("F7")]          [StringLength(50)]  public string? F7 { get; set; }
        [Column("F8")]          [StringLength(50)]  public string? F8 { get; set; }
        [Column("F9")]          [StringLength(50)]  public string? F9 { get; set; }
        [Column("F10")]         [StringLength(50)]  public string? F10 { get; set; }
        [Column("F11")]         [StringLength(50)]  public string? F11 { get; set; }
        [Column("F12")]         [StringLength(50)]  public string? F12 { get; set; }
        [Column("F13")]         [StringLength(50)]  public string? F13 { get; set; }
        [Column("F14")]         [StringLength(50)]  public string? F14 { get; set; }
        [Column("F15")]         [StringLength(50)]  public string? F15 { get; set; }
        [Column("ptype")]       [StringLength(50)]  public string? PType { get; set; }
        [Column("pindex")]                          public float?  PIndex { get; set; }
        [Column("sd")]          [StringLength(50)]  public string? Sd { get; set; }
        [Column("term")]        [StringLength(50)]  public string? Term { get; set; }
        [Column("F16")]         [StringLength(50)]  public string? F16 { get; set; }
        [Column("F17")]         [StringLength(50)]  public string? F17 { get; set; }
        [Column("F18")]         [StringLength(50)]  public string? F18 { get; set; }
        [Column("F19")]         [StringLength(50)]  public string? F19 { get; set; }
        [Column("testdate")]                        public DateTime? TestDate { get; set; }
        [Column("clause")]      [StringLength(250)] public string? Clause { get; set; }
        [Column("testname")]    [StringLength(50)]  public string? TestName { get; set; }
        [Column("approvename")] [StringLength(50)]  public string? ApproveName { get; set; }
        [Column("cname1")]      [StringLength(50)]  public string? CName1 { get; set; }
        [Column("cname2")]      [StringLength(50)]  public string? CName2 { get; set; }
        [Column("custref")]     [StringLength(200)] public string? CustRef { get; set; }
        [Column("workno")]      [StringLength(250)] public string? WorkNo { get; set; }
        [Column("revno")]       [StringLength(50)]  public string? RevNo { get; set; }
        [Column("cname3")]      [StringLength(50)]  public string? CName3 { get; set; }
        [Column("cname4")]      [StringLength(50)]  public string? CName4 { get; set; }
        [Column("logo")]                            public byte[]? Logo { get; set; }
        [Column("ft4")]         [StringLength(50)]  public string? Ft4 { get; set; }
        [Column("fo1")]         [StringLength(100)] public string? Fo1 { get; set; }
        [Column("fo2")]         [StringLength(100)] public string? Fo2 { get; set; }
        [Column("fo3")]         [StringLength(100)] public string? Fo3 { get; set; }
        [Column("fo4")]         [StringLength(100)] public string? Fo4 { get; set; }
        [Column("fo5")]         [StringLength(100)] public string? Fo5 { get; set; }
        [Column("fo6")]         [StringLength(100)] public string? Fo6 { get; set; }
        [Column("fo7")]         [StringLength(100)] public string? Fo7 { get; set; }
        [Column("fo8")]         [StringLength(100)] public string? Fo8 { get; set; }
        [Column("fo9")]         [StringLength(200)] public string? Fo9 { get; set; }
        [Column("fo10")]        [StringLength(200)] public string? Fo10 { get; set; }
        [Column("fo11")]        [StringLength(200)] public string? Fo11 { get; set; }
        [Column("fo12")]        [StringLength(200)] public string? Fo12 { get; set; }
        [Column("fo13")]        [StringLength(200)] public string? Fo13 { get; set; }
        [Column("fo14")]        [StringLength(200)] public string? Fo14 { get; set; }
        [Column("fo15")]        [StringLength(200)] public string? Fo15 { get; set; }
        [Column("fo16")]        [StringLength(200)] public string? Fo16 { get; set; }
        [Column("MB1")]         [StringLength(100)] public string? MB1 { get; set; }
        [Column("MB2")]         [StringLength(100)] public string? MB2 { get; set; }
        [Column("CB1")]         [StringLength(100)] public string? CB1 { get; set; }
        [Column("CB2")]         [StringLength(100)] public string? CB2 { get; set; }
        [Column("CB3")]         [StringLength(100)] public string? CB3 { get; set; }
        [Column("w_i1")]        [StringLength(50)]  public string? WI1 { get; set; }
        [Column("w_i2")]        [StringLength(50)]  public string? WI2 { get; set; }
        [Column("w_o1")]        [StringLength(50)]  public string? WO1 { get; set; }
        [Column("w_o2")]        [StringLength(50)]  public string? WO2 { get; set; }
        [Column("fTopOil2")]    [StringLength(50)]  public string? FTopOil2 { get; set; }
        [Column("fTopOil3")]    [StringLength(50)]  public string? FTopOil3 { get; set; }
        [Column("TopOilAvg")]   [StringLength(50)]  public string? TopOilAvg { get; set; }
        [Column("F20")]         [StringLength(50)]  public string? F20 { get; set; }
        [Column("F21")]         [StringLength(50)]  public string? F21 { get; set; }
        [Column("F22")]         [StringLength(50)]  public string? F22 { get; set; }
        [Column("f23")]         [StringLength(100)] public string? F23 { get; set; }
        [Column("f24")]         [StringLength(100)] public string? F24 { get; set; }
        [Column("F205")]        [StringLength(50)]  public string? F205 { get; set; }
    }
}
