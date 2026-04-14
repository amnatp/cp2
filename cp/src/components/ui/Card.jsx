import * as React from "react";
import { cn } from "@/lib/utils";

// ── shadcn Card primitives ────────────────────────────────────────────────────

function Card({ className, ...props }) {
  return (
    <div
      data-slot="card"
      className={cn("bg-card text-card-foreground flex flex-col gap-6 rounded-xl border py-6 shadow-sm", className)}
      {...props}
    />
  );
}

function CardHeader({ className, ...props }) {
  return (
    <div
      data-slot="card-header"
      className={cn("flex flex-col gap-1.5 px-6", className)}
      {...props}
    />
  );
}

function CardTitle({ className, ...props }) {
  return (
    <div
      data-slot="card-title"
      className={cn("leading-none font-semibold", className)}
      {...props}
    />
  );
}

function CardDescription({ className, ...props }) {
  return (
    <div
      data-slot="card-description"
      className={cn("text-muted-foreground text-sm", className)}
      {...props}
    />
  );
}

function CardContent({ className, ...props }) {
  return (
    <div
      data-slot="card-content"
      className={cn("px-6", className)}
      {...props}
    />
  );
}

function CardFooter({ className, ...props }) {
  return (
    <div
      data-slot="card-footer"
      className={cn("flex items-center px-6", className)}
      {...props}
    />
  );
}

// ── StatCard — KPI / metric tiles ────────────────────────────────────────────

function StatCard({ title, value, sub, tone = "default" }) {
  const toneCard =
    tone === "good"    ? "bg-emerald-50 border-emerald-200"
    : tone === "warn"  ? "bg-amber-50 border-amber-200"
    : tone === "bad"   ? "bg-red-50 border-red-200"
    : "";

  return (
    <Card className={cn("gap-0 py-0 rounded-2xl", toneCard)}>
      <CardContent className="p-4">
        <div className="text-xs font-semibold text-muted-foreground">{title}</div>
        <div className="mt-1 text-2xl font-bold">{value}</div>
        {sub && <div className="mt-1 text-xs text-muted-foreground">{sub}</div>}
      </CardContent>
    </Card>
  );
}

export { Card, CardHeader, CardTitle, CardDescription, CardContent, CardFooter, StatCard };
export default StatCard;

