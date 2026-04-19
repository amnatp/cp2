import React from "react";
import { money } from "./spendingData";
import {
  Table,
  TableHeader,
  TableBody,
  TableRow,
  TableHead,
  TableCell,
} from "@/components/ui/table";

export default function SpendingTable({
  byCategoryForMonth,
  monthTotal,
  monthOutlay,
  ytdTotal,
  ytdOutlay,
  selectedMonthLabel,
}) {
  return (
    <div className="mt-4 overflow-hidden rounded-2xl border bg-card">
      <div className="border-b bg-muted/40 px-4 py-3 text-sm font-semibold">
        Detail table
      </div>
      <Table>
        <TableHeader>
          <TableRow className="bg-wice-navy hover:bg-wice-navy">
            <TableHead className="text-white">Category</TableHead>
            <TableHead className="text-white text-right">Spending ({selectedMonthLabel})</TableHead>
            <TableHead className="text-white text-right">Outlay ({selectedMonthLabel})</TableHead>
            <TableHead className="text-white text-right">YTD Spending</TableHead>
            <TableHead className="text-white text-right">YTD Outlay</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {byCategoryForMonth.map((r) => (
            <TableRow key={r.category}>
              <TableCell className="font-medium">{r.category}</TableCell>
              <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.amount)}</TableCell>
              <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.outlay)}</TableCell>
              <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.ytd)}</TableCell>
              <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.ytdOutlay)}</TableCell>
            </TableRow>
          ))}
          <TableRow className="bg-muted/50 font-bold">
            <TableCell>TOTAL</TableCell>
            <TableCell className="text-right tabular-nums">{money(monthTotal)}</TableCell>
            <TableCell className="text-right tabular-nums">{money(monthOutlay)}</TableCell>
            <TableCell className="text-right tabular-nums">{money(ytdTotal)}</TableCell>
            <TableCell className="text-right tabular-nums">{money(ytdOutlay)}</TableCell>
          </TableRow>
        </TableBody>
      </Table>
    </div>
  );
}
