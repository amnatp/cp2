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

export default function Dashboard() {
  const authFetch = useAuthFetch();
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError(null);
    authFetch("/api/dashboard")
      .then((r) => {
        if (!r.ok) throw Object.assign(new Error("fetch"), { status: r.status });
        return r.json();
      })
      .then((d) => { if (!cancelled) { setData(d); setLoading(false); } })
      .catch((e) => { if (!cancelled) { setError(apiErrorMessage(e)); setLoading(false); } });
    return () => { cancelled = true; };
  }, [authFetch]);

  const kpis       = data?.kpis       ?? { otif: null, delayed: 0, clearanceDays: null, inTransit: 0 };
  const donutData  = data?.donutData  ?? [];
  const exceptions = data?.exceptions ?? [];
  const recent     = data?.recent     ?? [];

  if (loading) return <PageLoader message="Loading dashboard…" />;

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1
            className="text-2xl font-black bg-clip-text text-transparent"
            style={{ backgroundImage: "linear-gradient(90deg, #1A2B4A 0%, #F47920 100%)" }}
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
        <div className="flex gap-2">
          <Button asChild>
            <Link to="/shipments">View Shipments</Link>
          </Button>
          <Button asChild variant="outline">
            <Link to="/reports-kpi">View KPIs</Link>
          </Button>
        </div>
      </div>

      <DashboardKpiCards kpis={kpis} />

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
    </div>
  );
}
