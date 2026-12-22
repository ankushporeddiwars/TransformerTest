-- Adds winding-name columns (HV, LV, ...) to temp_trt_header for the
-- Temperature Determination (trt_detHeader) report.
-- Same as EF migration 20261222100000_AddWindingHeadersToTempTrtHeader; safe to run more than once.
-- Existing rows keep NULL and the report falls back to h1..h6.

IF COL_LENGTH('temp_trt_header', 'wind_h1') IS NULL ALTER TABLE temp_trt_header ADD wind_h1 nvarchar(50) NULL;
IF COL_LENGTH('temp_trt_header', 'wind_h2') IS NULL ALTER TABLE temp_trt_header ADD wind_h2 nvarchar(50) NULL;
IF COL_LENGTH('temp_trt_header', 'wind_h3') IS NULL ALTER TABLE temp_trt_header ADD wind_h3 nvarchar(50) NULL;
IF COL_LENGTH('temp_trt_header', 'wind_h4') IS NULL ALTER TABLE temp_trt_header ADD wind_h4 nvarchar(50) NULL;
IF COL_LENGTH('temp_trt_header', 'wind_h5') IS NULL ALTER TABLE temp_trt_header ADD wind_h5 nvarchar(50) NULL;
IF COL_LENGTH('temp_trt_header', 'wind_h6') IS NULL ALTER TABLE temp_trt_header ADD wind_h6 nvarchar(50) NULL;
GO
