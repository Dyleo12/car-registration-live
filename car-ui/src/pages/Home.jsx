import React, { useEffect, useState } from "react";
import CarsTable from "../components/CarsTable";

export default function Home() {
  const [cars, setCars] = useState([]);

  useEffect(() => {
    fetch("https://localhost:7108/api/cars") 
      .then((r) => r.json())
      .then(setCars)
      .catch((err) => console.error(err));
  }, []);

  return (
    <div>
      <h2>Cars</h2>
      <CarsTable cars={cars} showStatus={false} />
    </div>
  );
}
