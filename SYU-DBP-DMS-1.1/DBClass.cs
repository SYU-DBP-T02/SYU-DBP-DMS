using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // ODP.NET 참조

namespace SYU_DBP_DMS_1_1
{
    public class DBClass
    {
        // 외부에서 접근 가능한 Connection 객체
        public OracleConnection conn = new OracleConnection();

        // 연결 문자열 (환경에 맞게 수정 필요)
        string connectionString = "User Id=hong1; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = localhost)(PORT = 1521)) (CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

        // 1. DB 연결
        public void DB_Open()
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.ConnectionString = connectionString;
                    conn.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터베이스 연결 실패: " + ex.Message);
            }
        }

        // 2. DB 종료
        public void DB_Close()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        // =================================================================
        // [수정] 매개변수(Parameter)를 지원하는 ExecuteNonQuery
        // ** BindByName = true 설정 추가 **
        // =================================================================
        public int DB_ExecuteNonQuery(string sql, OracleParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    // [핵심 수정] 파라미터 이름을 기준으로 바인딩하도록 설정 (중복 사용 가능해짐)
                    cmd.BindByName = true;

                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DML 수행 오류: " + ex.Message + "\nSQL: " + sql);
            }
            return rowsAffected;
        }

        // =================================================================
        // [수정] 매개변수(Parameter)를 지원하는 ExecuteReader
        // ** BindByName = true 설정 추가 **
        // =================================================================
        public DataTable DB_ExecuteReader(string sql, OracleParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            OracleDataReader rdr = null;
            try
            {
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    // [핵심 수정] 파라미터 이름을 기준으로 바인딩하도록 설정
                    cmd.BindByName = true;

                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    rdr = cmd.ExecuteReader();
                    dt.Load(rdr);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터 조회 오류: " + ex.Message + "\nSQL: " + sql);
            }
            finally
            {
                if (rdr != null && !rdr.IsClosed) rdr.Close();
            }
            return dt;
        }
    }
}