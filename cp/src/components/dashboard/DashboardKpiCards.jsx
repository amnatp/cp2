import React from "react";
import Card from "../ui/Card";

export default function DashboardKpiCards({ kpis }) {
  return (
    <div className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
      <Card title="On-time delivery (OTIF)" value={`${kpis.otif}%`}     sub="Last 30 days"  tone="good" />
      <Card title="Delayed shipments"       value={kpis.delayed}         sub="Need attention" tone="bad"  />
      <Card title="Customs clearance avg."  value={`${kpis.clearanceDays} days`} sub="Sea & Air" tone="warn" />
      <Card title="In transit now"          value={kpis.inTransit}       sub="All services" />
    </div>
  );
}
