import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { PageLoader } from "@/components/ui/spinner";
import { useAuthFetch } from "@/lib/useAuthFetch";
import { apiErrorMessage } from "@/lib/utils";
import { buildRows, parsePct } from "../components/kpi/kpiUtils";
import KpiModeTabs from "../components/kpi/KpiModeTabs";
import KpiCharts from "../components/kpi/KpiCharts";
import KpiTable from "../components/kpi/KpiTable";

export default function ReportsKpi() {
  const authFetch = useAuthFetch();
  const navigate = useNavigate();
  const [mode, setMode] = useState("SEA_AIR");
  const [entries, setEntries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;
    authFetch(`/api/kpi`)
      .then((r) => {
        if (!r.ok) throw Object.assign(new Error("fetch"), { status: r.status });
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
          setError(apiErrorMessage(e));
          setLoading(false);
        }
      });
    return () => { cancelled = true; };
  }, [authFetch]);

  const filteredEntries = useMemo(
    () => entries.filter((e) => e.service === mode),
    [entries, mode]
  );

  const { rows, monthCols, year } = useMemo(
    () => buildRows(mode, filteredEntries),
    [mode, filteredEntries]
  );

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
      avg: avgRow[ci] === null ? null : Math.round(avgRow[ci] * 10) / 10,
    })),
  [monthCols, avgRow]);

  const categoryYtdData = useMemo(() =>
    rows
      .filter((r) => r.type === "category")
      .map((r) => ({
        name: r.label.length > 30 ? r.label.slice(0, 28) + "..." : r.label,
        ytd: r.ytdPct === null ? 0 : Math.round(r.ytdPct * 10) / 10,
        target: parsePct(r.targetKpi) ?? 98,
      })),
  [rows]);

  if (loading) return <PageLoader message="Loading KPI data…" />;

  if (error) return (
    <div className="py-24 text-center text-sm text-destructive">
      {error}
    </div>
  );

  return (
    <div>
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Reports &amp; KPIs</h1>
          <p className="mt-0.5 text-xs text-slate-400">KPI Customs brokerage — monthly performance</p>
        </div>
        <div className="flex items-center gap-2">
          <KpiModeTabs mode={mode} setMode={setMode} />
          <button
            onClick={() => navigate("/reports-kpi/entry")}
            className="rounded-lg px-3 py-1.5 text-sm font-semibold bg-wice-orange text-white shadow-sm hover:bg-wice-orange-dark transition-colors"
          >
            + New Entry
          </button>
        </div>
      </div>

      <KpiCharts trendData={trendData} categoryYtdData={categoryYtdData} />

      <KpiTable
        rows={rows}
        monthCols={monthCols}
        year={year}
        avgRow={avgRow}
        avgYtd={avgYtd}
        loading={loading}
        error={error}
        totalColCount={totalColCount}
      />
    </div>
  );
}
