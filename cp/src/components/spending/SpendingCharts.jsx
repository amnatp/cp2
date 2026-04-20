import React from "react";
import {
  ResponsiveContainer,
  LineChart,
  Line,
  BarChart,
  Bar,
  CartesianGrid,
  XAxis,
  YAxis,
  Tooltip,
  Legend,
} from "recharts";
import { CATEGORY_COLORS } from "./spendingData";
import { money } from "./spendingData";
import Panel from "../ui/Panel";

export default function SpendingCharts({
  monthlyTotalsTrend,
  byCategoryForMonth,
  monthlyCategoryData,
  categories,
  selectedMonthLabel,
}) {
  return (
    <>
      <div className="mt-4 grid gap-4 lg:grid-cols-12">
        {/* Monthly trend */}
        <div className="lg:col-span-6">
          <Panel title="Monthly total trend">
            <div className="h-72 w-full">
              <ResponsiveContainer width="99%" height={288}>
                <LineChart data={monthlyTotalsTrend}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="month" />
                  <YAxis />
                  <Tooltip />
                  <Legend />
                  <Line type="monotone" dataKey="total" name="Spending" stroke="#1e293b" />
                  <Line type="monotone" dataKey="outlay" name="Outlay" stroke="#f59e0b" />
                </LineChart>
              </ResponsiveContainer>
            </div>
          </Panel>
        </div>

        {/* Category bar */}
        <div className="lg:col-span-6">
          <Panel title={`Spending by transport mode (${selectedMonthLabel})`}>
            <div className="h-72 w-full">
              <ResponsiveContainer width="99%" height={288}>
                <BarChart data={byCategoryForMonth} layout="vertical" margin={{ left: 20 }}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis type="number" />
                  <YAxis type="category" dataKey="category" width={190} />
                  <Tooltip />
                  <Legend />
                  <Bar dataKey="amount" name="Spending" fill="#1e293b" />
                  <Bar dataKey="outlay" name="Outlay" fill="#f59e0b" />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </Panel>
        </div>
      </div>

      {/* Stacked bar — monthly spending by category */}
      <div className="mt-4">
        <Panel title="Monthly spending by transport mode">
          <div className="h-72 w-full">
            <ResponsiveContainer width="99%" height={288}>
              <BarChart data={monthlyCategoryData} margin={{ left: 10 }}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="month" />
                <YAxis />
                <Tooltip formatter={(v) => money(v)} />
                <Legend />
                {categories.map((cat, i) => (
                  <Bar
                    key={cat}
                    dataKey={cat}
                    stackId="rev"
                    fill={CATEGORY_COLORS[i % CATEGORY_COLORS.length]}
                  />
                ))}
              </BarChart>
            </ResponsiveContainer>
          </div>
        </Panel>
      </div>
    </>
  );
}
