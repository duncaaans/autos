import React, { useEffect, useState } from "react";
import { apiFetch } from "../api.js";

export default function Vehicles({ role }) {
  const [items, setItems] = useState([]);
  const [err, setErr] = useState("");

  const [form, setForm] = useState({ make: "", model: "", year: 2020, plateNumber: "" });

  async function load() {
    setErr("");
    try {
      const data = await apiFetch("/api/vehicles");
      setItems(data);
    } catch (ex) {
      setErr(ex.message);
    }
  }

  useEffect(() => { load(); }, []);

  async function create() {
    setErr("");
    try {
      await apiFetch("/api/vehicles", { method: "POST", body: form });
      setForm({ make: "", model: "", year: 2020, plateNumber: "" });
      await load();
    } catch (ex) {
      setErr(ex.message);
    }
  }

  return (
    <div>
      <h3>Vehicles</h3>
      {err && <p style={{ color: "crimson" }}>{err}</p>}

      <ul>
        {items.map(v => (
          <li key={v.id}>
            <b>{v.make} {v.model}</b> ({v.year}) — {v.plateNumber}
          </li>
        ))}
      </ul>

      {role === "Customer" && (
        <div style={{ marginTop: 16, padding: 12, border: "1px solid #333", borderRadius: 12 }}>
          <h4>Add vehicle (Customer)</h4>
          <input placeholder="Make" value={form.make} onChange={e => setForm({ ...form, make: e.target.value })} />
          <input placeholder="Model" value={form.model} onChange={e => setForm({ ...form, model: e.target.value })} />
          <input type="number" placeholder="Year" value={form.year} onChange={e => setForm({ ...form, year: Number(e.target.value) })} />
          <input placeholder="Plate" value={form.plateNumber} onChange={e => setForm({ ...form, plateNumber: e.target.value })} />
          <div style={{ marginTop: 8 }}>
            <button onClick={create}>Create</button>
          </div>
        </div>
      )}

      {role !== "Customer" && <p style={{ opacity: 0.7 }}>Vehicle creation is for Customer role.</p>}
    </div>
  );
}
