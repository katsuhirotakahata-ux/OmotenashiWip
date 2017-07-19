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
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        public int Remove(string kaisyaCd, string tenpoCd, decimal vclCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --申し送りリスト情報を更新 ");
            sb.AppendLine(" UPDATE TVWL022T                            ");
            sb.AppendLine("    SET CD_STATUS = :NEW_CD_STATUS,         ");
            sb.AppendLine("        DT_KOSIN = SYSDATE,                 ");
            sb.AppendLine("        CD_KSNSYA = :CD_KSNSYA,             ");
            sb.AppendLine("        CD_KSNKINO = :CD_KSNKINO            ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA              ");
            sb.AppendLine("    AND CD_TENPO = :CD_TENPO                ");
            sb.AppendLine("    AND CD_VCL = :CD_VCL                    ");
            sb.AppendLine("    AND CD_CSTMR   = :CD_CSTMR              ");
            sb.AppendLine("    AND CD_STATUS = :CD_STATUS              ");
            sb.AppendLine("    AND KB_TUTI = :KB_TUTI                  ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":NEW_CD_STATUS", L0Constant.TVWL022TConst.CD_STATUS.Done);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_STATUS", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
                cmd.Add(":KB_TUTI", L0Constant.TVWL022TConst.KB_TUTI.OnlyThisTime);

                return ExecuteNonQuery(cmd);
            }
        }

        #endregion
    }
}
