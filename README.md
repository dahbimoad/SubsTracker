# SubsTracker

A .NET MAUI subscription and free trial management application built with .NET 8.

## Overview

SubsTracker helps you track all your subscriptions and free trials, sending intelligent notifications before renewal dates to prevent unwanted charges.

## Features (MVP)

- ✅ Add, edit, and delete subscriptions
- ✅ Track free trials with expiration dates
- ✅ Local notifications before renewal/trial end
- ✅ Customizable reminder timing (1, 3, or 7 days before)
- ✅ Persistent local storage (JSON)
- ✅ Days until renewal display
- ✅ Free trial badge indicator
- ✅ Swipe to delete

## Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | .NET MAUI 8.0 |
| Language | C# 12 |
| Architecture | MVVM (CommunityToolkit.Mvvm) |
| UI | XAML |
| Local Storage | JSON file |
| Notifications | Plugin.LocalNotification |
| Platforms | Android, Windows |

## Project Structure

```
SubsTracker/
├── Models/
│   ├── Subscription.cs          # Main data model
│   └── Enums.cs                 # BillingCycle, ReminderOption
├── ViewModels/
│   ├── BaseViewModel.cs         # Base class with IsBusy pattern
│   ├── SubscriptionListViewModel.cs
│   ├── AddEditSubscriptionViewModel.cs
│   └── SubscriptionDetailViewModel.cs
├── Views/
│   ├── SubscriptionListPage.xaml
│   ├── AddEditSubscriptionPage.xaml
│   └── SubscriptionDetailPage.xaml
├── Services/
│   ├── IDataService.cs          # Data persistence interface
│   ├── DataService.cs           # JSON file implementation
│   ├── INotificationService.cs  # Notification interface
│   └── NotificationService.cs   # Local notification implementation
├── Converters/
│   └── Converters.cs            # XAML value converters
├── Behaviors/
│   └── EventToCommandBehavior.cs
├── Resources/
│   ├── Styles/
│   │   ├── Colors.xaml          # Color palette
│   │   └── Styles.xaml          # UI styles
│   ├── AppIcon/
│   └── Splash/
├── App.xaml
├── AppShell.xaml
└── MauiProgram.cs               # DI configuration
```

## Architecture & Design Principles

### SOLID Principles

- **Single Responsibility**: Each class has one responsibility (e.g., `DataService` for persistence, `NotificationService` for notifications)
- **Open/Closed**: `BaseViewModel` is open for extension, closed for modification
- **Liskov Substitution**: Interfaces (`IDataService`, `INotificationService`) allow for different implementations
- **Interface Segregation**: Separate interfaces for data and notification operations
- **Dependency Inversion**: ViewModels depend on abstractions (interfaces), not concrete implementations

### DRY (Don't Repeat Yourself)

- `BaseViewModel` provides reusable `IsBusy` pattern and `ExecuteBusyActionAsync` method
- Common styles defined in `Styles.xaml`
- Converters handle repeated transformation logic

### MVVM Pattern

- **Models**: Plain C# classes with no UI dependencies
- **Views**: XAML pages with minimal code-behind
- **ViewModels**: Handle all business logic and data binding

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code with C# Dev Kit
- .NET MAUI workload (`dotnet workload install maui`)
- For Android: Android SDK (optional, for Android deployment)

### Build & Run

```bash
# Restore packages
dotnet restore

# Build for Windows
dotnet build -f net8.0-windows10.0.19041.0

# Build for Android (requires Android SDK)
dotnet build -f net8.0-android

# Run on Windows
dotnet run -f net8.0-windows10.0.19041.0
```

## Notification Behavior

The app schedules local notifications at these intervals:
- X days before (user-configurable: 1, 3, or 7 days)
- 1 day before
- On the day of renewal/trial end

Notifications are scheduled at 9:00 AM local time.

## Data Storage

Subscriptions are stored locally in a JSON file at:
- **Windows**: `%LOCALAPPDATA%\SubsTracker\subscriptions.json`
- **Android**: App-specific internal storage

## Color Palette

| Name | Hex | Usage |
|------|-----|-------|
| Primary | #6366F1 | Buttons, headers, accents |
| Success | #10B981 | Active subscriptions |
| Warning | #F59E0B | Trial ending soon |
| Danger | #EF4444 | Delete actions |

## Future Enhancements (Phase 2+)

- Dashboard with spending analytics
- Dark/Light theme toggle
- Categories and filtering
- Camera for receipt photos
- QR code scanning
- Location tagging
- Cloud sync

## License

This project is for educational purposes.
