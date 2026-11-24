# Research: RSS Subscription Management

## Decisions

### Target .NET 10 LTS

- **Decision**: Target `net10.0` for the backend and Blazor WebAssembly frontend.
- **Rationale**: The stakeholder documents select ASP.NET Core and Blazor but omit a target framework. .NET 10 LTS is the conservative support-focused target for an application intended to remain extensible. The current development host has only SDK 11.0.100 installed, so install the .NET 10 SDK before running the planned build and test commands, or approve a different target framework.
- **Alternatives considered**: Target .NET 11 to match the currently installed SDK; leave the target unspecified. Matching only the local SDK does not establish a project-wide support policy, and leaving it unspecified would defer a required implementation decision.

### In-memory URL-only subscription collection

- **Decision**: Store each submitted non-whitespace value as a URL-only subscription entry in a process-local collection. Preserve repeated entries and the entered value; do not add feed metadata, URL reachability checks, or persistence.
- **Rationale**: This matches the MVP goals and avoids dependencies or abstractions for deferred features. Blank values are excluded because the feature specification explicitly requires it.
- **Alternatives considered**: Persistent storage, duplicate detection, and feed parsing. Each expands the MVP beyond its stated add-and-list value.

### Local collection API

- **Decision**: Provide `GET /api/subscriptions` and `POST /api/subscriptions`. Return the current URL entries from GET and return the created entry from POST so the UI can append it immediately.
- **Rationale**: These two operations match the documented backend responsibility and are sufficient for the frontend workflow. The contract is described in `contracts/subscriptions.openapi.yaml`.
- **Alternatives considered**: A frontend-only collection or additional update/delete endpoints. The stakeholder stack requires an API-backed list; update and delete are outside scope.

### Focused test strategy

- **Decision**: Use one xUnit test project for API behavior and contract-level cases, then use a local browser smoke test for the frontend-to-backend flow.
- **Rationale**: The stakeholder documents identify xUnit for future tests and specify the backend/frontend startup, configured API base URL, CORS, and browser connectivity as the MVP verification path.
- **Alternatives considered**: Separate test projects for each application layer. The MVP has one small workflow and does not justify extra project structure.

## Resolved Unknowns

- **Framework version**: .NET 10 LTS is selected; the host SDK mismatch is called out as a prerequisite rather than left unresolved.
- **API route and payload**: Defined in the OpenAPI contract.
- **Blank submissions**: Rejected; non-empty values are otherwise accepted without URL validation.
- **Duplicate submissions**: Preserved as separate entries, consistent with the feature assumptions.
- **Persistence**: None; the list is process-local and resets when the backend stops.
