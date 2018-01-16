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
    /// SC9L09806_メモ設定データアクセス
    /// </summary>
    class SC9L09806Repository : BaseRepository, ISC9L09806Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09806Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 申し送り入力マスタよりメモ情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メモ情報リスト</returns>
        public DataTable GetMemoInfoList(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL025M T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_MOUSI <> :CD_MOUSI ");
                sql.AppendLine("    AND T1.MJ_SIYO = :MJ_SIYO ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.CD_SORT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_MOUSI", "90");
                command.Add(":MJ_SIYO", L0Constant.TVWL024MConst.MJ_SIYO.Use);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 申し送り入力マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteMemoMaster(string cdKaisya, string cdTenpo, string cdMousi)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL025M T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_MOUSI = :CD_MOUSI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_MOUSI", cdMousi.PadRight(2));

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 申し送りリストを更新(固定選択項目をフリー項目へ変更)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <returns>処理結果件数</returns>
        public int ChangeFreeItemMemoList(string cdKaisya, string cdTenpo, string cdMousi)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL022T T1 ");
                sql.AppendLine("    SET T1.CD_MOUSI = NULL ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_MOUSI = :CD_MOUSI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_MOUSI", cdMousi.PadRight(2));

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 申し送り入力マスタよりメモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <returns>ご用命情報</returns>
        public DataTable GetMemoInfo(string cdKaisya, string cdTenpo, string cdMousi)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL025M T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_MOUSI = :CD_MOUSI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_MOUSI", cdMousi.PadRight(2));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 申し送りコードを採番する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命コード</returns>
        public string GetMemoCode(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT MIN(T1.CD_MOUSI) + 1 AS CD_MOUSI ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine("        SELECT TO_NUMBER(CD_MOUSI) AS CD_MOUSI  ");
                sql.AppendLine("          FROM TVWL025M  ");
                sql.AppendLine("         WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  ");
                sql.AppendLine("         UNION ");
                sql.AppendLine("  ");
                sql.AppendLine("        SELECT 0 AS CD_MOUSI  ");
                sql.AppendLine("         FROM DUAL ");
                sql.AppendLine("   ) T1 ");
                sql.AppendLine("  WHERE NOT EXISTS ( ");
                sql.AppendLine("        SELECT * ");
                sql.AppendLine("          FROM TVWL025M T2 ");
                sql.AppendLine("         WHERE T2.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND T2.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("           AND TO_NUMBER(T2.CD_MOUSI) = (T1.CD_MOUSI + 1) ");
                sql.AppendLine("    ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            string cdMousi = dt.Rows[0]["CD_MOUSI"].ToString();
            return cdMousi.PadLeft(2, '0');
        }

        /// <summary>
        /// 申し送り入力マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        public int UpdateMemoMaster(string cdKaisya, string cdTenpo, string cdMousi, string mjValue, string cdSort)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL025M T1 ");
                sql.AppendLine("    SET T1.MJ_TEXT = :MJ_TEXT ");
                sql.AppendLine("      , T1.MJ_VALUE = :MJ_VALUE ");
                sql.AppendLine("      , T1.CD_SORT = :CD_SORT ");
                sql.AppendLine("      , T1.MJ_SIYO = :MJ_SIYO ");
                sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_MOUSI = :CD_MOUSI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":MJ_TEXT", mjValue);
                command.Add(":MJ_VALUE", mjValue);
                command.Add(":CD_SORT", cdSort);
                command.Add(":MJ_SIYO", L0Constant.TVWL025MConst.MJ_SIYO.Use);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_MOUSI", cdMousi.PadRight(2));

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 申し送り入力マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <param name="mjValue">登録文字列</param>
        /// <param name="cdSort">表示順</param>
        /// <returns>処理結果件数</returns>
        public int CreateMemoMaster(string cdKaisya, string cdTenpo, string cdMousi, string mjValue, string cdSort)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT  ");
                sql.AppendLine("   INTO TVWL025M ( ");
                sql.AppendLine("        CD_KAISYA ");
                sql.AppendLine("      , CD_TENPO ");
                sql.AppendLine("      , CD_MOUSI ");
                sql.AppendLine("      , MJ_TEXT ");
                sql.AppendLine("      , MJ_VALUE ");
                sql.AppendLine("      , CD_SORT ");
                sql.AppendLine("      , MJ_SIYO ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" VALUES ( ");
                sql.AppendLine("        :CD_KAISYA ");
                sql.AppendLine("      , :CD_TENPO ");
                sql.AppendLine("      , :CD_MOUSI ");
                sql.AppendLine("      , :MJ_TEXT ");
                sql.AppendLine("      , :MJ_VALUE ");
                sql.AppendLine("      , :CD_SORT ");
                sql.AppendLine("      , :MJ_SIYO ");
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
                command.Add(":CD_MOUSI", cdMousi.PadRight(2));
                command.Add(":MJ_TEXT", mjValue);
                command.Add(":MJ_VALUE", mjValue);
                command.Add(":CD_SORT", cdSort);
                command.Add(":MJ_SIYO", L0Constant.TVWL025MConst.MJ_SIYO.Use);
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
