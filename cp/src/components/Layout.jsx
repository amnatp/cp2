import React from "react";
import { NavLink } from "react-router-dom";
import { useMsal } from "@azure/msal-react";
import { Button } from "@/components/ui/button";

function TopBar() {
  const { instance, accounts } = useMsal();
  const displayName = accounts[0]?.name ?? accounts[0]?.username ?? "Account";

  function handleSignOut() {
    instance.logoutRedirect().catch(console.error);
  }

  return (
    <div className="sticky top-0 z-20 border-b bg-wice-navy text-white">
      <div className="mx-auto flex h-14 max-w-6xl items-center justify-between px-4">
        <div className="flex items-center gap-3">
          <div className="grid h-8 w-8 place-items-center rounded-lg bg-wice-orange font-bold text-white text-sm">W</div>
          <div className="text-sm font-semibold tracking-wide">Customer Portal</div>
        </div>
        <div className="flex items-center gap-2 text-sm text-white/80">
          <span className="hidden sm:inline">{displayName}</span>
          <span className="h-5 w-px bg-white/20" />
          <button className="rounded-lg px-3 py-1.5 text-sm hover:bg-white/10" onClick={handleSignOut}>Sign out</button>
        </div>
      </div>
    </div>
  );
}

function NavItem({ to, children }) {
  return (
    <NavLink to={to}>
      {({ isActive }) => (
        <Button
          variant={isActive ? "default" : "outline"}
          size="sm"
          className={isActive ? "" : "text-wice-navy border-border hover:bg-accent"}
        >
          {children}
        </Button>
      )}
    </NavLink>
  );
}

export default function Layout({ children }) {
  return (
    <div className="min-h-screen bg-background">
      <TopBar />
      <div className="mx-auto max-w-6xl px-4 py-6">
        <div className="flex flex-wrap gap-2">
          <NavItem to="/dashboard">Dashboard</NavItem>
          <NavItem to="/shipments">Shipments</NavItem>
          <NavItem to="/reports-kpi">Reports &amp; KPIs</NavItem>
          <NavItem to="/spending">Value Spending</NavItem>
        </div>

        <div className="mt-6">{children}</div>
      </div>
    </div>
  );
}