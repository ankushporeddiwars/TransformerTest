using System.Collections;

namespace Transformer
{
    public static class GlobalState
    {
        public static int BulkMainID { get; set; }
        public static int LotId { get; set; }
        public static Hashtable htauto = new Hashtable();
        public static int _TestNo2 = 0;
        public static int _TestNo1 = 0;
        public static double _TapNo1 = 0;
        public static double _TapNo2 = 0;
        public static bool RTDMsgDisplay = false;
        public static int RTDMsgDisplayMsg = 0;
        public static bool VoltagePageLoadCalled = false;
        public static bool voltagecompleted = false;
        public static bool IOVTPageLoadCalled = false;
        public static bool IOVComplted = false;
        public static bool HVCompleted = false;
        public static bool hvmsgtrue = false;
        public static bool _HVTrip = false;
        public static bool _LVTrip = false;
        public static bool _nlltrip = false;
        public static bool vbtrip = false;
        public static bool _indvoltrip_vol = false;
        public static bool _indvoltrip_cur = false;
        public static bool _lltrip = false;
        public static string SerialNo;
        public static string SerialNo1;
        public static string UpdatedReportNo { get; set; } = string.Empty;
    }
}
