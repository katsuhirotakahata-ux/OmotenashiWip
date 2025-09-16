using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// お客様表示名取得データアクセス
    /// </summary>
    public class GetCustomerDisplayNameRepository : BaseRepository, IGetCustomerDisplayNameRepository
    {
        #region コンストラクタ
        public GetCustomerDisplayNameRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// お客様名と予約IDを取得する
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>お客様名と予約ID</returns>
        public CustomerDisplayNameDTO GetCustomerDisplayName(decimal cstmrCd)
        {
            string sql =
                "SELECT TVWL010T.KN_OKYAKUSE "
              + "     , TVWL010T.KN_OKYAKUME "
              + "     , TVWL010T.KJ_OKYAKUM "
              + "     , (SELECT TVWL101T.CD_YOYAKU "
              + "          FROM TVWL101T "
              + "         WHERE TVWL101T.CD_HANBAITEN = TVWL010T.CD_HANBAITEN "
              + "           AND TVWL101T.CD_CSTMR = TVWL010T.CD_CSTMR "
              + "           AND (KB_DELETE IS NULL "
              + "            OR KB_DELETE = '0') "
              + "           AND ROWNUM = '1') "
              + "            AS CD_YOYAKU "
              + "  FROM TVWL010T "
              + " WHERE TVWL010T.CD_HANBAITEN = :CD_HANBAITEN "
              + "   AND TVWL010T.CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", cstmrCd);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new CustomerDisplayNameDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }
    }
}
