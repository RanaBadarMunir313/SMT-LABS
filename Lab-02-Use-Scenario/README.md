# Lab 02: Use Scenario

## Objective
Describe the steps and alternative flows for generating a summary in DigestBot.

## Use case: Generate summary (UC-01)
| Field | Description |
| --- | --- |
| Actor | User |
| Goal | Obtain a concise summary of a piece of text. |
| Precondition | The proposed web page is open and the service is available. |
| Trigger | User selects Generate Summary. |
| Postcondition | A summary appears, or an error is displayed. |

## Main success scenario
1. User opens the DigestBot web page.
2. User enters or pastes the text.
3. User selects Generate Summary.
4. The system checks that the text is not empty.
5. The summarization service processes the valid text.
6. The system displays the summary to the user.

## Alternative and exception flows
- A1 (step 4): If text is empty, display "Please enter text" and allow the user to try again. Do not call the summarization service.
- E1 (step 5): If the service fails, show an error and allow the user to retry.

## Example
Input: "Git is a version control system. It tracks changes in files and supports collaboration."

Illustrative summary: "Git tracks file changes and supports collaboration."

## Result
The main scenario, input validation and service-failure paths were described.

## Viva (easy Roman Urdu)
Use scenario mein user aur system ke kaam step by step likhte hain. Main flow normal steps hain; alternative flow alag situation, jaise khali text.
