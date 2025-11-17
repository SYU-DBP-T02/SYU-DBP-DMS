using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using System.Windows.Forms;
using System.Data;

namespace SYU_DBP_DMS_1_1
{
    public class DBClass // DBClass 정의 시작
    {
        // --- 1. 공용 변수 ---
        private int selectedRowIndex; // DataGridView에서 선택된 행의 인덱스
        private int selectedKeyValue; // 선택된 행의 기본 키 (ID) 값

        public int SelectedRowIndex { get { return selectedRowIndex; } set { selectedRowIndex = value; } }
        public int SelectedKeyValue { get { return selectedKeyValue; } set { selectedKeyValue = value; } }

        // --- 2. Oracle 연결 및 데이터셋 ---
        private OracleConnection conn = new OracleConnection();
        private DataSet dS; // 모든 테이블 데이터를 담을 DataSet

        // --- 3. DataAdapters (각 테이블마다 하나씩) ---
        // OracleCommandBuilder가 Update, Insert, Delete 쿼리를 자동으로 생성해줍니다.
        private OracleDataAdapter adapterStudent;
        private OracleDataAdapter adapterDormitory;
        private OracleDataAdapter adapterRoom;
        private OracleDataAdapter adapterAcademicTerm;
        private OracleDataAdapter adapterStudentTermResidency;
        private OracleDataAdapter adapterRoomAssignment;
        private OracleDataAdapter adapterDailyLeaveExemption;
        private OracleDataAdapter adapterAttendance;

        // CommandBuilders
        private OracleCommandBuilder builderStudent;
        private OracleCommandBuilder builderDormitory;
        private OracleCommandBuilder builderRoom;
        private OracleCommandBuilder builderAcademicTerm;
        private OracleCommandBuilder builderStudentTermResidency;
        private OracleCommandBuilder builderRoomAssignment;
        private OracleCommandBuilder builderDailyLeaveExemption;
        private OracleCommandBuilder builderAttendance;

        // --- 4. DataTables (Form에서 사용할 테이블 객체) ---
        public DataTable StudentTable { get; private set; }
        public DataTable DormitoryTable { get; private set; }
        public DataTable RoomTable { get; private set; }
        public DataTable AcademicTermTable { get; private set; }
        public DataTable StudentTermResidencyTable { get; private set; }
        public DataTable RoomAssignmentTable { get; private set; }
        public DataTable DailyLeaveExemptionTable { get; private set; }
        public DataTable AttendanceTable { get; private set; }

        /// <summary>
        /// 데이터베이스 연결 및 모든 테이블 데이터 로드
        /// </summary>
        public void DB_Open()
        {
            try
            {
                // 1. 연결 문자열 설정 (hong1 계정 사용)
                string connectionString = "User Id=hong1; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = localhost)(PORT = 1521)) (CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                conn.ConnectionString = connectionString;
                conn.Open();

                // 2. DataSet 초기화
                dS = new DataSet();

                // 3. 모든 테이블에 대해 Adapter 생성 및 데이터 채우기 (Fill)
                // (주의: SQL 파일의 외래 키 종속성 순서와 관계없이 로드 가능)

                // AcademicTerm
                adapterAcademicTerm = new OracleDataAdapter("SELECT * FROM AcademicTerm", conn);
                builderAcademicTerm = new OracleCommandBuilder(adapterAcademicTerm);
                adapterAcademicTerm.Fill(dS, "AcademicTerm");
                AcademicTermTable = dS.Tables["AcademicTerm"];

                // Dormitory
                adapterDormitory = new OracleDataAdapter("SELECT * FROM Dormitory", conn);
                builderDormitory = new OracleCommandBuilder(adapterDormitory);
                adapterDormitory.Fill(dS, "Dormitory");
                DormitoryTable = dS.Tables["Dormitory"];

                // Student
                adapterStudent = new OracleDataAdapter("SELECT * FROM Student", conn);
                builderStudent = new OracleCommandBuilder(adapterStudent);
                adapterStudent.Fill(dS, "Student");
                StudentTable = dS.Tables["Student"];

                // Room
                adapterRoom = new OracleDataAdapter("SELECT * FROM Room", conn);
                builderRoom = new OracleCommandBuilder(adapterRoom);
                adapterRoom.Fill(dS, "Room");
                RoomTable = dS.Tables["Room"];

                // StudentTermResidency
                adapterStudentTermResidency = new OracleDataAdapter("SELECT * FROM StudentTermResidency", conn);
                builderStudentTermResidency = new OracleCommandBuilder(adapterStudentTermResidency);
                adapterStudentTermResidency.Fill(dS, "StudentTermResidency");
                StudentTermResidencyTable = dS.Tables["StudentTermResidency"];

                // DailyLeaveExemption
                adapterDailyLeaveExemption = new OracleDataAdapter("SELECT * FROM DailyLeaveExemption", conn);
                builderDailyLeaveExemption = new OracleCommandBuilder(adapterDailyLeaveExemption);
                adapterDailyLeaveExemption.Fill(dS, "DailyLeaveExemption");
                DailyLeaveExemptionTable = dS.Tables["DailyLeaveExemption"];

                // Attendance
                adapterAttendance = new OracleDataAdapter("SELECT * FROM Attendance", conn);
                builderAttendance = new OracleCommandBuilder(adapterAttendance);
                adapterAttendance.Fill(dS, "Attendance");
                AttendanceTable = dS.Tables["Attendance"];

                // RoomAssignment
                adapterRoomAssignment = new OracleDataAdapter("SELECT * FROM RoomAssignment", conn);
                builderRoomAssignment = new OracleCommandBuilder(adapterRoomAssignment);
                adapterRoomAssignment.Fill(dS, "RoomAssignment");
                RoomAssignmentTable = dS.Tables["RoomAssignment"];

                // 4. (선택적) 테이블 간 관계 설정 (외래 키 관계)
                // 예: Dormitory(PK) -> Room(FK)
                DataColumn parentCol_Dorm = dS.Tables["Dormitory"].Columns["DormitoryId"];
                DataColumn childCol_Room = dS.Tables["Room"].Columns["DormitoryId"];
                dS.Relations.Add("Dorm_Room", parentCol_Dorm, childCol_Room);

                // 예: Student(PK) -> StudentTermResidency(FK)
                DataColumn parentCol_Stud = dS.Tables["Student"].Columns["StudentId"];
                DataColumn childCol_Res = dS.Tables["StudentTermResidency"].Columns["StudentId"];
                dS.Relations.Add("Stud_Res", parentCol_Stud, childCol_Res);

                // (...다른 관계들도 필요에 따라 추가...)
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터베이스 연결 실패: " + ex.Message);
            }
        }

        /// <summary>
        /// 데이터베이스 연결 닫기
        /// </summary>
        public void DB_Close()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        /// <summary>
        /// DataTable의 변경 사항을 DB에 저장합니다.
        /// (예: UpdateChanges("Student") )
        /// </summary>
        /// <param name="tableName">업데이트할 테이블 이름</param>
        public bool UpdateChanges(string tableName)
        {
            try
            {
                switch (tableName)
                {
                    case "Student":
                        adapterStudent.Update(dS, "Student");
                        break;
                    case "Dormitory":
                        adapterDormitory.Update(dS, "Dormitory");
                        break;
                    case "Room":
                        adapterRoom.Update(dS, "Room");
                        break;
                    case "AcademicTerm":
                        adapterAcademicTerm.Update(dS, "AcademicTerm");
                        break;
                    case "StudentTermResidency":
                        adapterStudentTermResidency.Update(dS, "StudentTermResidency");
                        break;
                    case "RoomAssignment":
                        adapterRoomAssignment.Update(dS, "RoomAssignment");
                        break;
                    case "DailyLeaveExemption":
                        adapterDailyLeaveExemption.Update(dS, "DailyLeaveExemption");
                        break;
                    case "Attendance":
                        adapterAttendance.Update(dS, "Attendance");
                        break;
                    default:
                        MessageBox.Show($"테이블 이름({tableName})을(를) 찾을 수 없습니다.");
                        return false;
                }
                dS.Tables[tableName].AcceptChanges();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"업데이트 실패 ({tableName}): " + ex.Message);
                dS.Tables[tableName].RejectChanges(); // 오류 발생 시 변경 사항 롤백
                return false;
            }
        }

        // DBClass가 소멸될 때 연결을 닫도록 보장합니다.
        ~DBClass()
        {
            DB_Close();
        }

        // 이전 예제의 DB_ObjCreate()는 DB_Open()에서
        // dS.Tables[]를 직접 채우므로 더 이상 필요하지 않습니다.

        // 이전 예제의 dbAdapter, myCommandBuilder, phoneTable 필드는
        // 각 테이블별 Adapter와 Table로 대체되었으므로 삭제되었습니다.
    }
}
