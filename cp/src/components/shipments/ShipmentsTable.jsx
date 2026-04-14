import React from "react";
import { formatDate, statusBadge, serviceIcon } from "./shipmentsData";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Table,
  TableHeader,
  TableBody,
  TableRow,
  TableHead,
  TableCell,
} from "@/components/ui/table";

function StatusBadge({ status }) {
  const variant =
    status === "Delayed"    ? "danger"
    : status === "In Customs" ? "warning"
    : status === "Delivered"  ? "success"
    : "info";
  return <Badge variant={variant}>{status}</Badge>;
}

export default function ShipmentsTable({ rows }) {
  return (
    <div className="hidden lg:block mt-4 overflow-hidden rounded-2xl border bg-card">
      <div className="border-b bg-muted/40 px-4 py-3 text-sm font-semibold">
        Shipments
      </div>
      <Table>
        <TableHeader>
          <TableRow className="bg-wice-navy hover:bg-wice-navy">
            <TableHead className="text-white">Shipment #</TableHead>
            <TableHead className="text-white">Service</TableHead>
            <TableHead className="text-white">Status</TableHead>
            <TableHead className="text-white">Origin</TableHead>
            <TableHead className="text-white">Destination</TableHead>
            <TableHead className="text-white">ETA</TableHead>
            <TableHead className="text-white text-right">Details</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {rows.map((s) => (
            <TableRow key={s.id}>
              <TableCell>
                <div className="font-semibold">{s.id}</div>
                <div className="mt-1 text-xs text-muted-foreground line-clamp-1">
                  {(s.refs || []).join(" • ")}
                </div>
              </TableCell>
              <TableCell>
                <div className="flex items-center gap-2">
                  {serviceIcon(s.service)}
                  <div>
                    <div className="font-medium">
                      {s.service === "CROSS_BORDER" ? "Cross-border" : s.service}
                    </div>
                    {s.importOrExport && (
                      <div className="text-xs text-muted-foreground">{s.importOrExport}</div>
                    )}
                  </div>
                </div>
              </TableCell>
              <TableCell>
                <StatusBadge status={s.status} />
                {s.customsStatus && s.customsStatus !== "N/A" && (
                  <div className="mt-1 text-xs text-muted-foreground">Customs: {s.customsStatus}</div>
                )}
              </TableCell>
              <TableCell className="text-muted-foreground">{s.origin}</TableCell>
              <TableCell className="text-muted-foreground">{s.destination}</TableCell>
              <TableCell className="text-muted-foreground">{formatDate(s.eta)}</TableCell>
              <TableCell className="text-right">
                <Button
                  size="sm"
                  variant="outline"
                  onClick={() => alert(`Open shipment detail: ${s.id}`)}
                >
                  View
                </Button>
              </TableCell>
            </TableRow>
          ))}
          {rows.length === 0 && (
            <TableRow>
              <TableCell colSpan={7} className="py-8 text-center text-muted-foreground">
                No shipments match your filters.
              </TableCell>
            </TableRow>
          )}
        </TableBody>
      </Table>
    </div>
  );
}
