# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

University dormitory management system (기숙사 관리 시스템) built with C# Windows Forms (.NET Framework 4.7.2) and Oracle 11g XE. Handles student residency, room assignments, attendance/roll call (점호), and leave management (외박).

## Build & Run

```bash
# Build (from repo root)
msbuild SYU-DBP-DMS-1.1.sln /p:Configuration=Debug

# Output binary
SYU-DBP-DMS-1.1/bin/Debug/SYU-DBP-DMS-1.1.exe
```

**Prerequisites:**
- .NET Framework 4.7.2
- Oracle 11g XE running on localhost:1521 (service name: xe)
- Oracle ODP.NET (Oracle.DataAccess.dll) — referenced from `C:\oraclexe\app\oracle\product\11.2.0\server\odp.net\bin\2.x\`
- Debug platform target is x64

## Architecture

**Shell + UserControl pattern:** A single main form (`Form1`) acts as a container shell with a left sidebar navigation. Feature modules are implemented as `UserControl` classes (prefixed `UC_`) that swap in and out of a content panel via `ShowControl()`.

**Database layer:** `DBClass` is a thin wrapper around Oracle ODP.NET providing two methods:
- `DB_ExecuteReader(sql, params)` → returns `DataTable`
- `DB_ExecuteNonQuery(sql, params)` → returns affected row count

All queries use parameterized `OracleParameter[]` with `BindByName = true`. The single `DBClass` instance is created in `Form1` and injected into each UC via `Init(DBClass dbc)`.

**Connection string** is hardcoded in `DBClass.cs` (line 14).

## Feature Modules

| UC Class | Navigation Label | Domain |
|----------|-----------------|--------|
| `UC_Admin_Settings` | 기숙사 정보 관리 | Academic terms, dormitories, rooms, residency |
| `UC_Student` | 기숙사생 관리 | Student CRUD and search |
| `UC_Assignment_Status` | 배정 현황 조회 | Visual room occupancy via `UC_RoomCard` |
| `UC_Assignment_Manage` | 호실 배정 관리 | Assign students to rooms |
| `UC_Leave_Manage` | 외박 신청 | Leave/exemption requests |
| `UC_RollCall_Process` | 점호 처리 | Daily attendance recording |
| `UC_RollCall_Stats` | 점호 통계 | Attendance statistics and reports |

**Popup forms:** `FormTermPopup`, `FormDormitoryPopup`, `FormRoomPopup`, `FormResidencyPopup` for CRUD operations. `Form2` displays detailed student history.

## Database Tables

Core tables: `Student`, `AcademicTerm`, `Dormitory`, `Room`, `StudentTermResidency`, `RoomAssignment`, `DailyLeaveExemption`, `Attendance`.

Key relationships: Student → StudentTermResidency → RoomAssignment → Room → Dormitory. Attendance and DailyLeaveExemption link to Student by date.

## Status Color Coding

Used in `UC_RoomCard` and roll call screens:
- **Yellow** = 외박 (leave/overnight absence)
- **Red** = 미귀가 (absent/not returned)
- **Green** = 면제 (exempted)
- **Gray** = 재실 (present in room)

## Conventions

- UI control names are type-prefixed: `btn*`, `txt*`, `cmb*`, `grid*`, `lbl*`, `panel*`
- Korean comments throughout; variable/method names in English PascalCase
- Each UC follows the pattern: `Init(DBClass db)` → store reference → load initial data
- Designer files (`*.Designer.cs`) are auto-generated — edit via Visual Studio designer, not by hand
- Namespace: `SYU_DBP_DMS_1_1` (underscores replace hyphens/dots from project name)
