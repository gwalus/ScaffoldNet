# ScaffoldNet 🏗️

ScaffoldNet is a CLI tool designed to rapidly generate production-ready .NET Clean Architecture solutions. 
It supports the latest **.NET 10** ecosystem.

## Features

- 🚀 **Interactive UI:** Powered by `Spectre.Console` for a seamless developer experience.
- 📱 **MAUI Focused:** Specifically tuned for modern .NET MAUI development.
- ⚙️ **Configurable Architecture:**
  - **Pragmatic:** Ideal for small-to-medium apps (Core + Infra + UI).
  - **Enterprise:** Full Domain-Driven Design (Domain + App + Infra + UI).
- 🧪 **Tests included:** Automatically scaffolds xUnit test projects linked to your logic.

## Usage

### Option 1: Download Binary
1. Go to the [GitHub Actions](../../actions) tab.
2. Click on the latest run.
3. Download the `ScaffoldNet-Windows` artifact.
4. Run `ScaffoldNet.exe`.

### Option 2: Build from Source
Requirements: .NET 10 SDK (Preview)

```bash
# Clone repository
git clone https://github.com/gwalus/ScaffoldNet.git

# Run directly
dotnet run --project ScaffoldNet