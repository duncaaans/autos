import React, { useEffect, useState } from "react";
import { apiFetch } from "../api.js";

export default function WorkShifts({ role }) {
  const [items, setItems] = useState([]);
  const [err, setErr] = useState("");

  // Default to tomorrow at 8 AM for start time, 4 PM for end time
  const tomorrow = new Date();
  tomorrow.setDate(tomorrow.getDate() + 1);
  tomorrow.setHours(8, 0, 0, 0);
  
  const tomorrowEnd = new Date(tomorrow);
  tomorrowEnd.setHours(16, 0, 0, 0);

  const [form, setForm] = useState({
    startTime: tomorrow.toISOString().slice(0, 16),
    endTime: tomorrowEnd.toISOString().slice(0, 16)
  });

  async function load() {
    setErr("");
    try {
      const data = await apiFetch("/api/workshifts");
      setItems(data);
    } catch (ex) {
      console.error("Failed to load work shifts:", ex);
      setErr(ex.message || "Failed to load work shifts. Make sure you have Mechanic or Admin role.");
    }
  }

  useEffect(() => { load(); }, []);

  async function create() {
    setErr("");
    try {
      const start = new Date(form.startTime);
      const end = new Date(form.endTime);
      
      if (end <= start) {
        setErr("End time must be after start time.");
        return;
      }

      await apiFetch("/api/workshifts", { 
        method: "POST", 
        body: { 
          startTime: start.toISOString(), 
          endTime: end.toISOString() 
        } 
      });
      
      // Reset form with new default times
      const newStart = new Date();
      newStart.setDate(newStart.getDate() + 1);
      newStart.setHours(8, 0, 0, 0);
      const newEnd = new Date(newStart);
      newEnd.setHours(16, 0, 0, 0);
      
      setForm({
        startTime: newStart.toISOString().slice(0, 16),
        endTime: newEnd.toISOString().slice(0, 16)
      });
      
      await load();
    } catch (ex) {
      setErr(ex.message);
    }
  }

  // Format date for display
  const formatDate = (dateStr) => {
    const d = new Date(dateStr);
    return d.toLocaleString('lv-LV', { 
      year: 'numeric', 
      month: 'short', 
      day: 'numeric',
      hour: '2-digit', 
      minute: '2-digit'
    });
  };

  return (
    <div>
      <h3>Work Shifts</h3>
      {err && <p style={{ color: "crimson" }}>{err}</p>}

      <ul>
        {items.length === 0 ? (
          <li style={{ opacity: 0.7 }}>No work shifts found.</li>
        ) : (
          items.map(ws => (
            <li key={ws.id}>
              <b>#{ws.id}</b> — {formatDate(ws.startTime)} to {formatDate(ws.endTime)}
              {ws.mechanic?.email && <span> — {ws.mechanic.email}</span>}
            </li>
          ))
        )}
      </ul>

      {(role === "Mechanic" || role === "Admin") && (
        <div style={{ marginTop: 16, padding: 12, border: "1px solid #333", borderRadius: 12 }}>
          <h4>Create Work Shift</h4>
          
          <div style={{ display: "flex", gap: 8, flexWrap: "wrap", marginBottom: 8 }}>
            <div>
              <label style={{ display: "block", fontSize: "0.8em", marginBottom: 4 }}>Start Time</label>
              <input
                type="datetime-local"
                value={form.startTime}
                onChange={e => setForm({ ...form, startTime: e.target.value })}
              />
            </div>
            
            <div>
              <label style={{ display: "block", fontSize: "0.8em", marginBottom: 4 }}>End Time</label>
              <input
                type="datetime-local"
                value={form.endTime}
                onChange={e => setForm({ ...form, endTime: e.target.value })}
              />
            </div>
          </div>

          <button onClick={create}>
            Create Shift
          </button>
        </div>
      )}
    </div>
  );
}

