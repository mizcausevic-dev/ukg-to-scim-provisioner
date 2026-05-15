using System.Net;
using System.Text;
using ukg_to_scim_provisioner.Models;

namespace ukg_to_scim_provisioner.Services;

public static class HtmlRenderer
{
    public static string Page(string active, string body) =>
        $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1" />
          <title>UKG to SCIM Provisioner</title>
          <style>
            :root {
              color-scheme: dark;
              --bg: #0c1222;
              --shell: #0f172a;
              --panel: #121b31;
              --panel-soft: #18233d;
              --line: rgba(255,255,255,0.08);
              --text: #f8fbff;
              --muted: #b3c0db;
              --ukg-purple: #7f56ff;
              --ukg-violet: #5b8cff;
              --ukg-cyan: #2dd4bf;
              --ukg-amber: #fbbf24;
              --ukg-rose: #fb7185;
              --ukg-green: #4ade80;
            }
            * { box-sizing: border-box; }
            body {
              margin: 0;
              font-family: Inter, "Segoe UI", system-ui, sans-serif;
              color: var(--text);
              background:
                radial-gradient(circle at top right, rgba(127,86,255,0.22), transparent 24%),
                radial-gradient(circle at top left, rgba(45,212,191,0.16), transparent 18%),
                linear-gradient(180deg, #09111f 0%, #0c1222 100%);
            }
            a { color: inherit; text-decoration: none; }
            .shell { max-width: 1460px; margin: 0 auto; padding: 28px; }
            .topbar {
              display: flex; align-items: center; justify-content: space-between; gap: 20px;
              padding: 20px 24px; border-radius: 28px; border: 1px solid var(--line);
              background: linear-gradient(180deg, rgba(19,27,47,0.98), rgba(12,18,34,0.98));
              box-shadow: 0 28px 60px rgba(0,0,0,0.28);
            }
            .brand { display: flex; align-items: center; gap: 14px; }
            .mark {
              width: 50px; height: 50px; border-radius: 16px; display: grid; place-items: center;
              background: linear-gradient(135deg, var(--ukg-purple), var(--ukg-violet));
              font-weight: 900; letter-spacing: 0.06em; color: white;
            }
            .brand strong { display: block; font-size: 17px; }
            .brand span { display: block; margin-top: 4px; color: #9fdcf6; font-size: 11px; letter-spacing: 0.18em; text-transform: uppercase; }
            .nav { display: flex; flex-wrap: wrap; gap: 10px; }
            .nav-link {
              padding: 12px 16px; border-radius: 999px; border: 1px solid var(--line);
              background: rgba(255,255,255,0.03); color: #d2daf0; font-size: 11px; font-weight: 800; letter-spacing: 0.14em; text-transform: uppercase;
            }
            .nav-link.active { background: linear-gradient(135deg, var(--ukg-purple), var(--ukg-violet)); color: white; }
            .hero, .panel {
              border: 1px solid var(--line);
              background: linear-gradient(180deg, rgba(18,27,49,0.96), rgba(13,19,35,0.96));
              box-shadow: 0 22px 54px rgba(0,0,0,0.18);
            }
            .hero { margin-top: 20px; padding: 30px; border-radius: 30px; }
            .panel { border-radius: 26px; }
            .section, .metric { padding: 24px; }
            .eyebrow {
              color: #8fc9ff; font-size: 11px; font-weight: 800; letter-spacing: 0.22em; text-transform: uppercase;
            }
            h1 {
              margin: 14px 0 14px;
              font-size: clamp(42px, 5vw, 72px);
              line-height: 0.95;
              letter-spacing: -0.05em;
              font-family: Georgia, "Times New Roman", serif;
            }
            h2 {
              margin: 12px 0 10px;
              font-size: 28px;
              line-height: 1.08;
              letter-spacing: -0.03em;
              font-family: Georgia, "Times New Roman", serif;
            }
            h3 { margin: 0; font-size: 22px; letter-spacing: -0.02em; }
            p, .meta, td, th, div, span, strong { overflow-wrap: anywhere; }
            p, .meta { color: var(--muted); line-height: 1.6; }
            .callout {
              margin-top: 20px; padding: 18px 20px; border-radius: 18px;
              background: rgba(255,255,255,0.04); border: 1px solid var(--line);
            }
            .callout strong {
              display: block; color: var(--ukg-amber); margin-bottom: 8px;
              font-size: 10px; letter-spacing: 0.18em; text-transform: uppercase;
            }
            .grid { display: grid; gap: 18px; margin-top: 20px; }
            .grid-four { grid-template-columns: repeat(4, minmax(0, 1fr)); }
            .grid-two { grid-template-columns: 1fr 1fr; }
            .metric .label { color: #92a9cf; font-size: 10px; font-weight: 800; letter-spacing: 0.18em; text-transform: uppercase; }
            .metric .value { margin-top: 12px; font-size: 44px; font-weight: 900; letter-spacing: -0.04em; }
            .signal-row { display: flex; flex-wrap: wrap; gap: 10px; margin-top: 12px; }
            .signal {
              display: inline-flex; align-items: center; padding: 8px 10px; border-radius: 999px;
              background: rgba(127,86,255,0.14); color: #c7bbff; font-size: 10px; font-weight: 800; letter-spacing: 0.12em; text-transform: uppercase;
            }
            .status {
              display: inline-flex; align-items: center; justify-content: center; min-width: 92px;
              padding: 8px 12px; border-radius: 999px; font-size: 10px; font-weight: 900; letter-spacing: 0.14em; text-transform: uppercase;
            }
            .status.ready, .status.execute { color: #adf6c5; background: rgba(74,222,128,0.12); border: 1px solid rgba(74,222,128,0.2); }
            .status.review, .status.manual { color: #ffe29b; background: rgba(251,191,36,0.12); border: 1px solid rgba(251,191,36,0.2); }
            .status.watch, .status.reconciliation { color: #a8f0e9; background: rgba(45,212,191,0.12); border: 1px solid rgba(45,212,191,0.18); }
            .status.critical { color: #ffc2cc; background: rgba(251,113,133,0.14); border: 1px solid rgba(251,113,133,0.2); }
            .list-row {
              padding: 18px 0; border-top: 1px solid rgba(255,255,255,0.06);
              display: grid; grid-template-columns: 1fr auto; gap: 14px; align-items: start;
            }
            .list-row:first-of-type { border-top: none; }
            .mono { font-family: "Cascadia Code", Consolas, monospace; }
            table { width: 100%; border-collapse: collapse; }
            th, td { padding: 16px 18px; text-align: left; vertical-align: top; }
            thead th {
              color: #92a9cf; font-size: 10px; text-transform: uppercase;
              letter-spacing: 0.16em; border-bottom: 1px solid rgba(255,255,255,0.08);
            }
            tbody tr + tr td { border-top: 1px solid rgba(255,255,255,0.06); }
            .footer {
              margin-top: 18px; color: #9eb0ca; font-size: 12px;
              display: flex; justify-content: space-between; gap: 12px;
            }
            @media (max-width: 1180px) { .grid-four, .grid-two { grid-template-columns: 1fr 1fr; } }
            @media (max-width: 860px) { .grid-four, .grid-two { grid-template-columns: 1fr; } .topbar { display: block; } }
          </style>
        </head>
        <body>
          <main class="shell">
            <section class="topbar">
              <div class="brand">
                <div class="mark">UKG</div>
                <div>
                  <strong>UKG to SCIM Provisioner</strong>
                  <span>HR lifecycle bridge + reconciliation guide</span>
                </div>
              </div>
              <div class="nav">
                {{Nav(active)}}
              </div>
            </section>
            {{body}}
            <div class="footer">
              <span>Turn UKG lifecycle events into reviewable SCIM create, patch, deactivate, and rehire actions.</span>
              <span>Built to keep HR-to-identity automation legible before drift or entitlement debt spreads.</span>
            </div>
          </main>
        </body>
        </html>
        """;

    public static string Overview(ProvisioningService service)
    {
        var summary = service.Summary();
        return $$"""
        <section class="hero">
          <div class="eyebrow">UKG to SCIM provisioner</div>
          <h1>Bridge workforce events into SCIM actions without hiding the review trail.</h1>
          <p>Use this repo to model hire, transfer, termination, and rehire events from UKG into SCIM-safe create, patch, deactivate, and reconciliation flows.</p>
          <div class="callout">
            <strong>Lead recommendation</strong>
            <span>{{Escape(summary.LeadRecommendation)}}</span>
          </div>
        </section>
        <section class="grid grid-four">
          {{MetricCard("Events in window", summary.EventsInWindow.ToString(), "Recent UKG lifecycle changes under review.")}}
          {{MetricCard("Create ops", summary.CreateOps.ToString(), "New identities staged for SCIM creation.")}}
          {{MetricCard("Update ops", summary.UpdateOps.ToString(), "Transfers and rehires requiring patch logic.")}}
          {{MetricCard("Deactivate ops", summary.DeactivateOps.ToString(), "Termination actions queued for cleanup.")}}
        </section>
        <section class="grid grid-two">
          <article class="panel section">
            <div class="eyebrow">Event stream</div>
            <h2>The bridge treats HR lifecycle changes as provisioning lanes, not loose webhooks.</h2>
            <p>Each event carries enough org, manager, and employment context to decide whether the SCIM action is safe to run automatically.</p>
            {{SignalList(service.WorkforceEvents().Select(evt => $"{evt.EventType} · {evt.EmployeeId} · {evt.Department}"))}}
          </article>
          <article class="panel section">
            <div class="eyebrow">Provisioning posture</div>
            <h2>Dry-run, reconcile, and execute are kept visibly separate.</h2>
            <p>That separation keeps rehire, transfer, and privileged downstream cases from slipping into unreviewed bulk automation.</p>
            {{ReviewList(service.VerificationChecks())}}
          </article>
        </section>
        """;
    }

    public static string MappingBoard(ProvisioningService service)
    {
        var rows = new StringBuilder();
        foreach (var rule in service.MappingRules())
        {
            rows.Append($$"""
            <tr>
              <td><strong>{{Escape(rule.SourceField)}}</strong><div class="meta mono">{{Escape(rule.SourceExample)}}</div></td>
              <td>{{Escape(rule.TargetField)}}</td>
              <td>{{Escape(rule.Transform)}}</td>
              <td>{{Escape(rule.Rationale)}}</td>
            </tr>
            """);
        }

        return $$"""
        <section class="hero">
          <div class="eyebrow">Mapping board</div>
          <h1>Field transforms stay explicit before a HR event becomes a SCIM mutation.</h1>
          <p>Source examples, target fields, and transform rules are visible here so HRIS and identity teams can agree on what the bridge is allowed to change.</p>
        </section>
        <section class="grid grid-two">
          <article class="panel section">
            <div class="eyebrow">Transform priorities</div>
            <h2>Manager references, status changes, and external identifiers carry the most drift risk.</h2>
            <p>Those lanes deserve deterministic transforms so downstream directories and apps see stable inputs.</p>
            {{SignalList(service.MappingRules().Select(rule => $"{rule.SourceField} → {rule.TargetField}"))}}
          </article>
          <article class="panel section">
            <div class="eyebrow">Execution lanes</div>
            <h2>Not every SCIM call is allowed to auto-run.</h2>
            <p>Transfers and rehires stay more constrained than basic hires because group and access deltas are easier to get wrong.</p>
            {{SignalList(service.ScimActions().Select(action => $"{action.Action} · {action.ExecutionMode}"))}}
          </article>
        </section>
        <section class="grid">
          <article class="panel section">
            <table>
              <thead>
                <tr><th>UKG source</th><th>SCIM target</th><th>Transform</th><th>Why it matters</th></tr>
              </thead>
              <tbody>{{rows}}</tbody>
            </table>
          </article>
        </section>
        """;
    }

    public static string Reconciliation(ProvisioningService service)
    {
        var items = new StringBuilder();
        foreach (var issue in service.ReconciliationIssues())
        {
            items.Append($$"""
            <div class="list-row">
              <div>
                <h3>{{Escape(issue.EmployeeId)}} · {{Escape(issue.IssueType)}}</h3>
                <div class="meta">{{Escape(issue.CurrentState)}}</div>
                <div class="meta">{{Escape(issue.DesiredState)}}</div>
                <div class="signal-row"><span class="signal">{{Escape(issue.NextAction)}}</span></div>
              </div>
              <div><span class="status {{StatusClass(issue.Severity)}}">{{Escape(issue.Severity)}}</span></div>
            </div>
            """);
        }

        return $$"""
        <section class="hero">
          <div class="eyebrow">Reconciliation</div>
          <h1>See where directory and app state drift away from the latest UKG event.</h1>
          <p>The reconciliation board keeps transfers, rehires, and lagging terminations visible until target systems actually reflect the desired state.</p>
        </section>
        <section class="grid grid-four">
          {{MetricCard("Open drift alerts", service.ReconciliationIssues().Count.ToString(), "Cases still carrying unresolved target-state mismatch.")}}
          {{MetricCard("Critical lane", service.ReconciliationIssues().Count(issue => issue.Severity == "critical").ToString(), "Immediate group or entitlement correction required.")}}
          {{MetricCard("Review lane", service.ReconciliationIssues().Count(issue => issue.Severity == "review").ToString(), "Human approval needed before restoring access.")}}
          {{MetricCard("Watch lane", service.ReconciliationIssues().Count(issue => issue.Severity == "watch").ToString(), "Target confirmations still settling.")}}
        </section>
        <section class="grid">
          <article class="panel section">
            <div class="eyebrow">Drift board</div>
            <h2>Reconciliation keeps the bridge honest after the SCIM call leaves the service.</h2>
            <p>Provisioning is only truly done when the directory and downstream apps converge on the desired state.</p>
            {{items}}
          </article>
        </section>
        """;
    }

    public static string DryRun(ProvisioningService service)
    {
        var actions = new StringBuilder();
        foreach (var action in service.ScimActions())
        {
            actions.Append($$"""
            <div class="list-row">
              <div>
                <h3>{{Escape(action.EmployeeId)}} · {{Escape(action.Action)}}</h3>
                <div class="meta mono">{{Escape(action.ScimMethod)}} {{Escape(action.TargetPath)}}</div>
                <div class="meta">{{Escape(action.PayloadShape)}}</div>
                <div class="signal-row"><span class="signal">{{Escape(action.TargetSystem)}}</span><span class="signal">{{Escape(action.Rationale)}}</span></div>
              </div>
              <div><span class="status {{StatusClass(action.ExecutionMode)}}">{{Escape(action.ExecutionMode)}}</span></div>
            </div>
            """);
        }

        return $$"""
        <section class="hero">
          <div class="eyebrow">Dry-run</div>
          <h1>Preview SCIM payload lanes before they mutate the identity target.</h1>
          <p>This route separates safe execution from manual review and reconciliation-required cases so workforce automation never turns into blind sync behavior.</p>
        </section>
        <section class="grid grid-two">
          <article class="panel section">
            <div class="eyebrow">Action inventory</div>
            <h2>Each workforce event becomes an explicit provisioning action.</h2>
            <p>Create, patch, deactivate, and rehire flows are modeled independently so their risk posture stays visible.</p>
            {{actions}}
          </article>
          <article class="panel section">
            <div class="eyebrow">Execution policy</div>
            <h2>Rehire and transfer cases need more control than basic hires.</h2>
            <p>Dry-run surfaces are where teams check whether manager links, group changes, and prior-account restores still look safe before execution.</p>
            {{SignalList(service.ScimActions().Select(action => $"{action.EmployeeId} · {action.ExecutionMode}"))}}
          </article>
        </section>
        """;
    }

    public static string Verification(ProvisioningService service)
    {
        var summary = service.Summary();
        var checks = service.VerificationChecks();
        var ready = checks.Count(check => check.Status == "ready");
        var review = checks.Count(check => check.Status == "review");

        return $$"""
        <section class="hero">
          <div class="eyebrow">Verification</div>
          <h1>What the bridge proves about workforce-event safety, dry-run discipline, and SCIM drift right now.</h1>
          <p>The snapshot shows whether the provisioner is treating HR changes as safe identity instructions or letting ambiguous cases slip through the automation boundary.</p>
        </section>
        <section class="grid grid-four">
          {{MetricCard("Mapped fields", service.MappingRules().Count.ToString(), "Transform rules already expressed for source-to-target mapping.")}}
          {{MetricCard("Provisioning actions", service.ScimActions().Count.ToString(), "Modeled create, patch, deactivate, and rehire flows.")}}
          {{MetricCard("Ready checks", ready.ToString(), "Verification lanes already in the green posture.")}}
          {{MetricCard("Review checks", review.ToString(), "Controls that still deserve manual attention.")}}
        </section>
        <section class="grid grid-two">
          <article class="panel section">
            <div class="eyebrow">Snapshot posture</div>
            <h2>The bridge is strongest when HR context and target-state review stay coupled.</h2>
            <p>Identity changes are easier to trust when dry-run and reconciliation remain visible in the same surface.</p>
            <div class="signal-row"><span class="signal">{{ready}} ready</span><span class="signal">{{review}} review</span><span class="signal">{{summary.ReconciliationAlerts}} reconciliation alerts</span></div>
          </article>
          <article class="panel section">
            <div class="eyebrow">Control checks</div>
            <h2>Verification stays focused on deterministic mapping and exception handling.</h2>
            <p>That makes the repo useful to both HR integration teams and identity governance reviewers.</p>
            {{ReviewList(checks)}}
          </article>
        </section>
        """;
    }

    public static string Docs() =>
        """
        <section class="hero">
          <div class="eyebrow">Docs</div>
          <h1>Route and payload map for the UKG-to-SCIM provisioner.</h1>
          <p>The HTML routes explain the workforce bridge visually. The JSON routes expose the same event, mapping, reconciliation, and verification payloads for tests and automation.</p>
        </section>
        <section class="grid grid-two">
          <article class="panel section">
            <div class="eyebrow">HTML surfaces</div>
            <h2>The repo keeps the HR-to-identity bridge legible from several angles.</h2>
            <div class="list-row"><div><h3>Overview</h3><div class="meta mono">GET /</div></div></div>
            <div class="list-row"><div><h3>Mapping board</h3><div class="meta mono">GET /mapping-board</div></div></div>
            <div class="list-row"><div><h3>Reconciliation</h3><div class="meta mono">GET /reconciliation</div></div></div>
            <div class="list-row"><div><h3>Dry-run</h3><div class="meta mono">GET /dry-run</div></div></div>
            <div class="list-row"><div><h3>Verification</h3><div class="meta mono">GET /verification</div></div></div>
          </article>
          <article class="panel section">
            <div class="eyebrow">JSON APIs</div>
            <h2>The same provisioning state is available as machine-readable payloads.</h2>
            <div class="list-row"><div><h3>Summary</h3><div class="meta mono">GET /api/dashboard/summary</div></div></div>
            <div class="list-row"><div><h3>HR + SCIM lanes</h3><div class="meta mono">GET /api/workforce-events · GET /api/scim-actions</div></div></div>
            <div class="list-row"><div><h3>Mapping + drift</h3><div class="meta mono">GET /api/mapping-rules · GET /api/reconciliation-issues</div></div></div>
            <div class="list-row"><div><h3>Verification + snapshot</h3><div class="meta mono">GET /api/verification-checks · GET /api/sample</div></div></div>
          </article>
        </section>
        """;

    private static string Nav(string active) =>
        $$"""
        <a class="nav-link {{Active(active, "overview")}}" href="/">Overview</a>
        <a class="nav-link {{Active(active, "mapping")}}" href="/mapping-board">Mapping Board</a>
        <a class="nav-link {{Active(active, "reconciliation")}}" href="/reconciliation">Reconciliation</a>
        <a class="nav-link {{Active(active, "dry-run")}}" href="/dry-run">Dry Run</a>
        <a class="nav-link {{Active(active, "verification")}}" href="/verification">Verification</a>
        <a class="nav-link {{Active(active, "docs")}}" href="/docs">Docs</a>
        """;

    private static string Active(string active, string key) => active == key ? "active" : string.Empty;

    private static string MetricCard(string label, string value, string detail) =>
        $$"""
        <article class="panel metric">
          <div class="label">{{Escape(label)}}</div>
          <div class="value">{{Escape(value)}}</div>
          <p>{{Escape(detail)}}</p>
        </article>
        """;

    private static string SignalList(IEnumerable<string> values)
    {
        var builder = new StringBuilder("<div class=\"signal-row\">");
        foreach (var value in values)
        {
            builder.Append("<span class=\"signal\">").Append(Escape(value)).Append("</span>");
        }

        builder.Append("</div>");
        return builder.ToString();
    }

    private static string ReviewList(IEnumerable<VerificationCheck> checks)
    {
        var builder = new StringBuilder();
        foreach (var check in checks)
        {
            builder.Append($$"""
            <div class="list-row">
              <div>
                <h3>{{Escape(check.Category)}}</h3>
                <div class="meta">{{Escape(check.Question)}}</div>
                <div class="signal-row"><span class="signal">{{Escape(check.Recommendation)}}</span></div>
              </div>
              <div><span class="status {{StatusClass(check.Status)}}">{{Escape(check.Status)}}</span></div>
            </div>
            """);
        }

        return builder.ToString();
    }

    private static string StatusClass(string value) => value.ToLowerInvariant() switch
    {
        "ready" => "ready",
        "review" => "review",
        "watch" => "watch",
        "critical" => "critical",
        "dry-run ready" => "ready",
        "execute now" => "execute",
        "manual review" => "manual",
        "reconciliation required" => "reconciliation",
        _ => "review"
    };

    private static string Escape(string value) => WebUtility.HtmlEncode(value);
}
