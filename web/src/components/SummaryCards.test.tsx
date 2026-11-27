import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { sampleReport } from "../test/fixtures";
import { ProductBreakdown } from "./ProductBreakdown";
import { SummaryCards } from "./SummaryCards";

describe("SummaryCards", () => {
  it("renders the report counts", () => {
    render(<SummaryCards report={sampleReport} />);
    expect(screen.getByText("Open break items").parentElement).toHaveTextContent("2");
    expect(screen.getByText("Unmatched").parentElement).toHaveTextContent("1");
    expect(screen.getByText(/Report generated/)).toBeInTheDocument();
  });
});

describe("ProductBreakdown", () => {
  it("lists product rows from the report", () => {
    render(<ProductBreakdown rows={sampleReport.byProduct} />);
    expect(screen.getByText("FxForward")).toBeInTheDocument();
    expect(screen.queryByText("No product totals yet.")).not.toBeInTheDocument();
  });

  it("shows an empty state", () => {
    render(<ProductBreakdown rows={[]} />);
    expect(screen.getByText("No product totals yet.")).toBeInTheDocument();
  });
});
