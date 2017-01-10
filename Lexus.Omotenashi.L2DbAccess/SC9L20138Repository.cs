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
    /// SC9L20138_スタッフ連絡先管理画面のデータアクセスクラス
    /// </summary>
    class SC9L20138Repository : BaseRepository, ISC9L20138Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20138Repository(BaseDbAccessContext context)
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
        /// <param name="name">氏名</param>
        /// <returns>スタッフ情報</returns>
        public DataTable GetStaffInfoList(string kaisyaCd, string tenpoCd, string name)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_SYAIN");
                sb.AppendLine("  , KJ_SYAINMEI");
                sb.AppendLine("  , CD_YAKUSYOKU");
                sb.AppendLine("  , MJ_YAKUSYOKU");
                sb.AppendLine("  , DD_TAISYOKU");
                sb.AppendLine("  , MJ_MAIL");
                sb.AppendLine("  , CD_PEASYAIN");
                sb.AppendLine("  , KB_KMAILUMU");
                sb.AppendLine("  , CD_VLAYOUT");
                sb.AppendLine("  , KB_SAKUSEISYS");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL224V");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  and CD_TENPO = :CD_TENPO");
                if (!string.IsNullOrEmpty(name))
                {
                    sb.AppendLine("  and KJ_SYAINMEI LIKE '%" + name + "%'");
                }
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_SYAIN");

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 役職リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>スタッフ情報</returns>
        public DataTable GetYakuSyokuList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_YAKUSYOKU AS CD");
                sb.AppendLine("  , MJ_YAKUSYOKU AS VALUE");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL231M");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  and CD_TENPO = :CD_TENPO");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  NU_DISPORDR");

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// ペアSCリストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>スタッフ情報</returns>
        public DataTable GetPeaSyainList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_SYAIN AS CD");
                sb.AppendLine("  , KJ_SYAINMEI AS VALUE");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL224V");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  and CD_TENPO = :CD_TENPO");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_SYAIN");

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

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
                    sb.AppendLine("   CD_KAOTUTI = :ID");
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
                    sb.AppendLine("  CD_KAOHTT = :ID");
                }

                command.CommandText = sb.ToString();

                // パラメータ構築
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
                sb.AppendLine("  CD_KAOTUTI = :CD_KAOTUTI");

                command.CommandText = sb.ToString();

                // パラメータ構築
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
        /// スタッフマスタを更新する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <param name="mjMail">ﾒｰﾙｱﾄﾞﾚｽ</param>
        /// <param name="cdPeasyain">ペア社員</param>
        /// <param name="cdYakusyoku">役職</param>
        /// <param name="kbKmailumu">休日メール送信有無区分</param>
        /// <returns>処理結果</returns>
        public int UpdateStaffInfo(string kaisyaCd, string tenpoCd, string syainCd, string mjMail, string cdPeasyain, string cdYakusyoku, string kbKmailumu)
        {
            int ret;

            try
            {
                DbCommand command = this.Connection.CreateCommand();

                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("UPDATE TVWL223M");
                sb.AppendLine("SET");
                sb.AppendLine("   DT_KOSIN = SYSDATE");
                sb.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                sb.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                if (!string.IsNullOrEmpty(mjMail))
                {
                    sb.AppendLine("  , MJ_MAIL = :MJ_MAIL");
                    command.Add(":MJ_MAIL", mjMail);
                }
                if (!string.IsNullOrEmpty(cdPeasyain))
                {
                    sb.AppendLine("  , CD_PEASYAIN = :CD_PEASYAIN");
                    command.Add(":CD_PEASYAIN", cdPeasyain);
                }
                if (!string.IsNullOrEmpty(cdYakusyoku))
                {
                    sb.AppendLine("  , CD_YAKUSYOKU = :CD_YAKUSYOKU");
                    command.Add(":CD_YAKUSYOKU", cdYakusyoku);
                }
                if (!string.IsNullOrEmpty(kbKmailumu))
                {
                    sb.AppendLine("  , KB_KMAILUMU = :KB_KMAILUMU");
                    command.Add(":KB_KMAILUMU", kbKmailumu);
                }
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  and CD_TENPO = :CD_TENPO");
                sb.AppendLine("  and CD_SYAIN = :CD_SYAIN");

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", syainCd);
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

        #endregion
    }
}
