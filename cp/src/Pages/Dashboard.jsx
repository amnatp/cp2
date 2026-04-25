import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { Button } from "@/components/ui/button";
import { PageLoader } from "@/components/ui/spinner";
import { useAuthFetch } from "@/lib/useAuthFetch";
import { apiErrorMessage } from "@/lib/utils";
import DashboardKpiCards from "../components/dashboard/DashboardKpiCards";
import DashboardStatusDonut from "../components/dashboard/DashboardStatusDonut";
import DashboardExceptions from "../components/dashboard/DashboardExceptions";
import DashboardRecent from "../components/dashboard/DashboardRecent";
import DashboardPortDonut from "../components/dashboard/DashboardPortDonut";

const PERIODS = [
  { key: "wtd", label: "WTD" },
  { key: "mtd", label: "MTD" },
  { key: "ytd", label: "YTD" },
  { key: "all", label: "All" },
];

const DIRECTIONS = [
  { key: "all",    label: "All" },
  { key: "import", label: "Import" },
  { key: "export", label: "Export" },
];

export default function Dashboard() {
  const authFetch = useAuthFetch();
  const [period, setPeriod] = useState("mtd");
  const [direction, setDirection] = useState("all");
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError(null);
    authFetch(`/api/dashboard?period=${period}&direction=${direction}`)
      .then((r) => {
        if (!r.ok) throw Object.assign(new Error("fetch"), { status: r.status });
        return r.json();
      })
      .then((d) => { if (!cancelled) { setData(d); setLoading(false); } })
      .catch((e) => { if (!cancelled) { setError(apiErrorMessage(e)); setLoading(false); } });
    return () => { cancelled = true; };
  }, [authFetch, period, direction]);

  const kpis             = data?.kpis             ?? { booked: 0, arriving: 0, clearanceDays: null, inTransit: 0, total: 0, delivered: 0, air: 0, sea: 0, customs: 0, inland: 0, crossBorder: 0 };
  const donutData        = data?.donutData        ?? [];
  const exceptions       = data?.exceptions       ?? [];
  const recent           = data?.recent           ?? [];
  const airRoutes        = data?.airRoutes        ?? [];
  const seaRoutes        = data?.seaRoutes        ?? [];
  const crossBorderRoutes = data?.crossBorderRoutes ?? [];

  const periodLabel = PERIODS.find((p) => p.key === period)?.label ?? "";

  if (loading) return <PageLoader message="Loading dashboard�" />;

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1
            className="text-2xl font-black bg-clip-text text-transparent"
            style={{ backgroundImage: "linear-gradient(90deg, #2A388F 0%, #ED1C24 100%)" }}
          >
            Dashboard
          </h1>
          <p className="mt-1 text-sm text-muted-foreground">
            Overview of shipment performance, current workload, and exceptions.
          </p>
          {error && (
            <p className="mt-1 text-sm text-destructive">{error}</p>
          )}
        </div>
        <div className="flex items-center gap-3">
          {/* Direction toggle */}
          <div className="flex rounded-lg border border-slate-200 bg-white p-0.5 shadow-sm">
            {DIRECTIONS.map((d) => (
              <button
                key={d.key}
                onClick={() => setDirection(d.key)}
                className={
                  direction === d.key
                    ? "rounded-md px-3 py-1.5 text-xs font-bold bg-wice-red text-white shadow-sm transition-colors"
                    : "rounded-md px-3 py-1.5 text-xs font-medium text-slate-500 hover:text-slate-800 transition-colors"
                }
              >
                {d.label}
              </button>
            ))}
          </div>
          {/* Period toggle */}
          <div className="flex rounded-lg border border-slate-200 bg-white p-0.5 shadow-sm">
            {PERIODS.map((p) => (
              <button
                key={p.key}
                onClick={() => setPeriod(p.key)}
                className={
                  period === p.key
                    ? "rounded-md px-3 py-1.5 text-xs font-bold bg-wice-blue text-white shadow-sm transition-colors"
                    : "rounded-md px-3 py-1.5 text-xs font-medium text-slate-500 hover:text-slate-800 transition-colors"
                }
              >
                {p.label}
              </button>
            ))}
          </div>
          <Button asChild>
            <Link to="/shipments">View Shipments</Link>
          </Button>
          <Button asChild variant="outline">
            <Link to="/reports-kpi">View KPIs</Link>
          </Button>
        </div>
      </div>

      <DashboardKpiCards kpis={kpis} periodLabel={periodLabel} />

      <div className="mt-4 grid gap-4 lg:grid-cols-12">
        <div className="lg:col-span-5">
          <DashboardStatusDonut donutData={donutData} />
        </div>
        <div className="lg:col-span-7">
          <DashboardExceptions exceptions={exceptions} />
          <div className="mt-4">
            <DashboardRecent recent={recent} />
          </div>
        </div>
      </div>

      <div className="mt-4 grid gap-4 lg:grid-cols-3">
        <DashboardPortDonut title="Air � top routes (shipments)" data={airRoutes} />
        <DashboardPortDonut title="Sea � top routes (containers)" data={seaRoutes} />
        <DashboardPortDonut title="Cross-border � top routes (shipments)" data={crossBorderRoutes} />
      </div>
    </div>
  );
}
