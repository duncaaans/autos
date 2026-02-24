import React, { useEffect, useState } from "react";
import { apiFetch } from "../api.js";

export default function Services({ role }) {
  const [items, setItems] = useState([]);
  const [err, setErr] = useState("");

  const [form, setForm] = useState({ name: "", durationMinutes: 60, price: 0, description: "" });

  async function load() {
    setErr("");
    try {
      const data = await apiFetch("/api/services", { auth: false });
      setItems(data);
    } catch (ex) {
      setErr(ex.message);
    }
  }

  useEffect(() => { load(); }, []);

  async function create() {
    setErr("");
    try {
      await apiFetch("/api/services", { method: "POST", body: form, auth: true });
      setForm({ name: "", durationMinutes: 60, price: 0, description: "" });
      await load();
    } catch (ex) {
      setErr(ex.message);
    }
  }

  return (
    <div>
      <h3>Services</h3>
      {err && <p style={{ color: "crimson" }}>{err}</p>}

      <ul>
        {items.map(s => (
          <li key={s.id}>
            <b>{s.name}</b> — {s.durationMinutes} min — €{s.price}
            {s.description ? ` (${s.description})` : ""}
          </li>
        ))}
      </ul>

      {role === "Admin" && (
        <div style={{ marginTop: 16, padding: 12, border: "1px solid #333", borderRadius: 12 }}>
          <h4>Add service (Admin)</h4>
          <input placeholder="Name" value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} />
          <input type="number" placeholder="Duration" value={form.durationMinutes} onChange={e => setForm({ ...form, durationMinutes: Number(e.target.value) })} />
          <input type="number" placeholder="Price" value={form.price} onChange={e => setForm({ ...form, price: Number(e.target.value) })} />
          <input placeholder="Description" value={form.description} onChange={e => setForm({ ...form, description: e.target.value })} />
          <div style={{ marginTop: 8 }}>
            <button onClick={create}>Create</button>
          </div>
        </div>
      )}
    </div>
  );
}
