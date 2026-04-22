select jobtype, DestCode,
 sum(   NoOf20ftContainer + NoOf40ftContainer + NoOf45ftContainer )
  from vSeaExportBillOfLaddings
where customercode  in ('MEAJOH','MEAJOH03')
and etddate >= '2026-04-01'
and StatusCode != 'DEL' and StatusCode != 'CLS'
and ShipmentType !='M'
group by jobtype, DestCode