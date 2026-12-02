# Lab 03: Sequence Diagram

## Objective
Model the messages exchanged when a user requests a DigestBot summary.

## Participants
User: enters text and requests a summary. Web UI: collects input and shows the result. Backend: validates text and manages the request. Summary service: generates the summary. These are proposed logical components.

## Sequence diagram
```mermaid
sequenceDiagram
    actor U as User
    participant W as Web UI
    participant B as Backend
    participant S as Summary Service
    U->>W: Enter text and request summary
    W->>B: Send text
    B->>B: Validate input
    alt Invalid text
        B-->>W: Validation error
        W-->>U: Show error
    else Valid text
        B->>S: Request summary
        alt Service succeeds
            S-->>B: Summary
            B-->>W: Summary
            W-->>U: Display summary
        else Service fails
            S-->>B: Error
            B-->>W: Error
            W-->>U: Show retry message
        end
    end
```

Editable Mermaid source: [sequence.mmd](sequence.mmd).

## Explanation
1. The user enters text and clicks Generate Summary.
2. The web interface sends the text to the backend.
3. The backend checks the input.
4. Invalid input returns an error without calling the service.
5. For valid input, the backend calls the summary service and receives a summary (or an error).
6. The web interface displays the appropriate result.

## Result
A sequence diagram represents message order and both success and failure paths.

## Viva (easy Roman Urdu)
Sequence diagram mein time upar se neeche chalta hai. Arrow batata hai kis component ne doosre component ko kya message bheja. Alt different conditions dikhata hai.
