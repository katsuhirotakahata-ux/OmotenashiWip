using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    public class IC9L30920Repository : BaseRepository, IIC9L30920Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30920Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// SMB予約IDに紐づくおもてなしの予約IDを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSmbYoyaku">SMB予約ID</param>
        /// <returns>予約ID</returns>
        public decimal? GetYoyakuIdBySmbYoyakuId(string cdKaisya, string cdTenpo, string cdSmbYoyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_YOYAKU");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND CD_SMBYOYAKU = :CD_SMBYOYAKU");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_SMBYOYAKU", cdSmbYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            return decimal.Parse(dt.Rows[0]["CD_YOYAKU"].ToString());
        }
        #endregion
    }
}
