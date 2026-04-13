
-- ── 1. KPI Criterion catalogue (written once, owned by ops team) ──────────────
CREATE TABLE kpi_criterion (
    Id          INT           IDENTITY(1,1) PRIMARY KEY,
    Service     NVARCHAR(20)  NOT NULL,          -- 'SEA_AIR' | 'CROSS_BORDER'
    SectionGroup NVARCHAR(100) NOT NULL,          -- 'On-time Shipment Clearing' | 'Accuracy'
    Category    NVARCHAR(200) NOT NULL,           -- 'On-time Customs clearance'
    SubLabel    NVARCHAR(500) NULL,               -- NULL = this row IS the category summary
    KpiDays     NVARCHAR(20)  NULL,               -- '3', '0.5 Hrs.', 'Hit/Missed', NULL
    TargetKpi   NVARCHAR(10)  NULL,               -- '98%', '100%'
    SortOrder   SMALLINT      NOT NULL DEFAULT 0,
    IsActive    BIT           NOT NULL DEFAULT 1,

    INDEX IX_kpi_criterion_service (Service, SortOrder)
);

-- ── 2. KPI Entry header (one per customer / service / month / year) ───────────
CREATE TABLE kpi_entry (
    Id          INT           IDENTITY(1,1) PRIMARY KEY,
    CustomerId  NVARCHAR(100) NOT NULL,
    Service     NVARCHAR(20)  NOT NULL,           -- 'SEA_AIR' | 'CROSS_BORDER'
    Month       TINYINT       NOT NULL,            -- 1-12  (was 'JAN' string)
    Year        SMALLINT      NOT NULL,
    SubmittedBy NVARCHAR(200) NOT NULL,
    SubmittedAt DATETIME      NOT NULL,

    CONSTRAINT UQ_kpi_entry UNIQUE (CustomerId, Service, Month, Year),
    INDEX IX_kpi_entry_customer (CustomerId, Year, Month)
);

-- ── 3. KPI Entry items (one per criterion per entry) ─────────────────────────
CREATE TABLE kpi_entry_item (
    Id              INT           IDENTITY(1,1) PRIMARY KEY,
    KpiEntryId      INT           NOT NULL REFERENCES kpi_entry(Id) ON DELETE CASCADE,
    KpiCriterionId  INT           NOT NULL REFERENCES kpi_criterion(Id),
    Total           INT           NULL,
    Missed          INT           NULL,
    Pct             DECIMAL(5,2)  NULL,            -- stored for display; computed on insert

    CONSTRAINT UQ_kpi_entry_item UNIQUE (KpiEntryId, KpiCriterionId),
    INDEX IX_kpi_entry_item_entry (KpiEntryId)
);




-- ============================================================
--  KPI Seed v2  –  Mead Johnson  (JAN/FEB/MAR 2026)
--  New 3-table structure: kpi_criterion / kpi_entry / kpi_entry_item
--  kpi_entry.Month   = TINYINT  (1=JAN … 12=DEC)
--  kpi_entry_item    uses KpiCriterionId FK (no SectionName/Label)
--
--  CriterionId map
--    SEA_AIR      :  1 – 35
--    CROSS_BORDER : 36 – 66
--
--  Run against: one_database
-- ============================================================

-- ─── Clean existing seed data (safe to re-run) ────────────
DELETE FROM kpi_entry_item
WHERE KpiEntryId IN (
    SELECT Id FROM kpi_entry
    WHERE  CustomerId = 'MEADJOHNSONNUTRITION(THAILAND)LTD'
);
DELETE FROM kpi_entry
WHERE CustomerId = 'MEADJOHNSONNUTRITION(THAILAND)LTD';

-- ─── kpi_entry ────────────────────────────────────────────
SET IDENTITY_INSERT kpi_entry ON;
INSERT INTO kpi_entry (Id, CustomerId,                           Service,        Month, Year, SubmittedBy, SubmittedAt)
VALUES
(1, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'SEA_AIR',      1, 2026, 'system', '2026-02-01'),
(2, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'SEA_AIR',      2, 2026, 'system', '2026-03-01'),
(3, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'SEA_AIR',      3, 2026, 'system', '2026-04-01'),
(4, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'CROSS_BORDER', 1, 2026, 'system', '2026-02-01'),
(5, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'CROSS_BORDER', 2, 2026, 'system', '2026-03-01'),
(6, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'CROSS_BORDER', 3, 2026, 'system', '2026-04-01');
SET IDENTITY_INSERT kpi_entry OFF;

-- ─── kpi_entry_item ───────────────────────────────────────
SET IDENTITY_INSERT kpi_entry_item ON;

-- ════════════════════════════════════════════════════════════
--  Entry 1 – SEA_AIR  JAN 2026  (CriterionId 1-35)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
--   Id   EntryId  CriterionId  Total  Missed    Pct
-- On-time Customs clearance
(  1,   1,  1,   88,   NULL, 100.00),  -- category
(  2,   1,  2,   79,   NULL, 100.00),  -- Sea Import FCL
(  3,   1,  3,   79,   NULL, 100.00),  -- Sea Import FCL Actual
(  4,   1,  4,    2,   NULL, 100.00),  -- Sea Import LCL
(  5,   1,  5,    2,   NULL, 100.00),  -- Sea Import LCL Actual
(  6,   1,  6,    9,   NULL, 100.00),  -- Air Import
(  7,   1,  7,    9,   NULL, 100.00),  -- Air Import Actual
-- On time arrival at W/H vs slot time
(  8,   1,  8,  156,      9,  94.00),  -- category
(  9,   1,  9,   77,      4,  95.00),  -- Sea Export Container
( 10,   1, 10,   77,      4,  95.00),  -- Sea Export Container Actual
( 11,   1, 11,   79,     16,  80.00),  -- Sea Import Container
( 12,   1, 12,   79,      5,  94.00),  -- Sea Import Container Actual
-- On-time Billing
( 13,   1, 13,   87,      1,  99.00),  -- category
( 14,   1, 14,   50,   NULL, 100.00),  -- Sea Import
( 15,   1, 15,   28,      1,  96.00),  -- Sea Export
( 16,   1, 16,    9,   NULL, 100.00),  -- Air Import
( 17,   1, 17, NULL,   NULL,   NULL),  -- Air Export
-- Return entry under BIS19/Status 04 on time
( 18,   1, 18, NULL,   NULL,   NULL),  -- category
( 19,   1, 19, NULL,   NULL,   NULL),  -- Sea Export Entry
( 20,   1, 20, NULL,   NULL,   NULL),  -- Air Export Entry
-- Refund Import duty on time
( 21,   1, 21, NULL,   NULL,   NULL),  -- category
( 22,   1, 22, NULL,   NULL,   NULL),  -- Re-Export Sea Import
-- Communication and Solution response
( 23,   1, 23, NULL,   NULL,   NULL),  -- category
( 24,   1, 24, NULL,   NULL,   NULL),  -- Urgently case
( 25,   1, 25, NULL,   NULL,   NULL),  -- Normally case
-- Billing Accuracy
( 26,   1, 26,   78,      1,  99.00),  -- category
( 27,   1, 27,   50,   NULL, 100.00),  -- Sea Import
( 28,   1, 28,   28,      1,  96.00),  -- Sea Export
( 29,   1, 29, NULL,   NULL,   NULL),  -- Air Import
( 30,   1, 30, NULL,   NULL,   NULL),  -- Air Export
-- Draft customs entry accuracy
( 31,   1, 31,   64,   NULL, 100.00),  -- category
( 32,   1, 32,   23,   NULL, 100.00),  -- Sea Import Entry
( 33,   1, 33,   23,   NULL, 100.00),  -- Sea Export Entry
( 34,   1, 34,    9,   NULL, 100.00),  -- Air Import Entry
( 35,   1, 35,    9,   NULL, 100.00);  -- Air Export Entry

-- ════════════════════════════════════════════════════════════
--  Entry 2 – SEA_AIR  FEB 2026  (CriterionId 1-35)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
-- On-time Customs clearance
( 36,   2,  1,  108,   NULL, 100.00),
( 37,   2,  2,  100,   NULL, 100.00),
( 38,   2,  3,  100,   NULL, 100.00),
( 39,   2,  4,    2,   NULL, 100.00),
( 40,   2,  5,    2,   NULL, 100.00),
( 41,   2,  6,    6,   NULL, 100.00),
( 42,   2,  7,    6,   NULL, 100.00),
-- On time arrival at W/H vs slot time
( 43,   2,  8,  240,     62,  74.00),
( 44,   2,  9,  140,     15,  89.00),
( 45,   2, 10,  140,     15,  89.00),
( 46,   2, 11,  100,     47,  53.00),
( 47,   2, 12,  100,     47,  53.00),
-- On-time Billing
( 48,   2, 13,   46,      2,  96.00),
( 49,   2, 14,   24,      1,  96.00),
( 50,   2, 15,   16,      1,  94.00),
( 51,   2, 16,    6,   NULL, 100.00),
( 52,   2, 17, NULL,   NULL,   NULL),
-- Return entry under BIS19/Status 04 on time
( 53,   2, 18, NULL,   NULL,   NULL),
( 54,   2, 19, NULL,   NULL,   NULL),
( 55,   2, 20, NULL,   NULL,   NULL),
-- Refund Import duty on time
( 56,   2, 21, NULL,   NULL,   NULL),
( 57,   2, 22, NULL,   NULL,   NULL),
-- Communication and Solution response
( 58,   2, 23, NULL,   NULL,   NULL),
( 59,   2, 24, NULL,   NULL,   NULL),
( 60,   2, 25, NULL,   NULL,   NULL),
-- Billing Accuracy
( 61,   2, 26,   40,      2,  95.00),
( 62,   2, 27,   24,      1,  96.00),
( 63,   2, 28,   16,      1,  94.00),
( 64,   2, 29, NULL,   NULL,   NULL),
( 65,   2, 30, NULL,   NULL,   NULL),
-- Draft customs entry accuracy
( 66,   2, 31,  100,      1,  99.00),
( 67,   2, 32,   37,   NULL, 100.00),
( 68,   2, 33,   57,   NULL, 100.00),
( 69,   2, 34,    6,      1,  83.00),
( 70,   2, 35, NULL,   NULL,   NULL);

-- ════════════════════════════════════════════════════════════
--  Entry 3 – SEA_AIR  MAR 2026  (no data yet — all NULL)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
( 71,   3,  1, NULL, NULL, NULL),
( 72,   3,  2, NULL, NULL, NULL),
( 73,   3,  3, NULL, NULL, NULL),
( 74,   3,  4, NULL, NULL, NULL),
( 75,   3,  5, NULL, NULL, NULL),
( 76,   3,  6, NULL, NULL, NULL),
( 77,   3,  7, NULL, NULL, NULL),
( 78,   3,  8, NULL, NULL, NULL),
( 79,   3,  9, NULL, NULL, NULL),
( 80,   3, 10, NULL, NULL, NULL),
( 81,   3, 11, NULL, NULL, NULL),
( 82,   3, 12, NULL, NULL, NULL),
( 83,   3, 13, NULL, NULL, NULL),
( 84,   3, 14, NULL, NULL, NULL),
( 85,   3, 15, NULL, NULL, NULL),
( 86,   3, 16, NULL, NULL, NULL),
( 87,   3, 17, NULL, NULL, NULL),
( 88,   3, 18, NULL, NULL, NULL),
( 89,   3, 19, NULL, NULL, NULL),
( 90,   3, 20, NULL, NULL, NULL),
( 91,   3, 21, NULL, NULL, NULL),
( 92,   3, 22, NULL, NULL, NULL),
( 93,   3, 23, NULL, NULL, NULL),
( 94,   3, 24, NULL, NULL, NULL),
( 95,   3, 25, NULL, NULL, NULL),
( 96,   3, 26, NULL, NULL, NULL),
( 97,   3, 27, NULL, NULL, NULL),
( 98,   3, 28, NULL, NULL, NULL),
( 99,   3, 29, NULL, NULL, NULL),
(100,   3, 30, NULL, NULL, NULL),
(101,   3, 31, NULL, NULL, NULL),
(102,   3, 32, NULL, NULL, NULL),
(103,   3, 33, NULL, NULL, NULL),
(104,   3, 34, NULL, NULL, NULL),
(105,   3, 35, NULL, NULL, NULL);

-- ════════════════════════════════════════════════════════════
--  Entry 4 – CROSS_BORDER  JAN 2026  (CriterionId 36-66)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
-- On-time Delivery
(106,   4, 36,   42,      7,  83.00),
(107,   4, 37,   27,      8,  70.00),
(108,   4, 38,   27,      7,  74.00),
(109,   4, 39,   15,   NULL, 100.00),
(110,   4, 40,   15,   NULL, 100.00),
-- On time arrival at W/H vs slot time
(111,   4, 41,   42,   NULL, 100.00),
(112,   4, 42,   27,   NULL, 100.00),
(113,   4, 43,   27,   NULL, 100.00),
(114,   4, 44,   15,   NULL, 100.00),
(115,   4, 45,   15,   NULL, 100.00),
-- On-time Billing
(116,   4, 46,   33,   NULL, 100.00),
(117,   4, 47,   27,   NULL, 100.00),
(118,   4, 48,    6,   NULL, 100.00),
-- Return entry under BIS19/Status 04 on time
(119,   4, 49,    6,   NULL, 100.00),
(120,   4, 50,    6,   NULL, 100.00),
-- Refund Import duty on time
(121,   4, 51, NULL,   NULL,   NULL),
(122,   4, 52, NULL,   NULL,   NULL),
(123,   4, 53, NULL,   NULL,   NULL),
-- Communication and Solution response
(124,   4, 54, NULL,   NULL,   NULL),
(125,   4, 55, NULL,   NULL,   NULL),
(126,   4, 56, NULL,   NULL,   NULL),
-- Billing Accuracy
(127,   4, 57,   27,   NULL, 100.00),
(128,   4, 58,   27,   NULL, 100.00),
(129,   4, 59,    6,   NULL, 100.00),
-- Draft customs entry accuracy
(130,   4, 60,   27,   NULL, 100.00),
(131,   4, 61,   27,   NULL, 100.00),
(132,   4, 62,    6,   NULL, 100.00),
-- Quality of Container
(133,   4, 63,   42,      2,  95.00),
(134,   4, 64,   27,   NULL, 100.00),
(135,   4, 65, NULL,   NULL,   NULL),
(136,   4, 66,   15,      2,  87.00);

-- ════════════════════════════════════════════════════════════
--  Entry 5 – CROSS_BORDER  FEB 2026  (CriterionId 36-66)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
-- On-time Delivery
(137,   5, 36,   25,      4,  84.00),
(138,   5, 37,    8,      4,  50.00),
(139,   5, 38,    8,      4,  50.00),
(140,   5, 39,   17,   NULL, 100.00),
(141,   5, 40,   17,   NULL, 100.00),
-- On time arrival at W/H vs slot time
(142,   5, 41,   25,      5,  80.00),
(143,   5, 42,    8,   NULL, 100.00),
(144,   5, 43,    8,   NULL, 100.00),
(145,   5, 44,   17,      5,  71.00),
(146,   5, 45,   17,      5,  71.00),
-- On-time Billing
(147,   5, 46,   14,   NULL, 100.00),
(148,   5, 47,    8,   NULL, 100.00),
(149,   5, 48,    6,   NULL, 100.00),
-- Return entry under BIS19/Status 04 on time
(150,   5, 49, NULL,   NULL,   NULL),
(151,   5, 50, NULL,   NULL,   NULL),
-- Refund Import duty on time
(152,   5, 51, NULL,   NULL,   NULL),
(153,   5, 52, NULL,   NULL,   NULL),
(154,   5, 53, NULL,   NULL,   NULL),
-- Communication and Solution response
(155,   5, 54, NULL,   NULL,   NULL),
(156,   5, 55, NULL,   NULL,   NULL),
(157,   5, 56, NULL,   NULL,   NULL),
-- Billing Accuracy
(158,   5, 57,   14,   NULL, 100.00),
(159,   5, 58,    8,   NULL, 100.00),
(160,   5, 59,    6,   NULL, 100.00),
-- Draft customs entry accuracy
(161,   5, 60,   16,   NULL, 100.00),
(162,   5, 61,    8,   NULL, 100.00),
(163,   5, 62,    8,   NULL, 100.00),
-- Quality of Container
(164,   5, 63,   25,   NULL, 100.00),
(165,   5, 64,    8,   NULL, 100.00),
(166,   5, 65, NULL,   NULL,   NULL),
(167,   5, 66,   17,   NULL, 100.00);

-- ════════════════════════════════════════════════════════════
--  Entry 6 – CROSS_BORDER  MAR 2026  (CriterionId 36-66)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
-- On-time Delivery
(168,   6, 36,   32,      9,  72.00),
(169,   6, 37,   18,      7,  61.00),
(170,   6, 38,   18,      6,  67.00),
(171,   6, 39,   14,      3,  79.00),
(172,   6, 40,   14,      3,  79.00),
-- On time arrival at W/H vs slot time
(173,   6, 41,   32,      1,  97.00),
(174,   6, 42,   18,   NULL, 100.00),
(175,   6, 43,   18,   NULL, 100.00),
(176,   6, 44,   14,      1,  93.00),
(177,   6, 45,   14,      1,  93.00),
-- On-time Billing
(178,   6, 46,   28,   NULL, 100.00),
(179,   6, 47,   18,   NULL, 100.00),
(180,   6, 48,   10,   NULL, 100.00),
-- Return entry under BIS19/Status 04 on time
(181,   6, 49, NULL,   NULL,   NULL),
(182,   6, 50, NULL,   NULL,   NULL),
-- Refund Import duty on time
(183,   6, 51, NULL,   NULL,   NULL),
(184,   6, 52, NULL,   NULL,   NULL),
(185,   6, 53, NULL,   NULL,   NULL),
-- Communication and Solution response
(186,   6, 54, NULL,   NULL,   NULL),
(187,   6, 55, NULL,   NULL,   NULL),
(188,   6, 56, NULL,   NULL,   NULL),
-- Billing Accuracy
(189,   6, 57,   28,   NULL, 100.00),
(190,   6, 58,   18,   NULL, 100.00),
(191,   6, 59,   10,   NULL, 100.00),
-- Draft customs entry accuracy
(192,   6, 60,   28,   NULL, 100.00),
(193,   6, 61,   18,   NULL, 100.00),
(194,   6, 62,   10,   NULL, 100.00),
-- Quality of Container
(195,   6, 63,   32,   NULL, 100.00),
(196,   6, 64,   18,   NULL, 100.00),
(197,   6, 65, NULL,   NULL,   NULL),
(198,   6, 66,   14,   NULL, 100.00);

SET IDENTITY_INSERT kpi_entry_item OFF;

-- ─── Verify ───────────────────────────────────────────────
SELECT
    e.Id,
    e.Service,
    e.Month,
    e.Year,
    COUNT(i.Id)  AS ItemCount
FROM   kpi_entry e
JOIN   kpi_entry_item i ON i.KpiEntryId = e.Id
WHERE  e.CustomerId = 'MEADJOHNSONNUTRITION(THAILAND)LTD'
GROUP BY e.Id, e.Service, e.Month, e.Year
ORDER BY e.Service, e.Year, e.Month;
-- Expected: 6 rows — SEA_AIR months 1/2/3 with 35 items each,
--           CROSS_BORDER months 1/2/3 with 31 items each
