import React, { useEffect, useState } from "react";
import * as signalR from "@microsoft/signalr";
import CarsTable from "../components/CarsTable";

export default function Registration() {
  const [statuses, setStatuses] = useState([]);

  useEffect(() => {
  const fetchInitial = async () => {
    const res = await fetch("https://localhost:7108/api/cars");
    const data = await res.json();
    const statuses = data.map(c => ({
      ...c,
      isExpired: new Date(c.registrationExpiry) < new Date()
    }));
    setStatuses(statuses);
  };

  fetchInitial();

  const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:7108/registrationHub")
    .withAutomaticReconnect()
    .build();

  connection.on("RegistrationStatus", (data) => {
    setStatuses(data);
  });

  connection.start().catch(console.error);

  return () => connection.stop().catch(console.error);
}, []);

  return (
    <div>
      <h2>Live Registration Status</h2>
      <CarsTable cars={statuses} showStatus={true} />
    </div>
  );
}
