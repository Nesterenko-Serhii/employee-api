# Employee API

REST API for employees: get tree by ID and toggle Enable flag. WCF, ADO.NET, no EF.

## Run

**1. DB**

```bash
docker-compose up -d
```

SQL Server on port 1433. sa password: `YourStrong@Passw0rd` (same as in docker-compose).

**2. Connection string**

Web.config already has `EmployeeDb` for this setup. To use env var instead, set `EmployeeDb_ConnectionString`, e.g.:

```
Data Source=localhost,1433;Initial Catalog=Test;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True
```

**3. App**

Open the solution in Rider/Visual Studio, run EmployeeService (F5). First request creates DB Test, table Employee and seeds test data.

**4. Check**

- Tree: `GET http://localhost:64014/EmployeeService.svc/GetEmployeeById?id=1` (port may differ — check console).
- Enable/disable: `PUT http://localhost:64014/EmployeeService.svc/EnableEmployee?id=1&enable=true` (or `false`).

## Stack

.NET Framework 4.8, WCF WebHttp, ADO.NET, MS SQL Server 2022, Docker.
