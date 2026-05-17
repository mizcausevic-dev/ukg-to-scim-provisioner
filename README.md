# ukg-to-scim-provisioner

C# ASP.NET Core bridge for mapping UKG workforce lifecycle events into SCIM create, patch, deactivate, and reconciliation-safe identity actions.

## Why this repo exists

HR lifecycle automation usually looks easy right up until transfer drift, rehire restores, and termination lag start creating entitlement mistakes. This repo treats UKG-to-SCIM provisioning as an operator surface: workforce events, transform rules, SCIM actions, reconciliation issues, and verification checks all stay reviewable in one place.

## What it proves

- C# and ASP.NET Core coverage in your identity and governance portfolio
- UKG-flavored HR event modeling for hire, transfer, termination, and rehire flows
- SCIM action separation across dry-run, review, reconciliation, and execute lanes
- Real browser-rendered README screenshots from the actual running app

## Screenshots

![Overview proof](./screenshots/01-overview-proof.png)
![Mapping board proof](./screenshots/02-mapping-board-proof.png)
![Reconciliation proof](./screenshots/03-reconciliation-proof.png)
![Verification proof](./screenshots/04-verification-proof.png)

## Routes

### HTML

- `/`
- `/mapping-board`
- `/reconciliation`
- `/dry-run`
- `/verification`
- `/docs`

### JSON

- `/api/dashboard/summary`
- `/api/workforce-events`
- `/api/scim-actions`
- `/api/mapping-rules`
- `/api/reconciliation-issues`
- `/api/verification-checks`
- `/api/sample`
- `/api/health`

## Run locally

```powershell
cd ukg-to-scim-provisioner
dotnet run
```

Open [http://127.0.0.1:5108/](http://127.0.0.1:5108/).

## Validate

```powershell
dotnet test
powershell -ExecutionPolicy Bypass -File .\scripts\smoke_check.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\render_readme_assets.ps1
```

## Docs

- [Architecture](./docs/architecture.md)
- [Origin](./docs/ORIGIN.md)
- [Changelog](./CHANGELOG.md)
