import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { sampleTrade } from "../test/fixtures";
import { TradesTable } from "./TradesTable";

describe("TradesTable", () => {
  it("renders a booked trade", () => {
    render(<TradesTable trades={[sampleTrade]} />);
    expect(screen.getByText("TRD-2026-1001")).toBeInTheDocument();
    expect(screen.getByText("Helios Capital Markets")).toBeInTheDocument();
    expect(screen.getByText("Matched")).toBeInTheDocument();
    expect(screen.getByText("2,000,000.00 EUR")).toBeInTheDocument();
  });

  it("shows an empty state", () => {
    render(<TradesTable trades={[]} />);
    expect(screen.getByText("No trades booked yet.")).toBeInTheDocument();
  });
});
