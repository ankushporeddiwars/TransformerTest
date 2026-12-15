-- Fix design templates saved while TransformerDesign had the CT dropdown lists swapped.
-- Old (buggy) TransformerDesign bound:  cmbCTRatio -> 'CTLoadLoss',  cmbCTRatioLoadLoss -> 'CT'
-- Correct mapping (NewTransformerForm / TransformerTestingForm):
--                                        CTRatio    -> 'CT',          CTRatioLoadLoss    -> 'CTLoadLoss'
-- This swaps the two columns only on rows that still hold the swapped Ids, so it is safe to re-run.

-- 1) Preview the rows that will change
SELECT d.DesignId, d.TemplateName,
       d.CTRatio,         ct1.Category AS CTRatioCategory,         ct1.Value AS CTRatioValue,
       d.CTRatioLoadLoss, ct2.Category AS CTRatioLoadLossCategory, ct2.Value AS CTRatioLoadLossValue
FROM   DesignDataEntities d
LEFT JOIN MasterData ct1 ON ct1.Id = d.CTRatio
LEFT JOIN MasterData ct2 ON ct2.Id = d.CTRatioLoadLoss
WHERE  (d.CTRatio IS NOT NULL OR d.CTRatioLoadLoss IS NOT NULL)
  AND  (d.CTRatio         IS NULL OR d.CTRatio         = 0 OR ct1.Category = 'CTLoadLoss')
  AND  (d.CTRatioLoadLoss IS NULL OR d.CTRatioLoadLoss = 0 OR ct2.Category = 'CT')
  AND  (ct1.Category = 'CTLoadLoss' OR ct2.Category = 'CT');

-- 2) Swap (review the preview first)
BEGIN TRAN;

UPDATE d
SET    d.CTRatio         = d.CTRatioLoadLoss,
       d.CTRatioLoadLoss = d.CTRatio
FROM   DesignDataEntities d
LEFT JOIN MasterData ct1 ON ct1.Id = d.CTRatio
LEFT JOIN MasterData ct2 ON ct2.Id = d.CTRatioLoadLoss
WHERE  (d.CTRatio IS NOT NULL OR d.CTRatioLoadLoss IS NOT NULL)
  AND  (d.CTRatio         IS NULL OR d.CTRatio         = 0 OR ct1.Category = 'CTLoadLoss')
  AND  (d.CTRatioLoadLoss IS NULL OR d.CTRatioLoadLoss = 0 OR ct2.Category = 'CT')
  AND  (ct1.Category = 'CTLoadLoss' OR ct2.Category = 'CT');

SELECT @@ROWCOUNT AS RowsSwapped;

-- COMMIT TRAN;   -- run after checking RowsSwapped matches the preview
-- ROLLBACK TRAN; -- otherwise
