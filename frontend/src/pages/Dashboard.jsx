import React, { useState } from "react";
import Services from "./Services.jsx";
import Vehicles from "./Vehicles.jsx";
import Appointments from "./Appointments.jsx";
import WorkShifts from "./WorkShifts.jsx";

export default function Dashboard({ role, onLogout }) {
  const [tab, setTab] = useState("services");

  return (
    <div style={{ maxWidth: 980, margin: "24px auto", padding: 16 }}>
      <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
        <h2>AutoService Dashboard</h2>
        <div>
          <span style={{ marginRight: 12, opacity: 0.8 }}>Role: {role}</span>
          <button onClick={onLogout}>Logout</button>
        </div>
      </div>

      <div style={{ display: "flex", gap: 8, margin: "16px 0" }}>
        <button onClick={() => setTab("services")}>Services</button>
        <button onClick={() => setTab("vehicles")}>Vehicles</button>
        <button onClick={() => setTab("appointments")}>Appointments</button>
        {(role === "Mechanic" || role === "Admin") && (
          <button onClick={() => setTab("workshifts")}>Work Shifts</button>
        )}
      </div>

      {tab === "services" && <Services role={role} />}
      {tab === "vehicles" && <Vehicles role={role} />}
      {tab === "appointments" && <Appointments role={role} />}
      {tab === "workshifts" && <WorkShifts role={role} />}
    </div>
  );
}
