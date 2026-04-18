import React, { useMemo } from "react";
import { Link } from "react-router-dom";
import { Button } from "@/components/ui/button";
import DashboardKpiCards from "../components/dashboard/DashboardKpiCards";
import DashboardStatusDonut from "../components/dashboard/DashboardStatusDonut";
import DashboardExceptions from "../components/dashboard/DashboardExceptions";
import DashboardRecent from "../components/dashboard/DashboardRecent";

export default function Dashboard() {
  const kpis = useMemo(() => ({ otif: 92, delayed: 12, clearanceDays: 1.8, inTransit: 36 }), []);

  const donutData = useMemo(() => [
    { name: "In Transit", value: 36 },
    { name: "In Customs", value: 9 },
    { name: "Delayed",    value: 12 },
    { name: "Delivered",  value: 24 },
  ], []);

  const exceptions = useMemo(() => [
    { id: "HBL-THBKK-001928", title: "Pending customs documents", severity: "High" },
    { id: "CB-CN-TH-008122",  title: "Delay: border congestion",  severity: "Medium" },
    { id: "X7374-3504008",    title: "ETA changed by carrier",    severity: "Low" },
  ], []);

  const recent = useMemo(() => [
    { id: "X7374-3504008",    route: "BKK -> SIN",    status: "In Transit", eta: "Feb 02, 2026" },
    { id: "HBL-THBKK-001928", route: "CNSHA -> USLAX", status: "In Customs", eta: "Feb 08, 2026" },
    { id: "CB-CN-TH-008122",  route: "SGN -> BKK",    status: "Delayed",    eta: "Jan 30, 2026" },
  ], []);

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
