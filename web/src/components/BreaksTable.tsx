import type { BreakRow } from "../types";
import { StatusBadge } from "./StatusBadge";

type BreaksTableProps = {
  breaks: BreakRow[];
  onResolve?: (id: string) => void;
  busyId?: string | null;
};

export function BreaksTable({ breaks, onResolve, busyId }: BreaksTableProps) {
  return (
    <section className="panel">
      <header className="panel-head">
        <h2>Breaks</h2>
        <p>Open items outside tolerance</p>
      </header>
      {breaks.length === 0 ? (
        <p className="empty">No breaks.</p>
      ) : (
        <div className="table-wrap">
          <table>
            <caption>Economic breaks between bookings and confirmations</caption>
            <thead>
              <tr>
                <th>Trade</th>
                <th>Field</th>
                <th>Booked</th>
                <th>Confirmed</th>
                <th>Status</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {breaks.map((item) => (
                <tr key={item.id}>
                  <td className="mono">{item.tradeReference}</td>
                  <td>{item.field}</td>
                  <td className="mono">{item.bookedValue}</td>
                  <td className="mono">{item.confirmedValue}</td>
                  <td>
                    <StatusBadge status={item.status} />
                  </td>
                  <td>
                    {item.status === "Open" && onResolve ? (
                      <button type="button" onClick={() => onResolve(item.id)} disabled={busyId === item.id}>
                        {busyId === item.id ? "Resolving…" : "Resolve"}
                      </button>
                    ) : null}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}
