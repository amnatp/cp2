import React from "react";
import { NavLink } from "react-router-dom";

const cx = (...xs) => xs.filter(Boolean).join(" ");

function TopBar() {
  return (
    <div className="sticky top-0 z-20 border-b bg-slate-900 text-white">
      <div className="mx-auto flex h-14 max-w-6xl items-center justify-between px-4">
        <div className="flex items-center gap-3">
          <div className="grid h-8 w-8 place-items-center rounded-lg bg-white/10 font-bold">W</div>
          <div className="text-sm font-semibold">Customer Portal</div>
        </div>
        <div className="flex items-center gap-2 text-sm text-white/80">
          <span className="hidden sm:inline">Mead Johnson</span>
          <span className="h-5 w-px bg-white/20" />
          <button className="rounded-lg px-3 py-1.5 hover:bg-white/10">Account</button>
        </div>
      </div>
    </div>
  );
}

function NavItem({ to, children }) {
  return (
    <NavLink
      to={to}
      className={({ isActive }) =>
        cx(
          "rounded-xl px-3 py-2 text-sm font-semibold border",
          isActive
            ? "bg-slate-900 text-white border-slate-900"
            : "bg-white text-slate-700 border-slate-200 hover:bg-slate-50"
        )
      }
    >
      {children}
    </NavLink>
  );
}

export default function Layout({ children }) {
  return (
    <div className="min-h-screen bg-slate-50">
      <TopBar />
      <div className="mx-auto max-w-6xl px-4 py-6">
        <div className="flex flex-wrap gap-2">
          <NavItem to="/dashboard">Dashboard</NavItem>
          <NavItem to="/shipments">Shipments</NavItem>
          <NavItem to="/reports-kpi">Reports & KPIs</NavItem>
          <NavItem to="/spending">Value Spending</NavItem> {/* ✅ add */}
        </div>

        <div className="mt-6">{children}</div>
      </div>
    </div>
  );
}