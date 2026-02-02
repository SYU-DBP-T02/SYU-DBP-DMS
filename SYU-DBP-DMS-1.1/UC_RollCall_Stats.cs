using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SYU_DBP_DMS_1._1;
using Oracle.DataAccess.Client; // 추가
using System.Text; // StringBuilder
using System.Collections.Generic; // List

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_RollCall_Stats : UserControl
    {
        private DBClass dbc;

        public UC_RollCall_Stats()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            if (this.dbc != null)
            {
                LoadDormitoryCombo();
            }
        }

        private void LoadDormitoryCombo()
        {
            try
            {
                string sql = "SELECT DormitoryId, Name FROM Dormitory ORDER BY Name";
                DataTable dt = dbc.DB_ExecuteReader(sql);

                DataRow allRow = dt.NewRow();
                allRow["DormitoryId"] = 0;
                allRow["Name"] = "전체";
                dt.Rows.InsertAt(allRow, 0);

                cmbDormitory.DisplayMember = "Name";
                cmbDormitory.ValueMember = "DormitoryId";
                cmbDormitory.DataSource = dt;
                cmbDormitory.SelectedIndex = 0;
            }
            catch { }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dbc == null) return;

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;
            string searchName = txtSearchName.Text.Trim();

            long dormId = 0;
            if (cmbDormitory.SelectedValue != null)
                long.TryParse(cmbDormitory.SelectedValue.ToString(), out dormId);

            gridStats.Rows.Clear();

            try
            {
                // [수정] 매개변수화 및 동적 쿼리 구성 (StringBuilder)
                StringBuilder sb = new StringBuilder();
                sb.Append(@"
                    SELECT 
                        TO_CHAR(A.TargetDate, 'YYYY-MM-DD') AS TargetDateStr,
                        S.Name, 
                        S.StudentNo, 
                        A.Status, 
                        A.Memo 
                    FROM Attendance A
                    JOIN Student S ON A.StudentId = S.StudentId
                    WHERE A.TargetDate >= :fromDate 
                      AND A.TargetDate <= :toDate ");

                // LINQ 대신 제네릭 List 사용
                List<OracleParameter> pList = new List<OracleParameter>();
                pList.Add(new OracleParameter("fromDate", OracleDbType.Date) { Value = fromDate });
                pList.Add(new OracleParameter("toDate", OracleDbType.Date) { Value = toDate });

                if (!string.IsNullOrEmpty(searchName))
                {
                    sb.Append(" AND S.Name LIKE :searchName ");
                    pList.Add(new OracleParameter("searchName", "%" + searchName + "%"));
                }

                if (dormId > 0)
                {
                    sb.Append(@" AND S.StudentId IN (
                                SELECT STR.StudentId 
                                FROM RoomAssignment RA
                                JOIN StudentTermResidency STR ON RA.StudentTermResidencyId = STR.StudentTermResidencyId
                                WHERE RA.DormitoryId = :dormId AND RA.ReleasedOn IS NULL
                              ) ");
                    pList.Add(new OracleParameter("dormId", dormId));
                }

                sb.Append(" ORDER BY A.TargetDate DESC, S.Name ASC");

                // List -> Array 변환 (LINQ 아님, List 클래스 메서드)
                DataTable dt = dbc.DB_ExecuteReader(sb.ToString(), pList.ToArray());

                foreach (DataRow row in dt.Rows)
                {
                    int idx = gridStats.Rows.Add();
                    DataGridViewRow gridRow = gridStats.Rows[idx];

                    gridRow.Cells["colDate"].Value = row["TargetDateStr"];
                    gridRow.Cells["colName"].Value = row["Name"];
                    gridRow.Cells["colStudentNo"].Value = row["StudentNo"];
                    gridRow.Cells["colStatus"].Value = row["Status"];
                    gridRow.Cells["colMemo"].Value = row["Memo"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("검색 오류: " + ex.Message);
            }
        }

        private void 외박신청내역ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridStats.CurrentRow == null) return;

            string sNoStr = gridStats.CurrentRow.Cells["colStudentNo"].Value?.ToString();
            string sName = gridStats.CurrentRow.Cells["colName"].Value?.ToString();

            if (int.TryParse(sNoStr, out int studentNo))
            {
                using (Form2 form2 = new Form2(studentNo, sName))
                {
                    form2.StartPosition = FormStartPosition.CenterParent;
                    form2.ShowDialog();
                }
            }
        }
    }
}