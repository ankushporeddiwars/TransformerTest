-- One-design data fix for the Temperature Determination (trt_det / trt_detHeader) report:
--   1. LV resistance rows stored in milli-ohm -> convert to ohm (÷1000)
--   2. Column headers h1/h2 show t1/t2 -> set winding names HV / LV (wind_h1 / wind_h2)
--
-- Column map: F4 = first winding column (HV), F5 = second (LV). Check with STEP 0 first.
-- Runs inside a transaction and ROLLS BACK by default. Change the last line to COMMIT
-- only after the preview in STEP 3 looks right.
-- Run it ONCE: running the ÷1000 again would divide the value a second time
-- (the guard below skips values that are already < 1, which covers normal LV milli-ohm data).

DECLARE @srno   nvarchar(50) = 'YOUR_SERIAL_NO';
DECLARE @mainid int          = 0;
DECLARE @lotid  int          = 0;
DECLARE @llkey  nvarchar(50) = 'YOUR_TEST_KEY';

-- STEP 0: current values (confirm F5 is LV and holds 29.78 / 33.010140)
SELECT Id, cname4, F1, F2, F3, F4, F5
FROM temp_trt_det
WHERE trsrno = @srno AND MainId = @mainid AND LotId = @lotid AND workno = @llkey
  AND (F2 LIKE 'Reference Cold Resistance%' OR F2 LIKE 'Winding Resis. at Shut down%')
ORDER BY CAST(cname4 AS int);

BEGIN TRAN;

-- STEP 1: LV (F5) resistance rows milli-ohm -> ohm
UPDATE temp_trt_det
SET F5 = CONVERT(nvarchar(50),
             CAST(TRY_CAST(F5 AS float) / 1000.0 AS decimal(18, 8)))
WHERE trsrno = @srno AND MainId = @mainid AND LotId = @lotid AND workno = @llkey
  AND (F2 LIKE 'Reference Cold Resistance%' OR F2 LIKE 'Winding Resis. at Shut down%')
  AND TRY_CAST(F5 AS float) >= 1;          -- guard: skip if already converted

-- STEP 2: winding-name headers (needs the wind_h columns from the new build's migration)
UPDATE temp_trt_header
SET wind_h1 = 'HV', wind_h2 = 'LV'
WHERE trsrno = @srno AND MainId = @mainid AND LotId = @lotid AND ll_key = @llkey;

-- STEP 3: preview what the report will read
SELECT d.cname4, d.F2, d.F4, d.F5,
       COALESCE(NULLIF(h.wind_h1, ''), h.h1) AS h1,
       COALESCE(NULLIF(h.wind_h2, ''), h.h2) AS h2
FROM temp_trt_det d
INNER JOIN temp_trt_header h ON h.trsrno = d.trsrno AND h.ll_key = d.workno
WHERE h.trsrno = @srno AND h.MainId = @mainid AND h.LotId = @lotid AND h.ll_key = @llkey
ORDER BY CAST(d.cname4 AS int);

ROLLBACK;   -- change to COMMIT when STEP 3 looks correct
