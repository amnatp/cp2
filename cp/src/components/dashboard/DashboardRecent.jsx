import React from "react";
import Panel from "../ui/Panel";

export default function DashboardRecent({ recent }) {
  return (
    <Panel title="Recent shipments">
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
    </Panel>
  );
}
