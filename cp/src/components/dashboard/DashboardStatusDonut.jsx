import React from "react";
import { PieChart, Pie, Tooltip, ResponsiveContainer } from "recharts";
import Panel from "../ui/Panel";

export default function DashboardStatusDonut({ donutData }) {
  return (
    <Panel title="Shipments by status">
      <div className="h-56 w-full">
        <ResponsiveContainer width="99%" height={224}>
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
    </Panel>
  );
}
