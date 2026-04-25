import React, { useState } from "react";
import { money } from "./spendingData";
import {
  Table,
  TableHeader,
  TableBody,
  TableRow,
  TableHead,
  TableCell,
} from "@/components/ui/table";
import { ChevronRight } from "lucide-react";

function pct(value, total) {
  if (!total) return "—";
  return (value / total * 100).toFixed(1) + "%";
}

function CategoryRow({ r, monthTotal, monthOutlay, ytdTotal, ytdOutlay }) {
  const [open, setOpen] = useState(false);
  const hasSubRows = r.subRows && r.subRows.length > 0;

  return (
    <>
      <TableRow
        className={`transition-colors ${hasSubRows ? "cursor-pointer" : ""} ${open ? "bg-orange-50/40" : "hover:bg-muted/50"}`}
        onClick={() => hasSubRows && setOpen(!open)}
      >
        <TableCell className="font-medium">
          <div className="flex items-center gap-2">
            {hasSubRows && (
              <ChevronRight className={`h-4 w-4 shrink-0 text-muted-foreground transition-transform duration-200 ${open ? "rotate-90" : ""}`} />
            )}
            {!hasSubRows && <span className="inline-block w-4" />}
            {r.category}
          </div>
        </TableCell>
        <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.amount)}</TableCell>
        <TableCell className="text-right tabular-nums text-slate-400 text-sm">{pct(r.amount, monthTotal)}</TableCell>
        <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.outlay)}</TableCell>
        <TableCell className="text-right tabular-nums text-slate-400 text-sm">{pct(r.outlay, monthOutlay)}</TableCell>
        <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.ytd)}</TableCell>
        <TableCell className="text-right tabular-nums text-slate-400 text-sm">{pct(r.ytd, ytdTotal)}</TableCell>
        <TableCell className="text-right tabular-nums text-muted-foreground">{money(r.ytdOutlay)}</TableCell>
        <TableCell className="text-right tabular-nums text-slate-400 text-sm">{pct(r.ytdOutlay, ytdOutlay)}</TableCell>
      </TableRow>
      {open && r.subRows.map((s, i) => (
        <TableRow key={i} className="bg-muted/20">
          <TableCell className="pl-10 text-sm text-muted-foreground">{s.category}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-muted-foreground">{money(s.amount)}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-slate-400">{pct(s.amount, monthTotal)}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-muted-foreground">{money(s.outlay)}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-slate-400">{pct(s.outlay, monthOutlay)}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-muted-foreground">{money(s.ytd)}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-slate-400">{pct(s.ytd, ytdTotal)}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-muted-foreground">{money(s.ytdOutlay)}</TableCell>
          <TableCell className="text-right tabular-nums text-sm text-slate-400">{pct(s.ytdOutlay, ytdOutlay)}</TableCell>
        </TableRow>
      ))}
    </>
  );
}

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
          <TableRow className="bg-wice-blue hover:bg-wice-blue">
            <TableHead className="text-white">Transport Mode</TableHead>
            <TableHead className="text-white text-right">Spending ({selectedMonthLabel})</TableHead>
            <TableHead className="text-white text-right">%</TableHead>
            <TableHead className="text-white text-right">Outlay ({selectedMonthLabel})</TableHead>
            <TableHead className="text-white text-right">%</TableHead>
            <TableHead className="text-white text-right">YTD Spending</TableHead>
            <TableHead className="text-white text-right">%</TableHead>
            <TableHead className="text-white text-right">YTD Outlay</TableHead>
            <TableHead className="text-white text-right">%</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {byCategoryForMonth.map((r) => (
            <CategoryRow key={r.category} r={r} monthTotal={monthTotal} monthOutlay={monthOutlay} ytdTotal={ytdTotal} ytdOutlay={ytdOutlay} />
          ))}
          <TableRow className="bg-muted/50 font-bold">
            <TableCell>TOTAL</TableCell>
            <TableCell className="text-right tabular-nums">{money(monthTotal)}</TableCell>
            <TableCell className="text-right tabular-nums text-slate-400 text-sm">100%</TableCell>
            <TableCell className="text-right tabular-nums">{money(monthOutlay)}</TableCell>
            <TableCell className="text-right tabular-nums text-slate-400 text-sm">100%</TableCell>
            <TableCell className="text-right tabular-nums">{money(ytdTotal)}</TableCell>
            <TableCell className="text-right tabular-nums text-slate-400 text-sm">100%</TableCell>
            <TableCell className="text-right tabular-nums">{money(ytdOutlay)}</TableCell>
            <TableCell className="text-right tabular-nums text-slate-400 text-sm">100%</TableCell>
          </TableRow>
        </TableBody>
      </Table>
    </div>
  );
}
