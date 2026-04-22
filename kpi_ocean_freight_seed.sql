-- ============================================================
--  KPI Ocean Freight Seed  –  Mead Johnson  (JAN/FEB/MAR 2026)
--  New service: OCEAN_FREIGHT
--  CriterionId map:  OCEAN_FREIGHT : 67 – 81
--  kpi_entry IDs     : 9, 10, 11
--  kpi_entry_item IDs: 265 – 309
--
--  Data sourced from: MJN KPI FREIGHT Q1 2026.xlsx
--  Run against: one_database
-- ============================================================

-- ─── kpi_entry ────────────────────────────────────────────
SET IDENTITY_INSERT kpi_entry ON;
INSERT INTO kpi_entry (Id, CustomerId,                              Service,          Month, Year, SubmittedBy, SubmittedAt)
VALUES
( 9, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'OCEAN_FREIGHT', 1, 2026, 'system', '2026-02-01'),
(10, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'OCEAN_FREIGHT', 2, 2026, 'system', '2026-03-01'),
(11, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'OCEAN_FREIGHT', 3, 2026, 'system', '2026-04-01');
SET IDENTITY_INSERT kpi_entry OFF;

-- ─── kpi_entry_item ───────────────────────────────────────
SET IDENTITY_INSERT kpi_entry_item ON;

-- ════════════════════════════════════════════════════════════
--  Entry 9 – OCEAN_FREIGHT  JAN 2026  (CriterionId 67-81, IDs 265-279)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
--    Id  EntryId  CriterionId  Total  Missed   Pct
(265,   9, 67,   16,    0, 100.00),  -- Booking confirmation Lead-time
(266,   9, 68,   16,    0, 100.00),  -- Booking confirmation Lead-time (actual)
(267,   9, 69,   16,    0, 100.00),  -- Daily Communication
(268,   9, 70,   16,    0, 100.00),  -- On-time positioning of vessel departure
(269,   9, 71,   67,    0, 100.00),  -- On-time positioning of vessel departure (actual)
(270,   9, 72,   67,    0, 100.00),  -- On-time positioning of Transit Time
(271,   9, 73,   67,    0, 100.00),  -- On-time positioning of Transit Time (actual)
(272,   9, 74,   67,    0, 100.00),  -- Good equipment available
(273,   9, 75,   67,    3,  95.52),  -- Good equipment available (actual)
(274,   9, 76,   16,    0, 100.00),  -- Handling of documents accuracy
(275,   9, 77,   16,    0, 100.00),  -- Handling of documents accuracy (actual)
(276,   9, 78,   16,    0, 100.00),  -- Reactivity for urgencies
(277,   9, 79,   16,    0, 100.00),  -- Information about problems
(278,   9, 80,   16,    0, 100.00),  -- On-time positioning of Freight invoice billing
(279,   9, 81,   16,    0, 100.00);  -- On-time positioning of Freight invoice billing (actual)

-- ════════════════════════════════════════════════════════════
--  Entry 10 – OCEAN_FREIGHT  FEB 2026  (CriterionId 67-81, IDs 280-294)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
(280,  10, 67,   22,    0, 100.00),  -- Booking confirmation Lead-time
(281,  10, 68,   22,    0, 100.00),  -- Booking confirmation Lead-time (actual)
(282,  10, 69,   22,    0, 100.00),  -- Daily Communication
(283,  10, 70,   89,    0, 100.00),  -- On-time positioning of vessel departure
(284,  10, 71,   89,    0, 100.00),  -- On-time positioning of vessel departure (actual)
(285,  10, 72,   89,    0, 100.00),  -- On-time positioning of Transit Time
(286,  10, 73,   89,    0, 100.00),  -- On-time positioning of Transit Time (actual)
(287,  10, 74,   89,    0, 100.00),  -- Good equipment available
(288,  10, 75,   89,    0, 100.00),  -- Good equipment available (actual)
(289,  10, 76,   22,    0, 100.00),  -- Handling of documents accuracy
(290,  10, 77,   22,    0, 100.00),  -- Handling of documents accuracy (actual)
(291,  10, 78,   22,    0, 100.00),  -- Reactivity for urgencies
(292,  10, 79,   22,    0, 100.00),  -- Information about problems
(293,  10, 80,   22,    0, 100.00),  -- On-time positioning of Freight invoice billing
(294,  10, 81,   22,    0, 100.00);  -- On-time positioning of Freight invoice billing (actual)

-- ════════════════════════════════════════════════════════════
--  Entry 11 – OCEAN_FREIGHT  MAR 2026  (CriterionId 67-81, IDs 295-309)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, KpiEntryId, KpiCriterionId, Total, Missed, Pct) VALUES
(295,  11, 67,   30,    0, 100.00),  -- Booking confirmation Lead-time
(296,  11, 68,   30,    0, 100.00),  -- Booking confirmation Lead-time (actual)
(297,  11, 69,   30,    0, 100.00),  -- Daily Communication
(298,  11, 70,  102,    5,  95.10),  -- On-time positioning of vessel departure
(299,  11, 71,  102,    5,  95.10),  -- On-time positioning of vessel departure (actual)
(300,  11, 72,  102,    0, 100.00),  -- On-time positioning of Transit Time
(301,  11, 73,  102,    0, 100.00),  -- On-time positioning of Transit Time (actual)
(302,  11, 74,  102,    0, 100.00),  -- Good equipment available
(303,  11, 75,  102,    0, 100.00),  -- Good equipment available (actual)
(304,  11, 76,   30,    0, 100.00),  -- Handling of documents accuracy
(305,  11, 77,   30,    0, 100.00),  -- Handling of documents accuracy (actual)
(306,  11, 78,   30,    0, 100.00),  -- Reactivity for urgencies
(307,  11, 79,   30,    1,  96.67),  -- Information about problems
(308,  11, 80,   30,    0, 100.00),  -- On-time positioning of Freight invoice billing
(309,  11, 81,   30,    0, 100.00);  -- On-time positioning of Freight invoice billing (actual)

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
  AND  e.Service = 'OCEAN_FREIGHT'
GROUP BY e.Id, e.Service, e.Month, e.Year
ORDER BY e.Year, e.Month;
-- Expected: 3 rows, each with 15 items and 15 with data
