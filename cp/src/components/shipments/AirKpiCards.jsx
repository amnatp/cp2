import React, { useMemo } from "react";
import { fmtNum } from "@/lib/fmt.js";

function Kpi({ label, value, tone = "primary" }) {
  const toneClass =
    tone === "accent"  ? "border-t-[#c35b2e]" :
    tone === "success" ? "border-t-[#69a82f]"  :
    tone === "warning" ? "border-t-[#f59e0b]"  :
    tone === "muted"   ? "border-t-[#64748b]"  :
                         "border-t-[#0b78bd]";

  return (
    <div className={`rounded-xl border border-slate-200 border-t-4 bg-white p-4 shadow-sm ${toneClass}`}>
      <div className="text-xs font-medium uppercase tracking-wide text-slate-500">{label}</div>
      <div className="mt-2 text-2xl font-semibold tabular-nums text-slate-900">{value}</div>
    </div>
  );
}

export default function AirKpiCards({ rows }) {
  const totals = useMemo(() => {
    let booked = 0, pickup = 0, departed = 0, arrival = 0, releasedDo = 0, delivery = 0;
    for (const s of rows || []) {
      if (s.deliveredDate)      delivery   += 1;
      else if (s.releaseDoDate) releasedDo += 1;
      else if (s.ata)           arrival    += 1;
      else if (s.atd)           departed   += 1;
      else if (s.pickupDate)    pickup     += 1;
      else                      booked     += 1;
    }
    return { booked, pickup, departed, arrival, releasedDo, delivery };
  }, [rows]);

  return (
    <div className="grid grid-cols-2 gap-3 md:grid-cols-6">
      <Kpi label="Booked"      value={fmtNum(totals.booked)}     tone="muted" />
      <Kpi label="Pickup"      value={fmtNum(totals.pickup)}     tone="primary" />
      <Kpi label="Departed"    value={fmtNum(totals.departed)}   tone="warning" />
      <Kpi label="Arrival"     value={fmtNum(totals.arrival)}    tone="accent" />
      <Kpi label="Released DO" value={fmtNum(totals.releasedDo)} tone="primary" />
      <Kpi label="Delivery"    value={fmtNum(totals.delivery)}   tone="success" />
    </div>
  );
}
