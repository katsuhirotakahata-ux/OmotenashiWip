using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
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
    public class OC9L00214Repository : BaseRepository, IOC9L00214Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public OC9L00214Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 作業状況を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        public OC9L00214DTO GetCustomerDetailsWorkStatus(string cdKaisya, string cdTenpo, decimal cdRtt)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("   -- 作業状況取得(OC9L00214) ");
            sb.AppendLine("   SELECT CASE WHEN L225T.CD_UKEST = :RECEPTION_COMPLETE AND L225T.MJ_UMOKUTEKI IS NOT NULL THEN L225T.MJ_UMOKUTEKI ");
            sb.AppendLine("               ELSE L225T.MJ_RTMOKUTEKI");
            sb.AppendLine("               END  AS MJ_UMOKUTEKI -- 来店目的 ");
            sb.AppendLine("        , L225T.CD_UMOKUTEKI    -- 来店目的 ");
            sb.AppendLine("        , L105M.MJ_NYUSYUKKO    -- 入出庫区分        ");
            sb.AppendLine("        , L224V.KJ_SYAINMEI     -- 応対SC - 社員名   ");
            sb.AppendLine("        , CASE WHEN L225T.CD_UKEST = :RECEPTION_COMPLETE ");
            sb.AppendLine("                AND L225T.KB_UMATIGAISYUTU = '1'         ");
            sb.AppendLine("                AND L225T.DD_UMODORI IS NOT NULL         ");
            sb.AppendLine("                AND L225T.TM_UMODORI IS NOT NULL THEN L225T.DD_UMODORI  ");
            sb.AppendLine("          ELSE L101T.DD_HKYOTEI  ");
            sb.AppendLine("          END AS DD_UMODORI  ");
            sb.AppendLine("        , CASE WHEN L225T.CD_UKEST = :RECEPTION_COMPLETE  ");
            sb.AppendLine("                AND L225T.KB_UMATIGAISYUTU = '1'         ");
            sb.AppendLine("                AND L225T.DD_UMODORI IS NOT NULL ");
            sb.AppendLine("                AND L225T.TM_UMODORI IS NOT NULL THEN L225T.TM_UMODORI  ");
            sb.AppendLine("          ELSE L101T.TM_HKYOTEI  ");
            sb.AppendLine("          END AS TM_UMODORI  ");
            sb.AppendLine("        , L101T.MJ_DAISYAME     -- 代車車名 ");
            sb.AppendLine("        , ''                    -- 代車登録ＮＯ陸支名称 ");
            sb.AppendLine("        , ''                    -- 代車登録ＮＯ車種区分 ");
            sb.AppendLine("        , ''                    -- 代車登録ＮＯ業態コード ");
            sb.AppendLine("        , ''                    -- 代車登録ＮＯ整理番号 ");
            sb.AppendLine("        , L306T.CD_STTSWORK ");
            sb.AppendLine("     FROM TVWL225T L225T ");
            sb.AppendLine("LEFT JOIN TVWL101T L101T ");
            sb.AppendLine("       ON L225T.CD_YOYAKU    = L101T.CD_YOYAKU ");
            sb.AppendLine("LEFT JOIN TVWL224V L224V ");
            sb.AppendLine("       ON L225T.CD_KAISYA    = L224V.CD_KAISYA ");
            sb.AppendLine("      AND L225T.CD_TENPO     = L224V.CD_TENPO ");
            sb.AppendLine("      AND L225T.CD_OUTAISC   = L224V.CD_SYAIN ");
            sb.AppendLine("LEFT JOIN TVWL105M L105M ");
            sb.AppendLine("       ON L105M.CD_NYUSYUKKO = L101T.CD_NYUSYUKKO ");
            sb.AppendLine("      AND L105M.CD_KAISYA    = L225T.CD_KAISYA ");
            sb.AppendLine("      AND L105M.CD_TENPO     = L225T.CD_TENPO ");
            sb.AppendLine("LEFT JOIN TVWL306T L306T ");
            sb.AppendLine("       ON L306T.CD_KAISYA    = L225T.CD_KAISYA ");
            sb.AppendLine("      AND L306T.CD_VCL       = L225T.CD_VCL ");
            sb.AppendLine("      AND L306T.CD_RTT       = L225T.CD_RTT ");
            sb.AppendLine("  WHERE ");
            sb.AppendLine("          L225T.CD_KAISYA    = :CD_KAISYA");
            sb.AppendLine("      AND L225T.CD_TENPO     = :CD_TENPO");
            sb.AppendLine("      AND L225T.CD_RTT       = :CD_RTT");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_RTT", cdRtt);
            command.Add(":RECEPTION_COMPLETE", L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var data = new OC9L00214DTO();
            CommonUtil.SetDTOValueFromDataTable(data, dt);
            return data;
        }

    }
}
