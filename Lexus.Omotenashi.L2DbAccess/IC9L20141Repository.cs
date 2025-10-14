using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// IC9L20141_来店目的登録IFのデータアクセスクラス
    /// </summary>
    class IC9L20141Repository : BaseRepository, IIC9L20141Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20141Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 来店目的情報を更新
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="matiazukariMj">来店目的名称</param>
        /// <param name="matiazukariKb">待ち/外出区分</param>
        /// <param name="modoriDd">戻り予定日</param>
        /// <param name="modoriTm">戻り予定日時</param>
        /// <returns>処理結果</returns>
        public int UpdateIC9L20141(decimal rttCd, decimal cdCstmr, decimal cdVcl, string mokutekiCd, string matiazukariMj, string matiazukariKb, string modoriDd, string modoriTm)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("UPDATE TVWL225T");
                sql.AppendLine("SET");
                sql.AppendLine("  KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU");

                if (!string.IsNullOrWhiteSpace(modoriDd))
                {
                    sql.AppendLine("  , DD_UMODORI = :DD_UMODORI");
                    command.Add(":DD_UMODORI", modoriDd);
                }

                if (!string.IsNullOrWhiteSpace(modoriDd))
                {
                    sql.AppendLine("  , TM_UMODORI = :TM_UMODORI");
                    command.Add(":TM_UMODORI", modoriTm);
                }

                sql.AppendLine("  , DT_KOSIN = SYSDATE");
                sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine("  , CD_UKEST = :CD_UKEST_20");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");
                sql.AppendLine("    AND CD_UKEST = :CD_UKEST_10");
                sql.AppendLine("    AND TO_CHAR(DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", rttCd);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":KB_UMATIGAISYUTU", matiazukariKb ?? "");
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 来店目的以外の情報を更新
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="matiazukariKb">待ち/外出区分</param>
        /// <param name="modoriDd">戻り予定日</param>
        /// <param name="modoriTm">戻り予定日時</param>
        /// <returns>処理結果</returns>
        public int UpdateRtt(decimal rttCd, decimal cdCstmr, decimal cdVcl, string matiazukariKb, string modoriDd, string modoriTm)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("UPDATE TVWL225T");
                sql.AppendLine("SET");
                sql.AppendLine("  KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU");

                if (!string.IsNullOrWhiteSpace(modoriDd))
                {
                    sql.AppendLine("  , DD_UMODORI = :DD_UMODORI");
                    command.Add(":DD_UMODORI", modoriDd);
                }

                if (!string.IsNullOrWhiteSpace(modoriDd))
                {
                    sql.AppendLine("  , TM_UMODORI = :TM_UMODORI");
                    command.Add(":TM_UMODORI", modoriTm);
                }

                sql.AppendLine("  , DT_KOSIN = SYSDATE");
                sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND NOT CD_RTT = :CD_RTT ");
                sql.AppendLine("    AND CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                sql.AppendLine("    AND TO_CHAR(DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", rttCd);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":KB_UMATIGAISYUTU", matiazukariKb ?? "");
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetNotifyVisitInfo(string notifyVisitId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine("  *");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL225V");
            sql.AppendLine("WHERE");
            sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND CD_RTT = :CD_RTT");
            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", notifyVisitId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 予約情報を取得する
        /// </summary>
        /// <param name="yoyakuId">予約ID</param>
        /// <returns>予約情報</returns>
        public DataTable GetYoyakuInfo(decimal yoyakuId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine("  *");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL101T");
            sql.AppendLine("WHERE");
            sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND CD_YOYAKU = :CD_YOYAKU");
            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", yoyakuId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }
        
        /// <summary>
        /// 来店目的コードに紐付く来店目的分類を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRaitenMokuteki">来店目的コード</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetKbRaitenMokuteki(string kaisyaCd, string tenpoCd, string cdRaitenMokuteki)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_MOKUTEKI");
                sb.AppendLine("  , KB_MOKUTEKI");
                sb.AppendLine("  , MJ_MOKUTEKI");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL221M");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND CD_MOKUTEKI = :CD_MOKUTEKI");
                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_MOKUTEKI", cdRaitenMokuteki);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// その他ご用命事項を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdSntagymeList">ご用命コードリスト</param>
        /// <returns>その他ご用命事項</returns>
        public DataTable GetSonotaGoyomeList(string kaisyaCd, string tenpoCd, string[] cdSntagymeList)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(" SELECT *");
                sb.AppendLine("   FROM TVWL220M");
                sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("    AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("    AND MJ_SIYOU = '1' ");
                sb.Append("    AND CD_GOYOMEI IN (");
                for (int i = 0; i < cdSntagymeList.Count(); i++)
                {
                    if (i > 0)
                    {
                        sb.Append(", ");
                    }
                    sb.Append("'" + cdSntagymeList[i].PadRight(3, ' ') + "'");
                }
                sb.AppendLine(")");

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// ご用命事項を登録する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjGgoyomei">ご用命内容</param>
        /// <returns></returns>
        public int CreateGoyomeiZikou(string kaisyaCd, string tenpoCd, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjGgoyomei)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" INSERT  ");
                sql.AppendLine("   INTO TVWL021T ( ");
                sql.AppendLine("     CD_HANBAITEN ");
                sql.AppendLine("   , CD_GYMELIST ");
                sql.AppendLine("   , CD_YOYAKU ");
                sql.AppendLine("   , CD_RTUKE ");
                sql.AppendLine("   , CD_KAISYA ");
                sql.AppendLine("   , CD_TENPO ");
                sql.AppendLine("   , CD_CSTMR ");
                sql.AppendLine("   , CD_VCL ");
                sql.AppendLine("   , CD_GOYOMEI ");
                sql.AppendLine("   , MJ_VALUE ");
                sql.AppendLine("   , CD_STATUS ");
                sql.AppendLine("   , DT_SAKUSEI ");
                sql.AppendLine("   , DT_KOSIN ");
                sql.AppendLine("   , CD_SKSISYA ");
                sql.AppendLine("   , CD_KSNSYA ");
                sql.AppendLine("   , CD_SKSIKINO ");
                sql.AppendLine("   , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" VALUES ( ");
                sql.AppendLine("     :CD_HANBAITEN ");
                sql.AppendLine("   , TVWL021S.NEXTVAL ");
                sql.AppendLine("   , NULL ");
                sql.AppendLine("   , NULL ");
                sql.AppendLine("   , :CD_KAISYA ");
                sql.AppendLine("   , :CD_TENPO ");
                sql.AppendLine("   , :CD_CSTMR ");
                sql.AppendLine("   , :CD_VCL ");
                sql.AppendLine("   , :CD_GOYOMEI ");
                sql.AppendLine("   , :MJ_VALUE ");
                sql.AppendLine("   , :CD_STATUS ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , SYSDATE ");
                sql.AppendLine("   , :CD_SKSISYA ");
                sql.AppendLine("   , :CD_KSNSYA ");
                sql.AppendLine("   , :CD_SKSIKINO ");
                sql.AppendLine("   , :CD_KSNKINO ");
                sql.AppendLine(" ) "); 


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_GOYOMEI", cdGoyomei);
                command.Add(":MJ_VALUE", mjGgoyomei);
                command.Add(":CD_STATUS", L0Constant.TVWL021TConst.CD_STATUS.Effectiveness);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        #endregion
    }
}
