using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// IC9L20134_お出迎え回答受信IFのデータアクセスクラス
    /// </summary>
    class IC9L20134Repository : BaseRepository, IIC9L20134Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20134Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// お出迎え担当スタッフ情報を更新
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="welcomeDate">お出迎え応答日時</param>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <param name="welcomeStaffName">お出迎えスタッフ名</param>
        /// <param name="uketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns></returns>
        public int UpdateWelcomeStaffInfo(string notifyVisitId, string welcomeDate, string welcomeStaffCode, string welcomeStaffName, string uketukeStatus)
        {
            int ret;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL225T ");
                sql.AppendLine("   SET DT_WEL = :DT_WEL ");
                sql.AppendLine("     , CD_WELST = :CD_WELST ");
                sql.AppendLine("     , MJ_WELST = :MJ_WELST ");
                sql.AppendLine("     , CD_UKEST = :CD_UKEST ");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine(" AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                if (string.IsNullOrEmpty(welcomeDate))
                {
                    command.Add(":DT_WEL", DBNull.Value);
                }
                else
                {
                    command.Add(":DT_WEL", DateTime.Parse(welcomeDate));
                }
                if (string.IsNullOrEmpty(welcomeStaffCode))
                {
                    command.Add(":CD_WELST", DBNull.Value);
                }
                else
                {
                    command.Add(":CD_WELST", welcomeStaffCode);
                }
                if (string.IsNullOrEmpty(welcomeStaffName))
                {
                    command.Add(":MJ_WELST", DBNull.Value);
                }
                else
                {
                    command.Add(":MJ_WELST", welcomeStaffName);
                }
                command.Add(":CD_UKEST", uketukeStatus);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", notifyVisitId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="haitaFlg">排他フラグ</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetNotifyVisitInfo(string notifyVisitId, ref bool haitaFlg)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT * ");
            sql.AppendLine("   FROM TVWL225T T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");
            sql.AppendLine("    FOR UPDATE NOWAIT "); 
            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", notifyVisitId);

            // 実行
            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (OracleException oex)
            {
                if (oex.Number == 54)
                {
                    haitaFlg = true;
                }
                else {
                    throw;
                }
            }

            return dt;
        }
        
        /// <summary>
        /// 応対中の来店通知情報を取得する
        /// </summary>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetOutaichuRaitenTutiData(string welcomeStaffCode)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine("  *");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL225T");
            sql.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND CD_WELST = :CD_WELST");
            sql.AppendLine("  AND CD_UKEST = :CD_UKEST");
            sql.AppendLine("  AND TO_CHAR(DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd')");
            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_WELST", welcomeStaffCode);
            command.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.Welcome);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 来店通知テーブルの無料洗車予約情報を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="KbMatiGaisyutu">待ち預り区分</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        public int UpdateCarWashInfo(decimal NotifyVisitID, decimal cdCstmr, decimal cdVcl, string KbMatiGaisyutu, string DdSgyoed, string TmSgyoed)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL225T T1 ");
                sql.AppendLine("    SET T1.KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");
                sql.AppendLine("      , T1.DD_UMODORI = :DD_UMODORI ");
                sql.AppendLine("      , T1.TM_UMODORI = :TM_UMODORI "); ;
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                sql.AppendLine("    AND TO_CHAR(T1.DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                if (!string.IsNullOrWhiteSpace(KbMatiGaisyutu))
                {
                    command.Add(":KB_UMATIGAISYUTU", KbMatiGaisyutu);
                }
                else
                {
                    command.Add(":KB_UMATIGAISYUTU", DBNull.Value);
                }

                if (!string.IsNullOrWhiteSpace(DdSgyoed))
                {
                    command.Add(":DD_UMODORI", DdSgyoed);
                }
                else
                {
                    command.Add(":DD_UMODORI", DBNull.Value);
                }

                if (!string.IsNullOrWhiteSpace(TmSgyoed))
                {
                    command.Add(":TM_UMODORI", TmSgyoed);
                }
                else
                {
                    command.Add(":TM_UMODORI", DBNull.Value);
                }

                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        #endregion
    }
}
