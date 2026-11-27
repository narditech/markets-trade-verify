import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import type { MatchRow } from "../types";
import { MatchesTable } from "./MatchesTable";

const match: MatchRow = {
  id: "50000000-0000-0000-0000-000000000005",
  tradeId: "10000000-0000-0000-0000-000000000001",
  tradeReference: "TRD-2026-1001",
  confirmationId: "40000000-0000-0000-0000-000000000004",
  confirmationReference: "CONF-2026-1001",
  outcome: "Matched",
  comparedAt: "2026-11-20T15:05:00Z",
  priceAbsoluteTolerance: 0.0001,
  notionalAbsoluteTolerance: 1,
  notionalRelativeTolerance: 0,
  tradeDateToleranceDays: 0,
  valueDateToleranceDays: 0,
  maturityDateToleranceDays: 0,
};

describe("MatchesTable", () => {
  it("renders a comparison row", () => {
    render(<MatchesTable matches={[match]} />);
    expect(screen.getByText("CONF-2026-1001")).toBeInTheDocument();
    expect(screen.getByText("Matched")).toBeInTheDocument();
  });

  it("shows an empty state", () => {
    render(<MatchesTable matches={[]} />);
    expect(screen.getByText("No matches have been run.")).toBeInTheDocument();
  });
});
