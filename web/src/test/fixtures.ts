import type { BreakRow, ReconciliationReport, Trade } from "../types";

export const sampleTrade: Trade = {
  id: "10000000-0000-0000-0000-000000000001",
  tradeReference: "TRD-2026-1001",
  productType: "FxSpot",
  direction: "Buy",
  counterpartyName: "Helios Capital Markets",
  underlying: "EUR/USD",
  notional: 2000000,
  currency: "EUR",
  price: 1.0852,
  tradeDate: "2026-11-20",
  valueDate: "2026-11-24",
  maturityDate: null,
  status: "Matched",
  bookedAt: "2026-11-20T15:00:00Z",
  updatedAt: "2026-11-20T15:05:00Z",
};

export const sampleBreak: BreakRow = {
  id: "20000000-0000-0000-0000-000000000002",
  tradeId: "10000000-0000-0000-0000-000000000009",
  tradeReference: "TRD-2026-1002",
  matchResultId: "30000000-0000-0000-0000-000000000003",
  confirmationId: "40000000-0000-0000-0000-000000000004",
  field: "Price",
  bookedValue: "1.271",
  confirmedValue: "1.2745",
  status: "Open",
  detectedAt: "2026-11-20T15:06:00Z",
  resolvedAt: null,
};

export const sampleReport: ReconciliationReport = {
  generatedAt: "2026-11-20T16:00:00Z",
  totalTrades: 5,
  booked: 1,
  pendingMatch: 0,
  matched: 2,
  breaks: 2,
  cancelled: 0,
  settled: 0,
  unmatched: 1,
  openBreaks: 2,
  byProduct: [
    { productType: "FxSpot", trades: 1, matched: 1, breaks: 0 },
    { productType: "FxForward", trades: 1, matched: 0, breaks: 1 },
  ],
};
