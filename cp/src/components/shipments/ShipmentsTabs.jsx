import React from "react";
import { SERVICE_TABS } from "./shipmentsData";
import { Button } from "@/components/ui/button";

export default function ShipmentsTabs({ value, onChange }) {
  return (
    <div className="flex flex-wrap gap-2">
      {SERVICE_TABS.map((t) => (
        <Button
          key={t.key}
          size="sm"
          variant={value === t.key ? "default" : "outline"}
          className={value !== t.key ? "text-wice-navy border-border hover:bg-accent" : ""}
          onClick={() => onChange(t.key)}
        >
          {t.label}
        </Button>
      ))}
    </div>
  );
}
