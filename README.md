# SYU-DBP-DMS-1.1  
## **3인 협업 개발 계획서 (기숙사 통합 관리 시스템)**

이 문서는 **기숙사 통합 관리 시스템**을 3명의 개발자가 **Form1.Designer.cs 충돌 없이 협업**하기 위한  
**역할•책임•파일 분배 기준**을 정의합니다.

---

## 1. 핵심 아키텍처 구조

### **📌 Form1.cs (셸)**
- 프로그램의 **메인 창(Wrapper)**  
- 구성 요소:
  - 왼쪽: 내비게이션 메뉴(`flowNav`)
  - 오른쪽: 컨텐츠 영역(`panelContent`)

### **📌 UserControl 7개 (핵심 기능)**
각 기능은 독립된 UserControl에서 개발하여 충돌을 원천 차단합니다.

### **📌 데이터 흐름 (DB 주입 방식)**
- Form1이 `DBClass dbc = new DBClass()` 생성
- 7개 UserControl에 대해 `Init(dbc)` 호출  
→ 모든 DB 연동은 DI(Dependency Injection) 방식으로 일원화

---

## 2. ⚠️ 협업의 황금률 (Golden Rules)

### **1) Form1.cs는 팀장만 수정**  
> 개발자 A(팀장) 외 **누구도 Form1.cs, Form1.Designer.cs를 수정 금지**

### **2) 각 개발자는 자신에게 배정된 UserControl만 수정**
UI 디자인 및 기능 로직은 **자기 파일 내부에서만 작성**

### **3) 모든 DB 작업은 this.dbc로만 수행**
직접 DB 연결 X  
Project 전역 일관성 유지

---

## 3. 👥 개발자 역할 및 담당 파일

---

### 👤 **개발자 A (팀장)**  
**[학생 라이프사이클 총괄·셸/DB 관리]**

#### 📌 역할
- Form1 셸/네비게이션 관리  
- DBClass 공용 데이터 처리  
- Git 리포지토리 운영  
- 학생 등록 → 배정 → 현황 전체 흐름 담당

#### 📌 담당 기능 (기능도 기준)
- (B2) 학생 관리  
- (B4) 호실 배정  
- (B3) 배정 현황  

#### 📌 수정 파일 (총 5개)
- Form1.cs / Form1.Designer.cs  
- DBClass.cs  
- UC_Student.cs / UC_Student.Designer.cs  
- UC_Assignment_Manage.cs / UC_Assignment_Manage.Designer.cs  
- UC_Assignment_Status.cs / UC_Assignment_Status.Designer.cs  

---

### 👤 **개발자 B**  
**[기준 정보(마스터 데이터) 관리]**

#### 📌 역할
필수 기준 정보(학기·기숙사동·호실)의 CRUD 담당

#### 📌 담당 기능
- (B1) 기숙사 정보 관리  
  - (B1a) 동 관리  
  - (B1b) 호실 관리  
  - (B1c) 학기 관리  
  → **UC_Admin_Settings에 통합**

#### 📌 수정 파일 (총 1개)
- UC_Admin_Settings.cs / UC_Admin_Settings.Designer.cs  

#### 📌 구현 가이드
- TabControl 추가  
  - 탭1: 학기 관리(CRUD)  
  - 탭2: 기숙사동 관리(CRUD)  
  - 탭3: 호실 관리(CRUD)

---

### 👤 **개발자 C**  
**[사감 운영 업무 기능 개발]**

#### 📌 역할
사감의 일상 운영 기능 개발

#### 📌 담당 기능
- (C1) 외박 신청 관리  
- (C2) 점호 처리  
- (C3) 점호 통계  

#### 📌 수정 파일 (총 3개)
- UC_Leave_Manage.cs / UC_Leave_Manage.Designer.cs  
- UC_RollCall_Process.cs / UC_RollCall_Process.Designer.cs  
- UC_RollCall_Stats.cs / UC_RollCall_Stats.Designer.cs  

---

## 4. 🗺️ 파일 책임 매트릭스

| 개발자 | 담당 기능 | 수정 UserControl 파일 |
|--------|-----------|------------------------|
| **A (팀장)** | (B2) 학생 관리 | UC_Student.cs |
| **A (팀장)** | (B4) 호실 배정 | UC_Assignment_Manage.cs |
| **A (팀장)** | (B3) 배정 현황 | UC_Assignment_Status.cs |
| **A (팀장)** | 공용(셸/DB) | Form1.cs, DBClass.cs, Program.cs |
| **B** | (B1) 기준 정보 통합 | UC_Admin_Settings.cs |
| **C** | (C1) 외박 신청 관리 | UC_Leave_Manage.cs |
| **C** | (C2) 일일 점호 처리 | UC_RollCall_Process.cs |
| **C** | (C3) 점호 통계 | UC_RollCall_Stats.cs |

---

## 5. 🚀 협업 시작 워크플로우

### **1) 팀장(A)**  
- Form1 + 7개 UserControl의 **스켈레톤 프로젝트** 생성  
- Git에 Push

### **2) B/C 개발자**
- Git Pull 수행  
- 반드시 **자신의 UserControl만** 작업  
- Form1.cs 절대 변경 금지

### **3) 전체 통합 단계**
1. 각자 Push  
2. 최신 버전 Pull  
3. **빌드(B) > 솔루션 다시 빌드(R)**  
4. F5 실행하여 통합 테스트

---

✔ Markdown 버전 완성!  
원하면 **PDF 버전** 또는 **GitHub README 완성형 템플릿**으로도 변환해드릴게.
