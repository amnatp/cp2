select jobtype, * from vSeaExportBillOfLaddings
where customercode  in ('MEAJOH','MEAJOH03')
and etd >= '2026-04-01'