# Why We Built This

HR-to-identity automation often looks deceptively straightforward. A workforce event arrives, a user record changes, a downstream system gets patched, and the job is supposedly done. In real environments, that is where the hard part starts. Transfers carry stale groups. Rehires bring back access decisions that no longer fit the person’s role. Terminations propagate unevenly across targets. Manager references and department changes become drift vectors if the bridge is not explicit about what it thinks should happen next.

That is the problem `ukg-to-scim-provisioner` is built around. We wanted a repo that treated UKG lifecycle data as a control-plane input, not just an integration payload. The goal was not to show one SCIM call in isolation. The goal was to make the full decision surface legible: what came from HR, how it maps into SCIM, whether the action is safe to run, and what should stay in reconciliation or human review.

Existing examples usually miss the mark in one of two ways. Some are too simplistic, which makes them easy to read but not useful for real workforce-change scenarios. Others jump straight into sync logic and hide the review model inside queue code, workflow tools, or downstream target behavior. Neither approach gives an identity or platform team a quick way to inspect whether transfer, rehire, and termination events are being handled with the right level of control.

The design philosophy here is operator-first, review-safe, and reconciliation-aware. That is why this repo keeps the bridge state visible across multiple routes:

- overview for current posture
- mapping board for source-to-target transforms
- dry-run for outbound SCIM intent
- reconciliation for downstream drift
- verification for control quality

That same state is also exposed through JSON APIs so the repo stays useful to tests, automation, or future workflow orchestration. The value is not in pretending the sample data is a live HR or identity system. The value is in showing how a workforce bridge can stay legible under the kinds of edge cases that actually matter.

What comes next would be deeper SCIM payload validation, target-specific contract tests, and workflow hooks for reviewer approval or exception routing. The important first step, though, is already here: a workforce automation repo that reads like serious identity plumbing instead of a blind sync script.
