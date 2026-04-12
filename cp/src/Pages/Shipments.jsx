import React, { useEffect, useMemo, useState } from "react";

const cx = (...xs) => xs.filter(Boolean).join(" ");

const SERVICE_TABS = [
  { key: "ALL", label: "All" },
  { key: "AIR", label: "Air" },
  { key: "SEA", label: "Sea" },
  { key: "CROSS_BORDER", label: "Cross-border" },
  { key: "INLAND", label: "Inland" },
  { key: "CUSTOMS", label: "Customs" }, // "view" not a mode
];

const STATUS_OPTIONS = ["All", "In Transit", "In Customs", "Delayed", "Delivered"];

function statusBadge(status) {
  const base =
    "inline-flex items-center rounded-full px-2.5 py-1 text-xs font-semibold border";
  switch (status) {
    case "Delayed":
      return cx(base, "bg-red-50 text-red-700 border-red-200");
    case "In Customs":
      return cx(base, "bg-amber-50 text-amber-800 border-amber-200");
    case "Delivered":
      return cx(base, "bg-emerald-50 text-emerald-700 border-emerald-200");
    default:
      return cx(base, "bg-sky-50 text-sky-700 border-sky-200");
  }
}

function serviceIcon(service) {
  const base =
    "inline-flex h-8 w-8 items-center justify-center rounded-lg border bg-white text-slate-700";
  const glyph =
    service === "AIR"
      ? "✈️"
      : service === "SEA"
      ? "🚢"
      : service === "CROSS_BORDER"
      ? "🚚"
      : service === "INLAND"
      ? "🛻"
      : "📦";
  return (
    <span className={base} title={service}>
      {glyph}
    </span>
  );
}

function formatDate(iso) {
  if (!iso) return "-";
  const d = new Date(iso);
  return d.toLocaleDateString(undefined, {
    year: "numeric",
    month: "short",
    day: "2-digit",
  });
}



function matchesQuery(s, q) {
  if (!q) return true;
  const hay = [
    s.id,
    s.origin,
    s.destination,
    s.service,
    s.status,
    s.customsStatus,
    ...(s.refs || []),
  ]
    .join(" ")
    .toLowerCase();
  return hay.includes(q.toLowerCase().trim());
}

function byTabFilter(s, tabKey) {
  if (tabKey === "ALL") return true;
  if (tabKey === "CUSTOMS") {
    return s.status === "In Customs" || ["Hold", "Pending Docs"].includes(s.customsStatus);
  }
  return s.service === tabKey;
}

function Tabs({ value, onChange }) {
  return (
    <div className="flex flex-wrap gap-2">
      {SERVICE_TABS.map((t) => (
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

function Toolbar({ query, setQuery, status, setStatus, lastDays, setLastDays }) {
  return (
    <div className="mt-4 rounded-2xl border bg-white p-4">
      <div className="grid gap-3 lg:grid-cols-12">
        <div className="lg:col-span-6">
          <div className="relative">
            <span className="absolute left-3 top-2.5 text-slate-400">🔎</span>
            <input
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder="Search: HAWB/MAWB, B/L, Booking, PO, Container, Reference..."
              className="w-full rounded-xl border border-slate-200 bg-white py-2 pl-9 pr-3 text-sm outline-none focus:ring-2 focus:ring-slate-300"
            />
          </div>
        </div>

        <div className="lg:col-span-3">
          <select
            value={status}
            onChange={(e) => setStatus(e.target.value)}
            className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-slate-300"
          >
            {STATUS_OPTIONS.map((s) => (
              <option key={s} value={s}>
                Status: {s}
              </option>
            ))}
          </select>
        </div>

        <div className="lg:col-span-3">
          <select
            value={lastDays}
            onChange={(e) => setLastDays(Number(e.target.value))}
            className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-slate-300"
          >
            <option value={7}>Last 7 days</option>
            <option value={30}>Last 30 days</option>
            <option value={90}>Last 90 days</option>
            <option value={365}>Last 12 months</option>
            <option value={9999}>All time</option>
          </select>
        </div>
      </div>

      <div className="mt-3 flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500">
        <div className="flex items-center gap-2">
          <span className="inline-flex items-center gap-1">
            <span className="h-2 w-2 rounded-full bg-emerald-500" /> Delivered
          </span>
          <span className="inline-flex items-center gap-1">
            <span className="h-2 w-2 rounded-full bg-sky-500" /> In Transit
          </span>
          <span className="inline-flex items-center gap-1">
            <span className="h-2 w-2 rounded-full bg-amber-500" /> Customs
          </span>
          <span className="inline-flex items-center gap-1">
            <span className="h-2 w-2 rounded-full bg-red-500" /> Delayed
          </span>
        </div>

        <button
          onClick={() => {
            setQuery("");
            setStatus("All");
            setLastDays(9999);
          }}
          className="rounded-lg border border-slate-200 bg-white px-3 py-1.5 hover:bg-slate-50"
        >
          Reset
        </button>
      </div>
    </div>
  );
}

function ShipmentsTable({ rows }) {
  return (
    <div className="hidden lg:block mt-4 overflow-hidden rounded-2xl border bg-white">
      <div className="border-b bg-slate-50 px-4 py-3 text-sm font-semibold text-slate-800">
        Shipments
      </div>
      <table className="w-full text-sm">
        <thead className="bg-slate-900 text-white">
          <tr>
            <th className="px-4 py-3 text-left font-semibold">Shipment #</th>
            <th className="px-4 py-3 text-left font-semibold">Service</th>
            <th className="px-4 py-3 text-left font-semibold">Status</th>
            <th className="px-4 py-3 text-left font-semibold">Origin</th>
            <th className="px-4 py-3 text-left font-semibold">Destination</th>
            <th className="px-4 py-3 text-left font-semibold">ETA</th>
            <th className="px-4 py-3 text-right font-semibold">Details</th>
          </tr>
        </thead>
        <tbody className="divide-y">
          {rows.map((s) => (
            <tr key={s.id} className="hover:bg-slate-50">
              <td className="px-4 py-3">
                <div className="font-semibold text-slate-900">{s.id}</div>
                <div className="mt-1 text-xs text-slate-500 line-clamp-1">
                  {(s.refs || []).join(" • ")}
                </div>
              </td>
              <td className="px-4 py-3">
                <div className="flex items-center gap-2">
                  {serviceIcon(s.service)}
                  <div>
                    <div className="font-medium text-slate-800">
                      {s.service === "CROSS_BORDER" ? "Cross-border" : s.service}
                    </div>
                    {s.importOrExport && (
                      <div className="text-xs text-slate-500">{s.importOrExport}</div>
                    )}
                  </div>
                </div>
              </td>
              <td className="px-4 py-3">
                <span className={statusBadge(s.status)}>{s.status}</span>
                {s.customsStatus && s.customsStatus !== "N/A" && (
                  <div className="mt-1 text-xs text-slate-500">Customs: {s.customsStatus}</div>
                )}
              </td>
              <td className="px-4 py-3 text-slate-700">{s.origin}</td>
              <td className="px-4 py-3 text-slate-700">{s.destination}</td>
              <td className="px-4 py-3 text-slate-700">{formatDate(s.eta)}</td>
              <td className="px-4 py-3 text-right">
                <button
                  onClick={() => alert(`Open shipment detail: ${s.id}`)}
                  className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-xs font-semibold hover:bg-slate-50"
                >
                  View
                </button>
              </td>
            </tr>
          ))}
          {rows.length === 0 && (
            <tr>
              <td className="px-4 py-8 text-center text-slate-500" colSpan={7}>
                No shipments match your filters.
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
}

function ShipmentsCards({ rows }) {
  return (
    <div className="lg:hidden mt-4 space-y-3">
      {rows.map((s) => (
        <div key={s.id} className="rounded-2xl border bg-white p-4">
          <div className="flex items-start justify-between gap-3">
            <div>
              <div className="text-sm font-semibold text-slate-900">{s.id}</div>
              <div className="mt-1 text-xs text-slate-500 line-clamp-1">
                {(s.refs || []).join(" • ")}
              </div>
            </div>
            <span className={statusBadge(s.status)}>{s.status}</span>
          </div>

          <div className="mt-3 flex items-center justify-between">
            <div className="flex items-center gap-2">
              {serviceIcon(s.service)}
              <div className="text-xs text-slate-600">
                <div className="font-semibold text-slate-800">
                  {s.service === "CROSS_BORDER" ? "Cross-border" : s.service}
                </div>
                {s.importOrExport && (
                  <div>{s.importOrExport}</div>
                )}
                {s.customsStatus && s.customsStatus !== "N/A" && (
                  <div>Customs: {s.customsStatus}</div>
                )}
              </div>
            </div>
            <div className="text-right text-xs text-slate-600">
              <div className="font-semibold text-slate-800">ETA</div>
              <div>{formatDate(s.eta)}</div>
            </div>
          </div>

          <div className="mt-3 grid grid-cols-2 gap-2 text-xs text-slate-700">
            <div className="rounded-xl bg-slate-50 p-2">
              <div className="text-[11px] text-slate-500">Origin</div>
              <div className="font-medium">{s.origin}</div>
            </div>
            <div className="rounded-xl bg-slate-50 p-2">
              <div className="text-[11px] text-slate-500">Destination</div>
              <div className="font-medium">{s.destination}</div>
            </div>
          </div>

          <button
            onClick={() => alert(`Open shipment detail: ${s.id}`)}
            className="mt-3 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm font-semibold hover:bg-slate-50"
          >
            View details
          </button>
        </div>
      ))}

      {rows.length === 0 && (
        <div className="rounded-2xl border bg-white p-6 text-center text-sm text-slate-500">
          No shipments match your filters.
        </div>
      )}
    </div>
  );
}

export default function Shipments() {
  const [tab, setTab] = useState("ALL");
  const [query, setQuery] = useState("");
  const [status, setStatus] = useState("All");
  const [lastDays, setLastDays] = useState(30);

  const customerCode = "MEAJOH,MEAJOH03"; // TODO: replace with auth context value

  const [shipments, setShipments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();
    setLoading(true);
    setError(null);
    fetch(`/api/shipments?customerCode=${encodeURIComponent(customerCode)}`, {
      signal: controller.signal,
    })
      .then((res) => {
        if (!res.ok) throw new Error(`Server error ${res.status}`);
        return res.json();
      })
      .then((data) => setShipments(data))
      .catch((err) => {
        if (err.name !== "AbortError") setError(err.message);
      })
      .finally(() => setLoading(false));
    return () => controller.abort();
  }, [customerCode]);

  const filtered = useMemo(() => {
    const now = new Date();
    const cutoff = new Date(now);
    cutoff.setDate(now.getDate() - lastDays);

    return shipments
      .filter((s) => byTabFilter(s, tab))
      .filter((s) => matchesQuery(s, query))
      .filter((s) => (status === "All" ? true : s.status === status))
      .filter((s) => {
        const d = s.createdDateTime ? new Date(s.createdDateTime) : null;
        return d ? d >= cutoff : true;
      });
  }, [shipments, tab, query, status, lastDays]);

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Shipments</h1>
          <p className="mt-1 text-sm text-slate-600">
            Search and filter your shipments across Air, Sea, Cross-border, Inland and Customs views.
          </p>
        </div>
        <button className="hidden sm:inline-flex rounded-xl bg-slate-900 px-4 py-2 text-sm font-semibold text-white hover:bg-slate-800">
          Export
        </button>
      </div>

      <div className="mt-4">
        <Tabs value={tab} onChange={setTab} />
      </div>

      <Toolbar
        query={query}
        setQuery={setQuery}
        status={status}
        setStatus={setStatus}
        lastDays={lastDays}
        setLastDays={setLastDays}
      />

      <div className="mt-4 flex items-center justify-between text-sm text-slate-600">
        <div>
          {loading && <span className="text-slate-400">Loading shipments…</span>}
          {error && <span className="text-red-600">Failed to load: {error}</span>}
          {!loading && !error && (
            <>Showing <span className="font-semibold text-slate-900">{filtered.length}</span> shipments</>
          )}
        </div>
        <button className="sm:hidden rounded-xl bg-slate-900 px-4 py-2 text-sm font-semibold text-white hover:bg-slate-800">
          Export
        </button>
      </div>

      <ShipmentsTable rows={filtered} />
      <ShipmentsCards rows={filtered} />
    </div>
  );
}