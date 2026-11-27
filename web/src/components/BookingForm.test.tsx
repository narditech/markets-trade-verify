import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { BookingForm } from "./BookingForm";

describe("BookingForm", () => {
  it("does not submit until the required fields are present", () => {
    const onBook = vi.fn();
    render(<BookingForm onBook={onBook} busy={false} />);
    fireEvent.click(screen.getByRole("button", { name: "Book trade" }));
    expect(screen.getByText("Reference, counterparty, and underlying are required.")).toBeInTheDocument();
    expect(onBook).not.toHaveBeenCalled();
  });
});
