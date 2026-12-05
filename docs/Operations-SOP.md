# Deployment SOP
1. Record approved commit, SDK, dependency audit, test results and CI URL.
2. Publish Release and record SHA-256 of ZIP. Reject failed CI.
3. Verify target host and database identity; approve backup and reviewed migration script with DBA.
4. Configure runtime secrets, TLS and persistent key custody separately from migration authority.
5. Deploy approved artifact; smoke-test catalog, login, organizer, participant and administrator workflows and persistence.
6. Record outcome, migration history and release decision. On failure stop promotion and consult recovery runbook.

CI URL, artifact digest, operator, host and actual outcomes: pending.
