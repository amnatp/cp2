import React from "react";
import { Link } from "react-router-dom";
import Panel from "../ui/Panel";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";

export default function DashboardExceptions({ exceptions }) {
  return (
    <Panel
      title="Alerts & Exceptions"
      right={
        <Button asChild variant="outline" size="sm">
          <Link to="/shipments">Open list</Link>
        </Button>
      }
    >
      <div className="space-y-2">
        {exceptions.map((e) => (
          <div
            key={e.id}
            className="flex items-start justify-between gap-3 rounded-xl border p-3"
          >
            <div>
              <div className="text-sm font-semibold">{e.title}</div>
              <div className="mt-0.5 text-xs text-muted-foreground">Shipment: {e.id}</div>
            </div>
            <Badge
              variant={
                e.severity === "High"   ? "danger"
                : e.severity === "Medium" ? "warning"
                : "info"
              }
            >
              {e.severity}
            </Badge>
          </div>
        ))}
      </div>
    </Panel>
  );
}
