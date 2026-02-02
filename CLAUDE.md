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
- Connection string hardcoded in `DBClass.cs` line 14 (User Id/Password/Data Source)

## Architecture

### Shell + UserControl Pattern

`Form1` is the single main shell with a left sidebar navigation and a right `panelContent` area. Feature modules are `UserControl` classes (prefixed `UC_`) that swap visibility via `ShowControl()` — all UCs are pre-loaded in the designer, only toggled visible/hidden at runtime (no dynamic instantiation).

On startup, `Form1_Load` creates one `DBClass` instance, calls `Init(dbc)` on every UC, then shows `UC_Student` as the default screen. Navigation buttons call `ShowControl()` and often `RefreshData()` on the target UC to reload data.

### Database Layer (`DBClass`)

Thin wrapper around Oracle ODP.NET with two core methods:
- `DB_ExecuteReader(sql, params)` → `DataTable`
- `DB_ExecuteNonQuery(sql, params)` → `int` (affected rows)

Both set `BindByName = true`, so the same named parameter (e.g., `:targetDate`) can appear multiple times in a query without needing duplicate parameter objects.

**Important:** Popup forms (`FormDormitoryPopup`, `FormRoomPopup`, `Form2`) create their **own** `DBClass` instance and call `DB_Open()` internally — they do NOT receive the shared instance from Form1. Only UC classes use the injected shared instance.

### ID Generation

All tables use manual ID generation — no Oracle sequences:
```csharp
string idSql = "SELECT NVL(MAX(TableId), 0) + 1 FROM TableName";
```
This pattern is used consistently across all INSERT operations.

### Active Assignment Check

The canonical way to check if a room assignment is currently active:
```sql
WHERE ReleasedOn IS NULL
```
Unassigning a student sets `ReleasedOn = SYSDATE` (soft release, not DELETE).

## Feature Modules

| UC Class | Navigation Label | Domain |
|----------|-----------------|--------|
| `UC_Admin_Settings` | 기숙사 정보 관리 | Academic terms, dormitories, rooms (TabControl with 3 tabs) |
| `UC_Student` | 기숙사생 관리 | Student CRUD, search, and residency history (split panel) |
| `UC_Assignment_Status` | 배정 현황 조회 | Visual room occupancy via `UC_RoomCard` with status colors |
| `UC_Assignment_Manage` | 호실 배정 관리 | Assign/unassign students via `UC_RoomCard` bed clicks |
| `UC_Leave_Manage` | 외박 신청 | Leave/exemption requests per student per date |
| `UC_RollCall_Process` | 점호 처리 | Daily attendance recording with upsert logic |
| `UC_RollCall_Stats` | 점호 통계 | Attendance search with dynamic query building (StringBuilder) |

`UC_RoomCard` is a reusable room visualization component shared by both `UC_Assignment_Status` and `UC_Assignment_Manage`. The `isManageMode` parameter controls behavior: `false` = status colors (yellow/red/green/gray), `true` = all gray with click-to-assign/unassign. Bed clicks fire the `OnBedClicked` delegate.

**Popup forms:** `FormTermPopup`, `FormDormitoryPopup`, `FormRoomPopup`, `FormResidencyPopup` handle CRUD via `ShowDialog()` → `DialogResult.OK` pattern. `Form2` is a read-only detail view showing a student's attendance history and statistics.

## Database Tables

Core tables: `Student`, `AcademicTerm`, `Dormitory`, `Room`, `StudentTermResidency`, `RoomAssignment`, `DailyLeaveExemption`, `Attendance`.

Key relationships: Student → StudentTermResidency → RoomAssignment → Room → Dormitory. Attendance and DailyLeaveExemption link to Student by date (`TargetDate`).

Student deletion is a manual cascade (no DB-level CASCADE or transactions): RoomAssignment → StudentTermResidency → DailyLeaveExemption → Attendance → Student, executed as sequential `DB_ExecuteNonQuery` calls.

## Status Color Coding

Used in `UC_RoomCard` and roll call screens:
- **Yellow** = 외박 (leave/overnight absence)
- **Red** = 미귀가 (absent/not returned)
- **Green** = 면제 (exempted)
- **Gray** = 재실 (present in room)

## Conventions

- UI control names are type-prefixed: `btn*`, `txt*`, `cmb*`, `grid*`, `lbl*`, `panel*`
- Korean comments throughout; variable/method names in English PascalCase
- Each UC follows: `Init(DBClass db)` → store reference → load combos/grids
- UCs that need fresh data on navigation expose `RefreshData()`, called by Form1's nav button handlers
- Designer files (`*.Designer.cs`) are auto-generated — never edit by hand
- **Namespace gotcha:** Most files use `SYU_DBP_DMS_1_1`, but `Form2` uses `SYU_DBP_DMS_1._1` (extra dot). Cross-references require a `using` directive for the other namespace
- Context menus (`ContextMenuStrip`) drive CRUD actions on grids — event handlers named `tsmi*_Click`
- `Form2` uses raw `OracleCommand`/`OracleDataReader` directly on `dbc.conn` instead of the `DBClass` wrapper methods
