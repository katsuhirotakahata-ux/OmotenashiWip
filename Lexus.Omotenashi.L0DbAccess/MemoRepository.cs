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
    class MemoRepository : BaseRepository, IMemoRepository
    {
        #region コンストラクタ
        public MemoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド


        /// <summary>
        /// 申し送りリスト情報を更新
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        public int Remove(decimal rttId)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --申し送りリスト情報を更新 ");
            sb.AppendLine(" UPDATE TVWL022T                            ");
            sb.AppendLine("    SET CD_STATUS = :NEW_CD_STATUS,         ");
            sb.AppendLine("        DT_KOSIN = SYSDATE,                 ");
            sb.AppendLine("        CD_KSNSYA = :CD_KSNSYA,             ");
            sb.AppendLine("        CD_KSNKINO = :CD_KSNKINO            ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN              ");
            sb.AppendLine("    AND CD_RTT = :CD_RTT              ");
            sb.AppendLine("    AND CD_STATUS = :CD_STATUS              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":NEW_CD_STATUS", L0Constant.TVWL022TConst.CD_STATUS.Done);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":CD_STATUS", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);

                return ExecuteNonQuery(cmd);
            }
        }

        #endregion
    }
}
