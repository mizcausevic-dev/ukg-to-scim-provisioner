using Microsoft.AspNetCore.Http.HttpResults;
using ukg_to_scim_provisioner.Models;
using ukg_to_scim_provisioner.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ProvisioningService>();

var app = builder.Build();

app.MapGet("/", (ProvisioningService service) =>
    TypedResults.Content(HtmlRenderer.Page("overview", HtmlRenderer.Overview(service)), "text/html"));

app.MapGet("/mapping-board", (ProvisioningService service) =>
    TypedResults.Content(HtmlRenderer.Page("mapping", HtmlRenderer.MappingBoard(service)), "text/html"));

app.MapGet("/reconciliation", (ProvisioningService service) =>
    TypedResults.Content(HtmlRenderer.Page("reconciliation", HtmlRenderer.Reconciliation(service)), "text/html"));

app.MapGet("/dry-run", (ProvisioningService service) =>
    TypedResults.Content(HtmlRenderer.Page("dry-run", HtmlRenderer.DryRun(service)), "text/html"));

app.MapGet("/verification", (ProvisioningService service) =>
    TypedResults.Content(HtmlRenderer.Page("verification", HtmlRenderer.Verification(service)), "text/html"));

app.MapGet("/docs", () =>
    TypedResults.Content(HtmlRenderer.Page("docs", HtmlRenderer.Docs()), "text/html"));

app.MapGet("/api/dashboard/summary", (ProvisioningService service) => TypedResults.Ok(service.Summary()));
app.MapGet("/api/workforce-events", (ProvisioningService service) => TypedResults.Ok(service.WorkforceEvents()));
app.MapGet("/api/scim-actions", (ProvisioningService service) => TypedResults.Ok(service.ScimActions()));
app.MapGet("/api/mapping-rules", (ProvisioningService service) => TypedResults.Ok(service.MappingRules()));
app.MapGet("/api/reconciliation-issues", (ProvisioningService service) => TypedResults.Ok(service.ReconciliationIssues()));
app.MapGet("/api/verification-checks", (ProvisioningService service) => TypedResults.Ok(service.VerificationChecks()));
app.MapGet("/api/sample", (ProvisioningService service) => TypedResults.Ok(service.Snapshot()));
app.MapGet("/api/health", () => TypedResults.Ok(new { status = "ok", service = "ukg-to-scim-provisioner" }));

app.Run();

public partial class Program;
