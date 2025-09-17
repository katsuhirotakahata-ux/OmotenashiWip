using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    ///  IC9L20153_その他ご用命情報取得IFのデータアクセスクラス
    /// </summary>
    class IC9L20153Repository : BaseRepository, IIC9L20153Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20153Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// その他ご用命情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>その他ご用命情報</returns>
        public DataTable GetGoyomeiMasterInfo(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_GOYOMEI");
                sb.AppendLine("  , MJ_TEXT");
                sb.AppendLine("  , MJ_VALUE");
                sb.AppendLine("  , CD_SORT");
                sb.AppendLine("  , MJ_SIYOU");
                sb.AppendLine("  , DT_SAKUSEI");
                sb.AppendLine("  , DT_KOSIN");
                sb.AppendLine("  , CD_SKSISYA");
                sb.AppendLine("  , CD_KSNSYA");
                sb.AppendLine("  , CD_SKSIKINO");
                sb.AppendLine("  , CD_KSNKINO");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL220M");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND TRIM(CD_TENPO) = TRIM(:CD_TENPO)");
                sb.AppendLine("  AND MJ_SIYOU = '1'/*1：使用する*/");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_SORT");
                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        #endregion
    }
}
