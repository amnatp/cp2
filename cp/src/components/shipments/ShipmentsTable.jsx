import React, { useMemo, useState } from "react";
import {
  useReactTable,
  getCoreRowModel,
  getSortedRowModel,
  getFilteredRowModel,
  getPaginationRowModel,
  getExpandedRowModel,
  flexRender,
} from "@tanstack/react-table";
import { formatDate, serviceIcon } from "./shipmentsData";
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
import { ChevronDown, ChevronRight, ChevronUp, ChevronsUpDown } from "lucide-react";

function StatusBadge({ status }) {
  const variant =
    status === "Delayed"      ? "danger"
    : status === "In Customs" ? "warning"
    : status === "Delivered"  ? "success"
    : "info";
  return <Badge variant={variant}>{status}</Badge>;
}

function SortIcon({ column }) {
  const sort = column.getIsSorted();
  if (sort === "asc") return <ChevronUp className="ml-1 inline h-4 w-4" />;
  if (sort === "desc") return <ChevronDown className="ml-1 inline h-4 w-4" />;
  if (column.getCanSort()) return <ChevronsUpDown className="ml-1 inline h-3.5 w-3.5 opacity-40" />;
  return null;
}

function ExpandedDetail({ row }) {
  const s = row.original;
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 gap-4 px-4 py-4 bg-muted/30 text-sm">
      <div>
        <div className="text-xs text-muted-foreground">Job No</div>
        <div className="font-medium">{s.id}</div>
      </div>
      <div>
        <div className="text-xs text-muted-foreground">Job Type</div>
        <div className="font-medium">{s.jobType}</div>
      </div>
      <div>
        <div className="text-xs text-muted-foreground">Direction</div>
        <div className="font-medium">{s.importOrExport}</div>
      </div>
      <div>
        <div className="text-xs text-muted-foreground">Customs Status</div>
        <div className="font-medium">{s.customsStatus ?? "N/A"}</div>
      </div>
      <div>
        <div className="text-xs text-muted-foreground">Created</div>
        <div className="font-medium">{formatDate(s.createdDateTime)}</div>
      </div>
      {(s.refs || []).length > 0 && (
        <div className="col-span-2 md:col-span-4">
          <div className="text-xs text-muted-foreground">References</div>
          <div className="mt-1 flex flex-wrap gap-1.5">
            {s.refs.map((r, i) => (
              <span key={i} className="inline-flex items-center rounded-md border bg-white px-2 py-0.5 text-xs">
                {r}
              </span>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

const columns = [
  {
    id: "expander",
    size: 40,
    enableSorting: false,
    enableResizing: false,
    header: () => null,
    cell: ({ row }) => (
      <button
        onClick={row.getToggleExpandedHandler()}
        className="p-1 rounded hover:bg-muted"
      >
        {row.getIsExpanded()
          ? <ChevronDown className="h-4 w-4" />
          : <ChevronRight className="h-4 w-4" />}
      </button>
    ),
  },
  {
    accessorKey: "awbBlNo",
    header: "AWB / BL #",
    size: 200,
    cell: ({ getValue }) => <div className="font-semibold">{getValue() || "-"}</div>,
  },
  {
    accessorKey: "customerRef",
    header: "Customer Ref",
    size: 140,
  },
  {
    accessorKey: "service",
    header: "Service",
    size: 150,
    cell: ({ row }) => {
      const s = row.original;
      return (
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
      );
    },
  },
  {
    accessorKey: "status",
    header: "Status",
    size: 140,
    cell: ({ row }) => {
      const s = row.original;
      return (
        <div>
          <StatusBadge status={s.status} />
          {s.customsStatus && s.customsStatus !== "N/A" && (
            <div className="mt-1 text-xs text-muted-foreground">Customs: {s.customsStatus}</div>
          )}
        </div>
      );
    },
  },
  {
    accessorKey: "origin",
    header: "Origin",
    size: 140,
    cell: ({ getValue }) => <span className="text-muted-foreground">{getValue()}</span>,
  },
  {
    accessorKey: "destination",
    header: "Destination",
    size: 140,
    cell: ({ getValue }) => <span className="text-muted-foreground">{getValue()}</span>,
  },
  {
    accessorKey: "eta",
    header: "ETA",
    size: 120,
    cell: ({ getValue }) => <span className="text-muted-foreground">{formatDate(getValue())}</span>,
    sortingFn: "datetime",
  },
];

export default function ShipmentsTable({ rows }) {
  const [sorting, setSorting] = useState([]);
  const [columnVisibility, setColumnVisibility] = useState({});
  const [columnSizing, setColumnSizing] = useState({});

  const table = useReactTable({
    data: rows,
    columns,
    state: { sorting, columnVisibility, columnSizing },
    onSortingChange: setSorting,
    onColumnVisibilityChange: setColumnVisibility,
    onColumnSizingChange: setColumnSizing,
    getCoreRowModel: getCoreRowModel(),
    getSortedRowModel: getSortedRowModel(),
    getFilteredRowModel: getFilteredRowModel(),
    getPaginationRowModel: getPaginationRowModel(),
    getExpandedRowModel: getExpandedRowModel(),
    getRowCanExpand: () => true,
    columnResizeMode: "onChange",
    initialState: {
      pagination: { pageSize: 50 },
    },
  });

  const colCount = table.getVisibleFlatColumns().length;

  return (
    <div className="hidden lg:block mt-4 overflow-hidden rounded-2xl border bg-card">
      <div className="border-b bg-muted/40 px-4 py-3 flex items-center justify-between">
        <span className="text-sm font-semibold">Shipments</span>
        {/* Column visibility toggles */}
        <div className="flex items-center gap-2">
          <span className="text-xs text-muted-foreground mr-1">Columns:</span>
          {table.getAllLeafColumns()
            .filter((c) => c.id !== "expander")
            .map((col) => (
              <label key={col.id} className="inline-flex items-center gap-1 text-xs cursor-pointer select-none">
                <input
                  type="checkbox"
                  checked={col.getIsVisible()}
                  onChange={col.getToggleVisibilityHandler()}
                  className="h-3 w-3 rounded border-gray-300"
                />
                {typeof col.columnDef.header === "string" ? col.columnDef.header : col.id}
              </label>
            ))}
        </div>
      </div>

      <Table style={{ width: table.getCenterTotalSize() }}>
        <TableHeader>
          {table.getHeaderGroups().map((hg) => (
            <TableRow key={hg.id} className="bg-wice-navy hover:bg-wice-navy">
              {hg.headers.map((header) => (
                <TableHead
                  key={header.id}
                  className="text-white relative"
                  style={{ width: header.getSize() }}
                >
                  {header.isPlaceholder ? null : (
                    <div
                      className={header.column.getCanSort() ? "cursor-pointer select-none" : ""}
                      onClick={header.column.getToggleSortingHandler()}
                    >
                      {flexRender(header.column.columnDef.header, header.getContext())}
                      <SortIcon column={header.column} />
                    </div>
                  )}
                  {/* Column resize handle */}
                  {header.column.getCanResize() && (
                    <div
                      onMouseDown={header.getResizeHandler()}
                      onTouchStart={header.getResizeHandler()}
                      className="absolute right-0 top-0 h-full w-1 cursor-col-resize select-none touch-none hover:bg-white/40"
                    />
                  )}
                </TableHead>
              ))}
            </TableRow>
          ))}
        </TableHeader>
        <TableBody>
          {table.getRowModel().rows.map((row) => (
            <React.Fragment key={row.id}>
              <TableRow className={row.getIsExpanded() ? "bg-muted/20" : ""}>
                {row.getVisibleCells().map((cell) => (
                  <TableCell key={cell.id} style={{ width: cell.column.getSize() }}>
                    {flexRender(cell.column.columnDef.cell, cell.getContext())}
                  </TableCell>
                ))}
              </TableRow>
              {row.getIsExpanded() && (
                <tr>
                  <td colSpan={colCount}>
                    <ExpandedDetail row={row} />
                  </td>
                </tr>
              )}
            </React.Fragment>
          ))}
          {table.getRowModel().rows.length === 0 && (
            <TableRow>
              <TableCell colSpan={colCount} className="py-8 text-center text-muted-foreground">
                No shipments match your filters.
              </TableCell>
            </TableRow>
          )}
        </TableBody>
      </Table>

      {/* Pagination */}
      {table.getPageCount() > 1 && (
        <div className="flex items-center justify-between border-t px-4 py-3 text-sm">
          <span className="text-muted-foreground">
            Page {table.getState().pagination.pageIndex + 1} of {table.getPageCount()}
          </span>
          <div className="flex gap-2">
            <Button size="sm" variant="outline" onClick={() => table.previousPage()} disabled={!table.getCanPreviousPage()}>
              Previous
            </Button>
            <Button size="sm" variant="outline" onClick={() => table.nextPage()} disabled={!table.getCanNextPage()}>
              Next
            </Button>
          </div>
        </div>
      )}
    </div>
  );
}
