import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { StatusBadge } from "./StatusBadge";

describe("StatusBadge", () => {
  it("shows the status and a tone class", () => {
    render(<StatusBadge status="Break" />);
    const badge = screen.getByText("Break");
    expect(badge).toHaveClass("badge-break");
  });
});
