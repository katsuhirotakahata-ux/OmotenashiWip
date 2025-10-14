using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09801_マスタメンテメニューデータアクセス
    /// </summary>
    class SC9L09801Repository : BaseRepository, ISC9L09801Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09801Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// マスタメンテメニューを取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public DataTable GetMasterMaintMenu(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT KJ_MNITEM ");
                sql.AppendLine("      , MJ_URL ");
                sql.AppendLine(" FROM TVWL031M ");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine(" ORDER BY NO_DISPODR ");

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

        #region 非公開関数

        #endregion
    }
}
