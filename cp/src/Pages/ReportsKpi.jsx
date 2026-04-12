import React, { useMemo, useState } from "react";
import {
  ResponsiveContainer,
  BarChart,
  Bar,
  LineChart,
  Line,
  CartesianGrid,
  XAxis,
  YAxis,
  Tooltip,
} from "recharts";

const cx = (...xs) => xs.filter(Boolean).join(" ");

const MODE_TABS = [
  { key: "SEA_AIR", label: "Sea & Air" },
  { key: "CROSS_BORDER", label: "Cross-border" },
];

const SEA_AIR_SECTIONS = [
  { key: "VOLUME", label: "Volume" },
  { key: "KPI", label: "KPI Summary" },
  { key: "CUSTOMS", label: "Customs Process Review" },
  { key: "TRANSPORT", label: "Transportation Performance" },
  { key: "DELAY", label: "Delay / Error Reasons" },
];

const CROSS_BORDER_SECTIONS = [
  { key: "VOLUME", label: "Volume" },
  { key: "KPI", label: "KPI Summary" },
  { key: "CUSTOMS", label: "Customs Process Review" },
];

function Tabs({ items, value, onChange }) {
  return (
    <div className="flex flex-wrap gap-2">
      {items.map((t) => (
        <button
          key={t.key}
          onClick={() => onChange(t.key)}
          className={cx(
            "rounded-xl px-3 py-2 text-sm font-semibold border",
            value === t.key
              ? "bg-slate-900 text-white border-slate-900"
              : "bg-white text-slate-700 border-slate-200 hover:bg-slate-50"
          )}
        >
          {t.label}
        </button>
      ))}
    </div>
  );
}

function Card({ title, right, children }) {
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

function Stat({ title, value, sub }) {
  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-4">
      <div className="text-xs font-semibold text-slate-600">{title}</div>
      <div className="mt-1 text-2xl font-bold text-slate-900">{value}</div>
      {sub && <div className="mt-1 text-xs text-slate-500">{sub}</div>}
    </div>
  );
}

/** ===== Demo datasets (replace later with API / real Excel pipeline) ===== */
const makeTrend = () => [
  { m: "Aug", otif: 88, clearance: 2.4 },
  { m: "Sep", otif: 90, clearance: 2.1 },
  { m: "Oct", otif: 91, clearance: 2.0 },
  { m: "Nov", otif: 92, clearance: 1.9 },
  { m: "Dec", otif: 92, clearance: 1.8 },
];

const makeVolume = () => [
  { lane: "TH→SG", shipments: 120 },
  { lane: "CN→TH", shipments: 160 },
  { lane: "JP→TH", shipments: 80 },
  { lane: "TH→US", shipments: 70 },
  { lane: "VN→TH", shipments: 95 },
];

const makeDelayReasons = (scope) => {
  if (scope === "EXPORT") {
    return [
      { reason: "Documentation", count: 14 },
      { reason: "Carrier roll-over", count: 9 },
      { reason: "Port congestion", count: 6 },
      { reason: "Weather", count: 3 },
    ];
  }
  if (scope === "IMPORT") {
    return [
      { reason: "Customs hold", count: 18 },
      { reason: "Pending permits", count: 10 },
      { reason: "Inspection queue", count: 7 },
      { reason: "Container availability", count: 4 },
    ];
  }
  return [
    { reason: "Customs hold", count: 18 },
    { reason: "Documentation", count: 12 },
    { reason: "Port congestion", count: 9 },
    { reason: "Carrier roll-over", count: 6 },
    { reason: "Weather", count: 3 },
  ];
};

const makeCustomsCycle = () => [
  { step: "Submit entry", days: 0.4 },
  { step: "Doc check", days: 0.6 },
  { step: "Inspection", days: 0.5 },
  { step: "Release", days: 0.3 },
];

const makeTransportPerf = () => [
  { metric: "On-time pickup", pct: 93 },
  { metric: "On-time delivery", pct: 90 },
  { metric: "Avg transit time (days)", pct: 6.5 }, // keep as numeric for chart demo
  { metric: "Damage/claim rate", pct: 0.3 },
];

export default function ReportsKpi() {
  const [mode, setMode] = useState("SEA_AIR");
  const [month, setMonth] = useState("Dec 2025");

  const sectionItems = mode === "SEA_AIR" ? SEA_AIR_SECTIONS : CROSS_BORDER_SECTIONS;
  const [section, setSection] = useState(sectionItems[0].key);

  // keep section valid when switching modes
  React.useEffect(() => {
    const ok = sectionItems.some((s) => s.key === section);
    if (!ok) setSection(sectionItems[0].key);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [mode]);

  const [delayScope, setDelayScope] = useState("ALL"); // ALL | EXPORT | IMPORT

  const trend = useMemo(() => makeTrend(), []);
  const volume = useMemo(() => makeVolume(), []);
  const delayReasons = useMemo(() => makeDelayReasons(delayScope), [delayScope]);
  const customsCycle = useMemo(() => makeCustomsCycle(), []);
  const transportPerf = useMemo(() => makeTransportPerf(), []);

  const headline = useMemo(() => {
    if (mode === "SEA_AIR") return { otif: "92%", clearance: "1.8 days", tat: "6.5 days" };
    return { otif: "90%", clearance: "1.2 days", tat: "2.8 days" };
  }, [mode]);

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Reports & KPIs</h1>
          <p className="mt-1 text-sm text-slate-600">
            Monthly review structure: Volume → KPI Summary → Process Review → Performance → Delay reasons.
          </p>
        </div>

        <div className="flex items-center gap-2">
          <select
            value={month}
            onChange={(e) => setMonth(e.target.value)}
            className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-slate-300"
          >
            <option>Dec 2025</option>
            <option>Nov 2025</option>
            <option>Oct 2025</option>
          </select>

          <button className="rounded-xl bg-slate-900 px-4 py-2 text-sm font-semibold text-white hover:bg-slate-800">
            Export KPI Pack
          </button>
        </div>
      </div>

      {/* Mode tabs */}
      <div className="mt-4">
        <Tabs items={MODE_TABS} value={mode} onChange={(k) => setMode(k)} />
      </div>

      {/* Section tabs */}
      <div className="mt-3">
        <Tabs items={sectionItems} value={section} onChange={(k) => setSection(k)} />
      </div>

      {/* Headline KPIs */}
      <div className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
        <Stat title="OTIF" value={headline.otif} sub={`Mode: ${mode === "SEA_AIR" ? "Sea & Air" : "Cross-border"} • ${month}`} />
        <Stat title="Customs clearance avg." value={headline.clearance} sub="Avg days to release" />
        <Stat title="End-to-end TAT" value={headline.tat} sub="Order to delivery (avg)" />
      </div>

      {/* ===== SECTION CONTENT ===== */}
      {section === "VOLUME" && (
        <div className="mt-4 grid gap-4 lg:grid-cols-12">
          <div className="lg:col-span-6">
            <Card title="Volume by lane">
              <div className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={volume}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="lane" />
                    <YAxis />
                    <Tooltip />
                    <Bar dataKey="shipments" name="Shipments" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </Card>
          </div>
          <div className="lg:col-span-6">
            <Card title="Volume trend (placeholder)">
              <div className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <LineChart data={trend.map((t) => ({ m: t.m, volume: Math.round(80 + t.otif) }))}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="m" />
                    <YAxis />
                    <Tooltip />
                    <Line type="monotone" dataKey="volume" name="Volume index" />
                  </LineChart>
                </ResponsiveContainer>
              </div>
              <div className="mt-2 text-xs text-slate-500">
                Replace “Volume index” with real monthly shipment count / TEU / KG.
              </div>
            </Card>
          </div>
        </div>
      )}

      {section === "KPI" && (
        <div className="mt-4 grid gap-4 lg:grid-cols-12">
          <div className="lg:col-span-7">
            <Card title="OTIF & Clearance trend">
              <div className="h-80">
                <ResponsiveContainer width="100%" height="100%">
                  <LineChart data={trend}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="m" />
                    <YAxis />
                    <Tooltip />
                    <Line type="monotone" dataKey="otif" name="OTIF (%)" />
                    <Line type="monotone" dataKey="clearance" name="Clearance (days)" />
                  </LineChart>
                </ResponsiveContainer>
              </div>
            </Card>
          </div>

          <div className="lg:col-span-5">
            <Card title="KPI Notes (placeholder)">
              <div className="space-y-3 text-sm text-slate-700">
                <div className="rounded-xl bg-slate-50 p-3">
                  <div className="font-semibold text-slate-900">Highlights</div>
                  <ul className="mt-1 list-disc pl-5">
                    <li>OTIF stable vs last month</li>
                    <li>Clearance improving with pre-alert checklist</li>
                  </ul>
                </div>
                <div className="rounded-xl bg-slate-50 p-3">
                  <div className="font-semibold text-slate-900">Risks</div>
                  <ul className="mt-1 list-disc pl-5">
                    <li>Delays concentrated in a few lanes</li>
                    <li>Documentation gaps causing customs holds</li>
                  </ul>
                </div>
              </div>
            </Card>
          </div>
        </div>
      )}

      {section === "CUSTOMS" && (
        <div className="mt-4 grid gap-4 lg:grid-cols-12">
          <div className="lg:col-span-6">
            <Card title="Customs cycle time breakdown (days)">
              <div className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={customsCycle} layout="vertical" margin={{ left: 12 }}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis type="number" />
                    <YAxis type="category" dataKey="step" width={140} />
                    <Tooltip />
                    <Bar dataKey="days" name="Days" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </Card>
          </div>

          <div className="lg:col-span-6">
            <Card title="Process review actions (placeholder)">
              <div className="space-y-3 text-sm text-slate-700">
                <div className="rounded-xl bg-slate-50 p-3">
                  <div className="font-semibold text-slate-900">Top bottlenecks</div>
                  <ul className="mt-1 list-disc pl-5">
                    <li>Document rework (missing / mismatch)</li>
                    <li>Inspection queue peaks</li>
                  </ul>
                </div>
                <div className="rounded-xl bg-slate-50 p-3">
                  <div className="font-semibold text-slate-900">Recommendations</div>
                  <ul className="mt-1 list-disc pl-5">
                    <li>Pre-alert doc checklist + reminders</li>
                    <li>Escalation for “Hold” &gt; 24 hours</li>
                  </ul>
                </div>
              </div>
            </Card>
          </div>
        </div>
      )}

      {section === "TRANSPORT" && mode === "SEA_AIR" && (
        <div className="mt-4 grid gap-4 lg:grid-cols-12">
          <div className="lg:col-span-7">
            <Card title="Transportation performance (KPIs)">
              <div className="h-80">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart
                    data={transportPerf.map((x) => ({
                      metric: x.metric,
                      value: x.pct,
                    }))}
                    layout="vertical"
                    margin={{ left: 18 }}
                  >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis type="number" />
                    <YAxis type="category" dataKey="metric" width={170} />
                    <Tooltip />
                    <Bar dataKey="value" name="Value" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
              <div className="mt-2 text-xs text-slate-500">
                Replace “Avg transit time” and “Damage/claim” with real measures and units.
              </div>
            </Card>
          </div>

          <div className="lg:col-span-5">
            <Card title="Carrier / Lane ranking (placeholder)">
              <div className="divide-y text-sm">
                {[
                  { name: "Carrier A", score: "Best OTIF" },
                  { name: "Carrier B", score: "Stable" },
                  { name: "Carrier C", score: "Needs improvement" },
                ].map((x) => (
                  <div key={x.name} className="flex items-center justify-between py-3">
                    <div className="font-semibold text-slate-900">{x.name}</div>
                    <div className="text-slate-600">{x.score}</div>
                  </div>
                ))}
              </div>
            </Card>
          </div>
        </div>
      )}

      {section === "DELAY" && mode === "SEA_AIR" && (
        <div className="mt-4 grid gap-4 lg:grid-cols-12">
          <div className="lg:col-span-7">
            <Card
              title="Delay / Error reasons"
              right={
                <div className="flex gap-2">
                  {["ALL", "EXPORT", "IMPORT"].map((k) => (
                    <button
                      key={k}
                      onClick={() => setDelayScope(k)}
                      className={cx(
                        "rounded-lg px-3 py-1.5 text-xs font-semibold border",
                        delayScope === k
                          ? "bg-slate-900 text-white border-slate-900"
                          : "bg-white text-slate-700 border-slate-200 hover:bg-slate-50"
                      )}
                    >
                      {k}
                    </button>
                  ))}
                </div>
              }
            >
              <div className="h-80">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={delayReasons} layout="vertical" margin={{ left: 16 }}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis type="number" />
                    <YAxis type="category" dataKey="reason" width={180} />
                    <Tooltip />
                    <Bar dataKey="count" name="Count" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </Card>
          </div>

          <div className="lg:col-span-5">
            <Card title="Action summary">
              <div className="space-y-3 text-sm text-slate-700">
                <div className="rounded-xl bg-slate-50 p-3">
                  <div className="font-semibold text-slate-900">What to do next</div>
                  <ul className="mt-1 list-disc pl-5">
                    <li>Attach impacted shipments list per reason</li>
                    <li>Assign owner + SLA per action</li>
                    <li>Notify customer contacts for “High impact”</li>
                  </ul>
                </div>
                <div className="rounded-xl bg-slate-50 p-3">
                  <div className="font-semibold text-slate-900">Drill-down</div>
                  <div className="mt-1 text-slate-600">
                    Next step: link each bar → Shipments list pre-filtered by reason.
                  </div>
                </div>
              </div>
            </Card>
          </div>
        </div>
      )}

      {/* Cross-border has no TRANSPORT / DELAY in the KPI deck structure.
          If you want them, we can enable them too. */}
      {mode === "CROSS_BORDER" && (section === "TRANSPORT" || section === "DELAY") && (
        <div className="mt-4 rounded-2xl border bg-white p-6 text-sm text-slate-600">
          This section is not enabled for Cross-border in the current KPI structure. If you want it, tell me and I’ll turn it on.
        </div>
      )}
    </div>
  );
}