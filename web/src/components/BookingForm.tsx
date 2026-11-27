import { FormEvent, useState } from "react";
import type { BookInput } from "../types";

const products = ["FxSpot", "FxForward", "FixedIncomeBond", "VanillaOption", "InterestRateSwap"];

type BookingFormProps = {
  onBook: (input: BookInput) => Promise<void>;
  busy: boolean;
};

export function BookingForm({ onBook, busy }: BookingFormProps) {
  const [tradeReference, setTradeReference] = useState("");
  const [productType, setProductType] = useState("FxSpot");
  const [direction, setDirection] = useState("Buy");
  const [counterpartyName, setCounterpartyName] = useState("");
  const [underlying, setUnderlying] = useState("");
  const [notional, setNotional] = useState("1000000");
  const [currency, setCurrency] = useState("EUR");
  const [price, setPrice] = useState("1.0850");
  const [tradeDate, setTradeDate] = useState("2026-11-20");
  const [valueDate, setValueDate] = useState("2026-11-24");
  const [maturityDate, setMaturityDate] = useState("");
  const [localError, setLocalError] = useState<string | null>(null);

  async function submit(event: FormEvent) {
    event.preventDefault();
    if (!tradeReference.trim() || !counterpartyName.trim() || !underlying.trim()) {
      setLocalError("Reference, counterparty, and underlying are required.");
      return;
    }
    if (productType !== "FxSpot" && !maturityDate) {
      setLocalError("This product needs a maturity date.");
      return;
    }
    setLocalError(null);
    await onBook({
      tradeReference: tradeReference.trim(),
      productType,
      direction,
      counterpartyName: counterpartyName.trim(),
      underlying: underlying.trim(),
      notional: Number(notional),
      currency: currency.trim(),
      price: Number(price),
      tradeDate,
      valueDate,
      maturityDate: productType === "FxSpot" || maturityDate === "" ? null : maturityDate,
    });
    setTradeReference("");
  }

  return (
    <form className="ticket" onSubmit={submit}>
      <h3>Book a trade</h3>
      <label>
        Reference
        <input value={tradeReference} onChange={(event) => setTradeReference(event.target.value)} />
      </label>
      <label>
        Product
        <select value={productType} onChange={(event) => setProductType(event.target.value)}>
          {products.map((product) => (
            <option key={product} value={product}>
              {product}
            </option>
          ))}
        </select>
      </label>
      <label>
        Direction
        <select value={direction} onChange={(event) => setDirection(event.target.value)}>
          <option>Buy</option>
          <option>Sell</option>
        </select>
      </label>
      <label>
        Counterparty
        <input value={counterpartyName} onChange={(event) => setCounterpartyName(event.target.value)} />
      </label>
      <label>
        Underlying
        <input value={underlying} onChange={(event) => setUnderlying(event.target.value)} />
      </label>
      <label>
        Notional
        <input value={notional} onChange={(event) => setNotional(event.target.value)} inputMode="decimal" />
      </label>
      <label>
        Currency
        <input value={currency} onChange={(event) => setCurrency(event.target.value)} maxLength={3} />
      </label>
      <label>
        Price
        <input value={price} onChange={(event) => setPrice(event.target.value)} inputMode="decimal" />
      </label>
      <label>
        Trade date
        <input type="date" value={tradeDate} onChange={(event) => setTradeDate(event.target.value)} />
      </label>
      <label>
        Value date
        <input type="date" value={valueDate} onChange={(event) => setValueDate(event.target.value)} />
      </label>
      <label>
        Maturity
        <input
          type="date"
          value={maturityDate}
          disabled={productType === "FxSpot"}
          onChange={(event) => setMaturityDate(event.target.value)}
        />
      </label>
      {localError ? <p className="form-error">{localError}</p> : null}
      <button type="submit" disabled={busy}>
        {busy ? "Booking…" : "Book trade"}
      </button>
    </form>
  );
}
