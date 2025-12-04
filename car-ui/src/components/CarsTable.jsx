import React from "react";

export default function CarsTable({ cars = [], showStatus = false }) {
  return (
    <table border="1" cellPadding="8" style={{ borderCollapse: "collapse", width: "100%" }}>
      <thead>
        <tr>
          <th>Make</th>
          <th>Model</th>
          <th>Expiry</th>
          {showStatus && <th>Status</th>}
        </tr>
      </thead>
      <tbody>
        {cars.length === 0 ? (
          <tr><td colSpan={showStatus ? 4 : 3}>No cars</td></tr>
        ) : (
          cars.map((c) => (
            <tr key={c.id ?? (c.make + c.model)}>
              <td>{c.make}</td>
              <td>{c.model}</td>
              <td>{new Date(c.registrationExpiry).toLocaleString()}</td>
              {showStatus && <td>{c.isExpired ? "Expired" : "Valid"}</td>}
            </tr>
          ))
        )}
      </tbody>
    </table>
  );
}
