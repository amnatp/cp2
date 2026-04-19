import React, { useEffect, useMemo, useState } from "react";
import { PageLoader } from "@/components/ui/spinner";
import { useAuthFetch } from "@/lib/useAuthFetch";
import { apiErrorMessage } from "@/lib/utils";
import { CURRENT_YEAR, MONTH_KEYS, money } from "../components/spending/spendingData";
import SpendingFilters from "../components/spending/SpendingFilters";
import SpendingCharts from "../components/spending/SpendingCharts";
import SpendingTable from "../components/spending/SpendingTable";
import Card from "../components/ui/Card";

export default function ValueSpending() {
  const authFetch = useAuthFetch();
  const [year, setYear] = useState(CURRENT_YEAR);
  const [monthKey, setMonthKey] = useState(() => MONTH_KEYS[new Date().getMonth()].key);
  const [apiRows, setApiRows] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError(null);
    authFetch(`/api/value-spending?year=${year}`)
      .then((r) => {
        if (!r.ok) throw Object.assign(new Error("fetch"), { status: r.status });
        return r.json();
      })
      .then((data) => {
        if (!cancelled) {
          setApiRows(data);
          setLoading(false);
        }
      })
      .catch((e) => {
        if (!cancelled) {
          setError(apiErrorMessage(e));
          setLoading(false);
        }
      });
    return () => { cancelled = true; };
  }, [year, authFetch]);

  const { rows, totalRow } = useMemo(() => {
    const byCategory = {};
    apiRows.forEach((r) => {
      if (!byCategory[r.category]) byCategory[r.category] = { rev: {}, out: {} };
      const b = byCategory[r.category];
      b.rev[r.month] = (b.rev[r.month] ?? 0) + Number(r.amount);
      b.out[r.month] = (b.out[r.month] ?? 0) + Number(r.outlay);
    });
    const nonTotal = Object.entries(byCategory).map(([cat, { rev, out }]) => {
      const row = { CATEGORIES: cat };
      let ytdRev = 0, ytdOut = 0;
      MONTH_KEYS.forEach((m) => {
        row[m.key] = rev[m.num] ?? 0;
        row[`${m.key}_OUT`] = out[m.num] ?? 0;
        ytdRev += rev[m.num] ?? 0;
        ytdOut += out[m.num] ?? 0;
      });
      row.AMOUNT = ytdRev;
      row.OUTLAY = ytdOut;
      return row;
    });
    const total = { CATEGORIES: "TOTAL", AMOUNT: 0, OUTLAY: 0 };
    MONTH_KEYS.forEach((m) => {
      total[m.key] = nonTotal.reduce((s, r) => s + (r[m.key] ?? 0), 0);
      total[`${m.key}_OUT`] = nonTotal.reduce((s, r) => s + (r[`${m.key}_OUT`] ?? 0), 0);
      total.AMOUNT += total[m.key];
      total.OUTLAY += total[`${m.key}_OUT`];
    });
    return { rows: nonTotal, totalRow: nonTotal.length ? total : null };
  }, [apiRows]);

  const selectedMonthLabel = useMemo(
    () => MONTH_KEYS.find((m) => m.key === monthKey)?.label ?? monthKey,
    [monthKey]
  );

  const monthTotal   = useMemo(() => (totalRow ? Number(totalRow[monthKey] || 0) : 0), [totalRow, monthKey]);
  const ytdTotal     = useMemo(() => (totalRow ? Number(totalRow.AMOUNT || 0) : 0), [totalRow]);
  const monthOutlay  = useMemo(() => (totalRow ? Number(totalRow[`${monthKey}_OUT`] || 0) : 0), [totalRow, monthKey]);
  const ytdOutlay    = useMemo(() => (totalRow ? Number(totalRow.OUTLAY || 0) : 0), [totalRow]);

  const byCategoryForMonth = useMemo(() =>
    rows
      .map((r) => ({
        category: r.CATEGORIES,
        amount:    Number(r[monthKey] || 0),
        outlay:    Number(r[`${monthKey}_OUT`] || 0),
        ytd:       Number(r.AMOUNT || 0),
        ytdOutlay: Number(r.OUTLAY || 0),
      }))
      .sort((a, b) => b.amount - a.amount),
  [rows, monthKey]);

  const monthlyTotalsTrend = useMemo(() => {
    if (!totalRow) return [];
    return MONTH_KEYS.map((m) => ({
      month:  m.label,
      total:  Number(totalRow[m.key] || 0),
      outlay: Number(totalRow[`${m.key}_OUT`] || 0),
    }));
  }, [totalRow]);

  const categories        = useMemo(() => rows.map((r) => r.CATEGORIES), [rows]);
  const monthlyCategoryData = useMemo(() =>
    MONTH_KEYS.map((m) => {
      const entry = { month: m.label };
      rows.forEach((r) => { entry[r.CATEGORIES] = Number(r[m.key] || 0); });
      return entry;
    }),
  [rows]);

  if (loading) return <PageLoader message="Loading spending data…" />;
  if (error)   return (
    <div className="py-24 text-center text-sm text-destructive">
      Failed to load spending data: {error}
    </div>
  );

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Value Spending Report</h1>
          <p className="mt-1 text-sm text-slate-600">
            Monthly spending by category (Customs / Transport / Storage / Others).
          </p>
        </div>
        <SpendingFilters year={year} setYear={setYear} monthKey={monthKey} setMonthKey={setMonthKey} />
      </div>

      <div className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
        <Card title={`Spending (${selectedMonthLabel})`} value={money(monthTotal)}  sub="LocalSellAmt" />
        <Card title={`Outlay (${selectedMonthLabel})`}  value={money(monthOutlay)} sub="LocalAdvanceSellAmt" />
        <Card title="YTD Spending" value={money(ytdTotal)}  sub="Sum of all months" />
        <Card title="YTD Outlay"  value={money(ytdOutlay)} sub="Sum of all months" />
      </div>

      <SpendingCharts
        monthlyTotalsTrend={monthlyTotalsTrend}
        byCategoryForMonth={byCategoryForMonth}
        monthlyCategoryData={monthlyCategoryData}
        categories={categories}
        selectedMonthLabel={selectedMonthLabel}
      />

      <SpendingTable
        byCategoryForMonth={byCategoryForMonth}
        monthTotal={monthTotal}
        monthOutlay={monthOutlay}
        ytdTotal={ytdTotal}
        ytdOutlay={ytdOutlay}
        selectedMonthLabel={selectedMonthLabel}
      />
    </div>
  );
}
