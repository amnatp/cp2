import {
  Truck,
  ClipboardList,
  PlaneTakeoff,
  PlaneLanding,
  FileText,
  Gavel,
  Package,
  CheckCircle,
} from "lucide-react";
import { cn } from "@/lib/utils";

// ── Helpers ───────────────────────────────────────────────────────────────────

function fmtDate(iso) {
  if (!iso) return null;
  const d = new Date(iso);
  return d.toLocaleDateString(undefined, { day: "2-digit", month: "short", year: "numeric" });
}

const STEP_ICONS = {
  "Pickup":          Truck,
  "Export Customs":  ClipboardList,
  "Departure":       PlaneTakeoff,
  "Arrival":         PlaneLanding,
  "Release DO":      FileText,
  "Import Customs":  Gavel,
  "Delivery":        Package,
};

// ── Step ──────────────────────────────────────────────────────────────────────

function Step({ label, actualDate, estimatedDate, done, isCurrent, currentIndex }) {
  const Icon = STEP_ICONS[label] ?? CheckCircle;
  return (
    <div className="flex flex-col items-center flex-1" style={{ minWidth: 100 }}>
      {/* Circle */}
      <div
        className={cn(
          "rounded-full border-2 flex items-center justify-center shadow-sm shrink-0 transition-colors",
          isCurrent ? "h-11 w-11" : "h-10 w-10",
          done
            ? "bg-teal-50 border-teal-500 text-teal-600"
            : "bg-gray-50 border-gray-300 text-gray-400"
        )}
      >
        <Icon className={cn(isCurrent ? "h-5 w-5" : "h-4 w-4")} />
      </div>

      {/* Labels */}
      <div className="mt-2 text-center px-1">
        <p
          className={cn(
            "text-[11px] font-semibold leading-tight",
            done ? "text-teal-700" : "text-muted-foreground"
          )}
        >
          {label}
        </p>

        {/* "Completed" text — for done steps that have no actual date */}
        {done && !actualDate && (
          <p className="mt-0.5 text-[10px] font-medium text-teal-600">Completed</p>
        )}

        {/* Date — actual or estimated */}
        {actualDate ? (
          <p className="mt-0.5 text-[10px] text-muted-foreground">{fmtDate(actualDate)}</p>
        ) : estimatedDate ? (
          <p className="mt-0.5 text-[10px] text-muted-foreground/60">Est. {fmtDate(estimatedDate)}</p>
        ) : null}
      </div>
    </div>
  );
}

// ── Component ─────────────────────────────────────────────────────────────────

export default function AirShipmentTimeline({
  pickupDate,
  customsClearDate,
  etd,
  atd,
  eta,
  ata,
  releaseDoDate,
  importCustomsDate,
  deliveredDate,
  importOrExport,
}) {
  const isImport = importOrExport?.toLowerCase().includes("import");

  const steps = [
    { label: "Pickup",         actualDate: pickupDate,        estimatedDate: null },
    { label: "Export Customs", actualDate: customsClearDate,  estimatedDate: null },
    { label: "Departure",      actualDate: atd,               estimatedDate: etd  },
    { label: "Arrival",        actualDate: ata,               estimatedDate: eta  },
    ...(isImport ? [{ label: "Release DO", actualDate: releaseDoDate, estimatedDate: null }] : []),
    { label: "Import Customs", actualDate: importCustomsDate, estimatedDate: null },
    { label: "Delivery",       actualDate: deliveredDate,     estimatedDate: null },
  ];

  // Index of the last step that has an actual date (-1 = none set yet)
  const currentIndex = steps.reduce((max, s, i) => (s.actualDate != null ? i : max), -1);

  return (
    <div className="overflow-x-auto pb-2">
      <div className="relative flex min-w-max items-start">
        {/* Connecting line */}
        <div className="absolute top-5 left-[50px] right-[50px] h-0.5 bg-border/60 z-0" />

        <div className="relative z-10 flex w-full">
          {steps.map((step, i) => {
            // All steps up to and including the latest dated step are completed
            const done = i <= currentIndex;
            const isCurrent = i === currentIndex;
            return (
              <Step
                key={step.label}
                label={step.label}
                actualDate={step.actualDate}
                estimatedDate={step.estimatedDate}
                done={done}
                isCurrent={isCurrent}
                currentIndex={currentIndex}
              />
            );
          })}
        </div>
      </div>
    </div>
  );
}


