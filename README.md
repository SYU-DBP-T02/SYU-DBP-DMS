# SYU-DBP-DMS-1.1: 기숙사 통합 관리 시스템

본 프로젝트는 **C# Windows Forms + Oracle DB** 기반의 *기숙사 통합 관리 시스템*입니다. (데이터베이스 프로그래밍 5조)

이 문서는 **3명의 개발자가 Form1.Designer.cs 파일의 충돌 없이 안전하게 병렬 개발**을 수행하기 위한  
**아키텍처, 역할 분담, 파일 책임 기준**을 정의합니다.

---

## 1. 핵심 아키텍처 구조

본 프로젝트는 **메인 폼(Form1)이 셸(Shell)** 역할만 하고,  
모든 기능은 **UserControl** 단위로 분리하여 개발하는 구조입니다.

---

### 📌 **Form1.cs (셸 – Shell)**

Form1은 프로그램의 메인 창(Wrapper) 역할을 수행합니다.

#### 구성 요소
- **splitMain.Panel1 (왼쪽)**  
  → 내비게이션 메뉴 영역 (`flowNav`)
- **splitMain.Panel2 (오른쪽)**  
  → 컨텐츠 영역 (`panelContent`)

---

### 📌 **UserControl 7개 (핵심 기능)**

모든 기능은 7개의 독립된 UserControl에서 개발하여  
**Git 병합 충돌을 원천 차단**합니다.

Form1은 이 UserControl들을 panelContent에 추가하고,  
`ShowControl(UserControl)` 헬퍼 메서드를 통해  
필요한 화면만 `Visible = true`로 전환합니다.

---

### 📌 **데이터 흐름 (DB 주입 방식)**

1. Form1이 `DBClass dbc = new DBClass()` 생성
2. `Form1_Load` 시점에 7개 UserControl의 `Init(dbc)` 메서드를 일괄 호출
3. 모든 UserControl은 **주입받은 this.dbc**로만 DB와 통신

---

## 2. ⚠️ 협업의 황금률 (Golden Rules)

프로젝트의 안정적인 협업을 위해 팀원은 아래 3가지 원칙을 반드시 준수합니다.

---

### **1) Form1.cs는 팀장만 수정**

- 개발자 **권현석(팀장)** 외  
  누구도 **Form1.cs**, **Form1.Designer.cs** 수정 금지  
- 해당 파일을 수정·커밋하는 행위는 충돌(Critical Conflict)의 주요 원인

---

### **2) 각 개발자는 자신에게 배정된 UserControl만 수정**

- 모든 UI 디자인 및 기능 로직은  
  **자신에게 할당된 UserControl(.cs, .Designer.cs)** 내부에서만 작성

---

### **3) 모든 DB 작업은 this.dbc로만 수행**

- UserControl 내부에서 `new DBClass()` 호출 금지  
- 오직 Form1에서 주입받은 **this.dbc** 사용  
- 프로젝트 전역의 **DB 일관성 유지**

---

## 3. 👥 개발자 역할 및 담당 파일

---

### ### **관리업무 (A)**

| 기능 | UserControl |
|------|-------------|
| 기숙사 정보 관리 | UC_Admin_Settings.cs |
| 기숙사생 관리 | UC_Student.cs |
| 기숙사생 현황 | UC_Assignment_Status.cs *(수정됨)* |
| 기숙사생 생활관 배정 | UC_Assignment_Manage.cs *(수정됨)* |

---

### ### **사감업무 (B)**

| 기능 | UserControl |
|------|-------------|
| 외박 신청 관리 | UC_Leave_Manage.cs |
| 점호 결과 처리 | UC_RollCall_Process.cs |
| 점호 결과 통계 | UC_RollCall_Stats.cs |

---

## 👤 **권현석 개발자 (팀장): [기준 정보 총괄]**

권현석 개발자는 A1 기능을  
**UC_Admin_Settings.cs 단일 UserControl**로 통합하여 관리합니다.

#### UC_Admin_Settings.cs (신규 통합)
해당 UserControl 내부에 TabControl 추가:

- **tabPageDorm**: 기숙사 동 관리 (CRUD)
- **tabPageRoom**: 호실 관리 (CRUD)
- **tabPageTerm**: 학기 관리 (CRUD)

---

## 👤 **임지현 개발자: [학생 라이프사이클 총괄]**

학생 입사 → 방 배정 → 현황 조회까지  
학생의 전체 흐름 담당.

- **UC_Student.cs** — (A2) 학생 기본 정보/입사 이력 관리  
- **UC_Assignment_Status.cs** — (A3) 동·호실별 배정 현황  
- **UC_Assignment_Manage.cs** — (A4) 학생 호실 배정 작업

---

## 👤 **유윤민 개발자 : [사감 업무 총괄]**

3개의 기능을 **3개의 독립 UserControl**로 분리하여 개발.

- **UC_Leave_Manage.cs** — (B1) 외박/점호면제 신청 관리  
- **UC_RollCall_Process.cs** — (B2) 일일 점호 결과 처리  
- **UC_RollCall_Stats.cs** — (B3) 점호 결과 통계

---

## 4. 🗺️ 파일 책임 매트릭스 (요약)

| 개발자 | 담당 | 기능 (기능도) | 수정 UserControl 파일 |
|--------|--------|----------------|------------------------|
| **권현석(팀장)** | 기준 정보 총괄 | (A1) 기숙사 정보 관리 | UC_Admin_Settings.cs |
| **임지현** | 학생 라이프사이클 | (A2) 기숙사생 관리 | UC_Student.cs |
| **임지현** | 학생 라이프사이클 | (A4) 생활관 배정 | UC_Assignment_Manage.cs |
| **임지현** | 학생 라이프사이클 | (A3) 기숙사생 현황 | UC_Assignment_Status.cs |
| **유윤민** | 사감 업무 총괄 | (B1) 외박 신청 관리 | UC_Leave_Manage.cs |
| **유윤민** | 사감 업무 총괄 | (B2) 점호 결과 처리 | UC_RollCall_Process.cs |
| **유윤민** | 사감 업무 총괄 | (B3) 점호 결과 통계 | UC_RollCall_Stats.cs |
| **권현석(팀장)** | 공용 | 셸/데이터/Git 관리 | Form1.cs, DBClass.cs, Program.cs |

---

## 5. 🚀 협업 시작 워크플로우

### **1) 팀장(권현석)**  
- Form1 + 7개 UserControl의 스켈레톤 프로젝트 생성  
- Git에 Push 완료

---

### **2) 임지현 · 유윤민 개발자**

- Git Pull 수행  
- 자신의 UserControl만 작업  
- **Form1.cs 절대 변경 금지**

---

### **3) 전체 통합 절차**

1. 각자 작업 내용 Push  
2. 최신 버전 Pull  
3. Visual Studio 상단 메뉴:  
   **빌드(B) → 솔루션 다시 빌드(R)**  
4. **F5 실행** 후 통합 테스트 진행

---

필요하다면 이 문서를 **PDF / README.md / 팀 협업 지침서 버전**으로도 변환해 드립니다.
