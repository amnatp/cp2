import React from "react";
import { Card, CardHeader, CardTitle, CardContent } from "./Card";

export default function Panel({ title, right, children }) {
  return (
    <Card className="gap-0 py-0 overflow-hidden rounded-2xl">
      <CardHeader className="flex-row items-center justify-between gap-3 border-b bg-muted/40 px-4 py-3 rounded-t-xl">
        <CardTitle className="text-sm">{title}</CardTitle>
        {right}
      </CardHeader>
      <CardContent className="p-4">{children}</CardContent>
    </Card>
  );
}
