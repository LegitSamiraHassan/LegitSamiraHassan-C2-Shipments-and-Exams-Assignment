# BusinessSystems

Console tools for shipment scheduling and remote exam administration.

## Projects

- **ShipmentManagement** – calculates dispatch times, delivery deadlines and statuses across Berlin, Cairo and Dubai; prints per-shipment reports and an end-of-day summary.
- **ExamManagement** – schedules exams in German time, checks candidate logins in 4 time zones, marks answers, grades, issues certificates and a daily summary.
- **ShipmentBenchmarks** – BenchmarkDotNet comparison of string building methods (concat vs StringBuilder vs pre-sized StringBuilder).

## Run

```bash
dotnet run --project ShipmentManagement
dotnet run --project ExamManagement
dotnet run --project ShipmentBenchmarks -c Release
```

