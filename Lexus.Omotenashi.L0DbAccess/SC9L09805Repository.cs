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
    /// SC9L09805_ご用命設定データアクセス
    /// </summary>
    class SC9L09805Repository : BaseRepository, ISC9L09805Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09805Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// ご用命入力補助マスタよりご用命情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命情報リスト</returns>
        public DataTable GetGoyoumeiInfoList(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL220M T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.MJ_SIYOU = :MJ_SIYOU ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.CD_SORT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":MJ_SIYOU", L0Constant.TVWL220MConst.MJ_SIYOU.Use);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }
       
        /// <summary>
        /// ご用命入力補助マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteGoyoumeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL220M T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GOYOMEI = :CD_GOYOMEI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_GOYOMEI", cdGoyomei.PadRight(3));

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// ご用命リストを更新(固定選択項目をフリー項目へ変更)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <returns>処理結果件数</returns>
        public int ChangeFreeItemGoyoumeiList(string cdKaisya, string cdTenpo, string cdGoyomei)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL021T T1 ");
                sql.AppendLine("    SET T1.CD_GOYOMEI = NULL ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GOYOMEI = :CD_GOYOMEI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_GOYOMEI", cdGoyomei.PadRight(3));
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// ご用命入力補助マスタよりご用命情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <returns>ご用命情報</returns>
        public DataTable GetGoyoumeiInfo(string cdKaisya, string cdTenpo, string cdGoyomei)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL220M T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GOYOMEI = :CD_GOYOMEI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_GOYOMEI", cdGoyomei.PadRight(3));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// ご用命コードを採番する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命コード</returns>
        public string GetGoyoumeiCode(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT MIN(T1.CD_GOYOMEI) + 1 AS CD_GOYOMEI ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine("        SELECT TO_NUMBER(CD_GOYOMEI) AS CD_GOYOMEI  ");
                sql.AppendLine("          FROM TVWL220M  ");
                sql.AppendLine("         WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("         ");
                sql.AppendLine("         UNION ");
                sql.AppendLine("  ");
                sql.AppendLine("        SELECT 0 AS CD_GOYOMEI  ");
                sql.AppendLine("          FROM DUAL ");
                sql.AppendLine("   ) T1 ");
                sql.AppendLine("  WHERE NOT EXISTS ( ");
                sql.AppendLine("        SELECT * ");
                sql.AppendLine("          FROM TVWL220M T2 ");
                sql.AppendLine("         WHERE T2.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND T2.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("           AND TO_NUMBER(T2.CD_GOYOMEI) = (T1.CD_GOYOMEI + 1) ");
                sql.AppendLine("  ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            string cdGoyomei = dt.Rows[0]["CD_GOYOMEI"].ToString();
            return cdGoyomei.PadLeft(3, '0');
        }

        /// <summary>
        /// ご用命入力補助マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        public int UpdateGoyoumeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei, string mjValue, string cdSort)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL220M T1 ");
                sql.AppendLine("    SET T1.MJ_TEXT = :MJ_TEXT ");
                sql.AppendLine("      , T1.MJ_VALUE = :MJ_VALUE ");
                sql.AppendLine("      , T1.CD_SORT = :CD_SORT ");
                sql.AppendLine("      , T1.MJ_SIYOU = :MJ_SIYOU ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GOYOMEI = :CD_GOYOMEI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":MJ_TEXT", mjValue);
                command.Add(":MJ_VALUE", mjValue);
                command.Add(":CD_SORT", cdSort);
                command.Add(":MJ_SIYOU", L0Constant.TVWL220MConst.MJ_SIYOU.Use);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_GOYOMEI", cdGoyomei.PadRight(3));

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// ご用命入力補助マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        public int CreateGoyoumeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei, string mjValue, string cdSort)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT  ");
                sql.AppendLine("   INTO TVWL220M ( ");
                sql.AppendLine("        CD_KAISYA ");
                sql.AppendLine("      , CD_TENPO ");
                sql.AppendLine("      , CD_GOYOMEI ");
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
                sql.AppendLine("        :CD_KAISYA ");
                sql.AppendLine("      , :CD_TENPO ");
                sql.AppendLine("      , :CD_GOYOMEI ");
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
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_GOYOMEI", cdGoyomei.PadRight(3));
                command.Add(":MJ_TEXT", mjValue);
                command.Add(":MJ_VALUE", mjValue);
                command.Add(":CD_SORT", cdSort);
                command.Add(":MJ_SIYOU", L0Constant.TVWL220MConst.MJ_SIYOU.Use);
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
