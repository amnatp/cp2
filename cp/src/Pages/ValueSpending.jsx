import React, { useMemo, useState } from "react";
import {
  ResponsiveContainer,
  BarChart,
  Bar,
  CartesianGrid,
  XAxis,
  YAxis,
  Tooltip,
  LineChart,
  Line,
} from "recharts";

const cx = (...xs) => xs.filter(Boolean).join(" ");

// Based on your uploaded "VALUE SPENDING MONTHLY REPORT  DEC2025.xlsm" Sheet1 layout:
// CATEGORIES, JAN..DEC (OCT is labeled "OTC" in the file), AMOUNT (YTD total)
const RAW = [
  {
    CATEGORIES: "Customs Brokerage Import",
    JAN: 93350,
    FEB: 91600,
    MAR: 113850,
    APR: 82700,
    MAY: 64350,
    JUN: 123300,
    JUL: 93350,
    AUG: 143750,
    SEP: 85750,
    OTC: 115650,
    NOV: 108750,
    DEC: 248333,
    AMOUNT: 1364733,
  },
  {
    CATEGORIES: "Customs Brokerage Export",
    JAN: 57950,
    FEB: 41700,
    MAR: 45100,
    APR: 99500,
    MAY: 52250,
    JUN: 39850,
    JUL: 60200,
    AUG: 61300,
    SEP: 49000,
    OTC: 46950,
    NOV: 131650,
    DEC: 70000,
    AMOUNT: 755450,
  },
  {
    CATEGORIES: "Cross Border Transportation Export",
    JAN: 738000,
    FEB: 1071000,
    MAR: 1030000,
    APR: 714000,
    MAY: 736000,
    JUN: 1092000,
    JUL: 252000,
    AUG: 1008000,
    SEP: 462000,
    OTC: 588000,
    NOV: 630000,
    DEC: 588000,
    AMOUNT: 8909000,
  },
  {
    CATEGORIES: "Cross Border Transportation Import",
    JAN: 448000,
    FEB: 320000,
    MAR: 320000,
    APR: 704000,
    MAY: 512000,
    JUN: 1472000,
    JUL: 1472000,
    AUG: 704000,
    SEP: 192000,
    OTC: 384000,
    NOV: 448000,
    DEC: 384000,
    AMOUNT: 7360000,
  },
  {
    CATEGORIES: "Inland Transportation Export+Import",
    JAN: 319200,
    FEB: 332200,
    MAR: 386650,
    APR: 531600,
    MAY: 179010,
    JUN: 114050,
    JUL: 259300,
    AUG: 296300,
    SEP: 55100,
    OTC: 325900,
    NOV: 262080,
    DEC: 107400,
    AMOUNT: 3168790,
  },
  {
    CATEGORIES: "Demurrage Charge",
    JAN: 28800,
    FEB: 43000,
    MAR: 44400,
    APR: 3500,
    MAY: 17100,
    JUN: 13300,
    JUL: 0,
    AUG: 53800,
    SEP: 26400,
    OTC: 74200,
    NOV: 205155,
    DEC: 358931,
    AMOUNT: 868586,
  },
  {
    CATEGORIES: "Detention Charge",
    JAN: 1166200,
    FEB: 82900,
    MAR: 282800,
    APR: 99300,
    MAY: 26600,
    JUN: 504300,
    JUL: 26600,
    AUG: 65600,
    SEP: 113950,
    OTC: 533500,
    NOV: 160200,
    DEC: 15800,
    AMOUNT: 3077750,
  },
  {
    CATEGORIES: "Storage Charge",
    JAN: 41388.08,
    FEB: 57854.9,
    MAR: 57324.4,
    APR: 264475.67,
    MAY: 121314.46,
    JUN: 120344.66,
    JUL: 143287.98,
    AUG: 389156.35,
    SEP: 74479.49,
    OTC: 138868.84,
    NOV: 194334.68,
    DEC: 137391.21,
    AMOUNT: 1740220.72,
  },
  {
    CATEGORIES: "Others",
    JAN: 1043103.08,
    FEB: 622100.23,
    MAR: 758761.12,
    APR: 760312.81,
    MAY: 368970.57,
    JUN: 600006.21,
    JUL: 496310.3,
    AUG: 895425.91,
    SEP: 600263.46,
    OTC: 1196086.02,
    NOV: 963466.56,
    DEC: 841874.75,
    AMOUNT: 9146681.02,
  },
  // TOTAL row (useful for monthly total line chart)
  {
    CATEGORIES: "TOTAL",
    JAN: 3935991.16,
    FEB: 2662355.13,
    MAR: 3038885.52,
    APR: 3259388.48,
    MAY: 2077595.03,
    JUN: 4079150.87,
    JUL: 2803048.28,
    AUG: 3617332.26,
    SEP: 1658942.95,
    OTC: 3403154.86,
    NOV: 3103636.24,
    DEC: 2751729.96,
    AMOUNT: 36391210.74,
  },
];

const MONTH_KEYS = [
  { key: "JAN", label: "Jan" },
  { key: "FEB", label: "Feb" },
  { key: "MAR", label: "Mar" },
  { key: "APR", label: "Apr" },
  { key: "MAY", label: "May" },
  { key: "JUN", label: "Jun" },
  { key: "JUL", label: "Jul" },
  { key: "AUG", label: "Aug" },
  { key: "SEP", label: "Sep" },
  { key: "OTC", label: "Oct" }, // file says OTC
  { key: "NOV", label: "Nov" },
  { key: "DEC", label: "Dec" },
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
  const [monthKey, setMonthKey] = useState("DEC");

  const { rows, totalRow } = useMemo(() => {
    const total = RAW.find((r) => r.CATEGORIES === "TOTAL");
    const nonTotal = RAW.filter((r) => r.CATEGORIES !== "TOTAL");
    return { rows: nonTotal, totalRow: total };
  }, []);

  const selectedMonthLabel = useMemo(
    () => MONTH_KEYS.find((m) => m.key === monthKey)?.label ?? monthKey,
    [monthKey]
  );

  const monthTotal = useMemo(() => (totalRow ? Number(totalRow[monthKey] || 0) : 0), [totalRow, monthKey]);

  const prevMonthKey = useMemo(() => {
    const idx = MONTH_KEYS.findIndex((m) => m.key === monthKey);
    return idx > 0 ? MONTH_KEYS[idx - 1].key : null;
  }, [monthKey]);

  const prevTotal = useMemo(() => {
    if (!prevMonthKey || !totalRow) return null;
    return Number(totalRow[prevMonthKey] || 0);
  }, [prevMonthKey, totalRow]);

  const momPct = useMemo(() => {
    if (prevTotal == null || prevTotal === 0) return null;
    return ((monthTotal - prevTotal) / prevTotal) * 100;
  }, [monthTotal, prevTotal]);

  const ytdTotal = useMemo(() => (totalRow ? Number(totalRow.AMOUNT || 0) : 0), [totalRow]);

  const byCategoryForMonth = useMemo(() => {
    // Sort categories by the selected month amount
    return rows
      .map((r) => ({
        category: r.CATEGORIES,
        amount: Number(r[monthKey] || 0),
        ytd: Number(r.AMOUNT || 0),
      }))
      .sort((a, b) => b.amount - a.amount);
  }, [rows, monthKey]);

  const topCategory = useMemo(() => byCategoryForMonth[0] || null, [byCategoryForMonth]);

  const monthlyTotalsTrend = useMemo(() => {
    if (!totalRow) return [];
    return MONTH_KEYS.map((m) => ({
      month: m.label,
      total: Number(totalRow[m.key] || 0),
    }));
  }, [totalRow]);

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
        <Card title={`Total spending (${selectedMonthLabel})`} value={money(monthTotal)} sub="All categories" />
        <Card
          title="MoM change"
          value={momPct == null ? "-" : `${momPct >= 0 ? "+" : ""}${momPct.toFixed(1)}%`}
          sub={prevMonthKey ? `vs ${MONTH_KEYS.find((m) => m.key === prevMonthKey)?.label}` : "No previous month"}
          tone={momPct == null ? "default" : momPct <= 0 ? "good" : "warn"}
        />
        <Card title="YTD total" value={money(ytdTotal)} sub="Sum of all months" />
        <Card
          title={`Top category (${selectedMonthLabel})`}
          value={topCategory ? `${topCategory.category}` : "-"}
          sub={topCategory ? `Amount: ${money(topCategory.amount)}` : ""}
        />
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
                  <Line type="monotone" dataKey="total" name="Total" />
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
                  <Bar dataKey="amount" name="Amount" />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </Panel>
        </div>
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
                <th className="px-4 py-3 text-right font-semibold">{selectedMonthLabel}</th>
                <th className="px-4 py-3 text-right font-semibold">YTD (AMOUNT)</th>
              </tr>
            </thead>
            <tbody className="divide-y">
              {byCategoryForMonth.map((r) => (
                <tr key={r.category} className="hover:bg-slate-50">
                  <td className="px-4 py-3 font-medium text-slate-900">{r.category}</td>
                  <td className="px-4 py-3 text-right tabular-nums text-slate-700">{money(r.amount)}</td>
                  <td className="px-4 py-3 text-right tabular-nums text-slate-700">{money(r.ytd)}</td>
                </tr>
              ))}
              <tr className="bg-slate-50">
                <td className="px-4 py-3 font-bold text-slate-900">TOTAL</td>
                <td className="px-4 py-3 text-right font-bold tabular-nums text-slate-900">{money(monthTotal)}</td>
                <td className="px-4 py-3 text-right font-bold tabular-nums text-slate-900">{money(ytdTotal)}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <div className="mt-6 text-xs text-slate-400">
        Next: connect this page to your backend API (or parse Excel server-side) instead of the embedded sample dataset.
      </div>
    </div>
  );
}