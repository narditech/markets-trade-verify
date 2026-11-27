import type { ProductBreakdown as ProductRow } from "../types";

type ProductBreakdownProps = {
  rows: ProductRow[];
};

export function ProductBreakdown({ rows }: ProductBreakdownProps) {
  return (
    <section className="panel">
      <header className="panel-head">
        <h2>By product</h2>
      </header>
      {rows.length === 0 ? (
        <p className="empty">No product totals yet.</p>
      ) : (
        <div className="table-wrap">
        <table>
          <caption>Trade counts by product</caption>
          <thead>
            <tr>
              <th>Product</th>
              <th>Trades</th>
              <th>Matched</th>
              <th>Breaks</th>
            </tr>
          </thead>
          <tbody>
            {rows.map((row) => (
              <tr key={row.productType}>
                <td>{row.productType}</td>
                <td className="num">{row.trades}</td>
                <td className="num">{row.matched}</td>
                <td className="num">{row.breaks}</td>
              </tr>
            ))}
          </tbody>
        </table>
        </div>
      )}
    </section>
  );
}
