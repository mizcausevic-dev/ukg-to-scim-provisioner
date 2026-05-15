using ukg_to_scim_provisioner.Models;

namespace ukg_to_scim_provisioner.Data;

public static class SampleProvisioningData
{
    public static IReadOnlyList<WorkforceEvent> WorkforceEvents() =>
    [
        new(
            "E-20418",
            "hire",
            "2026-05-12",
            "Kinetic Gain Services",
            "Revenue Operations",
            "M-1004",
            "pre-start",
            "New seller needs staged SCIM create plus manager assignment before first-day access."
        ),
        new(
            "E-11802",
            "transfer",
            "2026-05-13",
            "Kinetic Gain Services",
            "Platform Reliability",
            "M-1028",
            "active",
            "Engineer moved business unit and needs group recalculation plus entitlement delta."
        ),
        new(
            "E-09177",
            "termination",
            "2026-05-14",
            "Kinetic Gain Services",
            "Field Operations",
            "M-0994",
            "inactive",
            "Termination event should deactivate SCIM account and clear privileged assignments."
        ),
        new(
            "E-13266",
            "rehire",
            "2026-05-14",
            "Kinetic Gain Services",
            "Advisory",
            "M-1011",
            "active",
            "Rehire needs selective restoration instead of raw account recreation."
        )
    ];

    public static IReadOnlyList<ScimProvisioningAction> ScimActions() =>
    [
        new(
            "E-20418",
            "create user",
            "POST",
            "/Users",
            "dry-run ready",
            "Okta Workforce SCIM",
            "user core + enterprise extension + manager reference",
            "Hire event maps to staged identity creation with manager and cost-center attributes."
        ),
        new(
            "E-11802",
            "patch groups",
            "PATCH",
            "/Users/{id}",
            "reconciliation required",
            "Okta Workforce SCIM",
            "department, cost center, team memberships",
            "Transfer event updates org metadata and recalculates downstream app-group membership."
        ),
        new(
            "E-09177",
            "deactivate user",
            "PATCH",
            "/Users/{id}",
            "execute now",
            "Okta Workforce SCIM",
            "active=false + suspension note",
            "Termination event should deactivate identity and trigger downstream access cleanup."
        ),
        new(
            "E-13266",
            "reactivate user",
            "PATCH",
            "/Users/{id}",
            "manual review",
            "Okta Workforce SCIM",
            "active=true + entitlement restore set",
            "Rehire flow should preserve prior identifier but require reviewer sign-off on group restores."
        )
    ];

    public static IReadOnlyList<MappingRule> MappingRules() =>
    [
        new("personNumber", "E-20418", "externalId", "copy as-is", "Preserves UKG identity as the stable SCIM reconciliation anchor."),
        new("preferredName", "Nina", "name.givenName", "trim + title-case", "Keeps directory display values clean without mutating HR source data."),
        new("primaryWorkEmail", "nina.yang@kineticgain.com", "emails[type eq \"work\"].value", "normalize lowercase", "Supports downstream match logic that expects case-stable work email."),
        new("supervisor.personNumber", "M-1004", "urn:ietf:params:scim:schemas:extension:enterprise:2.0:User:manager.value", "lookup manager externalId", "Manager references must resolve through the same SCIM identity namespace."),
        new("employmentStatus", "inactive", "active", "inactive => false", "Termination and leave events should collapse into a deterministic active flag.")
    ];

    public static IReadOnlyList<ReconciliationIssue> ReconciliationIssues() =>
    [
        new(
            "E-11802",
            "critical",
            "group drift",
            "User still holds RevOps Salesforce territory groups.",
            "Platform Reliability groups only after transfer effective date.",
            "Run reconciliation patch before the next hourly outbound cycle."
        ),
        new(
            "E-13266",
            "review",
            "rehire entitlement restore",
            "Former collaboration groups are still archived from prior termination.",
            "Selective restore based on current department and manager chain.",
            "Require reviewer approval before reactivating privileged app groups."
        ),
        new(
            "E-09177",
            "watch",
            "downstream lag",
            "Core SCIM account deactivated but two SaaS targets still show active sessions.",
            "All connected targets should reflect inactive state inside SLA window.",
            "Keep the event in the watch lane until target confirmations settle."
        )
    ];

    public static IReadOnlyList<VerificationCheck> VerificationChecks() =>
    [
        new("Mapping hygiene", "ready", "Are UKG attributes mapped deterministically into SCIM core and enterprise extension fields?", "Keep transforms explicit and versioned so HR event changes do not silently drift downstream."),
        new("Dry-run posture", "ready", "Can teams preview create, patch, and deactivate payloads before they leave the bridge?", "Run all non-emergency changes through the dry-run lane first."),
        new("Reconciliation coverage", "review", "Does the bridge detect when directory or app state diverges from the latest UKG event stream?", "Keep transfer, rehire, and termination flows in the reconciliation board until target confirmations close."),
        new("Exception handling", "review", "Can operators separate safe auto-provisioning from cases that need manual approval?", "Route rehire restores and privileged group changes through human review.")
    ];
}
