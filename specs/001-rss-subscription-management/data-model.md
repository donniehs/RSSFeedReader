# Data Model: RSS Subscription Management

## Subscription

Represents one non-empty value submitted by the local user.

| Field | Type | Required | Rules |
|---|---|---:|---|
| `url` | string | Yes | Must contain at least one non-whitespace character. The MVP does not validate URL syntax, reachability, or feed format. Preserve the submitted value for display. |

### Relationships

- The session-scoped Subscription List contains zero or more Subscription entries.
- Repeated URL values are separate entries; duplicate detection is not part of the MVP.
- No title, feed items, or other metadata exists in this phase.

### Lifecycle

- **Create**: A non-empty submitted value is appended to the list.
- **Read**: The current list is returned to the frontend.
- **Update/Delete**: Not supported in the MVP.
- **Expiration**: Entries are lost when the backend process stops.

## Subscription List

The collection of Subscription entries available to the single local user during one backend process lifetime. An empty collection is returned as an empty list and represented by an empty state in the UI.
