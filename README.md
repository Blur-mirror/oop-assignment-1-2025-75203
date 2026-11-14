# C# Car Rental Management System

A robust .NET 8 solution built to practice core Object-Oriented Programming (OOP) principles, data encapsulation, robust input validation, and unit testing.

## Key Components & Architecture
* **`RentableAsset` (Abstract Base Class):** Encapsulates shared asset properties (`AssetTag`, `Borrowed`) and core behavior.
* **`IPriceable` (Interface):** Defines a contract for price management (`Price`, `ChangePrice`, `CheckPrice`).
* **`RentalCar` (Domain Model):** Inherits from `RentableAsset` and implements `IPriceable` with vehicle-specific attributes.
* **`ValidationHelper` (Utility):** Provides reusable validation logic for non-empty strings and positive pricing.
* **`RentalCarDriver` & Demo:** Manages application execution flows and console formatting.
* **`RentalCar.Tests` (xUnit Suite):** Comprehensive unit tests covering constructors, validation exceptions, and state changes.

## Tech
* Language: C# (.NET 8)
* Testing Framework: xUnit
