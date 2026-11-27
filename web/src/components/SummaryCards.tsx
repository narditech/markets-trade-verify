import type { ReconciliationReport } from "../types";
import { formatWhen } from "../format";

type SummaryCardsProps = {
  report: ReconciliationReport;
};

export function SummaryCards({ report }: SummaryCardsProps) {
  const items = [
    ["Trades", report.totalTrades],
    ["Matched", report.matched],
    ["Breaks", report.breaks],
    ["Unmatched", report.unmatched],
    ["Open break items", report.openBreaks],
  ] as const;

  return (
    <section className="summary" aria-label="Reconciliation summary">
      {items.map(([label, value]) => (
        <article key={label}>
          <p>{label}</p>
          <strong>{value}</strong>
        </article>
      ))}
      <p className="as-of">Report generated {formatWhen(report.generatedAt)} UTC</p>
    </section>
  );
}
