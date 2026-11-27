import { formatWhen } from "../format";
import type { MatchRow } from "../types";
import { StatusBadge } from "./StatusBadge";

type MatchesTableProps = {
  matches: MatchRow[];
};

export function MatchesTable({ matches }: MatchesTableProps) {
  return (
    <section className="panel">
      <header className="panel-head">
        <h2>Matches</h2>
        <p>Latest comparisons, including the tolerances that were applied</p>
      </header>
      {matches.length === 0 ? (
        <p className="empty">No matches have been run.</p>
      ) : (
        <div className="table-wrap">
          <table>
            <caption>Match results</caption>
            <thead>
              <tr>
                <th>When</th>
                <th>Trade</th>
                <th>Confirmation</th>
                <th>Outcome</th>
                <th>Price tol.</th>
                <th>Notional tol.</th>
                <th>Date days</th>
              </tr>
            </thead>
            <tbody>
              {matches.map((match) => (
                <tr key={match.id}>
                  <td>{formatWhen(match.comparedAt)}</td>
                  <td className="mono">{match.tradeReference}</td>
                  <td className="mono">{match.confirmationReference ?? "—"}</td>
                  <td>
                    <StatusBadge status={match.outcome} />
                  </td>
                  <td className="num">{match.priceAbsoluteTolerance}</td>
                  <td className="num">
                    {match.notionalAbsoluteTolerance}
                    {match.notionalRelativeTolerance > 0 ? ` / ${match.notionalRelativeTolerance}` : ""}
                  </td>
                  <td className="num">
                    {match.tradeDateToleranceDays}/{match.valueDateToleranceDays}/{match.maturityDateToleranceDays}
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
