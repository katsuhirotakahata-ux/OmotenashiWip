using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20145_非通知設定管理(顔認証)画面のデータアクセスクラス
    /// </summary>
    class SC9L20145Repository : BaseRepository, ISC9L20145Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20145Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <returns>顔削除・非通知情報</returns>
        public DataTable GetNonNotificationInfoList(string kaisyaCd, string tenpoCd,string searchType)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                if (searchType == "0")
                {
                    //削除
                    sb.AppendLine("SELECT");
                    sb.AppendLine("  CD_KAOTUTI");
                    sb.AppendLine("  , CD_KAISYA");
                    sb.AppendLine("  , CD_TENPO");
                    sb.AppendLine("  , DT_KAOTUTI");
                    sb.AppendLine("  , CD_KAOTOROKU");
                    sb.AppendLine("  , MJ_SKAOIMG");
                    sb.AppendLine("  , MJ_LKAOIMG");
                    sb.AppendLine("  , KB_ZYOUTAI");
                    sb.AppendLine("  , DT_SAKUSEI");
                    sb.AppendLine("  , DT_KOSIN");
                    sb.AppendLine("  , CD_SKSISYA");
                    sb.AppendLine("  , CD_KSNSYA");
                    sb.AppendLine("  , CD_SKSIKINO");
                    sb.AppendLine("  , CD_KSNKINO");
                    sb.AppendLine("FROM");
                    sb.AppendLine("  TVWL226T");
                    sb.AppendLine("WHERE");
                    sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                    sb.AppendLine("  and CD_TENPO = :CD_TENPO");
                    sb.AppendLine("  and DT_KAOTUTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2");
                    sb.AppendLine("  AND KB_ZYOUTAI = '" + L2Constant.TVWL226TConst.KB_ZYOUTAI.Delete + "'");
                    sb.AppendLine("ORDER BY");
                    sb.AppendLine("  DT_KOSIN desc");

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_TENPO", tenpoCd);
                    command.Add(":DT_KAOTUTI1", DateTime.Today);
                    command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));
                }
                else
                {
                    //非通知                
                    sb.AppendLine(" SELECT T1.CD_KAOHTT "); 
                    sb.AppendLine("      , T2.CD_KAOTUTI ");
                    sb.AppendLine("      , T2.CD_KAISYA ");
                    sb.AppendLine("      , T2.CD_TENPO ");
                    sb.AppendLine("      , T2.DT_KAOTUTI ");
                    sb.AppendLine("      , T2.CD_KAOTOROKU ");
                    sb.AppendLine("      , T2.MJ_SKAOIMG ");
                    sb.AppendLine("      , T2.MJ_LKAOIMG ");
                    sb.AppendLine("      , T2.KB_ZYOUTAI ");
                    sb.AppendLine("      , T2.DT_SAKUSEI ");
                    sb.AppendLine("      , T2.DT_KOSIN ");
                    sb.AppendLine("      , T2.CD_SKSISYA ");
                    sb.AppendLine("      , T2.CD_KSNSYA ");
                    sb.AppendLine("      , T2.CD_SKSIKINO ");
                    sb.AppendLine("      , T2.CD_KSNKINO ");
                    sb.AppendLine("   FROM TVWL229T T1 ");
                    sb.AppendLine("   LEFT JOIN TVWL226T T2 ");
                    sb.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                    sb.AppendLine("     AND T1.CD_KAOTUTI = T2.CD_KAOTUTI ");
                    sb.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sb.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                    sb.AppendLine("    AND T2.CD_TENPO = :CD_TENPO ");
                    sb.AppendLine("  ORDER BY ");
                    sb.AppendLine("        T1.CD_KAOHTT DESC ");
                    sb.AppendLine("      , T1.CD_KAOTUTI DESC ");

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_TENPO", tenpoCd);
                }

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 排他チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <returns>顔削除・非通知情報</returns>
        public DataTable ExclusiveCheck(string kaisyaCd, string tenpoCd, string searchType, string id)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                if (searchType == "0")
                {
                    sb.AppendLine("SELECT");
                    sb.AppendLine("  CD_KAOTUTI");
                    sb.AppendLine("  , CD_KAISYA");
                    sb.AppendLine("  , CD_TENPO");
                    sb.AppendLine("  , DT_KAOTUTI");
                    sb.AppendLine("  , CD_KAOTOROKU");
                    sb.AppendLine("  , MJ_SKAOIMG");
                    sb.AppendLine("  , MJ_LKAOIMG");
                    sb.AppendLine("  , KB_ZYOUTAI");
                    sb.AppendLine("  , DT_SAKUSEI");
                    sb.AppendLine("  , DT_KOSIN");
                    sb.AppendLine("  , CD_SKSISYA");
                    sb.AppendLine("  , CD_KSNSYA");
                    sb.AppendLine("  , CD_SKSIKINO");
                    sb.AppendLine("  , CD_KSNKINO");
                    sb.AppendLine("FROM");
                    sb.AppendLine("  TVWL226T");
                    sb.AppendLine("WHERE");
                    sb.AppendLine("   CD_HANBAITEN = :CD_HANBAITEN");
                    sb.AppendLine("  AND CD_KAOTUTI = :ID");
                    sb.AppendLine("  AND KB_ZYOUTAI = '9'");
                }
                else
                {
                    sb.AppendLine("SELECT");
                    sb.AppendLine("  CD_KAOHTT");
                    sb.AppendLine("  , CD_KAISYA");
                    sb.AppendLine("  , CD_TENPO");
                    sb.AppendLine("  , CD_KAOTUTI");
                    sb.AppendLine("  , CD_KAOTOROKU");
                    sb.AppendLine("  , DT_SAKUSEI");
                    sb.AppendLine("  , DT_KOSIN");
                    sb.AppendLine("  , CD_SKSISYA");
                    sb.AppendLine("  , CD_KSNSYA");
                    sb.AppendLine("  , CD_SKSIKINO");
                    sb.AppendLine("  , CD_KSNKINO");
                    sb.AppendLine("FROM");
                    sb.AppendLine("  TVWL229T");
                    sb.AppendLine("WHERE");
                    sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sb.AppendLine("  AND CD_KAOHTT = :ID");
                }

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":ID", id);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 顔通知履歴を更新する
        /// </summary>
        /// <param name="CdKaotuti">顔通知ID</param>
        /// <param name="KbZyoutai">状態区分</param>
        /// <returns>処理結果</returns>
        public int ResetDeleteFaceInfo(string CdKaotuti, string KbZyoutai)
        {
            int ret;

            try
            {
                DbCommand command = this.Connection.CreateCommand();

                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("UPDATE TVWL226T");
                sb.AppendLine("SET");
                sb.AppendLine("  KB_ZYOUTAI = :KB_ZYOUTAI");
                sb.AppendLine("  , DT_KOSIN = SYSDATE");
                sb.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                sb.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAOTUTI = :CD_KAOTUTI");

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", CdKaotuti);
                command.Add(":KB_ZYOUTAI", KbZyoutai);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            catch (Exception)
            {
                throw;
            }

            return ret;
        }

        /// <summary>
        /// 顔通知履歴を更新する
        /// </summary>
        /// <param name="CdKaotuti">顔通知ID</param>
        /// <returns>処理結果</returns>
        public int ResetNonNotifFaceInfo(string CdKaotuti)
        {
            int ret;

            try
            {
                DbCommand command = this.Connection.CreateCommand();

                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("UPDATE TVWL226T");
                sb.AppendLine("SET");
                sb.AppendLine("  KB_ZYOUTAI = :KB_ZYOUTAI");
                sb.AppendLine("  , DT_KOSIN = SYSDATE");
                sb.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                sb.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAOTUTI = :CD_KAOTUTI");
                sb.AppendLine("  AND KB_ZYOUTAI = '8'");
                sb.AppendLine("  AND TVWL226T.DT_KAOTUTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2");

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", CdKaotuti);
                command.Add(":KB_ZYOUTAI", "4");
                command.Add(":DT_KAOTUTI1", DateTime.Today);
                command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            catch (Exception)
            {
                throw;
            }

            return ret;
        }

        /// <summary>
        /// 顔認証非通知設定を削除する
        /// </summary>
        /// <param name="KaoTouHttId">非顔認証非通知ID</param>
        /// <returns>処理結果</returns>
        public int DeleteNonNotifFaceInfo(string KaoTouHttId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("DELETE");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL229T");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAOHTT = :CD_KAOHTT");
                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOHTT", KaoTouHttId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// おもてなし顧客を取得
        /// </summary>
        /// <param name="CdKaotouroku">顔登録ID</param>
        /// <returns>おもてなし顧客情報</returns>
        public DataTable GetOmotenashiKokyaku(decimal CdKaotouroku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(" SELECT * ");
                sb.AppendLine("   FROM TVWL010T ");
                sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sb.AppendLine("    AND CD_KAOTOROKU = :CD_KAOTOROKU ");

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTOROKU", CdKaotouroku);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        
        }
        #endregion
    }
}
