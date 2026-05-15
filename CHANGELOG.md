# Changelog

All notable changes to `ukg-to-scim-provisioner` are documented in this file.

## [1.0.0] - 2026-05-15

### Added

- Public ASP.NET Core repo for turning UKG lifecycle events into SCIM create, patch, deactivate, and rehire control lanes
- HTML surfaces for overview, mapping, reconciliation, dry-run, verification, and docs
- JSON APIs for workforce events, SCIM actions, mapping rules, reconciliation issues, and verification checks
- Real browser-rendered README proof captures with route-specific viewport sizing

### Framing

- Positioned the repo as a governance-aware workforce bridge instead of a thin sync script
- Kept reconciliation and dry-run posture explicit so HRIS-to-identity automation reads like platform engineering work

## [0.1.0] - 2026-03-22

### Prototype

- Modeled the core lifecycle flows: hire, transfer, termination, and rehire
- Split outbound actions into create, patch, deactivate, and manual-review lanes

## [0.0.6] - 2025-11-06

### Design

- Broke the bridge into four review surfaces: source events, target actions, reconciliation drift, and verification checks
- Chose SCIM as the lingua franca so the repo stays relevant across identity targets

## [0.0.3] - 2024-08-19

### Research

- Mapped recurring HR-to-identity problems: stale manager references, department-driven group drift, delayed termination propagation, and unsafe entitlement restore on rehire
- Compared those issues against the kinds of audit and control expectations governance teams now expect from provisioning pipelines

## [0.0.1] - 2023-05-10

### Idea origin

- Recognized that workforce-event sync examples usually optimized for throughput, not explainability
- Started treating HR lifecycle automation as a control-plane problem instead of a webhook relay problem
