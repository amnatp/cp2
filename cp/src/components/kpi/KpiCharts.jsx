import React from "react";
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

export default function KpiCharts({ trendData, categoryYtdData }) {
  return (
    <div className="mt-5 grid gap-4 lg:grid-cols-2">
      {/* Monthly average KPI % trend */}
      <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
        <div className="border-b bg-slate-50 px-4 py-3 text-sm font-semibold text-slate-800">
          Monthly average KPI %
        </div>
        <div className="p-4">
          <div className="h-64 w-full">
            <ResponsiveContainer width="99%" height={256}>
              <LineChart data={trendData} margin={{ top: 4, right: 16, left: 0, bottom: 0 }}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="month" tick={{ fontSize: 11 }} />
                <YAxis domain={[0, 100]} tickFormatter={(v) => `${v}%`} tick={{ fontSize: 11 }} />
                <Tooltip formatter={(v) => (v !== null ? `${v}%` : "—")} />
                <ReferenceLine
                  y={98}
                  stroke="#16a34a"
                  strokeDasharray="4 4"
                  label={{ value: "98%", position: "right", fontSize: 10, fill: "#16a34a" }}
                />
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
          <div className="h-64 w-full">
            <ResponsiveContainer width="99%" height={256}>
              <BarChart
                data={categoryYtdData}
                layout="vertical"
                margin={{ top: 0, right: 40, left: 0, bottom: 0 }}
              >
                <CartesianGrid strokeDasharray="3 3" horizontal={false} />
                <XAxis
                  type="number"
                  domain={[0, 100]}
                  tickFormatter={(v) => `${v}%`}
                  tick={{ fontSize: 10 }}
                />
                <YAxis
                  type="category"
                  dataKey="name"
                  width={180}
                  tick={{ fontSize: 10 }}
                />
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
  );
}
