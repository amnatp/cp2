-- ============================================================
--  KPI Seed  –  Mead Johnson  (JAN/FEB/MAR 2026)
--  Tables: kpi_entry, kpi_entry_item
--  Run against: one_database
-- ============================================================

-- Clean existing seed data (safe to re-run)
DELETE FROM kpi_entry_item WHERE kpi_entryId IN (
    SELECT Id FROM kpi_entry WHERE CustomerId = 'MEADJOHNSONNUTRITION(THAILAND)LTD'
);
DELETE FROM kpi_entry WHERE CustomerId = 'MEADJOHNSONNUTRITION(THAILAND)LTD';

-- ─── kpi_entry ────────────────────────────────────────────
SET IDENTITY_INSERT kpi_entry ON;
INSERT INTO kpi_entry (Id, CustomerId, Service,        Month, Year, SubmittedBy, SubmittedAt) VALUES
(1, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'SEA_AIR',      'JAN',  2026, 'system', '2026-02-01'),
(2, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'SEA_AIR',      'FEB',  2026, 'system', '2026-03-01'),
(3, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'SEA_AIR',      'MAR',  2026, 'system', '2026-04-01'),
(4, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'CROSS_BORDER', 'JAN',  2026, 'system', '2026-02-01'),
(5, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'CROSS_BORDER', 'FEB',  2026, 'system', '2026-03-01'),
(6, 'MEADJOHNSONNUTRITION(THAILAND)LTD', 'CROSS_BORDER', 'MAR',  2026, 'system', '2026-04-01');
SET IDENTITY_INSERT kpi_entry OFF;

-- ─── kpi_entry_item ───────────────────────────────────────
--  SectionName = category label for both category and sub rows
--  Label       = category label for category rows, sub label for sub rows
SET IDENTITY_INSERT kpi_entry_item ON;

-- ════════════════════════════════════════════════════════════
--  Entry 1 – SEA_AIR  JAN 2026
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, kpi_entryId, SectionName, Label, Total, Missed, Pct) VALUES
-- On-time Customs clearance
(  1, 1, 'On-time Customs clearance', 'On-time Customs clearance',                  88,   NULL, 100.00),
(  2, 1, 'On-time Customs clearance', '- Sea Import - FCL (Container)',              79,   NULL, 100.00),
(  3, 1, 'On-time Customs clearance', '- Sea Import - FCL (Container) - Actual',    79,   NULL, 100.00),
(  4, 1, 'On-time Customs clearance', '- Sea Import - LCL (Shipment)',               2,   NULL, 100.00),
(  5, 1, 'On-time Customs clearance', '- Sea Import - LCL (Shipment) - Actual',      2,   NULL, 100.00),
(  6, 1, 'On-time Customs clearance', '- Air Import (Shipment)',                     9,   NULL, 100.00),
(  7, 1, 'On-time Customs clearance', '- Air Import (Shipment) - Actual',            9,   NULL, 100.00),
-- On time arrival at W/H vs slot time
(  8, 1, 'On time arrival at W/H vs slot time', 'On time arrival at W/H vs slot time', 156, 9,   94.00),
(  9, 1, 'On time arrival at W/H vs slot time', '- Sea Export (Container)',            77,  4,   95.00),
( 10, 1, 'On time arrival at W/H vs slot time', '- Sea Export (Container) - Actual',   77,  4,   95.00),
( 11, 1, 'On time arrival at W/H vs slot time', '- Sea Import (Container)',            79, 16,   80.00),
( 12, 1, 'On time arrival at W/H vs slot time', '- Sea Import (Container) - Actual',   79,  5,   94.00),
-- On-time Billing
( 13, 1, 'On-time Billing', 'On-time Billing',               87,    1,  99.00),
( 14, 1, 'On-time Billing', '- Sea Import (Shipment)',        50, NULL, 100.00),
( 15, 1, 'On-time Billing', '- Sea Export (Shipment)',        28,    1,  96.00),
( 16, 1, 'On-time Billing', '- Air Import (Shipment)',         9, NULL, 100.00),
( 17, 1, 'On-time Billing', '- Air Export (Shipment)',      NULL, NULL,   NULL),
-- Return entry under BIS19/Status 04 on time
( 18, 1, 'Return entry under BIS19/Status 04 on time', 'Return entry under BIS19/Status 04 on time', NULL, NULL, NULL),
( 19, 1, 'Return entry under BIS19/Status 04 on time', '- Sea Export (Entry)',   NULL, NULL, NULL),
( 20, 1, 'Return entry under BIS19/Status 04 on time', '- Air Export (Entry)',   NULL, NULL, NULL),
-- Refund Import duty on time
( 21, 1, 'Refund Import duty on time', 'Refund Import duty on time',                      NULL, NULL, NULL),
( 22, 1, 'Refund Import duty on time', '- Re-Export Sea Import (Form D and COO)',          NULL, NULL, NULL),
-- Communication and Solution response
( 23, 1, 'Communication and Solution response', 'Communication and Solution response',        NULL, NULL, NULL),
( 24, 1, 'Communication and Solution response', '- Contact person responds (Urgently case)', NULL, NULL, NULL),
( 25, 1, 'Communication and Solution response', '- Contact person responds (Normally case)', NULL, NULL, NULL),
-- Billing Accuracy
( 26, 1, 'Billing Accuracy', 'Billing Accuracy',               78,    1,  99.00),
( 27, 1, 'Billing Accuracy', '- Sea Import (Shipment)',         50, NULL, 100.00),
( 28, 1, 'Billing Accuracy', '- Sea Export (Shipment)',         28,    1,  96.00),
( 29, 1, 'Billing Accuracy', '- Air Import (Shipment)',       NULL, NULL,   NULL),
( 30, 1, 'Billing Accuracy', '- Air Export (Shipment)',       NULL, NULL,   NULL),
-- Draft customs entry accuracy
( 31, 1, 'Draft customs entry accuracy', 'Draft customs entry accuracy', 64, NULL, 100.00),
( 32, 1, 'Draft customs entry accuracy', '- Sea Import (Entry)',         23, NULL, 100.00),
( 33, 1, 'Draft customs entry accuracy', '- Sea Export (Entry)',         23, NULL, 100.00),
( 34, 1, 'Draft customs entry accuracy', '- Air Import (Entry)',          9, NULL, 100.00),
( 35, 1, 'Draft customs entry accuracy', '- Air Export (Entry)',          9, NULL, 100.00);

-- ════════════════════════════════════════════════════════════
--  Entry 2 – SEA_AIR  FEB 2026
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, kpi_entryId, SectionName, Label, Total, Missed, Pct) VALUES
-- On-time Customs clearance
( 36, 2, 'On-time Customs clearance', 'On-time Customs clearance',                 108,   NULL, 100.00),
( 37, 2, 'On-time Customs clearance', '- Sea Import - FCL (Container)',             100,   NULL, 100.00),
( 38, 2, 'On-time Customs clearance', '- Sea Import - FCL (Container) - Actual',   100,   NULL, 100.00),
( 39, 2, 'On-time Customs clearance', '- Sea Import - LCL (Shipment)',                2,   NULL, 100.00),
( 40, 2, 'On-time Customs clearance', '- Sea Import - LCL (Shipment) - Actual',      2,   NULL, 100.00),
( 41, 2, 'On-time Customs clearance', '- Air Import (Shipment)',                      6,   NULL, 100.00),
( 42, 2, 'On-time Customs clearance', '- Air Import (Shipment) - Actual',             6,   NULL, 100.00),
-- On time arrival at W/H vs slot time
( 43, 2, 'On time arrival at W/H vs slot time', 'On time arrival at W/H vs slot time', 240, 62,  74.00),
( 44, 2, 'On time arrival at W/H vs slot time', '- Sea Export (Container)',            140, 15,  89.00),
( 45, 2, 'On time arrival at W/H vs slot time', '- Sea Export (Container) - Actual',  140, 15,  89.00),
( 46, 2, 'On time arrival at W/H vs slot time', '- Sea Import (Container)',            100, 47,  53.00),
( 47, 2, 'On time arrival at W/H vs slot time', '- Sea Import (Container) - Actual',  100, 47,  53.00),
-- On-time Billing
( 48, 2, 'On-time Billing', 'On-time Billing',               46,    2,  96.00),
( 49, 2, 'On-time Billing', '- Sea Import (Shipment)',        24,    1,  96.00),
( 50, 2, 'On-time Billing', '- Sea Export (Shipment)',        16,    1,  94.00),
( 51, 2, 'On-time Billing', '- Air Import (Shipment)',         6, NULL, 100.00),
( 52, 2, 'On-time Billing', '- Air Export (Shipment)',      NULL, NULL,   NULL),
-- Return entry under BIS19/Status 04 on time
( 53, 2, 'Return entry under BIS19/Status 04 on time', 'Return entry under BIS19/Status 04 on time', NULL, NULL, NULL),
( 54, 2, 'Return entry under BIS19/Status 04 on time', '- Sea Export (Entry)',   NULL, NULL, NULL),
( 55, 2, 'Return entry under BIS19/Status 04 on time', '- Air Export (Entry)',   NULL, NULL, NULL),
-- Refund Import duty on time
( 56, 2, 'Refund Import duty on time', 'Refund Import duty on time',                     NULL, NULL, NULL),
( 57, 2, 'Refund Import duty on time', '- Re-Export Sea Import (Form D and COO)',         NULL, NULL, NULL),
-- Communication and Solution response
( 58, 2, 'Communication and Solution response', 'Communication and Solution response',        NULL, NULL, NULL),
( 59, 2, 'Communication and Solution response', '- Contact person responds (Urgently case)', NULL, NULL, NULL),
( 60, 2, 'Communication and Solution response', '- Contact person responds (Normally case)', NULL, NULL, NULL),
-- Billing Accuracy
( 61, 2, 'Billing Accuracy', 'Billing Accuracy',               40,    2,  95.00),
( 62, 2, 'Billing Accuracy', '- Sea Import (Shipment)',         24,    1,  96.00),
( 63, 2, 'Billing Accuracy', '- Sea Export (Shipment)',         16,    1,  94.00),
( 64, 2, 'Billing Accuracy', '- Air Import (Shipment)',       NULL, NULL,   NULL),
( 65, 2, 'Billing Accuracy', '- Air Export (Shipment)',       NULL, NULL,   NULL),
-- Draft customs entry accuracy
( 66, 2, 'Draft customs entry accuracy', 'Draft customs entry accuracy', 100,    1,  99.00),
( 67, 2, 'Draft customs entry accuracy', '- Sea Import (Entry)',          37, NULL, 100.00),
( 68, 2, 'Draft customs entry accuracy', '- Sea Export (Entry)',          57, NULL, 100.00),
( 69, 2, 'Draft customs entry accuracy', '- Air Import (Entry)',           6,    1,  83.00),
( 70, 2, 'Draft customs entry accuracy', '- Air Export (Entry)',        NULL, NULL,   NULL);

-- ════════════════════════════════════════════════════════════
--  Entry 3 – SEA_AIR  MAR 2026  (no data yet)
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, kpi_entryId, SectionName, Label, Total, Missed, Pct) VALUES
( 71, 3, 'On-time Customs clearance',              'On-time Customs clearance',                              NULL, NULL, NULL),
( 72, 3, 'On-time Customs clearance',              '- Sea Import - FCL (Container)',                          NULL, NULL, NULL),
( 73, 3, 'On-time Customs clearance',              '- Sea Import - FCL (Container) - Actual',                 NULL, NULL, NULL),
( 74, 3, 'On-time Customs clearance',              '- Sea Import - LCL (Shipment)',                           NULL, NULL, NULL),
( 75, 3, 'On-time Customs clearance',              '- Sea Import - LCL (Shipment) - Actual',                  NULL, NULL, NULL),
( 76, 3, 'On-time Customs clearance',              '- Air Import (Shipment)',                                  NULL, NULL, NULL),
( 77, 3, 'On-time Customs clearance',              '- Air Import (Shipment) - Actual',                        NULL, NULL, NULL),
( 78, 3, 'On time arrival at W/H vs slot time',    'On time arrival at W/H vs slot time',                     NULL, NULL, NULL),
( 79, 3, 'On time arrival at W/H vs slot time',    '- Sea Export (Container)',                                 NULL, NULL, NULL),
( 80, 3, 'On time arrival at W/H vs slot time',    '- Sea Export (Container) - Actual',                       NULL, NULL, NULL),
( 81, 3, 'On time arrival at W/H vs slot time',    '- Sea Import (Container)',                                 NULL, NULL, NULL),
( 82, 3, 'On time arrival at W/H vs slot time',    '- Sea Import (Container) - Actual',                       NULL, NULL, NULL),
( 83, 3, 'On-time Billing',                        'On-time Billing',                                          NULL, NULL, NULL),
( 84, 3, 'On-time Billing',                        '- Sea Import (Shipment)',                                  NULL, NULL, NULL),
( 85, 3, 'On-time Billing',                        '- Sea Export (Shipment)',                                  NULL, NULL, NULL),
( 86, 3, 'On-time Billing',                        '- Air Import (Shipment)',                                  NULL, NULL, NULL),
( 87, 3, 'On-time Billing',                        '- Air Export (Shipment)',                                  NULL, NULL, NULL),
( 88, 3, 'Return entry under BIS19/Status 04 on time', 'Return entry under BIS19/Status 04 on time',          NULL, NULL, NULL),
( 89, 3, 'Return entry under BIS19/Status 04 on time', '- Sea Export (Entry)',                                 NULL, NULL, NULL),
( 90, 3, 'Return entry under BIS19/Status 04 on time', '- Air Export (Entry)',                                 NULL, NULL, NULL),
( 91, 3, 'Refund Import duty on time',             'Refund Import duty on time',                               NULL, NULL, NULL),
( 92, 3, 'Refund Import duty on time',             '- Re-Export Sea Import (Form D and COO)',                  NULL, NULL, NULL),
( 93, 3, 'Communication and Solution response',    'Communication and Solution response',                      NULL, NULL, NULL),
( 94, 3, 'Communication and Solution response',    '- Contact person responds (Urgently case)',                NULL, NULL, NULL),
( 95, 3, 'Communication and Solution response',    '- Contact person responds (Normally case)',                NULL, NULL, NULL),
( 96, 3, 'Billing Accuracy',                       'Billing Accuracy',                                         NULL, NULL, NULL),
( 97, 3, 'Billing Accuracy',                       '- Sea Import (Shipment)',                                  NULL, NULL, NULL),
( 98, 3, 'Billing Accuracy',                       '- Sea Export (Shipment)',                                  NULL, NULL, NULL),
( 99, 3, 'Billing Accuracy',                       '- Air Import (Shipment)',                                  NULL, NULL, NULL),
(100, 3, 'Billing Accuracy',                       '- Air Export (Shipment)',                                  NULL, NULL, NULL),
(101, 3, 'Draft customs entry accuracy',           'Draft customs entry accuracy',                             NULL, NULL, NULL),
(102, 3, 'Draft customs entry accuracy',           '- Sea Import (Entry)',                                     NULL, NULL, NULL),
(103, 3, 'Draft customs entry accuracy',           '- Sea Export (Entry)',                                     NULL, NULL, NULL),
(104, 3, 'Draft customs entry accuracy',           '- Air Import (Entry)',                                     NULL, NULL, NULL),
(105, 3, 'Draft customs entry accuracy',           '- Air Export (Entry)',                                     NULL, NULL, NULL);

-- ════════════════════════════════════════════════════════════
--  Entry 4 – CROSS_BORDER  JAN 2026
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, kpi_entryId, SectionName, Label, Total, Missed, Pct) VALUES
-- On-time Delivery
(106, 4, 'On-time Delivery', 'On-time Delivery',                    42,    7,  83.00),
(107, 4, 'On-time Delivery', '- Cross Border Import',               27,    8,  70.00),
(108, 4, 'On-time Delivery', '- Cross Border Import - Actual',      27,    7,  74.00),
(109, 4, 'On-time Delivery', '- Cross Border Export',               15, NULL, 100.00),
(110, 4, 'On-time Delivery', '- Cross Border Export - Actual',      15, NULL, 100.00),
-- On time arrival at W/H vs slot time
(111, 4, 'On time arrival at W/H vs slot time', 'On time arrival at W/H vs slot time', 42, NULL, 100.00),
(112, 4, 'On time arrival at W/H vs slot time', '- Cross Border Import',               27, NULL, 100.00),
(113, 4, 'On time arrival at W/H vs slot time', '- Cross Border Import - Actual',      27, NULL, 100.00),
(114, 4, 'On time arrival at W/H vs slot time', '- Cross Border Export',               15, NULL, 100.00),
(115, 4, 'On time arrival at W/H vs slot time', '- Cross Border Export - Actual',      15, NULL, 100.00),
-- On-time Billing
(116, 4, 'On-time Billing', 'On-time Billing',          33, NULL, 100.00),
(117, 4, 'On-time Billing', '- Cross Border Import',    27, NULL, 100.00),
(118, 4, 'On-time Billing', '- Cross Border Export',     6, NULL, 100.00),
-- Return entry under BIS19/Status 04 on time
(119, 4, 'Return entry under BIS19/Status 04 on time', 'Return entry under BIS19/Status 04 on time',  6, NULL, 100.00),
(120, 4, 'Return entry under BIS19/Status 04 on time', '- Cross Border Export (Entry)',               6, NULL, 100.00),
-- Refund Import duty on time
(121, 4, 'Refund Import duty on time', 'Refund Import duty on time',              NULL, NULL, NULL),
(122, 4, 'Refund Import duty on time', '- Cross Border Import (FORM D)',           NULL, NULL, NULL),
(123, 4, 'Refund Import duty on time', '- Cross Border Import (FORM AI)',          NULL, NULL, NULL),
-- Communication and Solution response
(124, 4, 'Communication and Solution response', 'Communication and Solution response',        NULL, NULL, NULL),
(125, 4, 'Communication and Solution response', '- Contact person responds (Urgently case)', NULL, NULL, NULL),
(126, 4, 'Communication and Solution response', '- Contact person responds (Normally case)', NULL, NULL, NULL),
-- Billing Accuracy
(127, 4, 'Billing Accuracy', 'Billing Accuracy',          27, NULL, 100.00),
(128, 4, 'Billing Accuracy', '- Cross Border Import',     27, NULL, 100.00),
(129, 4, 'Billing Accuracy', '- Cross Border Export',      6, NULL, 100.00),
-- Draft customs entry accuracy
(130, 4, 'Draft customs entry accuracy', 'Draft customs entry accuracy', 27, NULL, 100.00),
(131, 4, 'Draft customs entry accuracy', '- Cross Border Import',        27, NULL, 100.00),
(132, 4, 'Draft customs entry accuracy', '- Cross Border Export',         6, NULL, 100.00),
-- Quality of Container
(133, 4, 'Quality of Container', 'Quality of Container',        42,    2,  95.00),
(134, 4, 'Quality of Container', '- Import (Reject by SG)',     27, NULL, 100.00),
(135, 4, 'Quality of Container', '- Import (Reject by KERRY)', NULL, NULL,   NULL),
(136, 4, 'Quality of Container', '- Export (Reject by GAC TH)', 15,   2,  87.00);

-- ════════════════════════════════════════════════════════════
--  Entry 5 – CROSS_BORDER  FEB 2026
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, kpi_entryId, SectionName, Label, Total, Missed, Pct) VALUES
-- On-time Delivery
(137, 5, 'On-time Delivery', 'On-time Delivery',                    25,    4,  84.00),
(138, 5, 'On-time Delivery', '- Cross Border Import',                8,    4,  50.00),
(139, 5, 'On-time Delivery', '- Cross Border Import - Actual',       8,    4,  50.00),
(140, 5, 'On-time Delivery', '- Cross Border Export',               17, NULL, 100.00),
(141, 5, 'On-time Delivery', '- Cross Border Export - Actual',      17, NULL, 100.00),
-- On time arrival at W/H vs slot time
(142, 5, 'On time arrival at W/H vs slot time', 'On time arrival at W/H vs slot time', 25,    5,  80.00),
(143, 5, 'On time arrival at W/H vs slot time', '- Cross Border Import',                8, NULL, 100.00),
(144, 5, 'On time arrival at W/H vs slot time', '- Cross Border Import - Actual',       8, NULL, 100.00),
(145, 5, 'On time arrival at W/H vs slot time', '- Cross Border Export',               17,    5,  71.00),
(146, 5, 'On time arrival at W/H vs slot time', '- Cross Border Export - Actual',      17,    5,  71.00),
-- On-time Billing
(147, 5, 'On-time Billing', 'On-time Billing',          14, NULL, 100.00),
(148, 5, 'On-time Billing', '- Cross Border Import',     8, NULL, 100.00),
(149, 5, 'On-time Billing', '- Cross Border Export',     6, NULL, 100.00),
-- Return entry under BIS19/Status 04 on time
(150, 5, 'Return entry under BIS19/Status 04 on time', 'Return entry under BIS19/Status 04 on time', NULL, NULL, NULL),
(151, 5, 'Return entry under BIS19/Status 04 on time', '- Cross Border Export (Entry)',               NULL, NULL, NULL),
-- Refund Import duty on time
(152, 5, 'Refund Import duty on time', 'Refund Import duty on time',              NULL, NULL, NULL),
(153, 5, 'Refund Import duty on time', '- Cross Border Import (FORM D)',           NULL, NULL, NULL),
(154, 5, 'Refund Import duty on time', '- Cross Border Import (FORM AI)',          NULL, NULL, NULL),
-- Communication and Solution response
(155, 5, 'Communication and Solution response', 'Communication and Solution response',        NULL, NULL, NULL),
(156, 5, 'Communication and Solution response', '- Contact person responds (Urgently case)', NULL, NULL, NULL),
(157, 5, 'Communication and Solution response', '- Contact person responds (Normally case)', NULL, NULL, NULL),
-- Billing Accuracy
(158, 5, 'Billing Accuracy', 'Billing Accuracy',          14, NULL, 100.00),
(159, 5, 'Billing Accuracy', '- Cross Border Import',      8, NULL, 100.00),
(160, 5, 'Billing Accuracy', '- Cross Border Export',      6, NULL, 100.00),
-- Draft customs entry accuracy
(161, 5, 'Draft customs entry accuracy', 'Draft customs entry accuracy', 16, NULL, 100.00),
(162, 5, 'Draft customs entry accuracy', '- Cross Border Import',         8, NULL, 100.00),
(163, 5, 'Draft customs entry accuracy', '- Cross Border Export',         8, NULL, 100.00),
-- Quality of Container
(164, 5, 'Quality of Container', 'Quality of Container',         25, NULL, 100.00),
(165, 5, 'Quality of Container', '- Import (Reject by SG)',       8, NULL, 100.00),
(166, 5, 'Quality of Container', '- Import (Reject by KERRY)',  NULL, NULL,   NULL),
(167, 5, 'Quality of Container', '- Export (Reject by GAC TH)', 17, NULL, 100.00);

-- ════════════════════════════════════════════════════════════
--  Entry 6 – CROSS_BORDER  MAR 2026
-- ════════════════════════════════════════════════════════════
INSERT INTO kpi_entry_item (Id, kpi_entryId, SectionName, Label, Total, Missed, Pct) VALUES
-- On-time Delivery
(168, 6, 'On-time Delivery', 'On-time Delivery',                    32,    9,  72.00),
(169, 6, 'On-time Delivery', '- Cross Border Import',               18,    7,  61.00),
(170, 6, 'On-time Delivery', '- Cross Border Import - Actual',      18,    6,  67.00),
(171, 6, 'On-time Delivery', '- Cross Border Export',               14,    3,  79.00),
(172, 6, 'On-time Delivery', '- Cross Border Export - Actual',      14,    3,  79.00),
-- On time arrival at W/H vs slot time
(173, 6, 'On time arrival at W/H vs slot time', 'On time arrival at W/H vs slot time', 32,    1,  97.00),
(174, 6, 'On time arrival at W/H vs slot time', '- Cross Border Import',               18, NULL, 100.00),
(175, 6, 'On time arrival at W/H vs slot time', '- Cross Border Import - Actual',      18, NULL, 100.00),
(176, 6, 'On time arrival at W/H vs slot time', '- Cross Border Export',               14,    1,  93.00),
(177, 6, 'On time arrival at W/H vs slot time', '- Cross Border Export - Actual',      14,    1,  93.00),
-- On-time Billing
(178, 6, 'On-time Billing', 'On-time Billing',          28, NULL, 100.00),
(179, 6, 'On-time Billing', '- Cross Border Import',    18, NULL, 100.00),
(180, 6, 'On-time Billing', '- Cross Border Export',    10, NULL, 100.00),
-- Return entry under BIS19/Status 04 on time
(181, 6, 'Return entry under BIS19/Status 04 on time', 'Return entry under BIS19/Status 04 on time', NULL, NULL, NULL),
(182, 6, 'Return entry under BIS19/Status 04 on time', '- Cross Border Export (Entry)',               NULL, NULL, NULL),
-- Refund Import duty on time
(183, 6, 'Refund Import duty on time', 'Refund Import duty on time',              NULL, NULL, NULL),
(184, 6, 'Refund Import duty on time', '- Cross Border Import (FORM D)',           NULL, NULL, NULL),
(185, 6, 'Refund Import duty on time', '- Cross Border Import (FORM AI)',          NULL, NULL, NULL),
-- Communication and Solution response
(186, 6, 'Communication and Solution response', 'Communication and Solution response',        NULL, NULL, NULL),
(187, 6, 'Communication and Solution response', '- Contact person responds (Urgently case)', NULL, NULL, NULL),
(188, 6, 'Communication and Solution response', '- Contact person responds (Normally case)', NULL, NULL, NULL),
-- Billing Accuracy
(189, 6, 'Billing Accuracy', 'Billing Accuracy',          28, NULL, 100.00),
(190, 6, 'Billing Accuracy', '- Cross Border Import',     18, NULL, 100.00),
(191, 6, 'Billing Accuracy', '- Cross Border Export',     10, NULL, 100.00),
-- Draft customs entry accuracy
(192, 6, 'Draft customs entry accuracy', 'Draft customs entry accuracy', 28, NULL, 100.00),
(193, 6, 'Draft customs entry accuracy', '- Cross Border Import',        18, NULL, 100.00),
(194, 6, 'Draft customs entry accuracy', '- Cross Border Export',        10, NULL, 100.00),
-- Quality of Container
(195, 6, 'Quality of Container', 'Quality of Container',         32, NULL, 100.00),
(196, 6, 'Quality of Container', '- Import (Reject by SG)',      18, NULL, 100.00),
(197, 6, 'Quality of Container', '- Import (Reject by KERRY)',  NULL, NULL,   NULL),
(198, 6, 'Quality of Container', '- Export (Reject by GAC TH)', 14, NULL, 100.00);

SET IDENTITY_INSERT kpi_entry_item OFF;

-- ─── Verify ───────────────────────────────────────────────
SELECT e.Id, e.Service, e.Month, e.Year, COUNT(i.Id) AS ItemCount
FROM   kpi_entry e
JOIN   kpi_entry_item i ON i.kpi_entryId = e.Id
WHERE  e.CustomerId = 'MEADJOHNSONNUTRITION(THAILAND)LTD'
GROUP BY e.Id, e.Service, e.Month, e.Year
ORDER BY e.Service, e.Year, e.Month;
