import React, { useMemo } from "react";
import { Link } from "react-router-dom";
import { PieChart, Pie, Tooltip, ResponsiveContainer } from "recharts";

const cx = (...xs) => xs.filter(Boolean).join(" ");

function KpiCard({ title, value, sub, tone = "default" }) {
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

function Section({ title, right, children }) {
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

export default function Dashboard() {
  const kpis = useMemo(
    () => ({
      otif: 92,
      delayed: 12,
      clearanceDays: 1.8,
      inTransit: 36,
    }),
    []
  );

  const donutData = useMemo(
    () => [
      { name: "In Transit", value: 36 },
      { name: "In Customs", value: 9 },
      { name: "Delayed", value: 12 },
      { name: "Delivered", value: 24 },
    ],
    []
  );

  const exceptions = useMemo(
    () => [
      { id: "HBL-THBKK-001928", title: "Pending customs documents", severity: "High" },
      { id: "CB-CN-TH-008122", title: "Delay: border congestion", severity: "Medium" },
      { id: "X7374-3504008", title: "ETA changed by carrier", severity: "Low" },
    ],
    []
  );

  const recent = useMemo(
    () => [
      { id: "X7374-3504008", route: "BKK → SIN", status: "In Transit", eta: "Feb 02, 2026" },
      { id: "HBL-THBKK-001928", route: "CNSHA → USLAX", status: "In Customs", eta: "Feb 08, 2026" },
      { id: "CB-CN-TH-008122", route: "SGN → BKK", status: "Delayed", eta: "Jan 30, 2026" },
    ],
    []
  );

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Dashboard</h1>
          <p className="mt-1 text-sm text-slate-600">
            Overview of shipment performance, current workload, and exceptions.
          </p>
        </div>
        <div className="flex gap-2">
          <Link
            to="/shipments"
            className="rounded-xl bg-slate-900 px-4 py-2 text-sm font-semibold text-white hover:bg-slate-800"
          >
            View Shipments
          </Link>
          <Link
            to="/reports-kpi"
            className="rounded-xl border border-slate-200 bg-white px-4 py-2 text-sm font-semibold text-slate-800 hover:bg-slate-50"
          >
            View KPIs
          </Link>
        </div>
      </div>

      {/* KPI cards */}
      <div className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
        <KpiCard title="On-time delivery (OTIF)" value={`${kpis.otif}%`} sub="Last 30 days" tone="good" />
        <KpiCard title="Delayed shipments" value={kpis.delayed} sub="Need attention" tone="bad" />
        <KpiCard title="Customs clearance avg." value={`${kpis.clearanceDays} days`} sub="Sea & Air" tone="warn" />
        <KpiCard title="In transit now" value={kpis.inTransit} sub="All services" />
      </div>

      <div className="mt-4 grid gap-4 lg:grid-cols-12">
        {/* Workload donut */}
        <div className="lg:col-span-5">
          <Section title="Shipments by status">
            <div className="h-56">
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Pie data={donutData} dataKey="value" nameKey="name" innerRadius={60} outerRadius={85} />
                  <Tooltip />
                </PieChart>
              </ResponsiveContainer>
            </div>
            <div className="mt-2 grid grid-cols-2 gap-2 text-xs text-slate-600">
              {donutData.map((d) => (
                <div key={d.name} className="rounded-xl bg-slate-50 p-2">
                  <div className="font-semibold text-slate-800">{d.value}</div>
                  <div>{d.name}</div>
                </div>
              ))}
            </div>
          </Section>
        </div>

        {/* Exceptions */}
        <div className="lg:col-span-7">
          <Section
            title="Alerts & Exceptions"
            right={
              <Link
                to="/shipments"
                className="rounded-lg border border-slate-200 bg-white px-3 py-1.5 text-xs font-semibold hover:bg-slate-50"
              >
                Open list
              </Link>
            }
          >
            <div className="space-y-2">
              {exceptions.map((e) => (
                <div key={e.id} className="flex items-start justify-between gap-3 rounded-xl border border-slate-200 p-3">
                  <div>
                    <div className="text-sm font-semibold text-slate-900">{e.title}</div>
                    <div className="mt-0.5 text-xs text-slate-500">Shipment: {e.id}</div>
                  </div>
                  <span
                    className={cx(
                      "rounded-full px-2.5 py-1 text-xs font-semibold border",
                      e.severity === "High"
                        ? "bg-red-50 text-red-700 border-red-200"
                        : e.severity === "Medium"
                        ? "bg-amber-50 text-amber-800 border-amber-200"
                        : "bg-sky-50 text-sky-700 border-sky-200"
                    )}
                  >
                    {e.severity}
                  </span>
                </div>
              ))}
            </div>
          </Section>

          <div className="mt-4">
            <Section title="Recent shipments">
              <div className="divide-y">
                {recent.map((r) => (
                  <div key={r.id} className="flex items-center justify-between gap-3 py-3">
                    <div>
                      <div className="text-sm font-semibold text-slate-900">{r.id}</div>
                      <div className="text-xs text-slate-500">{r.route}</div>
                    </div>
                    <div className="text-right text-xs text-slate-600">
                      <div className="font-semibold text-slate-900">{r.status}</div>
                      <div>ETA: {r.eta}</div>
                    </div>
                  </div>
                ))}
              </div>
            </Section>
          </div>
        </div>
      </div>
    </div>
  );
}