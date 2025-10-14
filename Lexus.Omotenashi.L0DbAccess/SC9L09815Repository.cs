using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09815_その他目的データアクセス
    /// </summary>
    class SC9L09815Repository : BaseRepository, ISC9L09815Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09815Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// その他目的入力補助マスタよりその他目的情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>その他目的情報リスト</returns>
        public DataTable GetSonoteMokutekiInfoList(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL232M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.MJ_SIYOU = :MJ_SIYOU ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.CD_SORT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":MJ_SIYOU", L0Constant.TVWL232MConst.MJ_SIYOU.Use);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }
       
        /// <summary>
        /// その他目的入力補助マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteSonotaMokutekiMaster(string cdKaisya, string cdTenpo)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL232M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.MJ_SIYOU = :MJ_SIYOU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":MJ_SIYOU", L0Constant.TVWL232MConst.MJ_SIYOU.Use);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// その他目的コードを採番する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>その他目的コード</returns>
        public string GetCdSMokuteki(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT MIN(T1.CD_SMOKUTEKI) + 1 AS CD_SMOKUTEKI ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine("        SELECT TO_NUMBER(CD_SMOKUTEKI) AS CD_SMOKUTEKI  ");
                sql.AppendLine("          FROM TVWL232M  ");
                sql.AppendLine("         WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("           AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("         ");
                sql.AppendLine("         UNION ");
                sql.AppendLine("  ");
                sql.AppendLine("        SELECT 0 AS CD_SMOKUTEKI  ");
                sql.AppendLine("          FROM DUAL ");
                sql.AppendLine("   ) T1 ");
                sql.AppendLine("  WHERE NOT EXISTS ( ");
                sql.AppendLine("        SELECT * ");
                sql.AppendLine("          FROM TVWL232M T2 ");
                sql.AppendLine("         WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("           AND T2.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND T2.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("           AND TO_NUMBER(T2.CD_SMOKUTEKI) = (T1.CD_SMOKUTEKI + 1) ");
                sql.AppendLine("  ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            string cdGoyomei = dt.Rows[0]["CD_SMOKUTEKI"].ToString();
            return cdGoyomei.PadLeft(3, '0');
        }

        /// <summary>
        /// その他目的入力補助マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSMokuteki">その他目的コード</param>
        /// <param name="mjText">ボタン名称</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        public int CreateSonotaMokutekiMaster(string cdKaisya, string cdTenpo, string cdSMokuteki, string mjText, string mjValue, string cdSort)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT  ");
                sql.AppendLine("   INTO TVWL232M ( ");
                sql.AppendLine("        CD_HANBAITEN ");
                sql.AppendLine("      , CD_KAISYA ");
                sql.AppendLine("      , CD_TENPO ");
                sql.AppendLine("      , CD_SMOKUTEKI ");
                sql.AppendLine("      , MJ_TEXT ");
                sql.AppendLine("      , MJ_VALUE ");
                sql.AppendLine("      , CD_SORT ");
                sql.AppendLine("      , MJ_SIYOU ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine("   ) ");
                sql.AppendLine(" VALUES ( ");
                sql.AppendLine("        :CD_HANBAITEN ");
                sql.AppendLine("      , :CD_KAISYA ");
                sql.AppendLine("      , :CD_TENPO ");
                sql.AppendLine("      , :CD_SMOKUTEKI ");
                sql.AppendLine("      , :MJ_TEXT ");
                sql.AppendLine("      , :MJ_VALUE ");
                sql.AppendLine("      , :CD_SORT ");
                sql.AppendLine("      , :MJ_SIYOU ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine(" ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SMOKUTEKI", cdSMokuteki.PadRight(3));
                command.Add(":MJ_TEXT", mjText);
                command.Add(":MJ_VALUE", mjValue);
                command.Add(":CD_SORT", cdSort);
                command.Add(":MJ_SIYOU", L0Constant.TVWL232MConst.MJ_SIYOU.Use);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        #endregion

        #region 非公開関数

        #endregion


    }
}
