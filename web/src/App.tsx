import { useCallback, useEffect, useState } from "react";
import {
  bookTrade,
  getBreaks,
  getMatches,
  getReport,
  getTrades,
  receiveConfirmation,
  resolveBreak,
  runMatching,
} from "./api";
import { BookingForm } from "./components/BookingForm";
import { BreaksTable } from "./components/BreaksTable";
import { ConfirmationForm } from "./components/ConfirmationForm";
import { MatchesTable } from "./components/MatchesTable";
import { ProductBreakdown } from "./components/ProductBreakdown";
import { SummaryCards } from "./components/SummaryCards";
import { TradesTable } from "./components/TradesTable";
import type { BookInput, BreakRow, ConfirmationInput, MatchRow, ReconciliationReport, Trade } from "./types";

export function App() {
  const [report, setReport] = useState<ReconciliationReport | null>(null);
  const [trades, setTrades] = useState<Trade[]>([]);
  const [breaks, setBreaks] = useState<BreakRow[]>([]);
  const [matches, setMatches] = useState<MatchRow[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [resolvingId, setResolvingId] = useState<string | null>(null);

  const reload = useCallback(async () => {
    setError(null);
    try {
      const [nextReport, nextTrades, nextBreaks, nextMatches] = await Promise.all([
        getReport(),
        getTrades(),
        getBreaks(),
        getMatches(),
      ]);
      setReport(nextReport);
      setTrades(nextTrades);
      setBreaks(nextBreaks);
      setMatches(nextMatches);
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : "The desk could not reach the API.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void reload();
  }, [reload]);

  async function withBusy(action: () => Promise<void>) {
    setBusy(true);
    setError(null);
    try {
      await action();
      await reload();
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : "The request failed.");
    } finally {
      setBusy(false);
    }
  }

  function onBook(input: BookInput) {
    return withBusy(() => bookTrade(input).then(() => undefined));
  }

  function onReceive(input: ConfirmationInput) {
    return withBusy(() => receiveConfirmation(input).then(() => undefined));
  }

  return (
    <div className="desk">
      <header className="mast">
        <p className="eyebrow">Nardi Tech</p>
        <h1>Trade verification lab</h1>
        <p className="lede">
          Fictional markets desk for FX spot and forwards, fixed income, vanilla options, and interest rate swaps.
          Bookings are compared with counterparty confirmations. Differences outside tolerance become breaks.
        </p>
        <div className="actions">
          <button type="button" onClick={() => void reload()} disabled={busy}>
            Refresh
          </button>
          <button type="button" onClick={() => void withBusy(() => runMatching().then(() => undefined))} disabled={busy}>
            {busy ? "Working…" : "Run matching"}
          </button>
        </div>
      </header>

      {error ? <p className="banner">{error}</p> : null}
      {loading && !report ? <p className="empty">Loading the blotter…</p> : null}
      {report ? <SummaryCards report={report} /> : null}

      <div className="layout">
        <TradesTable trades={trades} />
        <BreaksTable
          breaks={breaks}
          busyId={resolvingId}
          onResolve={(id) => {
            setResolvingId(id);
            void withBusy(() => resolveBreak(id).then(() => undefined)).finally(() => setResolvingId(null));
          }}
        />
      </div>

      <MatchesTable matches={matches} />
      {report ? <ProductBreakdown rows={report.byProduct} /> : null}

      <section className="tickets">
        <BookingForm onBook={onBook} busy={busy} />
        <ConfirmationForm onReceive={onReceive} busy={busy} />
      </section>

      <footer>
        <p>
          Portfolio lab with fictional counterparties and invented instruments. It is not production software and it is
          not connected to a market, a clearing house, or a client.
        </p>
      </footer>
    </div>
  );
}
