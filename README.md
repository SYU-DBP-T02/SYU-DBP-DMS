# SYU_DBP_DMS: 기숙사 통합 관리 시스템

> **C# WinForms + Oracle DB 기반의 기숙사 사생 및 외박/점호 통합 관리 시스템**

기존 수기 및 엑셀 기반 관리 방식의 비효율을 해소하고, 기숙사 운영 전반을 하나의 시스템으로 통합 관리하기 위해 개발된 데이터베이스 프로그래밍 프로젝트입니다.

---

## 프로젝트 개요

| 항목 | 내용 |
|------|------|
| 프로젝트명 | 삼육대학교 데이터베이스 프로그래밍 기숙사 관리 시스템 |
| 개발 기간 | 2025.11 ~ 2026.01 |
| 팀 구성 | 3인 (PM/UI, DB, 기획/QA) |

### 주요 목표

- 호실 카드 UI를 통한 직관적인 배정 현황 파악
- 외박 신청 및 점호 데이터의 실시간 연동
- 학기별 사생 이력의 체계적 관리

---

## 기술 스택

| 구분 | 기술 |
|------|------|
| Language | C# (.NET Framework 4.7.2) |
| UI | Windows Forms (WinForms) |
| Database | Oracle 11g Express Edition (XE) |
| DB 연동 | ODP.NET (Oracle Data Provider for .NET) |
| IDE | Visual Studio 2017+, Oracle SQL Developer |

---

## 시스템 구조

```
Form1 (메인 셸)
├── 왼쪽 패널: 내비게이션 메뉴
└── 오른쪽 패널: UserControl 전환 영역
    │
    ├─ [관리 업무]
    │   ├── UC_Admin_Settings   — 학기/기숙사동/호실/입사정보 관리
    │   ├── UC_Student          — 사생 등록 및 검색
    │   ├── UC_Assignment_Status— 호실 카드 기반 배정 현황 조회
    │   └── UC_Assignment_Manage— 사생 호실 배정 처리
    │
    └─ [사감 업무]
        ├── UC_Leave_Manage     — 외박/점호면제 신청 등록
        ├── UC_RollCall_Process — 일일 점호 결과 입력
        └── UC_RollCall_Stats   — 점호 결과 통계 조회

DBClass ─── Oracle 11g XE (ODP.NET, 파라미터 바인딩)
```

- `Form1`이 단일 `DBClass` 인스턴스를 생성하고, 각 UserControl에 `Init(dbc)` 메서드로 주입
- 모든 SQL은 `OracleParameter[]` 파라미터 바인딩 사용
- UserControl 간 독립적 개발이 가능한 구조로 Git 충돌 최소화

---

## 핵심 기능

### 기숙사 정보 관리 (UC_Admin_Settings)

TabControl 기반으로 학기, 기숙사동, 호실, 입사 정보를 통합 관리합니다. 팝업 폼(`FormTermPopup`, `FormDormitoryPopup`, `FormRoomPopup`, `FormResidencyPopup`)을 통한 CRUD 처리.

### 사생 관리 (UC_Student)

사생의 기본 정보(학번, 이름, 성별, 학과, 연락처) 등록/수정/검색 및 상세 이력 조회(`Form2`).

### 배정 현황 조회 (UC_Assignment_Status)

각 호실을 카드 형태(`UC_RoomCard`)로 시각화하여 현재 배정 인원과 공실 여부를 확인합니다.

| 색상 | 상태 |
|------|------|
| 회색 | 재실 (Present) |
| 노란색 | 외박 (Leave) |
| 빨간색 | 미귀가 (Absent) |
| 초록색 | 면제 (Exempted) |

### 호실 배정 관리 (UC_Assignment_Manage)

기숙사동/학기 기준으로 사생을 호실에 배정하거나 배정을 해제합니다.

### 외박 신청 관리 (UC_Leave_Manage)

기숙사동별 사생 목록을 조회하고, 외박 또는 점호면제 신청을 등록/삭제합니다.

### 점호 처리 (UC_RollCall_Process)

날짜 및 기숙사동을 선택하여 해당일의 점호 결과(출석/미귀가)를 일괄 입력합니다. 외박/면제 대상자는 자동으로 표시됩니다.

### 점호 통계 (UC_RollCall_Stats)

날짜 범위, 기숙사동, 사생명 기준으로 점호 이력을 조회하고 통계를 확인합니다.

---

## 데이터베이스 설계

### 주요 테이블

| 테이블 | 설명 |
|--------|------|
| `Student` | 사생 기본 정보 |
| `AcademicTerm` | 학기 정보 (연도, 학기코드, 기간) |
| `Dormitory` | 기숙사동 정보 |
| `Room` | 호실 정보 (호실번호, 정원, 소속 동) |
| `StudentTermResidency` | 학기별 사생 입사 기록 |
| `RoomAssignment` | 사생-호실 배정 기록 |
| `DailyLeaveExemption` | 외박/점호면제 신청 기록 |
| `Attendance` | 일일 점호 결과 기록 |

### 주요 관계

```
Student ──┬── StudentTermResidency ── RoomAssignment ── Room ── Dormitory
          ├── DailyLeaveExemption
          └── Attendance
```

- 정규화를 통한 데이터 중복 최소화
- PK/FK 제약 조건으로 참조 무결성 보장
- 호실 정원 초과 방지 등 비즈니스 규칙 적용

---

## 실행 방법

### 사전 요구사항

1. **Oracle 11g XE** 설치 및 실행 (localhost:1521, service_name: xe)
2. **ODP.NET** (Oracle.DataAccess.dll) 설치
3. **.NET Framework 4.7.2** 이상
4. DB 스키마 및 테이블 사전 생성

### 빌드 및 실행

```bash
# Visual Studio에서 솔루션 열기
SYU-DBP-DMS-1.1.sln

# 또는 커맨드라인 빌드
msbuild SYU-DBP-DMS-1.1.sln /p:Configuration=Debug

# 실행
SYU-DBP-DMS-1.1\bin\Debug\SYU-DBP-DMS-1.1.exe
```

### DB 접속 정보 변경

`DBClass.cs`의 `connectionString` 필드를 환경에 맞게 수정:

```csharp
string connectionString = "User Id=<사용자>; Password=<비밀번호>; Data Source=...";
```


