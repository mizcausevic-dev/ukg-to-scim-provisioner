namespace ukg_to_scim_provisioner.Models;

public record DashboardSummary(
    int EventsInWindow,
    int CreateOps,
    int UpdateOps,
    int DeactivateOps,
    int ReconciliationAlerts,
    string LeadRecommendation
);

public record WorkforceEvent(
    string EmployeeId,
    string EventType,
    string EffectiveDate,
    string LegalEntity,
    string Department,
    string ManagerId,
    string EmploymentStatus,
    string Rationale
);

public record ScimProvisioningAction(
    string EmployeeId,
    string Action,
    string ScimMethod,
    string TargetPath,
    string ExecutionMode,
    string TargetSystem,
    string PayloadShape,
    string Rationale
);

public record MappingRule(
    string SourceField,
    string SourceExample,
    string TargetField,
    string Transform,
    string Rationale
);

public record ReconciliationIssue(
    string EmployeeId,
    string Severity,
    string IssueType,
    string CurrentState,
    string DesiredState,
    string NextAction
);

public record VerificationCheck(
    string Category,
    string Status,
    string Question,
    string Recommendation
);

public record Snapshot(
    DashboardSummary Summary,
    IReadOnlyList<WorkforceEvent> WorkforceEvents,
    IReadOnlyList<ScimProvisioningAction> ScimActions,
    IReadOnlyList<MappingRule> MappingRules,
    IReadOnlyList<ReconciliationIssue> ReconciliationIssues,
    IReadOnlyList<VerificationCheck> VerificationChecks
);
