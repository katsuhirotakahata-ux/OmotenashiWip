using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09802_表示時間設定データアクセス
    /// </summary>
    class SC9L09802Repository : BaseRepository, ISC9L09802Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09802Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        #region 取得

        /// <summary>
        /// 設定値一覧情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>設定値一覧</returns>
        public DataTable GetSettingListInfo(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL003M T1 ");
                sql.AppendLine("  INNER JOIN TVWL032M T2 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GMBLOCK = T2.CD_GMBLOCK ");
                sql.AppendLine("    AND T1.CD_SETTING = T2.CD_SETTING ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  ORDER BY T2.NO_DISPODR ");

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

        #endregion

        #region 更新

        /// <summary>
        /// 設定値マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGmblock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="mjSetvalue">設定値名称</param>
        /// <returns>処理結果件数</returns>
        public int UpdateSettingMaster(string cdKaisya, string cdTenpo, string cdGmblock, string cdSetting, string mjSetvalue)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL003M T1 ");
                sql.AppendLine(" SET T1.MJ_SETVALUE = :MJ_SETVALUE ");
                sql.AppendLine("   , T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("   , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("   , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("   AND T1.CD_GMBLOCK = :CD_GMBLOCK ");
                sql.AppendLine("   AND T1.CD_SETTING = :CD_SETTING ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_GMBLOCK", cdGmblock);
                command.Add(":CD_SETTING", cdSetting);
                command.Add(":MJ_SETVALUE", mjSetvalue);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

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
