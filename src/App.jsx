import React from "react";
import { Navigate, Route, Routes } from "react-router-dom";
import Layout from "./components/Layout.jsx";
import Dashboard from "./pages/Dashboard.jsx";
import Shipments from "./pages/Shipments.jsx";
import ReportsKpi from "./pages/ReportsKpi.jsx";
import ValueSpending from "./pages/ValueSpending.jsx"; // ✅ add

export default function App() {
  return (
    <Layout>
      <Routes>
        <Route path="/" element={<Navigate to="/dashboard" replace />} />
        <Route path="/dashboard" element={<Dashboard />} />
        <Route path="/shipments" element={<Shipments />} />
        <Route path="/reports-kpi" element={<ReportsKpi />} />
        <Route path="/spending" element={<ValueSpending />} /> {/* ✅ add */}
        <Route path="*" element={<div className="text-sm text-slate-600">Not found</div>} />
      </Routes>
    </Layout>
  );
}