export type Trade = {
  id: string;
  tradeReference: string;
  productType: string;
  direction: string;
  counterpartyName: string;
  underlying: string;
  notional: number;
  currency: string;
  price: number;
  tradeDate: string;
  valueDate: string;
  maturityDate: string | null;
  status: string;
  bookedAt: string;
  updatedAt: string;
};

export type BreakRow = {
  id: string;
  tradeId: string;
  tradeReference: string;
  matchResultId: string;
  confirmationId: string | null;
  field: string;
  bookedValue: string;
  confirmedValue: string;
  status: string;
  detectedAt: string;
  resolvedAt: string | null;
};

export type MatchRow = {
  id: string;
  tradeId: string;
  tradeReference: string;
  confirmationId: string | null;
  confirmationReference: string | null;
  outcome: string;
  comparedAt: string;
  priceAbsoluteTolerance: number;
  notionalAbsoluteTolerance: number;
  notionalRelativeTolerance: number;
  tradeDateToleranceDays: number;
  valueDateToleranceDays: number;
  maturityDateToleranceDays: number;
};

export type ProductBreakdown = {
  productType: string;
  trades: number;
  matched: number;
  breaks: number;
};

export type ReconciliationReport = {
  generatedAt: string;
  totalTrades: number;
  booked: number;
  pendingMatch: number;
  matched: number;
  breaks: number;
  cancelled: number;
  settled: number;
  unmatched: number;
  openBreaks: number;
  byProduct: ProductBreakdown[];
};

export type BookInput = {
  tradeReference: string;
  productType: string;
  direction: string;
  counterpartyName: string;
  underlying: string;
  notional: number;
  currency: string;
  price: number;
  tradeDate: string;
  valueDate: string;
  maturityDate: string | null;
};

export type ConfirmationInput = BookInput & {
  confirmationReference: string;
};
