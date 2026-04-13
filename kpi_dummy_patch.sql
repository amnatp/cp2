-- ============================================================
--  KPI dummy data patch  –  Mead Johnson  (JAN–APR 2026)
--
--  Fills in dummy values for:
--    • Return entry under BIS19/Status 04 on time
--    • Refund Import duty on time
--    • Communication and Solution response
--
--  Part 1 : UPDATE existing NULL rows in entries 1–6 (Jan–Mar)
--  Part 2 : INSERT April 2026 entries (entry IDs 7–8)
--           + full kpi_entry_item rows (IDs 199–264)
--
--  Run against: one_database
-- ============================================================

-- ═══════════════════════════════════════════════════════════
--  PART 1 – UPDATE existing NULL rows  (entries 1–6)
-- ═══════════════════════════════════════════════════════════

-- ── Entry 1 : SEA_AIR  JAN 2026 ──────────────────────────
-- Return entry under BIS19/Status 04 on time
UPDATE kpi_entry_item SET Total= 45, Missed= 1, Pct= 97.78 WHERE KpiEntryId=1 AND KpiCriterionId=18;  -- category
UPDATE kpi_entry_item SET Total= 30, Missed= 1, Pct= 96.67 WHERE KpiEntryId=1 AND KpiCriterionId=19;  -- Sea Export Entry
UPDATE kpi_entry_item SET Total= 15, Missed= 0, Pct=100.00 WHERE KpiEntryId=1 AND KpiCriterionId=20;  -- Air Export Entry
-- Refund Import duty on time
UPDATE kpi_entry_item SET Total=  8, Missed= 0, Pct=100.00 WHERE KpiEntryId=1 AND KpiCriterionId=21;  -- category
UPDATE kpi_entry_item SET Total=  8, Missed= 0, Pct=100.00 WHERE KpiEntryId=1 AND KpiCriterionId=22;  -- Re-Export Sea Import
-- Communication and Solution response
UPDATE kpi_entry_item SET Total= 62, Missed= 1, Pct= 98.39 WHERE KpiEntryId=1 AND KpiCriterionId=23;  -- category
UPDATE kpi_entry_item SET Total= 34, Missed= 1, Pct= 97.06 WHERE KpiEntryId=1 AND KpiCriterionId=24;  -- Urgently case
UPDATE kpi_entry_item SET Total= 28, Missed= 0, Pct=100.00 WHERE KpiEntryId=1 AND KpiCriterionId=25;  -- Normally case

-- ── Entry 2 : SEA_AIR  FEB 2026 ──────────────────────────
-- Return entry under BIS19/Status 04 on time
UPDATE kpi_entry_item SET Total= 38, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=18;
UPDATE kpi_entry_item SET Total= 25, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=19;
UPDATE kpi_entry_item SET Total= 13, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=20;
-- Refund Import duty on time
UPDATE kpi_entry_item SET Total=  6, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=21;
UPDATE kpi_entry_item SET Total=  6, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=22;
-- Communication and Solution response
UPDATE kpi_entry_item SET Total= 55, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=23;
UPDATE kpi_entry_item SET Total= 30, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=24;
UPDATE kpi_entry_item SET Total= 25, Missed= 0, Pct=100.00 WHERE KpiEntryId=2 AND KpiCriterionId=25;

-- ── Entry 3 : SEA_AIR  MAR 2026 ──────────────────────────
-- Return entry under BIS19/Status 04 on time
UPDATE kpi_entry_item SET Total= 52, Missed= 2, Pct= 96.15 WHERE KpiEntryId=3 AND KpiCriterionId=18;
UPDATE kpi_entry_item SET Total= 35, Missed= 1, Pct= 97.14 WHERE KpiEntryId=3 AND KpiCriterionId=19;
UPDATE kpi_entry_item SET Total= 17, Missed= 1, Pct= 94.12 WHERE KpiEntryId=3 AND KpiCriterionId=20;
-- Refund Import duty on time
UPDATE kpi_entry_item SET Total=  9, Missed= 1, Pct= 88.89 WHERE KpiEntryId=3 AND KpiCriterionId=21;
UPDATE kpi_entry_item SET Total=  9, Missed= 1, Pct= 88.89 WHERE KpiEntryId=3 AND KpiCriterionId=22;
-- Communication and Solution response
UPDATE kpi_entry_item SET Total= 70, Missed= 2, Pct= 97.14 WHERE KpiEntryId=3 AND KpiCriterionId=23;
UPDATE kpi_entry_item SET Total= 40, Missed= 1, Pct= 97.50 WHERE KpiEntryId=3 AND KpiCriterionId=24;
UPDATE kpi_entry_item SET Total= 30, Missed= 1, Pct= 96.67 WHERE KpiEntryId=3 AND KpiCriterionId=25;

-- ── Entry 4 : CROSS_BORDER  JAN 2026 ─────────────────────
-- Return entry under BIS19/Status 04 on time
UPDATE kpi_entry_item SET Total= 22, Missed= 1, Pct= 95.45 WHERE KpiEntryId=4 AND KpiCriterionId=49;
UPDATE kpi_entry_item SET Total= 22, Missed= 1, Pct= 95.45 WHERE KpiEntryId=4 AND KpiCriterionId=50;
-- Refund Import duty on time
UPDATE kpi_entry_item SET Total=  5, Missed= 0, Pct=100.00 WHERE KpiEntryId=4 AND KpiCriterionId=51;
UPDATE kpi_entry_item SET Total=  3, Missed= 0, Pct=100.00 WHERE KpiEntryId=4 AND KpiCriterionId=52;
UPDATE kpi_entry_item SET Total=  2, Missed= 0, Pct=100.00 WHERE KpiEntryId=4 AND KpiCriterionId=53;
-- Communication and Solution response
UPDATE kpi_entry_item SET Total= 40, Missed= 1, Pct= 97.50 WHERE KpiEntryId=4 AND KpiCriterionId=54;
UPDATE kpi_entry_item SET Total= 22, Missed= 1, Pct= 95.45 WHERE KpiEntryId=4 AND KpiCriterionId=55;
UPDATE kpi_entry_item SET Total= 18, Missed= 0, Pct=100.00 WHERE KpiEntryId=4 AND KpiCriterionId=56;

-- ── Entry 5 : CROSS_BORDER  FEB 2026 ─────────────────────
-- Return entry under BIS19/Status 04 on time
UPDATE kpi_entry_item SET Total= 18, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=49;
UPDATE kpi_entry_item SET Total= 18, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=50;
-- Refund Import duty on time
UPDATE kpi_entry_item SET Total=  4, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=51;
UPDATE kpi_entry_item SET Total=  2, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=52;
UPDATE kpi_entry_item SET Total=  2, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=53;
-- Communication and Solution response
UPDATE kpi_entry_item SET Total= 35, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=54;
UPDATE kpi_entry_item SET Total= 19, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=55;
UPDATE kpi_entry_item SET Total= 16, Missed= 0, Pct=100.00 WHERE KpiEntryId=5 AND KpiCriterionId=56;

-- ── Entry 6 : CROSS_BORDER  MAR 2026 ─────────────────────
-- Return entry under BIS19/Status 04 on time
UPDATE kpi_entry_item SET Total= 25, Missed= 1, Pct= 96.00 WHERE KpiEntryId=6 AND KpiCriterionId=49;
UPDATE kpi_entry_item SET Total= 25, Missed= 1, Pct= 96.00 WHERE KpiEntryId=6 AND KpiCriterionId=50;
-- Refund Import duty on time
UPDATE kpi_entry_item SET Total=  6, Missed= 1, Pct= 83.33 WHERE KpiEntryId=6 AND KpiCriterionId=51;
UPDATE kpi_entry_item SET Total=  4, Missed= 1, Pct= 75.00 WHERE KpiEntryId=6 AND KpiCriterionId=52;
UPDATE kpi_entry_item SET Total=  2, Missed= 0, Pct=100.00 WHERE KpiEntryId=6 AND KpiCriterionId=53;
-- Communication and Solution response
UPDATE kpi_entry_item SET Total= 44, Missed= 1, Pct= 97.73 WHERE KpiEntryId=6 AND KpiCriterionId=54;
UPDATE kpi_entry_item SET Total= 24, Missed= 1, Pct= 95.83 WHERE KpiEntryId=6 AND KpiCriterionId=55;
UPDATE kpi_entry_item SET Total= 20, Missed= 0, Pct=100.00 WHERE KpiEntryId=6 AND KpiCriterionId=56;


-- ═══════════════════════════════════════════════════════════
--  PART 2 – INSERT April 2026 entries (entry IDs 7 & 8)
-- ═══════════════════════════════════════════════════════════

SET IDENTITY_INSERT kpi_entry ON;
INSERT INTO kpi_entry (Id, CustomerId,                              Service,        Month, Year, SubmittedBy, SubmittedAt)
VALUES
(7, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'SEA_AIR',      4, 2026, 'system', '2026-05-01'),
(8, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'CROSS_BORDER', 4, 2026, 'system', '2026-05-01');
SET IDENTITY_INSERT kpi_entry OFF;

-- ─────────────────────────────────────────────────────────
SET IDENTITY_INSERT kpi_entry_item ON;

-- ════════════════════════════════════════════════════════════
--  Entry 7 – SEA_AIR  APR 2026  (CriterionId 1-35, IDs 199-233)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
--   Id   EntryId  CriterionId  Total  Missed    Pct
-- On-time Customs clearance (no April data yet)
(199,   7,  1, NULL, NULL,   NULL),
(200,   7,  2, NULL, NULL,   NULL),
(201,   7,  3, NULL, NULL,   NULL),
(202,   7,  4, NULL, NULL,   NULL),
(203,   7,  5, NULL, NULL,   NULL),
(204,   7,  6, NULL, NULL,   NULL),
(205,   7,  7, NULL, NULL,   NULL),
-- On time arrival at W/H vs slot time
(206,   7,  8, NULL, NULL,   NULL),
(207,   7,  9, NULL, NULL,   NULL),
(208,   7, 10, NULL, NULL,   NULL),
(209,   7, 11, NULL, NULL,   NULL),
(210,   7, 12, NULL, NULL,   NULL),
-- On-time Billing
(211,   7, 13, NULL, NULL,   NULL),
(212,   7, 14, NULL, NULL,   NULL),
(213,   7, 15, NULL, NULL,   NULL),
(214,   7, 16, NULL, NULL,   NULL),
(215,   7, 17, NULL, NULL,   NULL),
-- Return entry under BIS19/Status 04 on time
(216,   7, 18,   41,    0, 100.00),  -- category
(217,   7, 19,   28,    0, 100.00),  -- Sea Export Entry
(218,   7, 20,   13,    0, 100.00),  -- Air Export Entry
-- Refund Import duty on time
(219,   7, 21,    7,    0, 100.00),  -- category
(220,   7, 22,    7,    0, 100.00),  -- Re-Export Sea Import
-- Communication and Solution response
(221,   7, 23,   58,    1,  98.28),  -- category
(222,   7, 24,   32,    1,  96.88),  -- Urgently case
(223,   7, 25,   26,    0, 100.00),  -- Normally case
-- Billing Accuracy (no April data yet)
(224,   7, 26, NULL, NULL,   NULL),
(225,   7, 27, NULL, NULL,   NULL),
(226,   7, 28, NULL, NULL,   NULL),
(227,   7, 29, NULL, NULL,   NULL),
(228,   7, 30, NULL, NULL,   NULL),
-- Draft customs entry accuracy
(229,   7, 31, NULL, NULL,   NULL),
(230,   7, 32, NULL, NULL,   NULL),
(231,   7, 33, NULL, NULL,   NULL),
(232,   7, 34, NULL, NULL,   NULL),
(233,   7, 35, NULL, NULL,   NULL);

-- ════════════════════════════════════════════════════════════
--  Entry 8 – CROSS_BORDER  APR 2026  (CriterionId 36-66, IDs 234-264)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
-- On-time Delivery (no April data yet)
(234,   8, 36, NULL, NULL,   NULL),
(235,   8, 37, NULL, NULL,   NULL),
(236,   8, 38, NULL, NULL,   NULL),
(237,   8, 39, NULL, NULL,   NULL),
(238,   8, 40, NULL, NULL,   NULL),
-- On time arrival at W/H vs slot time
(239,   8, 41, NULL, NULL,   NULL),
(240,   8, 42, NULL, NULL,   NULL),
(241,   8, 43, NULL, NULL,   NULL),
(242,   8, 44, NULL, NULL,   NULL),
(243,   8, 45, NULL, NULL,   NULL),
-- On-time Billing
(244,   8, 46, NULL, NULL,   NULL),
(245,   8, 47, NULL, NULL,   NULL),
(246,   8, 48, NULL, NULL,   NULL),
-- Return entry under BIS19/Status 04 on time
(247,   8, 49,   20,    0, 100.00),  -- category
(248,   8, 50,   20,    0, 100.00),  -- Cross Border Export Entry
-- Refund Import duty on time
(249,   8, 51,    5,    0, 100.00),  -- category
(250,   8, 52,    3,    0, 100.00),  -- Cross Border Import FORM D
(251,   8, 53,    2,    0, 100.00),  -- Cross Border Import FORM AI
-- Communication and Solution response
(252,   8, 54,   38,    0, 100.00),  -- category
(253,   8, 55,   21,    0, 100.00),  -- Urgently case
(254,   8, 56,   17,    0, 100.00),  -- Normally case
-- Billing Accuracy (no April data yet)
(255,   8, 57, NULL, NULL,   NULL),
(256,   8, 58, NULL, NULL,   NULL),
(257,   8, 59, NULL, NULL,   NULL),
-- Draft customs entry accuracy
(258,   8, 60, NULL, NULL,   NULL),
(259,   8, 61, NULL, NULL,   NULL),
(260,   8, 62, NULL, NULL,   NULL),
-- Quality of Container
(261,   8, 63, NULL, NULL,   NULL),
(262,   8, 64, NULL, NULL,   NULL),
(263,   8, 65, NULL, NULL,   NULL),
(264,   8, 66, NULL, NULL,   NULL);

SET IDENTITY_INSERT kpi_entry_item OFF;

-- ─── Verify ───────────────────────────────────────────────
SELECT
    e.Id,
    e.Service,
    e.Month,
    e.Year,
    COUNT(i.Id)                                        AS ItemCount,
    SUM(CASE WHEN i.Pct IS NOT NULL THEN 1 ELSE 0 END) AS ItemsWithData
FROM   kpi_entry e
JOIN   kpi_entry_item i ON i.KpiEntryId = e.Id
WHERE  e.CustomerId = 'MEADJOHNSONNUTRITION(THAILAND)LTD'
GROUP BY e.Id, e.Service, e.Month, e.Year
ORDER BY e.Service, e.Year, e.Month;
-- Expected: 8 rows
--   SEA_AIR months 1/2/3 : 35 items each
--   SEA_AIR month 4       : 35 items, 8 with data (criteria 18-25)
--   CROSS_BORDER months 1/2/3 : 31 items each
--   CROSS_BORDER month 4      : 31 items, 8 with data (criteria 49-56)
