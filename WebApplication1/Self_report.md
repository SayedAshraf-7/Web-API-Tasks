# API Design & REST Architecture Q&A

## 1. What, When, and Why API Versioning?

* **What it is:** The practice of managing changes to an API by assigning unique identifiers (such as `v1`, `v2`) to different iterations of the API (via the URL path, query string, or HTTP headers).
* **When to use it:** Whenever you need to introduce **breaking changes**—such as removing or renaming fields, altering data types, changing authentication flows, or restructuring response payloads—that would break existing client applications. *(Additive, non-breaking changes like adding a new optional field generally do not require a new version.)*
* **Why it matters:** It allows you to evolve, refactor, and add new features to your backend safely while maintaining **backward compatibility**, giving existing consumers (mobile apps, third-party integrations, frontend clients) time to migrate without sudden downtime.

---

## 2. What are REST Principles?

REST (**Re**presentational **S**tate **T**ransfer) is defined by six core architectural constraints:

1. **Client–Server Separation:** The client (UI/frontend) and server (data storage/business logic) are completely decoupled, allowing each to evolve independently as long as the interface contract remains consistent.
2. **Statelessness:** Every request from a client must contain all the information needed to understand and process it (e.g., authentication tokens, parameters). The server does not store any client session state between requests.
3. **Cacheability:** Responses must explicitly define themselves as cacheable or non-cacheable so clients or intermediaries can reuse data, reducing server load and improving latency.
4. **Uniform Interface:** A standardized way of interacting with resources using standard HTTP methods (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`), resource-based URIs, self-descriptive messages, and HATEOAS (hypermedia links guiding state transitions).
5. **Layered System:** A client cannot tell whether it is connected directly to the end server or to an intermediary (such as a load balancer, API gateway, proxy, or CDN), improving scalability and security.
6. **Code on Demand *(Optional)*:** Servers can temporarily extend client functionality by transferring executable code (such as JavaScript) to the client.

---

## 3. What are REST Naming Conventions?

Clean, predictable URI design follows standard industry conventions:

* **Use Nouns, Not Verbs:** URIs represent resources, while HTTP methods define the action.
  * **Good:** `GET /orders`, `DELETE /orders/42`
  * **Bad:** `GET /getOrders`, `POST /deleteOrder/42`
* **Use Plural Nouns for Collections:** Keep collection names consistently plural.
  * **Example:** `/users`, `/products`, `/invoices` (and `/users/{id}` for a specific item).
* **Use Lowercase and Hyphens (`kebab-case`):** Avoid uppercase letters, underscores, or spaces in URI paths.
  * **Good:** `/order-items`
  * **Bad:** `/Order_Items` or `/orderItems`
* **Express Hierarchy Through Path Nesting:** Show parent-child relationships logically (keep nesting to 2–3 levels max).
  * **Example:** `/customers/{customerId}/orders/{orderId}`
* **Use Query Parameters for Filtering, Sorting, and Pagination:** Keep the base resource path clean.
  * **Example:** `GET /products?category=electronics&sort=-price&page=2`
* **Omit Trailing Slashes and File Extensions:** Do not end paths with `/` or include `.json`/`.xml` (use the `Accept` header instead).

---

## 4. What, When, and Why Rate Limiting?

* **What it is:** A technique that restricts the number of requests a client (identified by IP address, API key, or user ID) can make to an API within a specific time window (e.g., 100 requests per minute), returning HTTP `429 Too Many Requests` when exceeded.
* **When to use it:** On any public-facing API, authentication/login endpoints, resource-intensive endpoints (search, report generation, payment gateways), and tiered SaaS APIs with usage quotas.
* **Why it matters:**
  * **Prevents Abuse & Attacks:** Mitigates Denial-of-Service (DoS) attacks, brute-force password guessing, and aggressive data scraping.
  * **Ensures Fair Usage & Stability:** Stops a single noisy client from exhausting server CPU, memory, or database connections and degrading performance for everyone else.
  * **Controls Infrastructure Costs:** Prevents unexpected spikes in compute, bandwidth, or third-party service charges.