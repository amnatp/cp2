import React, { useEffect, useMemo, useState } from "react";
import {
  ResponsiveContainer,
  LineChart,
  Line,
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ReferenceLine,
} from "recharts";

const cx = (...xs) => xs.filter(Boolean).join(" ");

const MONTH_ABBR = ["JAN","FEB","MAR","APR","MAY","JUN","JUL","AUG","SEP","OCT","NOV","DEC"];

const MODE_TABS = [
  { key: "SEA_AIR",      label: "Sea & Air" },
  { key: "CROSS_BORDER", label: "Cross-border" },
];

/* ─── Template KPI structure ─────────────────────────────────────────────────── */
const TEMPLATE_ITEMS = {
  SEA_AIR: [
    // ─ Section ─────────────────────────────────────────────────────────────
    { type: "section", label: "On-time Shipment Clearing" },
    { type: "category", criterionId:  1, label: "On-time Customs clearance",                  kpiDays: "3",          targetKpi: "98%" },
    { type: "sub",      criterionId:  2, label: "- Sea Import - FCL (Container)" },
    { type: "sub",      criterionId:  3, label: "- Sea Import - FCL (Container) - Actual" },
    { type: "sub",      criterionId:  4, label: "- Sea Import - LCL (Shipment)" },
    { type: "sub",      criterionId:  5, label: "- Sea Import - LCL (Shipment) - Actual" },
    { type: "sub",      criterionId:  6, label: "- Air Import (Shipment)" },
    { type: "sub",      criterionId:  7, label: "- Air Import (Shipment) - Actual" },
    { type: "category", criterionId:  8, label: "On time arrival at W/H vs slot time",        kpiDays: "0.5 Hrs.",   targetKpi: "98%" },
    { type: "sub",      criterionId:  9, label: "- Sea Export (Container)" },
    { type: "sub",      criterionId: 10, label: "- Sea Export (Container) - Actual" },
    { type: "sub",      criterionId: 11, label: "- Sea Import (Container)" },
    { type: "sub",      criterionId: 12, label: "- Sea Import (Container) - Actual" },
    { type: "category", criterionId: 13, label: "On-time Billing",                            kpiDays: "14",         targetKpi: "98%" },
    { type: "sub",      criterionId: 14, label: "- Sea Import (Shipment)" },
    { type: "sub",      criterionId: 15, label: "- Sea Export (Shipment)" },
    { type: "sub",      criterionId: 16, label: "- Air Import (Shipment)" },
    { type: "sub",      criterionId: 17, label: "- Air Export (Shipment)" },
    { type: "category", criterionId: 18, label: "Return entry under BIS19/Status 04 on time", kpiDays: "10",         targetKpi: "98%" },
    { type: "sub",      criterionId: 19, label: "- Sea Export (Entry)" },
    { type: "sub",      criterionId: 20, label: "- Air Export (Entry)" },
    { type: "category", criterionId: 21, label: "Refund Import duty on time",                 kpiDays: "60",         targetKpi: "100%" },
    { type: "sub",      criterionId: 22, label: "- Re-Export Sea Import (Form D and COO)" },
    { type: "category", criterionId: 23, label: "Communication and Solution response",        kpiDays: "",           targetKpi: "98%" },
    { type: "sub",      criterionId: 24, label: "- Contact person responds (Urgently case)",  kpiDays: "24 Hrs." },
    { type: "sub",      criterionId: 25, label: "- Contact person responds (Normally case)",  kpiDays: "48 Hrs." },
    // ─ Section ─────────────────────────────────────────────────────────────
    { type: "section", label: "Accuracy" },
    { type: "category", criterionId: 26, label: "Billing Accuracy",                           kpiDays: "Hit/Missed", targetKpi: "100%" },
    { type: "sub",      criterionId: 27, label: "- Sea Import (Shipment)" },
    { type: "sub",      criterionId: 28, label: "- Sea Export (Shipment)" },
    { type: "sub",      criterionId: 29, label: "- Air Import (Shipment)" },
    { type: "sub",      criterionId: 30, label: "- Air Export (Shipment)" },
    { type: "category", criterionId: 31, label: "Draft customs entry accuracy",               kpiDays: "Hit/Missed", targetKpi: "100%" },
    { type: "sub",      criterionId: 32, label: "- Sea Import (Entry)" },
    { type: "sub",      criterionId: 33, label: "- Sea Export (Entry)" },
    { type: "sub",      criterionId: 34, label: "- Air Import (Entry)" },
    { type: "sub",      criterionId: 35, label: "- Air Export (Entry)" },
  ],
  CROSS_BORDER: [
    // ─ Section ─────────────────────────────────────────────────────────────
    { type: "section", label: "On-time Shipment" },
    { type: "category", criterionId: 36, label: "On-time Delivery",                           kpiDays: "3",          targetKpi: "98%" },
    { type: "sub",      criterionId: 37, label: "- Cross Border Import" },
    { type: "sub",      criterionId: 38, label: "- Cross Border Import - Actual" },
    { type: "sub",      criterionId: 39, label: "- Cross Border Export" },
    { type: "sub",      criterionId: 40, label: "- Cross Border Export - Actual" },
    { type: "category", criterionId: 41, label: "On time arrival at W/H vs slot time",        kpiDays: "0.5 Hrs.",   targetKpi: "98%" },
    { type: "sub",      criterionId: 42, label: "- Cross Border Import" },
    { type: "sub",      criterionId: 43, label: "- Cross Border Import - Actual" },
    { type: "sub",      criterionId: 44, label: "- Cross Border Export" },
    { type: "sub",      criterionId: 45, label: "- Cross Border Export - Actual" },
    { type: "category", criterionId: 46, label: "On-time Billing",                            kpiDays: "14",         targetKpi: "98%" },
    { type: "sub",      criterionId: 47, label: "- Cross Border Import" },
    { type: "sub",      criterionId: 48, label: "- Cross Border Export" },
    { type: "category", criterionId: 49, label: "Return entry under BIS19/Status 04 on time", kpiDays: "10",         targetKpi: "98%" },
    { type: "sub",      criterionId: 50, label: "- Cross Border Export (Entry)" },
    { type: "category", criterionId: 51, label: "Refund Import duty on time",                 kpiDays: "60",         targetKpi: "100%" },
    { type: "sub",      criterionId: 52, label: "- Cross Border Import (FORM D)" },
    { type: "sub",      criterionId: 53, label: "- Cross Border Import (FORM AI)" },
    { type: "category", criterionId: 54, label: "Communication and Solution response",        kpiDays: "",           targetKpi: "98%" },
    { type: "sub",      criterionId: 55, label: "- Contact person responds (Urgently case)",  kpiDays: "24 Hrs." },
    { type: "sub",      criterionId: 56, label: "- Contact person responds (Normally case)",  kpiDays: "48 Hrs." },
    // ─ Section ─────────────────────────────────────────────────────────────
    { type: "section", label: "Accuracy" },
    { type: "category", criterionId: 57, label: "Billing Accuracy",                           kpiDays: "Hit/Missed", targetKpi: "100%" },
    { type: "sub",      criterionId: 58, label: "- Cross Border Import" },
    { type: "sub",      criterionId: 59, label: "- Cross Border Export" },
    { type: "category", criterionId: 60, label: "Draft customs entry accuracy",               kpiDays: "Hit/Missed", targetKpi: "100%" },
    { type: "sub",      criterionId: 61, label: "- Cross Border Import" },
    { type: "sub",      criterionId: 62, label: "- Cross Border Export" },
    { type: "category", criterionId: 63, label: "Quality of Container",                       kpiDays: "Hit/Missed", targetKpi: "100%" },
    { type: "sub",      criterionId: 64, label: "- Import (Reject by SG)" },
    { type: "sub",      criterionId: 65, label: "- Import (Reject by KERRY)" },
    { type: "sub",      criterionId: 66, label: "- Export (Reject by GAC TH)" },
  ],
};

/* ─── helpers ───────────────────────────────────────────────────────────────── */
function parsePct(pct) {
  if (pct === null || pct === undefined || pct === "") return null;
  const s = String(pct).trim();
  const withSign = s.endsWith("%") ? s.slice(0, -1) : null;
  const n = Number.parseFloat(withSign ?? s);
  if (Number.isNaN(n)) return null;
  if (withSign !== null) return n;
  if (n >= 0 && n <= 1) return Math.round(n * 10000) / 100;
  return n;
}

/** No data → default to 0% */
function effectivePct(pct) {
  return parsePct(pct) ?? 0;
}

function fmtPct(n) {
  if (n === null) return "—";
  return `${n.toFixed(0)}%`;
}

function fmtNum(v) {
  return v != null ? String(v) : "0";
}

function toMonthLabel(monthNum) {
  return MONTH_ABBR[monthNum - 1] ?? String(monthNum);
}

function getPctColor(n) {
  if (n === null) return "#94a3b8";
  if (n >= 95)   return "#16a34a";
  if (n >= 85)   return "#d97706";
  return "#dc2626";
}

const CUSTOMER_ID = "MEAJOH,MEAJOH03";

/* ─── Build rows from template + API entries ─────────────────────────────────── */
function buildRows(mode, entries) {
  const now = new Date();
  const currentYear = now.getFullYear();
  const currentMonth = now.getMonth() + 1;

  const monthCols = Array.from({ length: currentMonth }, (_, i) => ({
    key: `${currentYear}-${i + 1}`,
    monthNum: i + 1,
    label: toMonthLabel(i + 1),
  }));

  const entryByMonth = {};
  (entries ?? []).forEach((e) => {
    const mNum = MONTH_ABBR.indexOf(e.month?.toUpperCase()) + 1;
    if (mNum > 0) entryByMonth[mNum] = e;
  });

  function findItem(col, criterionId) {
    const entry = entryByMonth[col.monthNum];
    return entry?.items?.find((it) => it.criterionId === criterionId) ?? null;
  }

  function makeDataRow(type, label, criterionId, kpiDays, targetKpi) {
    const monthData = monthCols.map((col) => findItem(col, criterionId));
    let ytdTotal = null, ytdMissed = null;
    const pctVals = [];
    monthData.forEach((d) => {
      if (d !== null) {
        ytdTotal = (ytdTotal ?? 0) + (d.total ?? 0);
        ytdMissed = (ytdMissed ?? 0) + (d.missed ?? 0);
        const p = parsePct(d.pct);
        if (p !== null) pctVals.push(p);
      }
    });
    const ytdPct = pctVals.length
      ? pctVals.reduce((s, v) => s + v, 0) / pctVals.length
      : null;
    return { type, label, kpiDays: kpiDays ?? "", targetKpi: targetKpi ?? "", monthData, ytdTotal, ytdMissed, ytdPct };
  }

  const rows = [];
  (TEMPLATE_ITEMS[mode] ?? []).forEach((item) => {
    if (item.type === "section") {
      rows.push({ type: "section", label: item.label });
    } else if (item.type === "category") {
      rows.push(makeDataRow("category", item.label, item.criterionId, item.kpiDays, item.targetKpi));
    } else {
      rows.push(makeDataRow("sub", item.label, item.criterionId, item.kpiDays ?? "", ""));
    }
  });

  return { rows, monthCols, year: currentYear };
}

/* ─── Section header row ─────────────────────────────────────────────────────*/
function SectionHeaderRow({ label, colCount }) {
  return (
    <tr>
      <td
        colSpan={colCount}
        className="border-b border-t border-slate-200 bg-sky-50 px-3 py-1.5 text-xs font-bold italic underline text-sky-800"
      >
        {label}
      </td>
    </tr>
  );
}

/* ─── Data cell group: Total / Missed / % ────────────────────────────────────*/
function DataCells({ d, isCategory }) {
  const n = effectivePct(d?.pct);
  const color = getPctColor(n);
  return (
    <>
      <td className={cx("px-2 py-1.5 text-center tabular-nums text-xs border-r border-slate-100", isCategory && "font-semibold")}>
        {fmtNum(d?.total)}
      </td>
      <td className={cx("px-2 py-1.5 text-center tabular-nums text-xs border-r border-slate-100", (d?.missed ?? 0) > 0 ? "text-red-600 font-semibold" : "text-slate-400")}>
        {fmtNum(d?.missed)}
      </td>
      <td
        className="px-2 py-1.5 text-center tabular-nums text-xs font-bold border-r-2 border-slate-200"
        style={{ color }}
      >
        {fmtPct(n)}
      </td>
    </>
  );
}

/* ─── YTD cell group ──────────────────────────────────────────────────────── */
function YtdCells({ total, missed, pct, isCategory }) {
  const n = effectivePct(pct);
  const color = getPctColor(n);
  return (
    <>
      <td className={cx("px-2 py-1.5 text-center tabular-nums text-xs border-r border-slate-100 bg-amber-50/40", isCategory && "font-semibold")}>
        {fmtNum(total)}
      </td>
      <td className={cx("px-2 py-1.5 text-center tabular-nums text-xs border-r border-slate-100 bg-amber-50/40", (missed ?? 0) > 0 ? "text-red-600 font-semibold" : "text-slate-400")}>
        {fmtNum(missed)}
      </td>
      <td
        className="px-2 py-1.5 text-center tabular-nums text-xs font-bold bg-amber-50/40"
        style={{ color }}
      >
        {fmtPct(n)}
      </td>
    </>
  );
}

/* ─── Main page ─────────────────────────────────────────────────────────────── */
export default function ReportsKpi() {
  const [mode, setMode] = useState("SEA_AIR");
  const [entries, setEntries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;
    fetch(`/api/kpi?customerId=${encodeURIComponent(CUSTOMER_ID)}`)
      .then((r) => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`);
        return r.json();
      })
      .then((data) => {
        if (!cancelled) {
          setEntries(Array.isArray(data) ? data : []);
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
  }, []);

  const filteredEntries = useMemo(
    () => entries.filter((e) => e.service === mode),
    [entries, mode]
  );

  const { rows, monthCols, year } = useMemo(() => buildRows(mode, filteredEntries), [mode, filteredEntries]);

  const totalColCount = 3 + monthCols.length * 3 + 3;

  const avgRow = useMemo(() => {
    const catRows = rows.filter((r) => r.type === "category");
    return monthCols.map((_col, ci) => {
      const vals = catRows.map((r) => parsePct(r.monthData[ci]?.pct)).filter((v) => v !== null);
      return vals.length ? vals.reduce((s, v) => s + v, 0) / vals.length : null;
    });
  }, [rows, monthCols]);

  const avgYtd = useMemo(() => {
    const catRows = rows.filter((r) => r.type === "category");
    const vals = catRows.map((r) => parsePct(r.ytdPct)).filter((v) => v !== null);
    return vals.length ? vals.reduce((s, v) => s + v, 0) / vals.length : null;
  }, [rows]);

  const trendData = useMemo(() =>
    monthCols.map((col, ci) => ({
      month: col.label,
      avg: avgRow[ci] !== null ? Math.round(avgRow[ci] * 10) / 10 : null,
    })),
  [monthCols, avgRow]);

  const categoryYtdData = useMemo(() =>
    rows
      .filter((r) => r.type === "category")
      .map((r) => ({
        name: r.label.length > 30 ? r.label.slice(0, 28) + "…" : r.label,
        ytd: r.ytdPct !== null ? Math.round(r.ytdPct * 10) / 10 : 0,
        target: parsePct(r.targetKpi) ?? 98,
      })),
  [rows]);

  return (
    <div>
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Reports &amp; KPIs</h1>
          <p className="mt-0.5 text-xs text-slate-400">KPI Customs brokerage — monthly performance</p>
        </div>

        <div className="inline-flex gap-1 rounded-xl border border-slate-200 bg-slate-100 p-1">
          {MODE_TABS.map((t) => (
            <button
              key={t.key}
              type="button"
              onClick={() => setMode(t.key)}
              className={cx(
                "rounded-lg px-4 py-1.5 text-sm font-semibold transition-all",
                mode === t.key ? "bg-white text-slate-900 shadow-sm" : "text-slate-500 hover:text-slate-700"
              )}
            >
              {t.label}
            </button>
          ))}
        </div>
      </div>

      {/* Charts */}
      <div className="mt-5 grid gap-4 lg:grid-cols-2">
        {/* Monthly average KPI % trend */}
        <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
          <div className="border-b bg-slate-50 px-4 py-3 text-sm font-semibold text-slate-800">
            Monthly average KPI %
          </div>
          <div className="p-4">
            <div className="h-64">
              <ResponsiveContainer width="100%" height="100%">
                <LineChart data={trendData} margin={{ top: 4, right: 16, left: 0, bottom: 0 }}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="month" tick={{ fontSize: 11 }} />
                  <YAxis domain={[0, 100]} tickFormatter={(v) => `${v}%`} tick={{ fontSize: 11 }} />
                  <Tooltip formatter={(v) => (v !== null ? `${v}%` : "—")} />
                  <ReferenceLine y={98} stroke="#16a34a" strokeDasharray="4 4" label={{ value: "98%", position: "right", fontSize: 10, fill: "#16a34a" }} />
                  <Line
                    type="monotone"
                    dataKey="avg"
                    name="Avg KPI %"
                    stroke="#1e293b"
                    strokeWidth={2}
                    dot={{ r: 4 }}
                    connectNulls
                  />
                </LineChart>
              </ResponsiveContainer>
            </div>
          </div>
        </div>

        {/* Category YTD performance */}
        <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
          <div className="border-b bg-slate-50 px-4 py-3 text-sm font-semibold text-slate-800">
            Category YTD performance
          </div>
          <div className="p-4">
            <div className="h-64">
              <ResponsiveContainer width="100%" height="100%">
                <BarChart
                  data={categoryYtdData}
                  layout="vertical"
                  margin={{ top: 0, right: 40, left: 0, bottom: 0 }}
                >
                  <CartesianGrid strokeDasharray="3 3" horizontal={false} />
                  <XAxis type="number" domain={[0, 100]} tickFormatter={(v) => `${v}%`} tick={{ fontSize: 10 }} />
                  <YAxis type="category" dataKey="name" width={180} tick={{ fontSize: 10 }} />
                  <Tooltip formatter={(v) => `${v}%`} />
                  <Legend />
                  <ReferenceLine x={98} stroke="#16a34a" strokeDasharray="4 4" />
                  <Bar dataKey="ytd" name="YTD %" fill="#1e293b" radius={[0, 3, 3, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </div>
        </div>
      </div>

      <div className={cx("mt-5 overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm", loading && "opacity-50 pointer-events-none")}>
        {error && (
          <div className="px-4 py-3 text-xs text-red-600 bg-red-50 border-b border-red-100">
            Failed to load data: {error}
          </div>
        )}
        <table
          className="w-full border-collapse text-sm"
          style={{ minWidth: 380 + monthCols.length * 180 + 180 }}
        >
          <thead>
            {/* Month group headers */}
            <tr className="bg-slate-700 text-white text-xs">
              <th
                rowSpan={2}
                className="border-r border-slate-600 px-3 py-2 text-left font-semibold align-bottom"
                style={{ minWidth: 280 }}
              >
                KPI Criterion
              </th>
              <th
                rowSpan={2}
                className="border-r border-slate-600 px-2 py-2 text-center font-semibold align-bottom whitespace-nowrap"
                style={{ minWidth: 80 }}
              >
                KPI (Days)
              </th>
              <th
                rowSpan={2}
                className="border-r-2 border-slate-500 px-2 py-2 text-center font-semibold align-bottom whitespace-nowrap"
                style={{ minWidth: 80 }}
              >
                Target KPI
              </th>
              {monthCols.map((col) => (
                <th
                  key={col.key}
                  colSpan={3}
                  className="border-r-2 border-slate-500 px-2 py-2 text-center font-bold tracking-wide"
                >
                  {col.label} &apos;{String(year).slice(2)}
                </th>
              ))}
              <th colSpan={3} className="bg-amber-700/80 px-2 py-2 text-center font-bold tracking-wide">
                YTD {year}
              </th>
            </tr>
            {/* Sub-column headers */}
            <tr className="bg-slate-600 text-white text-[10px] uppercase tracking-wide">
              {monthCols.map((col) => (
                <React.Fragment key={col.key}>
                  <th className="border-r border-slate-500 px-2 py-1.5 text-center w-14">Total</th>
                  <th className="border-r border-slate-500 px-2 py-1.5 text-center w-14">Missed</th>
                  <th className="border-r-2 border-slate-400 px-2 py-1.5 text-center w-14">%</th>
                </React.Fragment>
              ))}
              <th className="border-r border-slate-500 bg-amber-800/60 px-2 py-1.5 text-center w-14">Total</th>
              <th className="border-r border-slate-500 bg-amber-800/60 px-2 py-1.5 text-center w-14">Missed</th>
              <th className="bg-amber-800/60 px-2 py-1.5 text-center w-14">%</th>
            </tr>
          </thead>

          <tbody className="divide-y divide-slate-100">
            {rows.map((row, ri) => {
              if (row.type === "section") {
                return <SectionHeaderRow key={ri} label={row.label} colCount={totalColCount} />;
              }

              const isCategory = row.type === "category";

              return (
                <tr
                  key={ri}
                  className={cx(
                    "transition-colors",
                    isCategory
                      ? "bg-amber-50/70 hover:bg-amber-50"
                      : "hover:bg-slate-50/60"
                  )}
                >
                  {/* KPI Criterion */}
                  <td
                    className={cx(
                      "border-r border-slate-200 py-1.5 leading-snug",
                      isCategory
                        ? "px-3 text-xs font-bold text-amber-900"
                        : "pl-8 pr-3 text-xs italic text-slate-500"
                    )}
                  >
                    {row.label}
                  </td>

                  {/* KPI (Days) */}
                  <td className={cx(
                    "border-r border-slate-200 px-2 py-1.5 text-center text-xs tabular-nums",
                    isCategory ? "font-semibold text-slate-700" : "text-slate-400"
                  )}>
                    {row.kpiDays}
                  </td>

                  {/* Target KPI */}
                  <td className={cx(
                    "border-r-2 border-slate-300 px-2 py-1.5 text-center text-xs tabular-nums font-semibold",
                    isCategory ? "text-sky-700" : "text-slate-300"
                  )}>
                    {row.targetKpi}
                  </td>

                  {row.monthData.map((d, ci) => (
                    <DataCells key={monthCols[ci].key} d={d} isCategory={isCategory} />
                  ))}

                  <YtdCells
                    total={row.ytdTotal}
                    missed={row.ytdMissed}
                    pct={row.ytdPct}
                    isCategory={isCategory}
                  />
                </tr>
              );
            })}
          </tbody>

          <tfoot>
            <tr className="border-t-2 border-slate-300 bg-slate-700 text-white">
              <td className="px-3 py-2 text-xs font-bold border-r border-slate-600">Average KPI</td>
              <td className="border-r border-slate-600" />
              <td className="border-r-2 border-slate-500" />
              {avgRow.map((avg, ci) => (
                <React.Fragment key={monthCols[ci].key}>
                  <td className="border-r border-slate-600" />
                  <td className="border-r border-slate-600" />
                  <td
                    className="px-2 py-2 text-center text-sm font-black tabular-nums border-r-2 border-slate-500"
                    style={{ color: avg !== null ? getPctColor(avg) : "#94a3b8" }}
                  >
                    {avg !== null ? fmtPct(avg) : "—"}
                  </td>
                </React.Fragment>
              ))}
              <td className="border-r border-slate-600 bg-amber-900/40" />
              <td className="border-r border-slate-600 bg-amber-900/40" />
              <td
                className="px-2 py-2 text-center text-sm font-black tabular-nums bg-amber-900/40"
                style={{ color: avgYtd !== null ? getPctColor(avgYtd) : "#94a3b8" }}
              >
                {avgYtd !== null ? fmtPct(avgYtd) : "—"}
              </td>
            </tr>
          </tfoot>
        </table>
      </div>
    </div>
  );
}
