using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SYU_DBP_DMS_1_1 // 네임스페이스 변경
{
    public partial class UC_Student : UserControl
    {
        private DBClass dbc;
        private DataRow currentRow = null;

        public UC_Student()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            LoadStudentGrid();
        }

        private void LoadStudentGrid()
        {
            if (this.dbc != null)
            {
                gridStudents.DataSource = this.dbc.StudentTable;
            }
        }

        private void LoadResidencyGrid(string studentId)
        {
            if (this.dbc == null || string.IsNullOrEmpty(studentId))
            {
                gridResidency.DataSource = null;
                return;
            }

            try
            {
                this.dbc.StudentTermResidencyTable.DefaultView.RowFilter = $"StudentId = {studentId}";
                gridResidency.DataSource = this.dbc.StudentTermResidencyTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"입사 이력 로드 중 오류: {ex.Message}");
                gridResidency.DataSource = null;
            }
        }

        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            if (this.dbc == null) return;
            string filter = "";
            List<string> filters = new List<string>();
            if (!string.IsNullOrEmpty(txtSearchStudentName.Text))
            {
                filters.Add($"Name LIKE '%{txtSearchStudentName.Text}%'");
            }
            if (!string.IsNullOrEmpty(txtSearchStudentNumber.Text))
            {
                filters.Add($"StudentNo LIKE '%{txtSearchStudentNumber.Text}%'");
            }
            if (filters.Count > 0)
            {
                filter = string.Join(" AND ", filters);
            }
            this.dbc.StudentTable.DefaultView.RowFilter = filter;
        }

        private void gridStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dbc == null) return;

            try
            {
                DataRowView drv = this.dbc.StudentTable.DefaultView[e.RowIndex];
                currentRow = drv.Row;

                txtStudentId.Text = currentRow["StudentId"].ToString();
                txtStudentNo.Text = currentRow["StudentNo"].ToString();
                txtName.Text = currentRow["Name"].ToString();
                cmbGender.SelectedItem = currentRow["Gender"].ToString();
                txtPhone.Text = currentRow["Phone"].ToString();
                txtDepartment.Text = currentRow["Department"].ToString();
                cmbStatus.SelectedItem = currentRow["Status"].ToString();
                txtStudentRemark.Text = currentRow["Remark"].ToString();

                LoadResidencyGrid(txtStudentId.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"데이터 바인딩 오류: {ex.Message}");
            }
        }

        private void btnNewStudent_Click(object sender, EventArgs e)
        {
            currentRow = null;
            txtStudentId.Text = "[자동 생성]";
            txtStudentNo.Text = "";
            txtName.Text = "";
            cmbGender.SelectedIndex = -1;
            txtPhone.Text = "";
            txtDepartment.Text = "";
            cmbStatus.SelectedItem = "입사";
            txtStudentRemark.Text = "";
            gridResidency.DataSource = null;
            txtStudentNo.Focus();
        }

        private void btnSaveStudent_Click(object sender, EventArgs e)
        {
            if (this.dbc == null) return;
            try
            {
                if (currentRow == null) // 신규 등록
                {
                    DataRow newRow = this.dbc.StudentTable.NewRow();
                    newRow["StudentNo"] = txtStudentNo.Text;
                    newRow["Name"] = txtName.Text;
                    newRow["Gender"] = cmbGender.SelectedItem.ToString();
                    newRow["Phone"] = txtPhone.Text;
                    newRow["Department"] = txtDepartment.Text;
                    newRow["Status"] = cmbStatus.SelectedItem.ToString();
                    newRow["Remark"] = txtStudentRemark.Text;
                    // (A 개발자) TODO: StudentId는 DB에서 시퀀스/트리거로 자동 생성되거나,
                    // Max(StudentId) + 1 로직이 필요할 수 있습니다.
                    // newRow["StudentId"] = ... 

                    this.dbc.StudentTable.Rows.Add(newRow);
                }
                else // 정보 수정
                {
                    currentRow.BeginEdit();
                    currentRow["StudentNo"] = txtStudentNo.Text;
                    currentRow["Name"] = txtName.Text;
                    currentRow["Gender"] = cmbGender.SelectedItem.ToString();
                    currentRow["Phone"] = txtPhone.Text;
                    currentRow["Department"] = txtDepartment.Text;
                    currentRow["Status"] = cmbStatus.SelectedItem.ToString();
                    currentRow["Remark"] = txtStudentRemark.Text;
                    currentRow.EndEdit();
                }

                bool success = this.dbc.UpdateChanges("Student");
                if (success)
                {
                    MessageBox.Show("학생 정보가 성공적으로 저장되었습니다.");
                    this.dbc.StudentTable.DefaultView.RowFilter = ""; // 필터 초기화
                    LoadStudentGrid();
                }
                else
                {
                    MessageBox.Show("학생 정보 저장에 실패했습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"저장 중 오류 발생: {ex.Message}");
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (currentRow == null)
            {
                MessageBox.Show("삭제할 학생을 목록에서 선택하세요.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"정말로 '{txtName.Text}' 학생의 정보를 삭제하시겠습니까?\n(연관된 입사 이력, 호실 배정, 점호 내역이 모두 삭제될 수 있습니다!)",
                "삭제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // (A 개발자) TODO: 하위 테이블(StudentTermResidency 등) 데이터 먼저 삭제 필요

                    currentRow.Delete(); // 메모리에서 행 삭제
                    bool success = this.dbc.UpdateChanges("Student");
                    if (success)
                    {
                        MessageBox.Show("학생 정보가 삭제되었습니다.");
                        btnNewStudent_Click(null, null); // 상세 정보 폼 비우기
                    }
                    else
                    {
                        MessageBox.Show("삭제에 실패했습니다.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"삭제 중 오류 발생: {ex.Message}");
                    this.dbc.StudentTable.RejectChanges(); // 오류 시 메모리 롤백
                }
            }
        }
    }
}