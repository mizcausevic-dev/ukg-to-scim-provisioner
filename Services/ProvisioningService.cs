using ukg_to_scim_provisioner.Data;
using ukg_to_scim_provisioner.Models;

namespace ukg_to_scim_provisioner.Services;

public class ProvisioningService
{
    public DashboardSummary Summary() =>
        new(
            WorkforceEvents().Count,
            ScimActions().Count(action => action.Action == "create user"),
            ScimActions().Count(action => action.Action is "patch groups" or "reactivate user"),
            ScimActions().Count(action => action.Action == "deactivate user"),
            ReconciliationIssues().Count,
            "Keep transfer and rehire events in dry-run or review until group-drift checks confirm the SCIM target is safe to mutate."
        );

    public IReadOnlyList<WorkforceEvent> WorkforceEvents() => SampleProvisioningData.WorkforceEvents();

    public IReadOnlyList<ScimProvisioningAction> ScimActions() => SampleProvisioningData.ScimActions();

    public IReadOnlyList<MappingRule> MappingRules() => SampleProvisioningData.MappingRules();

    public IReadOnlyList<ReconciliationIssue> ReconciliationIssues() => SampleProvisioningData.ReconciliationIssues();

    public IReadOnlyList<VerificationCheck> VerificationChecks() => SampleProvisioningData.VerificationChecks();

    public Snapshot Snapshot() =>
        new(
            Summary(),
            WorkforceEvents(),
            ScimActions(),
            MappingRules(),
            ReconciliationIssues(),
            VerificationChecks()
        );
}
