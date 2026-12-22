-- Diagnostic: why trt_det subreport shows t1/t2 instead of HV/LV.
-- Set the four values below to the design you are printing in the combined (TAT) report.
DECLARE @srno   nvarchar(50) = 'YOUR_SERIAL_NO';
DECLARE @mainid int          = 0;   -- customer MainId
DECLARE @lotid  int          = 0;   -- lot selected in Report Selection
DECLARE @llkey  nvarchar(50) = 'YOUR_TEST_KEY';

-- 1. Were the new columns created? (expects 6 rows; 0 rows = migration did not run / old build)
SELECT name FROM sys.columns
WHERE object_id = OBJECT_ID('temp_trt_header') AND name LIKE 'wind_h%';

-- 2. All header rows for this serial no. (any lot/key) - look for duplicates or a different LotId/ll_key
SELECT Id, MainId, LotId, trsrno, '[' + ll_key + ']' AS ll_key,
       h1, h2, wind_h1, wind_h2
FROM temp_trt_header
WHERE trsrno = @srno
ORDER BY MainId, LotId, ll_key, Id;

-- 3. Exactly what the report reads
SELECT TOP 5 d.F1, h.Id AS header_id, h.h1, h.h2, h.wind_h1, h.wind_h2,
       COALESCE(NULLIF(h.wind_h1, ''), h.h1) AS report_h1,
       COALESCE(NULLIF(h.wind_h2, ''), h.h2) AS report_h2
FROM temp_trt_det d
INNER JOIN temp_trt_header h ON h.trsrno = d.trsrno AND h.ll_key = d.workno
WHERE h.trsrno = @srno AND h.MainId = @mainid AND h.LotId = @lotid AND h.ll_key = @llkey
ORDER BY CAST(d.cname4 AS int);
