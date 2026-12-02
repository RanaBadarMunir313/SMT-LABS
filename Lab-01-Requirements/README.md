# Lab 01: Project Scope, Functional and Non-Functional Requirements

## Objective
Identify the scope, use cases and requirements of a proposed DigestBot system.

## Project overview
Project: [DigestBot](https://digestbot-phi.vercel.app/). Proposed design: a web application that converts user-provided text into a concise summary. The requirements describe the proposed lab model, not verified features of the live website.

## Project scope
In scope: accepting text, requesting a summary, displaying it, and handling invalid input or a failed request.

Out of scope: user accounts, payment, history, mobile apps, and file uploads in this basic model.

## Functional requirements
| ID | Requirement |
| --- | --- |
| FR-01 | The system shall accept text entered by the user. |
| FR-02 | The system shall reject empty or whitespace-only input. |
| FR-03 | The system shall generate a concise summary of valid text. |
| FR-04 | The system shall display the generated summary. |
| FR-05 | The system shall show an error if summarization fails. |

## Non-functional requirements
| ID | Requirement |
| --- | --- |
| NFR-01 | Usability: provide a simple, clear interface. |
| NFR-02 | Performance: aim to return a short summary within 10 seconds under normal load (proposed target). |
| NFR-03 | Security: use HTTPS for transmitting user text. |
| NFR-04 | Reliability: handle failed requests without crashing. |
| NFR-05 | Compatibility: support current desktop and mobile browsers. |

## Use cases
Primary actor: User. Main use cases: enter text, generate summary, view summary. The system validates input and reports errors when needed.

## Result
A proposed scope, five functional requirements, five non-functional requirements and the main use cases were documented.

## Viva (easy Roman Urdu)
Functional ka matlab system kya kaam karega. Non-functional ka matlab woh kaam kitni achi tarah karega. Scope batata hai project mein kya shamil hai aur kya nahi.
