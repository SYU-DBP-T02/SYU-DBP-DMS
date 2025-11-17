SYU-DBP-DMS-1.1: 3인 협업 개발 계획서

이 문서는 '기숙사 통합 관리 시스템' 프로젝트를 3명의 개발자가 Form1.Designer.cs 파일 충돌 없이 안전하게 협업하기 위한 역할과 파일 분배를 정의합니다.

1. 핵심 아키텍처

Form1.cs (셸): 프로그램의 메인 창(껍데기)입니다. 왼쪽 내비게이션 메뉴(flowNav)와 오른쪽 컨텐츠 영역(panelContent)만 포함합니다.

UserControl 7개 (기능): 7개의 핵심 기능을 7개의 UserControl로 분리하여 개발합니다.

데이터 흐름: Form1이 DBClass의 인스턴스(dbc)를 생성하고, 7개 UserControl의 Init(dbc) 메서드를 호출하여 DB 객체를 "주입"합니다.

2. ⚠️ 협업의 황금률 (Golden Rules)

개발자 A(팀장) 외에는 Form1.cs와 Form1.Designer.cs를 절대 수정하지 않습니다.

모든 개발자(A, B, C)는 자신에게 할당된 UserControl 파일(.cs, .Designer.cs) 안에서만 UI 디자인과 코드 로직을 작성합니다.

모든 데이터베이스 작업은 Form1에서 주입받은 this.dbc 객체를 통해서만 수행합니다.

3. 🧑‍💻 개발자 역할 및 담당 파일

👤 개발자 A (팀장): [학생 라이프사이클 총괄]

역할: 프로젝트의 "셸"(Form1, DBClass 등)을 관리하고, Git 리포지토리를 운영하며, 학생 입사부터 방 배정, 현황 조회까지 이어지는 핵심 데이터 흐름을 담당합니다.

담당 기능 (기능도): (B2) 학생 관리, (B4) 호실 배정, (B3) 배정 현황

수정할 파일 (총 5개):

Form1.cs / Form1.Designer.cs (셸 관리)

DBClass.cs (공용 데이터 로직)

UC_Student.cs / UC_Student.Designer.cs

UC_Assignment_Manage.cs / UC_Assignment_Manage.Designer.cs

UC_Assignment_Status.cs / UC_Assignment_Status.Designer.cs

👤 개발자 B: [기준 정보 관리]

역할: 시스템 운영에 필수적인 "마스터 데이터"(학기, 기숙사동, 호실)를 등록, 수정, 삭제하는 관리자 화면을 담당합니다.

담당 기능 (기능도): (B1) 기숙사 정보 관리 (B1a, B1b, B1c 통합)

수정할 파일 (총 1개):

UC_Admin_Settings.cs / UC_Admin_Settings.Designer.cs

구현 가이드:

UC_Admin_Settings 컨트롤 안에 TabControl을 추가합니다.

탭 1: (B1c) "학기 관리" (CRUD)

탭 2: (B1a) "기숙사동 관리" (CRUD)

탭 3: (B1b) "호실 관리" (CRUD)

👤 개발자 C: [사감 업무 관리]

역할: 사감(직원)이 매일 수행하는 운영 업무(외박 신청, 점호 처리, 통계 확인)를 담당합니다.

담당 기능 (기능도): (C1) 외박 신청, (C2) 점호 처리, (C3) 점호 통계 (기능별 분리)

수정할 파일 (총 3개):

UC_Leave_Manage.cs / UC_Leave_Manage.Designer.cs

UC_RollCall_Process.cs / UC_RollCall_Process.Designer.cs

UC_RollCall_Stats.cs / UC_RollCall_Stats.Designer.cs

4. 🗺️ 파일 책임 매트릭스 (요약)

개발자

담당 기능 (기능도)

수정할 UserControl 파일

A (팀장)

(B2) 학생 관리

UC_Student.cs

A (팀장)

(B4) 호실 배정

UC_Assignment_Manage.cs

A (팀장)

(B3) 배정 현황

UC_Assignment_Status.cs

A (팀장)

(공용) 셸/데이터

Form1.cs, DBClass.cs, Program.cs

B

(B1) 기준 정보 (통합)

UC_Admin_Settings.cs

C

(C1) 외박 신청 관리

UC_Leave_Manage.cs

C

(C2) 일일 점호 처리

UC_RollCall_Process.cs

C

(C3) 점호 통계

UC_RollCall_Stats.cs

5. 🚀 작업 시작 워크플로우

A 개발자(팀장): Form1 셸과 7개의 빈 UserControl 템플릿 파일이 모두 포함된 "스켈레톤(뼈대) 프로젝트"를 Git에 푸시(Push)합니다.

B, C 개발자: Git에서 프로젝트를 풀(Pull) 받습니다.

B, C 개발자: Form1.cs나 다른 사람의 UserControl은 절대 열지 않고, 오직 자신에게 할당된 UserControl 파일만 열어서 UI 디자인과 로직 구현을 시작합니다.

전체 테스트: 모든 개발자가 변경 사항을 푸시하고, 다른 사람의 최신 변경 사항을 풀(Pull) 받습니다.

**빌드(B) > 솔루션 다시 빌드(R)**를 실행하여 Form1 디자이너가 다른 팀원들의 UserControl 변경 사항을 로드하도록 합니다.

F5 키를 눌러 모든 기능이 통합된 프로그램을 실행하고 테스트합니다.
