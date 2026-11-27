import type { BookInput, BreakRow, ConfirmationInput, MatchRow, ReconciliationReport, Trade } from "./types";

export class ApiError extends Error {
  readonly status: number;

  constructor(message: string, status: number) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

const base = import.meta.env.VITE_API_BASE_URL ?? "";

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${base}${path}`, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(init?.body ? { "Content-Type": "application/json" } : {}),
      ...init?.headers,
    },
  });

  if (!response.ok) {
    let detail = response.statusText || "Request failed";
    try {
      const problem = (await response.json()) as { title?: string; detail?: string };
      detail = problem.detail || problem.title || detail;
    } catch {
      // The body was not problem+json.
    }
    throw new ApiError(detail, response.status);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

export function getReport(): Promise<ReconciliationReport> {
  return request("/api/reconciliation/report");
}

export function getTrades(): Promise<Trade[]> {
  return request("/api/trades");
}

export function getBreaks(): Promise<BreakRow[]> {
  return request("/api/breaks?status=Open");
}

export function getMatches(): Promise<MatchRow[]> {
  return request("/api/reconciliation/matches?take=100");
}

export function bookTrade(input: BookInput): Promise<Trade> {
  return request("/api/trades", { method: "POST", body: JSON.stringify(input) });
}

export function receiveConfirmation(input: ConfirmationInput): Promise<unknown> {
  return request("/api/confirmations", { method: "POST", body: JSON.stringify(input) });
}

export function runMatching(): Promise<unknown> {
  return request("/api/reconciliation/run", { method: "POST" });
}

export function resolveBreak(id: string): Promise<BreakRow> {
  return request(`/api/breaks/${id}/resolve`, { method: "POST" });
}
