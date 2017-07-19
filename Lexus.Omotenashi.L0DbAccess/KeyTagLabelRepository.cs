using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class KeyTagLabelRepository : BaseRepository, IKeyTagLabelRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public KeyTagLabelRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 鍵タグラベル情報を取得します。
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public KeyTagDTO GetKagiTag(decimal rttCd)
        {
            string sql =
                "SELECT CD_RTT, FG_NEW, KB_RTT, CD_UKEST, CD_UMOKUTEKI, "
              + "KJ_OKYAKUM, KJ_SIYOM, MJ_SYASYU, NO_NOSEIRI, MJ_RTMOKUTEKI, KB_UMATIGAISYUTU, DT_KENTI, DD_UMODORI, TM_UMODORI, MJ_RYUUI, MJ_SNTAGYME "
              + "FROM TVWL240V "
              + "WHERE CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_RTT", rttCd);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new KeyTagDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }
    }
}
