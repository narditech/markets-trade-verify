import { formatNotional, formatPrice } from "../format";
import type { Trade } from "../types";
import { StatusBadge } from "./StatusBadge";

type TradesTableProps = {
  trades: Trade[];
};

export function TradesTable({ trades }: TradesTableProps) {
  return (
    <section className="panel">
      <header className="panel-head">
        <h2>Trades</h2>
        <p>{trades.length} on the blotter</p>
      </header>
      {trades.length === 0 ? (
        <p className="empty">No trades booked yet.</p>
      ) : (
        <div className="table-wrap">
          <table>
            <caption>Booked trades and lifecycle status</caption>
            <thead>
              <tr>
                <th>Reference</th>
                <th>Product</th>
                <th>Side</th>
                <th>Counterparty</th>
                <th>Underlying</th>
                <th>Notional</th>
                <th>Price</th>
                <th>Dates</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {trades.map((trade) => (
                <tr key={trade.id}>
                  <td className="mono">{trade.tradeReference}</td>
                  <td>{trade.productType}</td>
                  <td>{trade.direction}</td>
                  <td>{trade.counterpartyName}</td>
                  <td>{trade.underlying}</td>
                  <td className="num">{formatNotional(trade.notional, trade.currency)}</td>
                  <td className="num">{formatPrice(trade.price)}</td>
                  <td className="dates">
                    <span>{trade.tradeDate}</span>
                    <span>{trade.valueDate}</span>
                    <span>{trade.maturityDate ?? "—"}</span>
                  </td>
                  <td>
                    <StatusBadge status={trade.status} />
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
