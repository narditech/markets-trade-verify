import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { sampleBreak } from "../test/fixtures";
import { BreaksTable } from "./BreaksTable";

describe("BreaksTable", () => {
  it("shows the booked and confirmed values", () => {
    render(<BreaksTable breaks={[sampleBreak]} />);
    expect(screen.getByText("TRD-2026-1002")).toBeInTheDocument();
    expect(screen.getByText("Price")).toBeInTheDocument();
    expect(screen.getByText("1.271")).toBeInTheDocument();
    expect(screen.getByText("1.2745")).toBeInTheDocument();
  });

  it("calls resolve for an open break", () => {
    const onResolve = vi.fn();
    render(<BreaksTable breaks={[sampleBreak]} onResolve={onResolve} />);
    fireEvent.click(screen.getByRole("button", { name: "Resolve" }));
    expect(onResolve).toHaveBeenCalledWith(sampleBreak.id);
  });

  it("shows an empty state", () => {
    render(<BreaksTable breaks={[]} />);
    expect(screen.getByText("No breaks.")).toBeInTheDocument();
  });
});
