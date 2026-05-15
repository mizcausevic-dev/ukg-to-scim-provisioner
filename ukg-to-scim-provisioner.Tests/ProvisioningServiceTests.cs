using ukg_to_scim_provisioner.Services;

namespace ukg_to_scim_provisioner.Tests;

public class ProvisioningServiceTests
{
    [Fact]
    public void SummaryCountsMatchSampleState()
    {
        var service = new ProvisioningService();
        var summary = service.Summary();

        Assert.Equal(4, summary.EventsInWindow);
        Assert.Equal(1, summary.CreateOps);
        Assert.Equal(2, summary.UpdateOps);
        Assert.Equal(1, summary.DeactivateOps);
        Assert.Equal(3, summary.ReconciliationAlerts);
    }

    [Fact]
    public void SnapshotContainsExpectedRecords()
    {
        var service = new ProvisioningService();
        var snapshot = service.Snapshot();

        Assert.Equal(5, snapshot.MappingRules.Count);
        Assert.Contains(snapshot.ScimActions, action => action.ExecutionMode == "manual review");
    }
}
