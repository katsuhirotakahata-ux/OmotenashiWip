using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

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
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        NU_DISPORDR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_YAKUSYOKU IS NOT NULL ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.CD_HANBAITEN ");
                sql.AppendLine("      , T1.NO_GROUP ");
                sql.AppendLine("      , T1.NO_DISPODR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain.PadRight(6));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// スタッフマスタViewより社員情報を取得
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
                sql.AppendLine("   FROM TVWL224V T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_SYAIN = :CD_SYAIN ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// ダミーログインマスタより社員情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <returns>社員情報</returns>
        public DataTable GetDummyLoginMaster(string cdKaisya, string cdSyain)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT *  ");
                sql.AppendLine("   FROM TVWL001M ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }
        public List<StaffViewDTO> GetStaffViewList(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT CD_SYAIN, KJ_SYAINMEI,MJ_YAKUSYOKU,SYAINSEIYAKU ");
                sql.AppendLine("   FROM TVWL224V  ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }
            List<StaffViewDTO> list = new List<StaffViewDTO>();
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }
            return list;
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
                sql.AppendLine("       SELECT :CD_HANBAITEN AS CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA AS CD_KAISYA ");
                sql.AppendLine("            , :CD_SYAIN AS CD_SYAIN ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("              T1.CD_HANBAITEN = T2.CD_HANBAITEN  ");
                sql.AppendLine("          AND T1.CD_KAISYA = T2.CD_KAISYA  ");
                sql.AppendLine("          AND T1.CD_SYAIN = T2.CD_SYAIN ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("          SET T1.CD_SYOZOTEN = :CD_SYOZOTEN ");
                sql.AppendLine("            , T1.CD_DEALER   = :CD_DEALER ");
                sql.AppendLine("            , T1.KJ_SYAINMEI = :KJ_SYAINMEI ");
                sql.AppendLine("            , T1.DD_SAISINUP = SYSDATE ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("              CD_HANBAITEN ");
                sql.AppendLine("            , CD_KAISYA ");
                sql.AppendLine("            , CD_SYAIN ");
                sql.AppendLine("            , KJ_SYAINMEI ");
                sql.AppendLine("            , CD_SYOZOTEN ");
                sql.AppendLine("            , CD_DEALER ");
                sql.AppendLine("            , MJ_PASSWORD ");
                sql.AppendLine("            , DD_SAISINUP ");
                sql.AppendLine("            , KB_LEAVE ");
                sql.AppendLine("       ) ");
                sql.AppendLine("       VALUES( ");
                sql.AppendLine("              :CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA ");
                sql.AppendLine("            , :CD_SYAIN ");
                sql.AppendLine("            , :KJ_SYAINMEI ");
                sql.AppendLine("            , :CD_SYOZOTEN ");
                sql.AppendLine("            , :CD_DEALER ");
                sql.AppendLine("            , :MJ_PASSWORD ");
                sql.AppendLine("            , SYSDATE ");
                sql.AppendLine("            , '0' ");
                sql.AppendLine("       ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("       SELECT :CD_HANBAITEN AS CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA AS CD_KAISYA ");
                sql.AppendLine("            , :CD_SYAIN AS CD_SYAIN ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("              T1.CD_HANBAITEN = T2.CD_HANBAITEN  ");
                sql.AppendLine("          AND T1.CD_KAISYA = T2.CD_KAISYA  ");
                sql.AppendLine("          AND T1.CD_SYAIN = T2.CD_SYAIN ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("          SET T1.MJ_MAIL = :MJ_MAIL ");
                sql.AppendLine("            , T1.CD_YAKUSYOKU = :CD_YAKUSYOKU ");
                sql.AppendLine("            , T1.NO_DISPODR = :NO_DISPODR ");
                sql.AppendLine("            , T1.NO_GROUP = :NO_GROUP ");
                sql.AppendLine("            , T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("            , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("            , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("            , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("              CD_HANBAITEN ");
                sql.AppendLine("            , CD_KAISYA ");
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
                sql.AppendLine("              :CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA ");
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("       SELECT :CD_HANBAITEN AS CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA AS CD_KAISYA ");
                sql.AppendLine("            , :CD_SYAIN AS CD_SYAIN ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("              T1.CD_HANBAITEN = T2.CD_HANBAITEN  ");
                sql.AppendLine("          AND T1.CD_KAISYA = T2.CD_KAISYA  ");
                sql.AppendLine("          AND T1.CD_SYAIN = T2.CD_SYAIN ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("          SET T1.KJ_SYAINMEI = :KJ_SYAINMEI ");
                sql.AppendLine("            , T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("            , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("            , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("            , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("              CD_HANBAITEN ");
                sql.AppendLine("            , CD_KAISYA ");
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
                sql.AppendLine("              :CD_HANBAITEN ");
                sql.AppendLine("            , :CD_KAISYA ");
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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

        /// <summary>
        /// スタッフ名表示を変更
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="syainseiYaku">担当営業</param>
        //public int UpdateStaffInfo()
        //{
        //    int ret = 0;
        //    try
        //    {
        //        using (DbCommand command = this.Connection.CreateCommand())
        //        {
        //            // SQL構築
        //            StringBuilder sql = new StringBuilder();
        //            sql.AppendLine(" CREATE OR REPLACE VIEW  TVWL224V AS ");
        //            sql.AppendLine("    ( SELECT ");
        //            sql.AppendLine("  M222.CD_KAISYA ");
        //            sql.AppendLine("  , M222.CD_TENPO ");
        //            sql.AppendLine(" , M222.CD_SYAIN ");
        //            sql.AppendLine(" , M222.KJ_SYAINMEI ");
        //            sql.AppendLine(" , M223.CD_YAKUSYOKU ");
        //            sql.AppendLine(" , M231.MJ_YAKUSYOKU");
        //            sql.AppendLine(" , M222.DD_TAISYOKU ");
        //            sql.AppendLine(" , M223.MJ_MAIL ");
        //            sql.AppendLine(" , M223.CD_PEASYAIN ");
        //            sql.AppendLine(" , M223.KB_KMAILUMU ");
        //            sql.AppendLine(" , M223.CD_VLAYOUT");
        //            sql.AppendLine(" , '1' KB_SAKUSEISYS ");
        //            sql.AppendLine(" , M223.NO_GROUP ");
        //            sql.AppendLine(" , M223.NO_DISPODR ");
        //            sql.AppendLine(" , CASE M003.MJ_SETVALUE");
        //            sql.AppendLine("    WHEN '1' THEN  REGEXP_REPLACE(M222.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
        //            sql.AppendLine("    WHEN '0' THEN REGEXP_REPLACE(M222.KJ_SYAINMEI , '　','')");
        //            sql.AppendLine("    ELSE  REGEXP_REPLACE(M222.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
        //            sql.AppendLine("   END SYAINSEIYAKU ");
        //            sql.AppendLine("  FROM TVWL222M M222");
        //            sql.AppendLine("  LEFT JOIN  TVWL223M M223");
        //            sql.AppendLine("  ON  M222.CD_KAISYA = M223.CD_KAISYA");
        //            sql.AppendLine("  AND M222.CD_SYAIN = M223.CD_SYAIN ");
        //            sql.AppendLine("  LEFT JOIN  TVWL003M M003");
        //            sql.AppendLine("  ON M223.CD_KAISYA = M003.CD_KAISYA");
        //            sql.AppendLine("  AND M223.CD_TENPO  = M003.CD_TENPO");
        //            sql.AppendLine("  LEFT JOIN  TVWL231M M231");
        //            sql.AppendLine("  ON  M223.CD_KAISYA = M231.CD_KAISYA");
        //            sql.AppendLine("   AND M223.CD_TENPO  = M231.CD_TENPO");
        //            sql.AppendLine("   AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU");
        //            sql.AppendLine("  WHERE M003.CD_SETTING='0049'");
        //            sql.AppendLine("  UNION ALL");
        //            sql.AppendLine("  SELECT AJ214.CD_KAISYA");
        //            sql.AppendLine("    , AJ214.CD_SYOZOTEN");
        //            sql.AppendLine("    , AJ214.CD_SYAIN");
        //            sql.AppendLine("    , AJ214.KJ_SYAINMEI");
        //            sql.AppendLine("    , M223.CD_YAKUSYOKU");
        //            sql.AppendLine("    , M231.MJ_YAKUSYOKU");
        //            sql.AppendLine("    , AJ214.DD_TAISYOKU");
        //            sql.AppendLine("    , M223.MJ_MAIL");
        //            sql.AppendLine("    , M223.CD_PEASYAIN");
        //            sql.AppendLine("    , M223.KB_KMAILUMU");
        //            sql.AppendLine("    , M223.CD_VLAYOUT");
        //            sql.AppendLine("    , '0' KB_SAKUSEISYS");
        //            sql.AppendLine("    , M223.NO_GROUP");
        //            sql.AppendLine("    , M223.NO_DISPODR");
        //            sql.AppendLine(" , CASE M003.MJ_SETVALUE");
        //            sql.AppendLine("    WHEN '1' THEN  REGEXP_REPLACE(AJ214.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
        //            sql.AppendLine("    WHEN '0' THEN REGEXP_REPLACE(AJ214.KJ_SYAINMEI , '　','')");
        //            sql.AppendLine("    ELSE  REGEXP_REPLACE(AJ214.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
        //            sql.AppendLine("   END SYAINSEIYAKU ");
        //            sql.AppendLine("    FROM  TVWL244S AJ214");
        //            sql.AppendLine("  LEFT JOIN  TVWL223M M223");
        //            sql.AppendLine("  ON  AJ214.CD_KAISYA = M223.CD_KAISYA");
        //            sql.AppendLine("  AND AJ214.CD_SYAIN = M223.CD_SYAIN");
        //            sql.AppendLine("  LEFT JOIN  TVWL231M M231");
        //            sql.AppendLine("  ON  M223.CD_KAISYA = M231.CD_KAISYA");
        //            sql.AppendLine("  AND M223.CD_TENPO  = M231.CD_TENPO");
        //            sql.AppendLine("  AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU");
        //            sql.AppendLine("  LEFT JOIN  TVWL003M M003");
        //            sql.AppendLine("  ON M231.CD_KAISYA = M003.CD_KAISYA");
        //            sql.AppendLine("  AND M231.CD_TENPO  = M003.CD_TENPO");
        //            sql.AppendLine("  WHERE M003.CD_SETTING='0049')");
        //            command.CommandText = sql.ToString();

        //            // パラメータ構築
        //            ret = this.ExecuteNonQuery(command);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new ApplicationException("TVWL224V Update Error", ex);
        //    }

        //    return ret;
        //}
        #endregion

        #region 削除
        /// <summary>
        /// ダミーログインマスタの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteDummyLoginMaster(string cdKaisya, string cdTenpo, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL001M ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_SYOZOTEN = :CD_SYOZOTEN ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYOZOTEN", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);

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
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// スタッフスケジュールの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteStaffScheduleMaster(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL317T ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_HANBAITEN", cdHanbaiten);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// AppleWatch顧客詳細並び順マスタの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteCustomerDetailAppleWatchMaster(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL047M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_HANBAITEN", cdHanbaiten);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteGateCameraWatchDisplaySelection(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL230T ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_HANBAITEN", cdHanbaiten);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 店内エリア別ウォッチ表示選択の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteInStoreAreaWatchDisplaySelection(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL319T ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_HANBAITEN", cdHanbaiten);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteWorkNotificationWatchDisplaySelection(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL320T ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_HANBAITEN", cdHanbaiten);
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
