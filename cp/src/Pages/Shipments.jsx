import React, { useEffect, useMemo, useState } from "react";
import { byTabFilter, matchesQuery } from "../components/shipments/shipmentsData";
import ShipmentsTabs from "../components/shipments/ShipmentsTabs";
import ShipmentsToolbar from "../components/shipments/ShipmentsToolbar";
import ShipmentsTable from "../components/shipments/ShipmentsTable";
import ShipmentsCards from "../components/shipments/ShipmentsCards";
import AirKpiCards from "../components/shipments/AirKpiCards";
import { Button } from "@/components/ui/button";
import { InlineLoader } from "@/components/ui/spinner";
import { useAuthFetch } from "@/lib/useAuthFetch";
import { apiErrorMessage } from "@/lib/utils";

export default function Shipments() {
  const authFetch = useAuthFetch();
  const [tab, setTab] = useState("ALL");
  const [query, setQuery] = useState("");
  const [status, setStatus] = useState("All");
  const [direction, setDirection] = useState("All");
  const [lastDays, setLastDays] = useState(30);

  const [shipments, setShipments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();
    setLoading(true);
    setError(null);
    authFetch(`/api/shipments`, { signal: controller.signal })
      .then((res) => {
        if (!res.ok) throw Object.assign(new Error("fetch"), { status: res.status });
        return res.json();
      })
      .then((data) => setShipments(data))
      .catch((err) => {
        if (err.name !== "AbortError") setError(apiErrorMessage(err));
      })
      .finally(() => setLoading(false));
    return () => controller.abort();
  }, [authFetch]);

  const filtered = useMemo(() => {
    const now = new Date();
    const cutoff = new Date(now);
    cutoff.setDate(now.getDate() - lastDays);
    return shipments
      .filter((s) => byTabFilter(s, tab))
      .filter((s) => matchesQuery(s, query))
      .filter((s) => (status === "All" ? true : s.status === status))
      .filter((s) => (direction === "All" ? true : s.importOrExport?.toLowerCase() === direction.toLowerCase()))
      .filter((s) => {
        const d = s.createdDateTime ? new Date(s.createdDateTime) : null;
        return d ? d >= cutoff : true;
      });
  }, [shipments, tab, query, status, direction, lastDays]);

  return (
    <div>
      <div className="flex items-start justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold">Shipments</h1>
          <p className="mt-1 text-sm text-muted-foreground">
            Search and filter your shipments across Air, Sea, Cross-border, Inland and Customs views.
          </p>
        </div>
        <Button className="hidden sm:inline-flex">
          Export
        </Button>
      </div>

      <div className="mt-4">
        <ShipmentsTabs value={tab} onChange={setTab} direction={direction} onDirectionChange={setDirection} />
      </div>

      {!loading && tab === "AIR" && (
        <div className="mt-4">
          <AirKpiCards rows={filtered} />
        </div>
      )}

      <ShipmentsToolbar
        query={query}
        setQuery={setQuery}
        status={status}
        setStatus={setStatus}
        lastDays={lastDays}
        setLastDays={setLastDays}
      />

      <div className="mt-4 flex items-center justify-between text-sm text-slate-600">
        <div>
          {error && <span className="text-red-600">{error}</span>}
          {!loading && !error && (
            <>Showing <span className="font-semibold text-wice-blue">{filtered.length}</span> shipments</>
          )}
        </div>
        <Button className="sm:hidden">
          Export
        </Button>
      </div>

      {loading ? (
        <div className="flex items-center justify-center py-24">
          <InlineLoader message="Loading shipments…" />
        </div>
      ) : (
        <>
          <ShipmentsTable rows={filtered} />
          <ShipmentsCards rows={filtered} />
        </>
      )}
    </div>
  );
}
