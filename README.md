**Tech Stack**
-.NET 10 backend
-React frontend
-SignalR for live updates

API

GET /api/cars returns a list of cars

Supports an optional make query parameter, e.g. /api/cars?make=Toyota

Background Service
RegistrationCheckerService is a hosted background service that periodically checks each car’s registration expiry and marks it as valid or expired.
Whenever a status changes, it pushes the update to connected clients through SignalR.

Running the Project
Run both apps:

car-ui → http://localhost:5173

CarApi → https://localhost:7108

In the UI:

/ displays the full car list

/registration shows live registration status updates

You can also call the API directly:

https://localhost:7108/api/cars returns all cars

https://localhost:7108/api/cars?make=Toyota returns all Toyotas in the mock data
