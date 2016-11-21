using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class VisitorRepository : BaseRepository, IVisitorRepository
    {
        #region コンストラクタ
        public VisitorRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        public int UpdateVisitorDel(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --来店者情報登録_削除(AC9L30312) ");
            sb.AppendLine(" UPDATE TVWL310T L310T ");
            sb.AppendLine("    SET L310T.CD_CSTMR = (SELECT L225T.CD_CSTMR ");
            sb.AppendLine("                            FROM TVWL225T L225T ");
            sb.AppendLine("                           WHERE L225T.CD_RTT = :CD_RTT ");
            sb.AppendLine("                             AND L225T.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("                             AND L225T.CD_TENPO = :CD_TENPO) ");
            sb.AppendLine("  WHERE L310T.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND L310T.CD_TENPO = :CD_TENPO ");
            sb.AppendLine("    AND L310T.CD_RTT = :CD_RTT ");
            sb.AppendLine("    AND L310T.CD_CSTMR = :CD_CSTMR ");
            sb.AppendLine("    AND L310T.KB_RCHIP = :KB_RCHIP ");
            sb.AppendLine("    AND L310T.KB_DELETE = :KB_DELETE ");
            sb.AppendLine("    AND L310T.CD_RTT = (SELECT L225T.CD_RTT ");
            sb.AppendLine("                          FROM TVWL225T L225T ");
            sb.AppendLine("                         WHERE L225T.CD_RTT = :CD_RTT ");
            sb.AppendLine("                           AND L225T.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("                           AND L225T.CD_TENPO = :CD_TENPO); ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":CD_CSTMR", cstmrCd);
            cmd.Add(":CD_RCHIP", L3Constant.DB.KB_RCHIP.CHILD);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }
       
        #endregion
    }
}
