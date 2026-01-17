# Product Requirements Document

---

# SubsTracker

**Subscription & Free Trial Management Application**

---

## Document Information

| Field | Value |
|-------|-------|
| Version | 1.0 |
| Date | January 17, 2026 |
| Author | [Your Name] |
| Course | GSTR54 - Développement Mobile .NET |
| Professor | Nizar Ben Achhab |
| Institution | École Nationale des Sciences Appliquées de Tanger |
| University | Université Abdelmalek Essaadi |

---

## Table of Contents

1. [Executive Summary](#1-executive-summary)
2. [Target Audience](#2-target-audience)
3. [User Stories](#3-user-stories)
4. [Functional Requirements](#4-functional-requirements)
5. [Non-Functional Requirements](#5-non-functional-requirements)
6. [Technical Architecture](#6-technical-architecture)
7. [User Interface Design](#7-user-interface-design)
8. [Notification Strategy](#8-notification-strategy)
9. [Development Roadmap](#9-development-roadmap)
10. [Acceptance Criteria](#10-acceptance-criteria)
11. [Risks & Mitigations](#11-risks--mitigations)

---

## 1. Executive Summary

### 1.1 Problem Statement

In today's subscription economy, the average person manages 12+ recurring subscriptions. Free trials are designed to convert users into paying customers by counting on them forgetting cancellation dates. Studies show that 73% of users have been charged for a subscription they forgot to cancel.

### 1.2 Solution

**SubsTracker** is a mobile application that tracks all user subscriptions and free trials, sending intelligent notifications before renewal dates to prevent unwanted charges.

### 1.3 Value Proposition

- Never get charged for forgotten free trials
- Track all subscriptions in one place
- Get timely reminders before renewal dates
- Visualize monthly/yearly spending
- Make informed decisions about keeping or cancelling services

---

## 2. Target Audience

### 2.1 Primary Persona

| Attribute | Details |
|-----------|---------|
| Name | Sarah |
| Age | 24 |
| Occupation | University Student |
| Tech Savvy | High |
| Problem | Signs up for multiple streaming services, cloud storage, and software free trials. Often forgets to cancel before being charged. |

> *"I signed up for a 7-day free trial and got charged $15 because I forgot to cancel. This happens to me at least twice a year."*

### 2.2 Secondary Persona

| Attribute | Details |
|-----------|---------|
| Name | Ahmed |
| Age | 35 |
| Occupation | Freelance Developer |
| Tech Savvy | Very High |
| Problem | Has multiple software subscriptions (Adobe, GitHub, cloud services) and loses track of renewal dates. |

> *"I have so many subscriptions that I don't even know how much I'm spending monthly. I need visibility."*

---

## 3. User Stories

### 3.1 MVP User Stories (Phase 1)

| ID | As a... | I want to... | So that... | Priority |
|----|---------|--------------|------------|----------|
| US-001 | User | Add a new subscription with name, price, and billing date | I can track all my subscriptions | Critical |
| US-002 | User | View a list of all my subscriptions | I can see everything in one place | Critical |
| US-003 | User | Edit an existing subscription | I can update details when prices change | Critical |
| US-004 | User | Delete a subscription | I can remove services I've cancelled | Critical |
| US-005 | User | Mark a subscription as "Free Trial" | I can distinguish trials from paid subscriptions | Critical |
| US-006 | User | Receive a notification before my trial ends | I can cancel before being charged | Critical |
| US-007 | User | Receive a notification before subscription renewal | I can decide to keep or cancel | Critical |
| US-008 | User | Choose when to be reminded (1, 3, 7 days before) | I get notified at the right time for me | Important |
| US-009 | User | Have my data persist when I close the app | I don't lose my subscription data | Critical |
| US-010 | User | See how many days until renewal | I know how urgent it is | Important |

### 3.2 Phase 2 User Stories (Enhanced Features)

| ID | As a... | I want to... | So that... | Priority |
|----|---------|--------------|------------|----------|
| US-011 | User | See my total monthly spending | I understand my financial commitment | Important |
| US-012 | User | Categorize subscriptions (Streaming, Fitness, etc.) | I can organize and filter them | Nice-to-have |
| US-013 | User | Switch between dark and light theme | I can use the app comfortably at night | Nice-to-have |
| US-014 | User | Toggle notifications on/off for specific subscriptions | I only get reminded for what matters | Important |
| US-015 | User | Use a calculator to project yearly costs | I can see long-term spending impact | Nice-to-have |

### 3.3 Phase 3 User Stories (Device Features)

| ID | As a... | I want to... | So that... | Priority |
|----|---------|--------------|------------|----------|
| US-016 | User | Take a photo of my subscription card/receipt | I have visual reference | Nice-to-have |
| US-017 | User | Scan a QR code to add subscription | I can add subscriptions faster | Nice-to-have |
| US-018 | User | Tag a subscription with my current location | I remember where I signed up (gym, etc.) | Nice-to-have |
| US-019 | User | Share my subscription list via SMS | I can share with family members | Nice-to-have |
| US-020 | User | Feel haptic feedback when notifications arrive | I notice important alerts | Nice-to-have |

---

## 4. Functional Requirements

### 4.1 MVP Scope (Minimum Viable Product)

#### FR-001: Subscription Management

The system shall allow users to:
- Create a new subscription with:
  - Service name (required, text)
  - Price (required, decimal)
  - Currency (default: MAD)
  - Billing cycle (Weekly/Monthly/Yearly)
  - Start date (date picker)
  - Is free trial (boolean)
  - Trial duration in days (if trial)
- View all subscriptions in a scrollable list
- Edit any subscription details
- Delete a subscription with confirmation

#### FR-002: Notification System

The system shall:
- Calculate next billing/trial end date automatically
- Schedule local notifications at:
  - 3 days before (default)
  - 1 day before (default)
  - On the day (default)
- Display notification with:
  - Service name
  - Amount to be charged
  - Days remaining
- Allow users to customize reminder timing

#### FR-003: Data Persistence

The system shall:
- Store all data locally on device
- Persist data between app sessions
- Load data on app startup
- Save data on every change

### 4.2 Phase 2 Scope

#### FR-004: Dashboard & Analytics

The system shall display:
- Total monthly spending
- Total yearly spending (calculated)
- Number of active subscriptions
- Number of free trials
- Upcoming renewals (next 7 days)

#### FR-005: Theming

The system shall:
- Support light theme (default)
- Support dark theme
- Allow user to toggle between themes

#### FR-006: Categories

The system shall:
- Provide predefined categories (Streaming, Cloud, Fitness, Software, Gaming, Other)
- Assign color to each category
- Allow filtering by category

### 4.3 Phase 3 Scope

#### FR-007: Camera Integration

The system shall access device camera, capture photos of subscription cards/receipts, and link them to subscriptions.

#### FR-008: QR Code Scanner

The system shall scan QR codes and pre-fill subscription form with decoded data.

#### FR-009: Location Tagging

The system shall capture current GPS coordinates and associate them with subscriptions.

#### FR-010: SMS Sharing

The system shall generate subscription summary text and open device SMS app with pre-filled message.

---

## 5. Non-Functional Requirements

### 5.1 Performance

| Requirement | Target |
|-------------|--------|
| App launch time | < 2 seconds |
| List scroll | 60 FPS smooth |
| Notification delivery | Within 1 minute of scheduled time |
| Data save operation | < 500ms |

### 5.2 Usability

| Requirement | Target |
|-------------|--------|
| Add subscription flow | < 30 seconds |
| Learning curve | Zero training needed |
| Accessibility | Support system font scaling |

### 5.3 Reliability

| Requirement | Target |
|-------------|--------|
| Data persistence | 100% - no data loss |
| Crash rate | < 1% of sessions |
| Offline functionality | Full (no internet required) |

### 5.4 Security

| Requirement | Implementation |
|-------------|----------------|
| Data storage | Local only, no cloud |
| Encryption | Device-level encryption |
| Permissions | Minimal (camera, location, notifications) |

---

## 6. Technical Architecture

### 6.1 Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | .NET MAUI 8.0 |
| Language | C# 12 |
| Architecture | MVVM |
| UI | XAML |
| Local Storage | JSON file / Preferences |
| Notifications | Plugin.LocalNotification |
| Platform | Android (primary), iOS, Windows |

### 6.2 Project Structure

```
SubsTracker/
├── Models/
│   ├── Subscription.cs
│   └── Enums.cs
├── ViewModels/
│   ├── BaseViewModel.cs
│   ├── SubscriptionListViewModel.cs
│   ├── AddSubscriptionViewModel.cs
│   └── SettingsViewModel.cs
├── Views/
│   ├── SubscriptionListPage.xaml
│   ├── AddSubscriptionPage.xaml
│   ├── SubscriptionDetailPage.xaml
│   └── SettingsPage.xaml
├── Services/
│   ├── IDataService.cs
│   ├── DataService.cs
│   ├── INotificationService.cs
│   └── NotificationService.cs
├── Resources/
│   ├── Images/
│   ├── Fonts/
│   └── Styles/
├── App.xaml
├── AppShell.xaml
└── MauiProgram.cs
```

### 6.3 Data Model

```csharp
public class Subscription
{
    // Core Properties
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "MAD";
    
    // Billing
    public BillingCycle Cycle { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime NextBillingDate { get; set; }
    
    // Trial
    public bool IsFreeTrial { get; set; }
    public int TrialDurationDays { get; set; }
    public DateTime? TrialEndDate { get; set; }
    
    // Notifications
    public bool NotifyEnabled { get; set; } = true;
    public int ReminderDaysBefore { get; set; } = 3;
    
    // Status
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Phase 2+
    public Category? Category { get; set; }
    public string PhotoPath { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string Notes { get; set; }
}

public enum BillingCycle
{
    Weekly,
    Monthly,
    Yearly
}

public enum Category
{
    Streaming,
    Cloud,
    Fitness,
    Software,
    Gaming,
    News,
    Other
}
```

---

## 7. User Interface Design

### 7.1 Screen Wireframes

#### Screen 1: Subscription List (Home)

```
┌─────────────────────────────────┐
│  SubsTracker           [Settings]│
├─────────────────────────────────┤
│                                 │
│  Your Subscriptions             │
│                                 │
│  ┌─────────────────────────────┐│
│  │ Netflix                     ││
│  │ 120 MAD/month               ││
│  │ Renews in 5 days            ││
│  └─────────────────────────────┘│
│                                 │
│  ┌─────────────────────────────┐│
│  │ Spotify (FREE TRIAL)        ││
│  │ 50 MAD/month after trial    ││
│  │ Trial ends in 2 days        ││
│  └─────────────────────────────┘│
│                                 │
│  ┌─────────────────────────────┐│
│  │ Gym Membership              ││
│  │ 300 MAD/month               ││
│  │ Renews in 15 days           ││
│  └─────────────────────────────┘│
│                                 │
│              [+ Add]            │
└─────────────────────────────────┘
```

#### Screen 2: Add Subscription

```
┌─────────────────────────────────┐
│  <- Add Subscription            │
├─────────────────────────────────┤
│                                 │
│  Service Name *                 │
│  ┌─────────────────────────────┐│
│  │ Netflix                     ││
│  └─────────────────────────────┘│
│                                 │
│  Price *              Currency  │
│  ┌──────────────┐ ┌───────────┐│
│  │ 120.00       │ │ MAD    v ││
│  └──────────────┘ └───────────┘│
│                                 │
│  Billing Cycle *                │
│  ┌─────────────────────────────┐│
│  │ Monthly                  v  ││
│  └─────────────────────────────┘│
│                                 │
│  Start Date *                   │
│  ┌─────────────────────────────┐│
│  │ January 15, 2026            ││
│  └─────────────────────────────┘│
│                                 │
│  [ ] This is a free trial      │
│                                 │
│  Trial Duration (days)          │
│  ┌─────────────────────────────┐│
│  │ 7                           ││
│  └─────────────────────────────┘│
│                                 │
│  Remind me before               │
│  ┌─────────────────────────────┐│
│  │ 3 days before            v  ││
│  └─────────────────────────────┘│
│                                 │
│  ┌─────────────────────────────┐│
│  │           SAVE              ││
│  └─────────────────────────────┘│
└─────────────────────────────────┘
```

#### Screen 3: Subscription Details

```
┌─────────────────────────────────┐
│  <- Netflix              [Edit] │
├─────────────────────────────────┤
│                                 │
│           [Icon]                │
│          Netflix                │
│                                 │
│  ┌─────────────────────────────┐│
│  │  Price                      ││
│  │  120 MAD / month            ││
│  └─────────────────────────────┘│
│                                 │
│  ┌─────────────────────────────┐│
│  │  Next Billing               ││
│  │  January 22, 2026           ││
│  │  (in 5 days)                ││
│  └─────────────────────────────┘│
│                                 │
│  ┌─────────────────────────────┐│
│  │  Reminder          [ON/OFF] ││
│  │  3 days before              ││
│  └─────────────────────────────┘│
│                                 │
│  ┌─────────────────────────────┐│
│  │          DELETE             ││
│  └─────────────────────────────┘│
└─────────────────────────────────┘
```

### 7.2 Design System

#### Color Palette

| Name | Hex Code | Usage |
|------|----------|-------|
| Primary | #6366F1 | Buttons, headers, accents |
| Primary Dark | #4F46E5 | Pressed states |
| Success | #10B981 | Active subscriptions |
| Warning | #F59E0B | Trial ending soon (< 3 days) |
| Danger | #EF4444 | Delete actions, expired |
| Background Light | #F9FAFB | Light theme background |
| Background Dark | #111827 | Dark theme background |
| Surface Light | #FFFFFF | Cards (light theme) |
| Surface Dark | #1F2937 | Cards (dark theme) |
| Text Primary | #111827 | Main text (light theme) |
| Text Secondary | #6B7280 | Secondary text |

#### Typography

| Style | Size | Weight | Usage |
|-------|------|--------|-------|
| H1 | 28sp | Bold | Page titles |
| H2 | 22sp | SemiBold | Section headers |
| H3 | 18sp | SemiBold | Card titles |
| Body | 16sp | Regular | General text |
| Caption | 14sp | Regular | Secondary info |
| Small | 12sp | Regular | Timestamps, hints |

---

## 8. Notification Strategy

### 8.1 Notification Types

| Type | Trigger | Title | Message |
|------|---------|-------|---------|
| Trial Ending | X days before trial end | Trial Ending Soon | Your [Service] free trial ends in [X] days. Cancel now to avoid being charged [Price]. |
| Trial Ended | On trial end date | Trial Ended Today | Your [Service] free trial ends today. You will be charged [Price] if you don't cancel. |
| Renewal Reminder | X days before renewal | Renewal Reminder | [Service] renews in [X] days for [Price]. |
| Renewed | On renewal date | Subscription Renewed | [Service] renewed today for [Price]. |

### 8.2 Notification Schedule

```
Trial Subscription (7 days):

Day 1 ─────────────────────────────────── Day 7
              │              │              │
            Day 4          Day 6          Day 7
         (3 days)       (1 day)        (today)
    
Notification triggers: Day 4, Day 6, Day 7
```

---

## 9. Development Roadmap

### Phase 1: MVP (Week 1-2)

**Goal:** Core functionality working

| Task | TP Practice |
|------|-------------|
| Project setup & structure | - |
| Subscription model | - |
| Add subscription form | TP1-P1 |
| Subscription list (ListView) | TP1-P4 |
| Edit/Delete functionality | TP1-P1 |
| Local storage (JSON) | TP3-P11 |
| Local notifications | TP4-P16 |
| Styled buttons | TP1-P3 |
| Basic MVVM setup | TP2-P6 |

### Phase 2: Enhanced UX (Week 3)

**Goal:** Better user experience

| Task | TP Practice |
|------|-------------|
| Dashboard with totals | TP1-P2 |
| Dark/Light theme | TP2-P5, P7 |
| Category picker | TP2-P8 |
| Calculator page | TP1-P2 |
| Notification toggle | TP2-P6 |
| Vibration feedback | TP4-P14 |

### Phase 3: Device Features (Week 4)

**Goal:** Native integrations

| Task | TP Practice |
|------|-------------|
| Camera for photos | TP3-P9 |
| GPS location | TP3-P10 |
| QR code scanner | TP4-P15 |
| SMS sharing | TP4-P13 |
| Contact access | TP3-P12 |

---

## 10. Acceptance Criteria

### 10.1 MVP Acceptance Criteria

| ID | Criteria |
|----|----------|
| AC-001 | User can add a subscription with all required fields |
| AC-002 | User can view list of all subscriptions |
| AC-003 | User can edit an existing subscription |
| AC-004 | User can delete a subscription |
| AC-005 | Data persists after app restart |
| AC-006 | Notification appears before trial ends |
| AC-007 | Notification appears before renewal |
| AC-008 | Days remaining displays correctly |
| AC-009 | Free trial badge shows for trial subscriptions |
| AC-010 | App does not crash during normal use |

---

## 11. Risks & Mitigations

| Risk | Impact | Probability | Mitigation |
|------|--------|-------------|------------|
| Notifications not working on some devices | High | Medium | Test on multiple devices, use reliable plugin |
| Data loss on app update | High | Low | Implement backup mechanism |
| Complex date calculations | Medium | Medium | Use well-tested date library |
| UI not responsive | Medium | Low | Follow MAUI best practices |

---

## 12. Future Enhancements

Post-MVP features for consideration:

- Cloud sync with account
- Spending analytics and charts
- Multi-currency conversion
- Family/shared subscriptions
- Home screen widget
- Bank integration for auto-detection
- Email reminders
- Export to CSV/PDF

---

## 13. Glossary

| Term | Definition |
|------|------------|
| Subscription | A recurring payment for a service |
| Free Trial | A limited-time free access to a paid service |
| Billing Cycle | The frequency of payments (weekly, monthly, yearly) |
| Renewal | When a subscription payment is processed |
| MVVM | Model-View-ViewModel architectural pattern |
| Local Notification | A notification scheduled and displayed by the app |

---

## Document Approval

| Role | Name | Date | Signature |
|------|------|------|-----------|
| Developer | | | |
| Reviewer | | | |

---

*This document serves as the single source of truth for the SubsTracker application development.*
