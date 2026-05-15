# Architecture

## Overview

`ukg-to-scim-provisioner` is an ASP.NET Core reference app for modeling how UKG workforce events translate into SCIM provisioning actions. The repo is built to answer two questions quickly:

1. What does the bridge believe the next identity action should be?
2. Is that action safe to execute automatically, or does it need dry-run, reconciliation, or manual review?

## Runtime shape

- `Program`
  - Boots the web app and maps both HTML and JSON routes.
- `ProvisioningService`
  - Aggregates sample workforce events, SCIM actions, mapping rules, reconciliation issues, and verification checks into a consistent snapshot.
- `HtmlRenderer`
  - Renders the operator-facing control-plane routes with a UKG-inspired visual language.
- `SampleProvisioningData`
  - Supplies deterministic sample data for tests, screenshots, and API output.

## Control lanes

The repo organizes provisioning work across four explicit lanes:

- source workforce events
- outbound SCIM actions
- reconciliation drift
- verification checks

That separation makes it easier to inspect:

- whether a hire is safe to auto-create
- whether a transfer needs group recalculation
- whether a termination has actually propagated
- whether a rehire should restore prior access or wait for human review

## Proof strategy

README screenshots are captured from the real running app with route-specific viewport sizes. That keeps the proof layer symmetric and avoids the empty-space or overflow problems that show up when a single generic screenshot size gets reused everywhere.
