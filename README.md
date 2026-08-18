# SpendLog (`WADemo2`)

> **Fast, distraction-free, local-first daily expense and budget tracker built with Blazor WebAssembly.**

[![Live Demo](https://img.shields.io/badge/Live%20Demo-GitHub%20Pages-success?style=for-the-badge&logo=github)](https://frankstop.github.io/WADemo2/)

🔗 **Live App URL**: [https://frankstop.github.io/WADemo2/](https://frankstop.github.io/WADemo2/) (or [https://frankiejvaldez.com/WADemo2/](https://frankiejvaldez.com/WADemo2/))

![SpendLog Showcase](https://img.shields.io/badge/Platform-Blazor%20WebAssembly-512bd4?style=flat-square&logo=blazor)
![.NET Version](https://img.shields.io/badge/.NET-10.0%20%2F%209.0-512bd4?style=flat-square&logo=dotnet)
![Storage](https://img.shields.io/badge/Storage-100%25%20Local--First-10b981?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

---

## 🌟 Highlights & Key Features

- **⚡ Lightning-Fast Expense Logging**: Log purchases with custom amount quick-chips (`+$5`, `+$10`, `+$25`, `+$50`, `+$100`), instant category grid pickers, date selector, payment method tags, and receipt notes.
- **🛡️ 100% Local-First & Private**: Zero external servers, zero telemetry, zero banking aggregators. Your entire financial history lives safely in your browser’s local storage.
- **🎯 Dynamic Daily Safe-to-Spend Burn Rate**: Computes real-time safe daily allowances:
  $$\text{Safe Daily Spend} = \frac{\text{Remaining Monthly Budget}}{\text{Days Left in Month}}$$
- **⏱️ Spend Pacing Velocity Indicator**: Proactively flags whether your spend trajectory is `Under Pace` (green), `On Edge` (amber), or `Over Pace` (coral) relative to calendar progress.
- **📊 Zero-Dependency SVG Visual Analytics**:
  - Interactive SVG donut chart breakdown with hover tooltips and dynamic circumference segments.
  - Daily expenditure velocity bar graphs with peak indicators.
- **🔁 Recurring Subscriptions & Fixed Commitments**: Track monthly/annualized subscription liabilities with automatic due-date alerts (e.g. `Due in 4 days`).
- **💾 Comprehensive Backup Vault**: One-click JSON backup export/import and standard RFC 4180 CSV spreadsheet export/import.
- **🌓 Adaptive Theme Engine**: Custom luxury dark/light theme toggle, tabular numeric typography (`Plus Jakarta Sans`), and frosted glass surfaces.

---

## 🏗️ Architecture & Project Structure

```
WADemo2/
├── SpendLog/                        # Blazor WebAssembly Application
│   ├── Components/
│   │   ├── Dashboard/               # MetricsHeader, PacingGauge, CategoryBreakdown, WeeklyTrendChart
│   │   ├── Expenses/                # ExpenseFormModal, ExpenseFilterBar, ExpenseRow
│   │   ├── Categories/              # CategoryManagerModal, CategoryPill
│   │   ├── Subscriptions/           # RecurringList
│   │   └── Settings/                # SettingsModal, BackupRestoreModal
│   ├── Layout/                      # MainLayout, NavHeader, NotificationToast
│   ├── Models/                      # ExpenseItem, ExpenseCategory, MonthlyBudget, AppSettings, etc.
│   ├── Pages/                       # Dashboard (Home.razor), Transactions, Subscriptions, NotFound
│   ├── Services/
│   │   ├── Implementations/         # LocalStorageService, ExpenseService, BudgetService, etc.
│   │   └── Interfaces/              # IStorageService, IExpenseService, IBudgetService, etc.
│   └── wwwroot/                     # Custom CSS design system, audio feedback & JS interop
├── SpendLog.Tests/                  # xUnit Test Suite
│   ├── BudgetCalculationTests.cs    # Unit tests for burn rate, pacing thresholds & cycles
│   └── ExportImportTests.cs         # Unit tests for JSON/CSV backup & CSV parser
└── SpendLog.slnx                    # Solution manifest
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10 or .NET 9 SDK](https://dotnet.microsoft.com/download)

### Run Locally
```bash
# Clone the repository
git clone https://github.com/frankstop/WADemo2.git
cd WADemo2

# Run the Blazor WebAssembly standalone app
dotnet run --project SpendLog/SpendLog.csproj
```

Open your browser and navigate to `http://localhost:5000` (or the URL displayed in the terminal).

### Run Unit Tests
```bash
dotnet test SpendLog.Tests/SpendLog.Tests.csproj
```

---

## 🧪 Mathematical Models & Formulas

1. **Safe Daily Spend**:
   $$\text{Safe Daily Spend} = \max\left(0, \frac{\text{Budget} - \sum \text{Expenses}}{\text{Days Remaining}}\right)$$

2. **Pacing Benchmark**:
   $$\text{Benchmark} = \left(\frac{\text{Days Elapsed}}{\text{Days in Month}}\right) \times \text{Monthly Budget}$$

3. **Status Trigger**:
   - $\text{Spend} \le \text{Benchmark} \implies \text{Under Pace}$
   - $\text{Benchmark} < \text{Spend} \le \text{Benchmark} + (0.10 \times \text{Budget}) \implies \text{On Edge}$
   - $\text{Spend} > \text{Benchmark} + (0.10 \times \text{Budget}) \implies \text{Over Pace}$

---

## 📄 License
MIT License. Built for everyday personal use.
