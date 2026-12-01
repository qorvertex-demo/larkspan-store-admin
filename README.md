> **Part of the [QorVertex live demo](https://qorvertex.com).** A small sample application that shows one part of Larkspan Outfitters, a fictional retailer whose repositories span two generations of technology, coupled through shared databases, message queues and API contracts. It is intentionally minimal and not production code.

# store-admin

> **Larkspan Outfitters is a fictional company.** This repository is sample code
> written for the QorVertex demo; the business, its people and its data are invented.

The back-office site staff use for phone orders and customer credit,
**ASP.NET MVC 5** on .NET Framework 4.8, hosted in **IIS** with Windows
authentication. Written in 2015; data access moved into a `netstandard2.0`
library in 2019 so the nightly export job could share it.

| | |
|---|---|
| calls | `erp-order-service` SOAP `SubmitOrder` (WCF client generated from its WSDL, `Connected Services/ErpOrderService`) |
| database | SQL Server `erp` (owned by `erp-db`): calls `erp.usp_GetCustomerCredit` (ADO.NET) |
| database | PostgreSQL `commerce` (owned by `commerce-db`), read-only login: reads `commerce.orders`, `commerce.order_lines`, `commerce.products` (Dapper) |
| runs on | IIS, `Web.config` |

Phone orders go into the ERP through the same SOAP interface partners use, so
they are invoiced and bridged like any other legacy order. The storefront order
list reads the 2023 database directly: there is no API for it, and the
read-only login that was meant to be temporary in 2023 is still here.

## Layout

```
src/StoreAdmin.Web/     the MVC site (net48): controllers, Razor views, Web.config,
                        Connected Services/ErpOrderService/Reference.cs (generated)
src/StoreAdmin.Data/    data access (netstandard2.0): Dapper over commerce, ADO.NET over the ERP
tests/                  xUnit tests for the credit rules (net8.0)
```

## Build and test

```sh
dotnet build StoreAdmin.sln     # builds all three, including the net48 site, on any OS
dotnet test                     # the credit rules
```

The site runs only under IIS on Windows and was not run for the demo; nor were
the queries, which need the two databases.

## License

MIT
