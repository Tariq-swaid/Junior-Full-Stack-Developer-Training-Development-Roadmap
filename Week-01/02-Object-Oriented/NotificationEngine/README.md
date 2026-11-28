# Notification Engine (OOP Mini-Project)

A console-based notification engine built with C# to practice Object-Oriented Programming (OOP) principles, clean separation of concerns, input validation, and session audit history.

## Overview

The application simulates sending notifications across multiple channels (**Email**, **SMS**, and **Push**), enforcing shared and channel-specific validation rules while recording every attempt (`SENT` or `FAILED`) in a session history log.

## OOP Design & Structure

- **`Notifier` (`abstract` class):** Implements the **Template Method** pattern via `Notify(recipient, message)`, enforcing common message validation first, delegating recipient validation to `IsValidRecipient(...)`, and invoking channel-specific delivery via `SendChannel(...)`.
- **`EmailNotifier`:** Validates email syntax (`@` and a dot `.` after `@`) and formats outgoing email delivery.
- **`SmsNotifier`:** Validates Jordanian mobile numbers (`077`/`078`/`079` local 10-digit format or `+962`/`00962` international format) and normalizes numbers to `+9627XXXXXXXX`.
- **`PushNotifier`:** Validates non-empty device tokens/identifiers without spaces and minimum length.
- **`NotificationResult` & `NotificationRecord` (`record`s):** Immutable models representing operation outcomes and stored history entries.
- **`NotificationService`:** Coordinates dispatching, records every attempt in an encapsulated list exposed via `IReadOnlyList<NotificationRecord>`, and preserves full session history.
- **`Program`:** Handles the interactive console menu, user prompts, colored status feedback (`Green` for `SENT`, `Red` for `FAILED`), and history display.

## Business Rules

1. **Message Validation:** Messages cannot be null, empty, or whitespace-only.
2. **Channel Validation:**
   - **Email:** Must contain `@` and a `.` after `@` with valid surrounding characters.
   - **SMS:** Must match valid Jordanian mobile formats (`07XXXXXXXX` or `+9627XXXXXXXX` / `009627XXXXXXXX`).
   - **Push:** Must be a non-empty device identifier/token with no spaces and at least 4 characters.
3. **Audit Logging:** Both successful and failed attempts are logged with status, channel, recipient, details, and UTC timestamp.

## How to Run

From the `Week-01` directory:

```bash
dotnet build
dotnet run --project 02-Object-Oriented/NotificationEngine/NotificationEngine.csproj