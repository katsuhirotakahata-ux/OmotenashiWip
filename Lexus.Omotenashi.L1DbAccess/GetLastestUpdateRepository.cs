using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess
{
    class GetLastestUpdateRepository : BaseRepository, IGetLastestUpdateRepository
    {
        #region 定数

        /// <summary>
        /// 共通設定：会社コード、店舗コード
        /// </summary>
        private const string COMMON_CD_KAISYA_TENPO = "*";

        #endregion

        #region コンストラクタ
        public GetLastestUpdateRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// SMBの最新更新日を抽出します。
        /// </summary>
        /// <returns>最新更新日</returns>
        public List<LastestUpdateDTO> GetLastestUpdate(string CD_Kaisya, string CD_Tenpo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" CD_KAISYA");
            sb.AppendLine(",CD_TENPO");
            sb.AppendLine(",CD_SRCSYS");
            sb.AppendLine(",DT_LASTUPDATE_FROM");
            sb.AppendLine(",DT_LASTUPDATE_TO");
            sb.AppendLine(" FROM TVWL102T ");
            sb.AppendLine(" WHERE CD_HANBAITEN=:CD_HANBAITEN");
            sb.AppendLine(" AND CD_KAISYA=:CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO=:CD_TENPO");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            // 検索結果が0件の場合は、nullを返す
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var lastestupdate = new List<LastestUpdateDTO>();
            CommonUtil.SetDTOListValueFromDataTable<LastestUpdateDTO>(lastestupdate, dt);
            return lastestupdate;
        }

        /// <summary>
        /// SMBの最新更新日を抽出します。(SMB専用)
        /// </summary>
        /// <returns>最新更新日</returns>
        public List<LastestUpdateDTO> GetLastestUpdate(List<string> searchCondition)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" CD_KAISYA");
            sb.AppendLine(",CD_TENPO");
            sb.AppendLine(",CD_SRCSYS");
            sb.AppendLine(",DT_LASTUPDATE_FROM");
            sb.AppendLine(",DT_LASTUPDATE_TO");
            sb.AppendLine(" FROM TVWL102T ");
            sb.AppendLine(" WHERE CD_HANBAITEN=:CD_HANBAITEN");
            if (searchCondition.Count > 0)
            {
                sb.AppendLine(" AND (CD_KAISYA, CD_TENPO) IN ((:CD_KAISYA, :CD_TENPO)," + string.Join(",", searchCondition) + ")");
            }
            else
            {
                sb.AppendLine(" AND CD_KAISYA=:CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO=:CD_TENPO");
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", COMMON_CD_KAISYA_TENPO.PadRight(2));
            command.Add(":CD_TENPO", COMMON_CD_KAISYA_TENPO.PadRight(3));
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            // 検索結果が0件の場合は、nullを返す
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var lastestupdate = new List<LastestUpdateDTO>();
            CommonUtil.SetDTOListValueFromDataTable<LastestUpdateDTO>(lastestupdate, dt);
            return lastestupdate;
        }

        #endregion
    }
}
