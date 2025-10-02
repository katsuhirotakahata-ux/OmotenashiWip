using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// IC9L09902_eケアウォーニング通知データアクセスクラス
    /// </summary>
    class IC9L09902Repository : BaseRepository, IIC9L09902Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L09902Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 会社コードDBを検索します
        /// </summary>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>会社コードDB</returns>
        public DataTable GetKaisyaCodeDb(string cdHanbaiten)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_KAISYA ");
                sql.AppendLine("   FROM TBV0200M@AI21J T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITN = :CD_HANBAITN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITN", cdHanbaiten.PadRight(5, ' '));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// eケアウォーニング通知履歴を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoukyu">要求No</param>
        /// <param name="dtTuti">前回通知日時</param>
        /// <returns>eケアウォーニング通知履歴</returns>
        public DataTable GetECareWarningRireki(string cdKaisya, string cdTenpo, string cdYoukyu, string dtTuti)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_KAISYA ");
                sql.AppendLine("      , T1.CD_TENPO ");
                sql.AppendLine("      , T1.NO_YOUKYU ");
                sql.AppendLine("      , T1.DT_TUTI ");
                sql.AppendLine("   FROM TVWL036T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.NO_YOUKYU = :NO_YOUKYU ");
                sql.AppendLine("    AND T1.DT_TUTI > TO_DATE(:DT_TUTI, 'YYYY/MM/DD HH24:MI:SS') ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya.PadRight(2, ' '));
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                command.Add(":NO_YOUKYU", cdYoukyu.PadRight(12, ' '));
                command.Add(":DT_TUTI", dtTuti);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 担当営業取得を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNoRikusi">登録No陸支コード</param>
        /// <param name="cdNoSyasyu">登録No車種区分</param>
        /// <param name="cdNoGyotai">登録No業態コード</param>
        /// <param name="cdNoSeiri">登録No整理番号</param>
        /// <returns>担当営業情報</returns>
        public DataTable GetTantoEigyo(string cdKaisya, string cdNoRikusi, string cdNoSyasyu, string cdNoGyotai, string cdNoSeiri)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T2.CD_HANSTAFF ");
                sql.AppendLine("      , T3.KJ_SYAINMEI ");
                sql.AppendLine("   FROM TBAZ017M T1 ");
                sql.AppendLine("  INNER JOIN ");
                sql.AppendLine("        TBAZ018M T2 ");
                sql.AppendLine("     ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("    AND T2.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("    AND T2.CD_OKYAKU = T1.CD_OKYAKU ");
                sql.AppendLine("    AND T2.CD_NORIKUSI = T1.CD_NORIKUSI ");
                sql.AppendLine("    AND T2.KB_NOSYASYU = T1.KB_NOSYASYU ");
                sql.AppendLine("    AND T2.CD_NOGYOTAI = T1.CD_NOGYOTAI ");
                sql.AppendLine("    AND T2.NO_NOSEIRI = T1.NO_NOSEIRI ");
                sql.AppendLine("  INNER JOIN ");
                sql.AppendLine("        TBV0214M T3 ");
                sql.AppendLine("     ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T3.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T3.CD_SYAIN = T2.CD_HANSTAFF ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_NORIKUSI = :CD_NORIKUSI ");
                sql.AppendLine("    AND T1.KB_NOSYASYU = :KB_NOSYASYU ");
                sql.AppendLine("    AND T1.CD_NOGYOTAI = :CD_NOGYOTAI ");
                sql.AppendLine("    AND T1.NO_NOSEIRI  = :NO_NOSEIRI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);


                // 登録NO陸支名称(右全角スペース埋め)
                string keyRikusimKj = cdNoRikusi.PadRight(5);
                command.Add(":CD_NORIKUSI", keyRikusimKj);

                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = cdNoSyasyu.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);

                command.Add(":CD_NOGYOTAI", cdNoGyotai);

                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = cdNoSeiri.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// eケアウォーニング通知履歴を作成/更新します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoukyu">要求No</param>
        /// <returns>処理件数</returns>
        public int CreateOrUpdateECareWarningRireki(string cdKaisya, string cdTenpo, string cdYoukyu)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL036T T1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT :CD_HANBAITEN AS CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA AS CD_KAISYA ");
                sql.AppendLine("            , :CD_TENPO AS CD_TENPO ");
                sql.AppendLine("            , :NO_YOUKYU AS NO_YOUKYU ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("           T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("       AND T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("       AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("       AND T1.NO_YOUKYU = T2.NO_YOUKYU ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("          SET T1.DT_TUTI = SYSDATE ");
                sql.AppendLine("            , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("            , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("            , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("              CD_HANBAITEN ");
                sql.AppendLine("            , CD_KAISYA ");
                sql.AppendLine("            , CD_TENPO ");
                sql.AppendLine("            , NO_YOUKYU ");
                sql.AppendLine("            , DT_TUTI ");
                sql.AppendLine("            , DT_SAKUSEI ");
                sql.AppendLine("            , DT_KOSIN ");
                sql.AppendLine("            , CD_SKSISYA ");
                sql.AppendLine("            , CD_KSNSYA ");
                sql.AppendLine("            , CD_SKSIKINO ");
                sql.AppendLine("            , CD_KSNKINO ");
                sql.AppendLine("       ) ");
                sql.AppendLine("       VALUES( ");
                sql.AppendLine("              :CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA ");
                sql.AppendLine("            , :CD_TENPO ");
                sql.AppendLine("            , :NO_YOUKYU ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , :CD_SKSISYA ");
                sql.AppendLine("            , :CD_KSNSYA ");
                sql.AppendLine("            , :CD_SKSIKINO ");
                sql.AppendLine("            , :CD_KSNKINO ");
                sql.AppendLine("       ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":NO_YOUKYU", cdYoukyu);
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
