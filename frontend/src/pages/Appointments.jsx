import React, { useEffect, useState } from "react";
import { apiFetch } from "../api.js";

export default function Appointments({ role }) {
  const [items, setItems] = useState([]);
  const [services, setServices] = useState([]);
  const [vehicles, setVehicles] = useState([]);
  const [err, setErr] = useState("");

  const [form, setForm] = useState({
    vehicleId: 0,
    serviceItemId: 0,
    startTime: new Date().toISOString(),
    notes: ""
  });

  async function loadAll() {
    setErr("");
    try {
      const [a, s] = await Promise.all([
        apiFetch("/api/appointments"),
        apiFetch("/api/services", { auth: false })
      ]);
      setItems(a);
      setServices(s);

      if (role === "Customer") {
        const v = await apiFetch("/api/vehicles");
        setVehicles(v);
      }
    } catch (ex) {
      console.error("Failed to load appointments:", ex);
      setErr(ex.message || "Failed to load appointments.");
    }
  }

  useEffect(() => { loadAll(); }, []);

  async function create() {
    setErr("");
    try {
      await apiFetch("/api/appointments", { method: "POST", body: form });
      await loadAll();
    } catch (ex) {
      setErr(ex.message);
    }
  }

  return (
    <div>
      <h3>Appointments</h3>
      {err && <p style={{ color: "crimson" }}>{err}</p>}

      <ul>
        {items.map(a => (
          <li key={a.id}>
            <b>#{a.id}</b> — {a.startTime} — {a.status}
            {a.serviceItem?.name ? ` — ${a.serviceItem.name}` : ""}
            {a.vehicle?.plateNumber ? ` — ${a.vehicle.plateNumber}` : ""}
          </li>
        ))}
      </ul>

      {role === "Customer" && (
        <div style={{ marginTop: 16, padding: 12, border: "1px solid #333", borderRadius: 12 }}>
          <h4>Create appointment (Customer)</h4>

          <div style={{ display: "flex", gap: 8, flexWrap: "wrap" }}>
            <select value={form.vehicleId} onChange={e => setForm({ ...form, vehicleId: Number(e.target.value) })}>
              <option value={0}>Select vehicle</option>
              {vehicles.map(v => <option key={v.id} value={v.id}>{v.make} {v.model} ({v.plateNumber})</option>)}
            </select>

            <select value={form.serviceItemId} onChange={e => setForm({ ...form, serviceItemId: Number(e.target.value) })}>
              <option value={0}>Select service</option>
              {services.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>

            <input
              style={{ minWidth: 280 }}
              value={form.startTime}
              onChange={e => setForm({ ...form, startTime: e.target.value })}
              placeholder="StartTime (ISO)"
            />
          </div>

          <input
            style={{ width: "100%", marginTop: 8 }}
            placeholder="Notes"
            value={form.notes}
            onChange={e => setForm({ ...form, notes: e.target.value })}
          />

          <div style={{ marginTop: 8 }}>
            <button onClick={create} disabled={!form.vehicleId || !form.serviceItemId}>
              Create
            </button>
          </div>

          <p style={{ opacity: 0.7, marginTop: 8 }}>
            StartTime ievadi ISO formātā (piem. 2026-02-10T10:00:00.000Z)
          </p>
        </div>
      )}
    </div>
  );
}
