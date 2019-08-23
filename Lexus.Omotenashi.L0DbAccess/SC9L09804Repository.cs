using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09804_スタッフ登録データアクセス
    /// </summary>
    class SC9L09804Repository : BaseRepository, ISC9L09804Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09804Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        #region 取得
        /// <summary>
        /// 役職マスタより役職情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>役職情報</returns>
        public DataTable GetPostInfo(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL231M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        NU_DISPORDR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 社員情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>社員情報リスト</returns>
        public DataTable GetStaffList(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL224V T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_YAKUSYOKU IS NOT NULL ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.NO_GROUP ");
                sql.AppendLine("      , T1.NO_DISPODR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 社員情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>社員情報</returns>
        public DataTable GetStaffInfo(string cdKaisya, string cdTenpo, string cdSyain)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL224V T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain.PadRight(6));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 社員DB(ai21)より社員情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <returns>社員情報</returns>
        public DataTable GetSyainDb(string cdKaisya, string cdTenpo, string cdSyain)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TBV0214M@AI21J T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_SYAIN = :CD_SYAIN ");
                sql.AppendLine("    AND T1.CD_SYOZOTEN = :CD_SYOZOTEN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);
                command.Add(":CD_SYOZOTEN", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// スタッフマスタ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <returns>スタッフ情報</returns>
        public DataTable GetStaffDb(string cdKaisya, string cdSyain) 
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL222M T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        #endregion

        #region 作成/更新

        /// <summary>
        /// ダミーログインマスタの作成/更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <param name="kjSyainmei">社員名</param>
        /// <param name="mjPassWord">パスワード</param>
        /// <returns>処理結果件数</returns>
        public int CreateAndUpdateDummyLoginMaster(string cdKaisya, string cdTenpo, string cdHanbaiten, string mjPassWord, string cdSyain, string kjSyainmei)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL001M T1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT :CD_KAISYA AS CD_KAISYA ");
                sql.AppendLine("            , :CD_SYAIN AS CD_SYAIN ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("              T1.CD_KAISYA = T2.CD_KAISYA  ");
                sql.AppendLine("          AND T1.CD_SYAIN = T2.CD_SYAIN ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("          SET T1.KJ_SYAINMEI = :KJ_SYAINMEI ");
                sql.AppendLine("            , T1.DD_SAISINUP = SYSDATE ");
                // おもてなし-1158 sh.ka 2019/08/23 START
                sql.AppendLine("            , T1.CD_SYOZOTEN = :CD_SYOZOTEN ");
                // おもてなし-1158 sh.ka 2019/08/23 END
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("              CD_KAISYA ");
                sql.AppendLine("            , CD_SYAIN ");
                sql.AppendLine("            , KJ_SYAINMEI ");
                sql.AppendLine("            , CD_SYOZOTEN ");
                sql.AppendLine("            , CD_DEALER ");
                sql.AppendLine("            , MJ_PASSWORD ");
                sql.AppendLine("            , DD_SAISINUP ");
                sql.AppendLine("       ) ");
                sql.AppendLine("       VALUES( ");
                sql.AppendLine("              :CD_KAISYA ");
                sql.AppendLine("            , :CD_SYAIN ");
                sql.AppendLine("            , :KJ_SYAINMEI ");
                sql.AppendLine("            , :CD_SYOZOTEN ");
                sql.AppendLine("            , :CD_DEALER ");
                sql.AppendLine("            , :MJ_PASSWORD ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("       ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);
                command.Add(":KJ_SYAINMEI", kjSyainmei);
                command.Add(":CD_SYOZOTEN", cdTenpo);
                command.Add(":CD_DEALER", cdHanbaiten);
                command.Add(":MJ_PASSWORD", mjPassWord);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// スタッフ付加の作成/更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <param name="kjSyainmei">社員名</param>
        /// <param name="cdYakusyoku">役職コード</param>
        /// <param name="mjMail">メールアドレス</param>
        /// <param name="noGroup">グループID</param>
        /// <param name="noDispodr">表示順</param>
        /// <returns>処理結果件数</returns>
        public int CreateAndUpdateStaffAdditionalMaster(string cdKaisya, string cdTenpo, string cdSyain, string kjSyainmei, string cdYakusyoku, string mjMail, string noGroup, string noDispodr)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL223M T1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT :CD_KAISYA AS CD_KAISYA ");
                sql.AppendLine("            , :CD_TENPO AS CD_TENPO ");
                sql.AppendLine("            , :CD_SYAIN AS CD_SYAIN ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("              T1.CD_KAISYA = T2.CD_KAISYA  ");
                sql.AppendLine("          AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("          AND T1.CD_SYAIN = T2.CD_SYAIN ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("          SET T1.MJ_MAIL = :MJ_MAIL ");
                sql.AppendLine("            , T1.CD_YAKUSYOKU = :CD_YAKUSYOKU ");
                sql.AppendLine("            , T1.NO_DISPODR = :NO_DISPODR ");
                sql.AppendLine("            , T1.NO_GROUP = :NO_GROUP ");
                sql.AppendLine("            , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("            , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("            , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("              CD_KAISYA ");
                sql.AppendLine("            , CD_TENPO ");
                sql.AppendLine("            , CD_SYAIN ");
                sql.AppendLine("            , MJ_MAIL ");
                sql.AppendLine("            , CD_YAKUSYOKU ");
                sql.AppendLine("            , NO_DISPODR ");
                sql.AppendLine("            , NO_GROUP ");
                sql.AppendLine("            , DT_SAKUSEI ");
                sql.AppendLine("            , DT_KOSIN ");
                sql.AppendLine("            , CD_SKSISYA ");
                sql.AppendLine("            , CD_KSNSYA ");
                sql.AppendLine("            , CD_SKSIKINO ");
                sql.AppendLine("            , CD_KSNKINO ");
                sql.AppendLine("       ) ");
                sql.AppendLine("       VALUES( ");
                sql.AppendLine("              :CD_KAISYA ");
                sql.AppendLine("            , :CD_TENPO ");
                sql.AppendLine("            , :CD_SYAIN ");
                sql.AppendLine("            , :MJ_MAIL ");
                sql.AppendLine("            , :CD_YAKUSYOKU ");
                sql.AppendLine("            , :NO_DISPODR ");
                sql.AppendLine("            , :NO_GROUP ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , :CD_SKSISYA ");
                sql.AppendLine("            , :CD_KSNSYA ");
                sql.AppendLine("            , :CD_SKSIKINO ");
                sql.AppendLine("            , :CD_KSNKINO ");
                sql.AppendLine("       ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);
                command.Add(":MJ_MAIL", mjMail ?? string.Empty );
                command.Add(":CD_YAKUSYOKU", cdYakusyoku ?? string.Empty);
                command.Add(":NO_DISPODR", noDispodr ?? string.Empty);
                command.Add(":NO_GROUP", noGroup ?? string.Empty);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// スタッフマスタの作成/更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <param name="kjSyainmei">社員名</param>
        /// <returns>処理結果件数</returns>
        public int CreateAndUpdateStaffMaster(string cdKaisya, string cdTenpo, string cdSyain, string kjSyainmei)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL222M T1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT :CD_KAISYA AS CD_KAISYA ");
                sql.AppendLine("            , :CD_TENPO AS CD_TENPO ");
                sql.AppendLine("            , :CD_SYAIN AS CD_SYAIN ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("              T1.CD_KAISYA = T2.CD_KAISYA  ");
                sql.AppendLine("          AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("          AND T1.CD_SYAIN = T2.CD_SYAIN ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("          SET T1.KJ_SYAINMEI = :KJ_SYAINMEI ");
                sql.AppendLine("            , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("            , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("            , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("              CD_KAISYA ");
                sql.AppendLine("            , CD_TENPO ");
                sql.AppendLine("            , CD_SYAIN ");
                sql.AppendLine("            , KJ_SYAINMEI ");
                sql.AppendLine("            , DT_SAKUSEI ");
                sql.AppendLine("            , DT_KOSIN ");
                sql.AppendLine("            , CD_SKSISYA ");
                sql.AppendLine("            , CD_KSNSYA ");
                sql.AppendLine("            , CD_SKSIKINO ");
                sql.AppendLine("            , CD_KSNKINO ");
                sql.AppendLine("       ) ");
                sql.AppendLine("       VALUES( ");
                sql.AppendLine("              :CD_KAISYA ");
                sql.AppendLine("            , :CD_TENPO ");
                sql.AppendLine("            , :CD_SYAIN ");
                sql.AppendLine("            , :KJ_SYAINMEI ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , :CD_SKSISYA ");
                sql.AppendLine("            , :CD_KSNSYA ");
                sql.AppendLine("            , :CD_SKSIKINO ");
                sql.AppendLine("            , :CD_KSNKINO ");
                sql.AppendLine("       ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);
                command.Add(":KJ_SYAINMEI", kjSyainmei);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        #endregion

        #region 削除
        /// <summary>
        /// ダミーログインマスタの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <returns>処理結果件数</returns>
        public int DeleteDummyLoginMaster(string cdKaisya, string cdSyain, string cdTenpo)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL001M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");
                // おもてなし-1158 sh.ka 2019/08/23 START
                sql.AppendLine("    AND CD_SYOZOTEN = :CD_SYOZOTEN ");
                // おもてなし-1158 sh.ka 2019/08/23 END

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);
                // おもてなし-1158 sh.ka 2019/08/23 START
                command.Add(":CD_SYOZOTEN", cdTenpo);
                // おもてなし-1158 sh.ka 2019/08/23 END

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// スタッフマスタの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteStaffMaster(string cdKaisya, string cdTenpo, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL222M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// スタッフ付加の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteStaffAdditionalMaster(string cdKaisya, string cdTenpo, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL223M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        #endregion

        #endregion

        #region 非公開関数

        #endregion


    }
}
