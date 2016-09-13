using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// 来店通知APIデータアクセスクラスのInterface
    /// </summary>
    class SC9L20124Repository : BaseRepository, ISC9L20124Repository
    {
        #region コンストラクタ
        public SC9L20124Repository(DbConnection connection)
            : base(connection)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知情報</returns>
        public DataTable GetNotifyVisitInfo(decimal notifyVisitId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder(); 
            sql.AppendLine("SELECT CD_RTT");
            sql.AppendLine("     , CD_KAISYA");
            sql.AppendLine("     , CD_TENPO");
            sql.AppendLine("     , FG_TOHO");
            sql.AppendLine("     , DT_KENTI");
            sql.AppendLine("     , DT_UKETSIKE");
            sql.AppendLine("     , KJ_RIKUSIM");
            sql.AppendLine("     , KB_NOSYASYU");
            sql.AppendLine("     , CD_NOGYOTAI");
            sql.AppendLine("     , NO_NOSEIRI");
            sql.AppendLine("     , CD_GKAMERA");
            sql.AppendLine("     , KB_SYASYU");
            sql.AppendLine("     , KB_RTT");
            sql.AppendLine("     , CD_UKEST");
            sql.AppendLine("     , CD_UKESYA");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , DT_KOSIN");
            sql.AppendLine("     , CD_SKSISYA");
            sql.AppendLine("     , CD_KSNSYA");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("     , CD_KSNKINO");
            sql.AppendLine("  FROM TVWL201T");
            sql.AppendLine(" WHERE CD_RTT = :CD_RTT");

            command.CommandText = sql.ToString();
            
            // パラメータ構築
            command.Add(":CD_RTT", notifyVisitId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        public DataTable GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_KAISYA");
            sql.AppendLine("     , CD_TENPO");
            sql.AppendLine("     , CD_HTSYUBETU");
            sql.AppendLine("     , MJ_HTNM");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , DT_KOSIN");
            sql.AppendLine("     , CD_SKSISYA");
            sql.AppendLine("     , CD_KSNSYA");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("     , CD_KSNKINO");
            sql.AppendLine("  FROM TVWL202M");
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }


        /// <summary>
        /// 非通知車両IDを取得
        /// </summary>
        /// <returns>非通知車両ID</returns>
        public decimal GetHtsyaryoCd()
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT SEQ_VCD_HTSYARYO.NEXTVAL AS CD_HTSYARYO ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal htsyaryoCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    htsyaryoCd = (decimal)dt.Rows[0]["CD_HTSYARYO"];
                }
                catch (Exception)
                {
                    htsyaryoCd = 0;
                }
            }

            return htsyaryoCd;
        }


        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusim">登録ＮＯ陸支名称</param>
        /// <param name="syasyu">登録ＮＯ車種区分</param>
        /// <param name="gyotai">登録ＮＯ業態コード</param>
        /// <param name="seiri">登録ＮＯ整理番号</param>
        /// <param name="htSyubetuCd">非通知種別コード</param>
        /// <param name="htMemo">非通知メモ</param>
        /// <param name="httrDt">非通知登録日時</param>
        /// <param name="htTrmei">非通知登録社員名</param>
        /// <param name="nowDt">現在日時</param>
        /// <param name="userid">ユーザーID</param>
        /// <param name="appId">アプリID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationInfo(decimal htsyaryoCd, string kaisyaCd, string tenpoCd, string regNoRikusim, 
                                             string regNoSyasyu, string regNoGyotai, string regNoSeiri, string htSyubetuCd, 
                                             string htMemo, DateTime httrDt, string htTrmei, DateTime nowDt, string userid, 
                                             string appId)
        {
            int ret;

            try
            {
                this.Connection.Open();
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();

                        // SQL構築
                        StringBuilder sql = new StringBuilder();
                        sql.AppendLine("INSERT ");
                        sql.AppendLine("  INTO TVWL208T ( ");
                        sql.AppendLine("       CD_HTSYARYO ");
                        sql.AppendLine("     , CD_KAISYA ");
                        sql.AppendLine("     , CD_TENPO ");
                        sql.AppendLine("     , KJ_RIKUSIM ");
                        sql.AppendLine("     , KB_NOSYASYU ");
                        sql.AppendLine("     , CD_NOGYOTAI ");
                        sql.AppendLine("     , NO_NOSEIRI ");
                        sql.AppendLine("     , CD_HTSYUBETU ");
                        sql.AppendLine("     , MJ_HTMEMO ");
                        sql.AppendLine("     , DT_HTTR ");
                        sql.AppendLine("     , KJ_HTTRMEI ");
                        sql.AppendLine("     , DT_SAKUSEI ");
                        sql.AppendLine("     , DT_KOSIN ");
                        sql.AppendLine("     , CD_SKSISYA ");
                        sql.AppendLine("     , CD_KSNSYA ");
                        sql.AppendLine("     , CD_SKSIKINO ");
                        sql.AppendLine("     , CD_KSNKINO ");
                        sql.AppendLine(") ");
                        sql.AppendLine("VALUES ( ");
                        sql.AppendLine("       :CD_HTSYARYO ");
                        sql.AppendLine("     , :CD_KAISYA ");
                        sql.AppendLine("     , :CD_TENPO ");
                        sql.AppendLine("     , :KJ_RIKUSIM ");
                        sql.AppendLine("     , :KB_NOSYASYU ");
                        sql.AppendLine("     , :CD_NOGYOTAI ");
                        sql.AppendLine("     , :NO_NOSEIRI ");
                        sql.AppendLine("     , :CD_HTSYUBETU ");
                        sql.AppendLine("     , :MJ_HTMEMO ");
                        sql.AppendLine("     , :DT_HTTR ");
                        sql.AppendLine("     , :KJ_HTTRMEI ");
                        sql.AppendLine("     , :DT_SAKUSEI ");
                        sql.AppendLine("     , :DT_KOSIN ");
                        sql.AppendLine("     , :CD_SKSISYA ");
                        sql.AppendLine("     , :CD_KSNSYA ");
                        sql.AppendLine("     , :CD_SKSIKINO ");
                        sql.AppendLine("     , :CD_KSNKINO ");
                        sql.AppendLine(") ");

                        command.CommandText = sql.ToString();

                        // パラメータ構築
                        command.Add(":CD_HTSYARYO", kaisyaCd);
                        command.Add(":CD_KAISYA", kaisyaCd);
                        command.Add(":CD_TENPO", tenpoCd);
                        command.Add(":KJ_RIKUSIM", regNoRikusim);
                        command.Add(":KB_NOSYASYU", regNoSyasyu);
                        command.Add(":CD_NOGYOTAI", regNoGyotai);
                        command.Add(":NO_NOSEIRI", regNoSeiri);
                        command.Add(":CD_HTSYUBETU", htSyubetuCd);
                        command.Add(":MJ_HTMEMO", htMemo);
                        command.Add(":DT_HTTR", httrDt);
                        command.Add(":KJ_HTTRMEI", htTrmei);
                        command.Add(":DT_SAKUSEI", nowDt);
                        command.Add(":DT_KOSIN", nowDt);
                        command.Add(":CD_SKSISYA", userid);
                        command.Add(":CD_KSNSYA", userid);
                        command.Add(":CD_SKSIKINO", appId);
                        command.Add(":CD_KSNKINO", appId);

                        ret = this.ExecuteNonQuery(command);

                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }

            return ret;
        }

        #endregion
    }
}
