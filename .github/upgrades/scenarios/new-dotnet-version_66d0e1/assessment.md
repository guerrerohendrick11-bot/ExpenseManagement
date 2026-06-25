# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [ExpenseManagement.API\ExpenseManagement.API.csproj](#expensemanagementapiexpensemanagementapicsproj)
  - [ExpenseManagement.Application\ExpenseManagement.Application.csproj](#expensemanagementapplicationexpensemanagementapplicationcsproj)
  - [ExpenseManagement.Domain\ExpenseManagement.Domain.csproj](#expensemanagementdomainexpensemanagementdomaincsproj)
  - [ExpenseManagement.Infrastructure\ExpenseManagement.Infrastructure.csproj](#expensemanagementinfrastructureexpensemanagementinfrastructurecsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 4 | 3 require upgrade |
| Total NuGet Packages | 1 | All compatible |
| Total Code Files | 16 |  |
| Total Code Files with Incidents | 3 |  |
| Total Lines of Code | 309 |  |
| Total Number of Issues | 6 |  |
| Estimated LOC to modify | 0+ | at least 0.0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| [ExpenseManagement.API\ExpenseManagement.API.csproj](#expensemanagementapiexpensemanagementapicsproj) | net10.0 | ✅ None | 0 | 0 |  | AspNetCore, Sdk Style = True |
| [ExpenseManagement.Application\ExpenseManagement.Application.csproj](#expensemanagementapplicationexpensemanagementapplicationcsproj) | net472 | 🟢 Low | 0 | 0 |  | ClassicClassLibrary, Sdk Style = False |
| [ExpenseManagement.Domain\ExpenseManagement.Domain.csproj](#expensemanagementdomainexpensemanagementdomaincsproj) | net472 | 🟢 Low | 0 | 0 |  | ClassicClassLibrary, Sdk Style = False |
| [ExpenseManagement.Infrastructure\ExpenseManagement.Infrastructure.csproj](#expensemanagementinfrastructureexpensemanagementinfrastructurecsproj) | net472 | 🟢 Low | 0 | 0 |  | ClassicClassLibrary, Sdk Style = False |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 1 | 100.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***1*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 70 |  |
| ***Total APIs Analyzed*** | ***70*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Microsoft.AspNetCore.OpenApi | 10.0.5 |  | [ExpenseManagement.API.csproj](#expensemanagementapiexpensemanagementapicsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;ExpenseManagement.API.csproj</b><br/><small>net10.0</small>"]
    P2["<b>⚙️&nbsp;ExpenseManagement.Application.csproj</b><br/><small>net472</small>"]
    P3["<b>⚙️&nbsp;ExpenseManagement.Domain.csproj</b><br/><small>net472</small>"]
    P4["<b>⚙️&nbsp;ExpenseManagement.Infrastructure.csproj</b><br/><small>net472</small>"]
    P1 --> P4
    P1 --> P2
    P2 --> P3
    P4 --> P2
    P4 --> P3
    click P1 "#expensemanagementapiexpensemanagementapicsproj"
    click P2 "#expensemanagementapplicationexpensemanagementapplicationcsproj"
    click P3 "#expensemanagementdomainexpensemanagementdomaincsproj"
    click P4 "#expensemanagementinfrastructureexpensemanagementinfrastructurecsproj"

```

## Project Details

<a id="expensemanagementapiexpensemanagementapicsproj"></a>
### ExpenseManagement.API\ExpenseManagement.API.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 5
- **Lines of Code**: 62
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["ExpenseManagement.API.csproj"]
        MAIN["<b>📦&nbsp;ExpenseManagement.API.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#expensemanagementapiexpensemanagementapicsproj"
    end
    subgraph downstream["Dependencies (2"]
        P4["<b>⚙️&nbsp;ExpenseManagement.Infrastructure.csproj</b><br/><small>net472</small>"]
        P2["<b>⚙️&nbsp;ExpenseManagement.Application.csproj</b><br/><small>net472</small>"]
        click P4 "#expensemanagementinfrastructureexpensemanagementinfrastructurecsproj"
        click P2 "#expensemanagementapplicationexpensemanagementapplicationcsproj"
    end
    MAIN --> P4
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="expensemanagementapplicationexpensemanagementapplicationcsproj"></a>
### ExpenseManagement.Application\ExpenseManagement.Application.csproj

#### Project Info

- **Current Target Framework:** net472
- **Proposed Target Framework:** net10.0
- **SDK-style**: False
- **Project Kind:** ClassicClassLibrary
- **Dependencies**: 1
- **Dependants**: 2
- **Number of Files**: 2
- **Number of Files with Incidents**: 1
- **Lines of Code**: 45
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;ExpenseManagement.API.csproj</b><br/><small>net10.0</small>"]
        P4["<b>⚙️&nbsp;ExpenseManagement.Infrastructure.csproj</b><br/><small>net472</small>"]
        click P1 "#expensemanagementapiexpensemanagementapicsproj"
        click P4 "#expensemanagementinfrastructureexpensemanagementinfrastructurecsproj"
    end
    subgraph current["ExpenseManagement.Application.csproj"]
        MAIN["<b>⚙️&nbsp;ExpenseManagement.Application.csproj</b><br/><small>net472</small>"]
        click MAIN "#expensemanagementapplicationexpensemanagementapplicationcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P3["<b>⚙️&nbsp;ExpenseManagement.Domain.csproj</b><br/><small>net472</small>"]
        click P3 "#expensemanagementdomainexpensemanagementdomaincsproj"
    end
    P1 --> MAIN
    P4 --> MAIN
    MAIN --> P3

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="expensemanagementdomainexpensemanagementdomaincsproj"></a>
### ExpenseManagement.Domain\ExpenseManagement.Domain.csproj

#### Project Info

- **Current Target Framework:** net472
- **Proposed Target Framework:** net10.0
- **SDK-style**: False
- **Project Kind:** ClassicClassLibrary
- **Dependencies**: 0
- **Dependants**: 2
- **Number of Files**: 8
- **Number of Files with Incidents**: 1
- **Lines of Code**: 145
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P2["<b>⚙️&nbsp;ExpenseManagement.Application.csproj</b><br/><small>net472</small>"]
        P4["<b>⚙️&nbsp;ExpenseManagement.Infrastructure.csproj</b><br/><small>net472</small>"]
        click P2 "#expensemanagementapplicationexpensemanagementapplicationcsproj"
        click P4 "#expensemanagementinfrastructureexpensemanagementinfrastructurecsproj"
    end
    subgraph current["ExpenseManagement.Domain.csproj"]
        MAIN["<b>⚙️&nbsp;ExpenseManagement.Domain.csproj</b><br/><small>net472</small>"]
        click MAIN "#expensemanagementdomainexpensemanagementdomaincsproj"
    end
    P2 --> MAIN
    P4 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 70 |  |
| ***Total APIs Analyzed*** | ***70*** |  |

<a id="expensemanagementinfrastructureexpensemanagementinfrastructurecsproj"></a>
### ExpenseManagement.Infrastructure\ExpenseManagement.Infrastructure.csproj

#### Project Info

- **Current Target Framework:** net472
- **Proposed Target Framework:** net10.0
- **SDK-style**: False
- **Project Kind:** ClassicClassLibrary
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 3
- **Number of Files with Incidents**: 1
- **Lines of Code**: 57
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>📦&nbsp;ExpenseManagement.API.csproj</b><br/><small>net10.0</small>"]
        click P1 "#expensemanagementapiexpensemanagementapicsproj"
    end
    subgraph current["ExpenseManagement.Infrastructure.csproj"]
        MAIN["<b>⚙️&nbsp;ExpenseManagement.Infrastructure.csproj</b><br/><small>net472</small>"]
        click MAIN "#expensemanagementinfrastructureexpensemanagementinfrastructurecsproj"
    end
    subgraph downstream["Dependencies (2"]
        P2["<b>⚙️&nbsp;ExpenseManagement.Application.csproj</b><br/><small>net472</small>"]
        P3["<b>⚙️&nbsp;ExpenseManagement.Domain.csproj</b><br/><small>net472</small>"]
        click P2 "#expensemanagementapplicationexpensemanagementapplicationcsproj"
        click P3 "#expensemanagementdomainexpensemanagementdomaincsproj"
    end
    P1 --> MAIN
    MAIN --> P2
    MAIN --> P3

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

