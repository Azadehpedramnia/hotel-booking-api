##Hotel Booking API

A clean, RESTful ASP.NET Core Web API for managing hotel room bookings, built using Entity Framework Core and following SOLID principles.

---

## Features

- Search for hotels by name
- View available rooms for a hotel between two dates
- Book a room (ensuring no double booking or room changes)
- Retrieve booking details by reference
- Admin endpoints to seed/reset the database
- Swagger UI for testing the API
- Supports `DateOnly` with custom JSON and OpenAPI handling

---

## Tech Stack

- **ASP.NET Core 8**
- **Entity Framework Core (EF Core)**
- **SQLite** (local DB)
- **Swagger / OpenAPI**
- **RESTful API Design**

---

## Getting Started

### Prerequisites

- Visual Studio / VS Code / CLI
- Postman for testing

---
API Endpoints:

POST	/api/admin/reset					  Deletes and recreates DB
POST	/api/admin/seed						  Seeds sample hotel & rooms

GET     /api/hotels/search?name=XYZ			  Find hotel by name
GET     /api/hotels/{hotelId}/availability	  Get available rooms between dates

POST	/api/bookings						  Create a new room booking
GET		/api/bookings/{reference}			  Get booking by reference code


----

Notes: 

Room types supported: Single (1), Double (2), Deluxe (4)

Hotel has 6 rooms by default (2 of each type)

Bookings cannot overlap or span multiple rooms

Booking references are randomly generated and unique

----
Built by Azadeh Pedramnia