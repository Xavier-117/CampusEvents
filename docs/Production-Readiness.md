# Production readiness
All controls below require observed evidence; no production approval is asserted.

| Control | Owner | Decision / next check | Status |
|---|---|---|---|
| OPS-ACCOUNT | Maintainer | Five POSTs per minute per path/IP; retain existing no-lockout semantics; test 429 and recovery | NOT VERIFIED |
| OPS-HTTP-LOG | Host operator | Method/path/status/duration only; restrict sink and approve retention | NOT VERIFIED |
| OPS-SQL | DBA | Separate runtime DML from migration DDL; test least privilege; never use sa | BLOCKED—HOST NOT SPECIFIED |
| OPS-KEYS | Host operator | Persistent protected Data Protection keys; TLS, HttpOnly, SameSite Lax, eight-hour sliding cookie | NOT VERIFIED |
| OPS-TIME | Policy owner | Approve campus zone and DST handling before cloud deployment; current local wall-clock behavior retained | BLOCKED—POLICY UNDECIDED |
| OPS-RECOVERY | DBA | Approve RPO/RTO and rehearse isolated restore | NOT VERIFIED |
| OPS-PRIVACY | Data owner | Restrict roster, email, user IDs, backups and logs; approve retention | NOT VERIFIED |
| OPS-DEPENDENCIES | Maintainer | Audit direct/transitive packages and review advisories | NOT VERIFIED |

Runtime identity performs application queries/writes only; migration operator applies reviewed schema changes; DBA manages instance and backups; identity authority approves privileged roles; privacy owner governs data disclosure. Production connection configuration belongs in host secret storage or managed identity. Development seed credentials must not be deployed. No trusted proxy configuration until host topology is approved. Security logs contain stable IDs, action, outcome and trace ID, not roster contents. Review static asset headers, query paging, and browser accessibility before acceptance.
