import React, { useEffect, useMemo, useState } from "react";
import {
  ResponsiveContainer,
  BarChart,
  Bar,
  CartesianGrid,
  XAxis,
  YAxis,
  Tooltip,
  Legend,
  LineChart,
  Line,
  Cell,
} from "recharts";

const cx = (...xs) => xs.filter(Boolean).join(" ");

const CUSTOMER_CODE = "MEAJOH,MEAJOH03";

const CATEGORY_COLORS = [
  "#1e293b", "#f59e0b", "#3b82f6", "#10b981", "#ef4444", "#8b5cf6", "#06b6d4", "#f97316",
];
const CURRENT_YEAR = new Date().getFullYear();

const MONTH_KEYS = [
  { key: "JAN", label: "Jan", num: 1 },
  { key: "FEB", label: "Feb", num: 2 },
  { key: "MAR", label: "Mar", num: 3 },
  { key: "APR", label: "Apr", num: 4 },
  { key: "MAY", label: "May", num: 5 },
  { key: "JUN", label: "Jun", num: 6 },
  { key: "JUL", label: "Jul", num: 7 },
  { key: "AUG", label: "Aug", num: 8 },
  { key: "SEP", label: "Sep", num: 9 },
  { key: "OCT", label: "Oct", num: 10 },
  { key: "NOV", label: "Nov", num: 11 },
  { key: "DEC", label: "Dec", num: 12 },
];

function money(n) {
  if (n == null || Number.isNaN(Number(n))) return "-";
  return new Intl.NumberFormat(undefined, { minimumFractionDigits: 0, maximumFractionDigits: 2 }).format(n);
}

function Card({ title, value, sub, tone = "default" }) {
  const toneCls =
    tone === "good"
      ? "bg-emerald-50 border-emerald-200"
      : tone === "warn"
      ? "bg-amber-50 border-amber-200"
      : tone === "bad"
      ? "bg-red-50 border-red-200"
      : "bg-white border-slate-200";

  return (
    <div className={cx("rounded-2xl border p-4", toneCls)}>
      <div className="text-xs font-semibold text-slate-600">{title}</div>
      <div className="mt-1 text-2xl font-bold text-slate-900">{value}</div>
      {sub && <div className="mt-1 text-xs text-slate-500">{sub}</div>}
    </div>
  );
}

function Panel({ title, right, children }) {
  return (
    <div className="rounded-2xl border bg-white">
      <div className="flex items-center justify-between gap-3 border-b bg-slate-50 px-4 py-3">
        <div className="text-sm font-semibold text-slate-800">{title}</div>
        {right}
      </div>
      <div className="p-4">{children}</div>
    </div>
  );
}

export default function ValueSpending() {
  const [year, setYear] = useState(CURRENT_YEAR);
  const [monthKey, setMonthKey] = useState(() => MONTH_KEYS[new Date().getMonth()].key);
  const [apiRows, setApiRows] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError(null);
    fetch(`/api/value-spending?customerCode=${encodeURIComponent(CUSTOMER_CODE)}&year=${year}`)
      .then((r) => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`);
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
          setError(e.message);
          setLoading(false);
        }
      });
    return () => { cancelled = true; };
  }, [year]);

  // Pivot flat [{category, year, month, amount, outlay}] → [{CATEGORIES, JAN, JAN_OUT, …, AMOUNT, OUTLAY}]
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
    // Build synthetic TOTAL row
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

  const monthTotal = useMemo(() => (totalRow ? Number(totalRow[monthKey] || 0) : 0), [totalRow, monthKey]);

  const ytdTotal = useMemo(() => (totalRow ? Number(totalRow.AMOUNT || 0) : 0), [totalRow]);
  const monthOutlay = useMemo(() => (totalRow ? Number(totalRow[`${monthKey}_OUT`] || 0) : 0), [totalRow, monthKey]);
  const ytdOutlay = useMemo(() => (totalRow ? Number(totalRow.OUTLAY || 0) : 0), [totalRow]);

  const byCategoryForMonth = useMemo(() => {
    // Sort categories by the selected month amount
    return rows
      .map((r) => ({
        category: r.CATEGORIES,
        amount: Number(r[monthKey] || 0),
        outlay: Number(r[`${monthKey}_OUT`] || 0),
        ytd: Number(r.AMOUNT || 0),
        ytdOutlay: Number(r.OUTLAY || 0),
      }))
      .sort((a, b) => b.amount - a.amount);
  }, [rows, monthKey]);

  const topCategory = useMemo(() => byCategoryForMonth[0] || null, [byCategoryForMonth]);

  const monthlyTotalsTrend = useMemo(() => {
    if (!totalRow) return [];
    return MONTH_KEYS.map((m) => ({
      month: m.label,
      total: Number(totalRow[m.key] || 0),
      outlay: Number(totalRow[`${m.key}_OUT`] || 0),
    }));
  }, [totalRow]);

  const categories = useMemo(() => rows.map((r) => r.CATEGORIES), [rows]);

  const monthlyCategoryData = useMemo(() => {
    return MONTH_KEYS.map((m) => {
      const entry = { month: m.label };
      rows.forEach((r) => {
        entry[r.CATEGORIES] = Number(r[m.key] || 0);
      });
      return entry;
    });
  }, [rows]);

  if (loading) return <div className="p-8 text-center text-slate-500">Loading…</div>;
  if (error) return <div className="p-8 text-center text-red-500">Error: {error}</div>;

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Value Spending Report</h1>
          <p className="mt-1 text-sm text-slate-600">
            Monthly spending by category (Customs / Transport / Storage / Others).
          </p>
        </div>

        <div className="flex items-center gap-2">
          <select
            value={year}
            onChange={(e) => setYear(Number(e.target.value))}
            className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-slate-300"
          >
            {[CURRENT_YEAR, CURRENT_YEAR - 1, CURRENT_YEAR - 2].map((y) => (
              <option key={y} value={y}>{y}</option>
            ))}
          </select>

          <select
            value={monthKey}
            onChange={(e) => setMonthKey(e.target.value)}
            className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-slate-300"
          >
            {MONTH_KEYS.map((m) => (
              <option key={m.key} value={m.key}>
                {m.label}
              </option>
            ))}
          </select>

          <button className="rounded-xl bg-slate-900 px-4 py-2 text-sm font-semibold text-white hover:bg-slate-800">
            Export
          </button>
        </div>
      </div>

      {/* KPI cards */}
      <div className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
        <Card title={`Revenue (${selectedMonthLabel})`} value={money(monthTotal)} sub="LocalSellAmt" />
        <Card title={`Outlay (${selectedMonthLabel})`} value={money(monthOutlay)} sub="LocalAdvanceSellAmt" />
        <Card title="YTD Revenue" value={money(ytdTotal)} sub="Sum of all months" />
        <Card title="YTD Outlay" value={money(ytdOutlay)} sub="Sum of all months" />
      </div>

      <div className="mt-4 grid gap-4 lg:grid-cols-12">
        {/* Monthly trend */}
        <div className="lg:col-span-6">
          <Panel title="Monthly total trend">
            <div className="h-72">
              <ResponsiveContainer width="100%" height="100%">
                <LineChart data={monthlyTotalsTrend}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="month" />
                  <YAxis />
                  <Tooltip />
                  <Legend />
                  <Line type="monotone" dataKey="total" name="Revenue" stroke="#1e293b" />
                  <Line type="monotone" dataKey="outlay" name="Outlay" stroke="#f59e0b" />
                </LineChart>
              </ResponsiveContainer>
            </div>
          </Panel>
        </div>

        {/* Category bar */}
        <div className="lg:col-span-6">
          <Panel title={`Spending by category (${selectedMonthLabel})`}>
            <div className="h-72">
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={byCategoryForMonth} layout="vertical" margin={{ left: 20 }}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis type="number" />
                  <YAxis type="category" dataKey="category" width={190} />
                  <Tooltip />
                  <Legend />
                  <Bar dataKey="amount" name="Revenue" fill="#1e293b" />
                  <Bar dataKey="outlay" name="Outlay" fill="#f59e0b" />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </Panel>
        </div>
      </div>

      {/* Stacked bar — monthly revenue by category */}
      <div className="mt-4">
        <Panel title="Monthly revenue by category">
          <div className="h-72">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={monthlyCategoryData} margin={{ left: 10 }}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="month" />
                <YAxis />
                <Tooltip formatter={(v) => money(v)} />
                <Legend />
                {categories.map((cat, i) => (
                  <Bar key={cat} dataKey={cat} stackId="rev" fill={CATEGORY_COLORS[i % CATEGORY_COLORS.length]} />
                ))}
              </BarChart>
            </ResponsiveContainer>
          </div>
        </Panel>
      </div>

      {/* Table */}
      <div className="mt-4 overflow-hidden rounded-2xl border bg-white">
        <div className="border-b bg-slate-50 px-4 py-3 text-sm font-semibold text-slate-800">
          Detail table
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead className="bg-slate-900 text-white">
              <tr>
                <th className="px-4 py-3 text-left font-semibold">Category</th>
                <th className="px-4 py-3 text-right font-semibold">Revenue ({selectedMonthLabel})</th>
                <th className="px-4 py-3 text-right font-semibold">Outlay ({selectedMonthLabel})</th>
                <th className="px-4 py-3 text-right font-semibold">YTD Revenue</th>
                <th className="px-4 py-3 text-right font-semibold">YTD Outlay</th>
              </tr>
            </thead>
            <tbody className="divide-y">
              {byCategoryForMonth.map((r) => (
                <tr key={r.category} className="hover:bg-slate-50">
                  <td className="px-4 py-3 font-medium text-slate-900">{r.category}</td>
                  <td className="px-4 py-3 text-right tabular-nums text-slate-700">{money(r.amount)}</td>
                  <td className="px-4 py-3 text-right tabular-nums text-slate-700">{money(r.outlay)}</td>
                  <td className="px-4 py-3 text-right tabular-nums text-slate-700">{money(r.ytd)}</td>
                  <td className="px-4 py-3 text-right tabular-nums text-slate-700">{money(r.ytdOutlay)}</td>
                </tr>
              ))}
              <tr className="bg-slate-50">
                <td className="px-4 py-3 font-bold text-slate-900">TOTAL</td>
                <td className="px-4 py-3 text-right font-bold tabular-nums text-slate-900">{money(monthTotal)}</td>
                <td className="px-4 py-3 text-right font-bold tabular-nums text-slate-900">{money(monthOutlay)}</td>
                <td className="px-4 py-3 text-right font-bold tabular-nums text-slate-900">{money(ytdTotal)}</td>
                <td className="px-4 py-3 text-right font-bold tabular-nums text-slate-900">{money(ytdOutlay)}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>


    </div>
  );
}