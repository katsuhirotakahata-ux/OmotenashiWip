using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class VehicleConditionRepository : BaseRepository, IVehicleConditionRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleConditionRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        public enum ResevCancelDiv
        {
            WashNo,
            cdYoyaku,
            rttId
        }
        #endregion

        #region 来店情報取得
        /// <summary>
        /// 作業進捗予実の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="mokutekiCd"></param>
        /// <returns></returns>
        public WorkSequence_DTO GetWorkSequence(string kaisyaCd, string tenpoCd, decimal rttCd, string mokutekiCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine(" SELECT                               ");
                sb.AppendLine("     L240V.CD_UMOKUTEKI               ");
                sb.AppendLine("   , L240V.DT_YOYAKU                  ");
                sb.AppendLine("   , L240V.TM_YOTEI                   ");
                sb.AppendLine("   , L101T.DD_SGYOST                  ");
                sb.AppendLine("   , L101T.TM_SGYOST                  ");
                sb.AppendLine("   , L101T.DD_SGYOED                  ");
                sb.AppendLine("   , L101T.TM_SGYOED                  ");
                sb.AppendLine("   , L240V.DD_HKYOTEI                 ");
                sb.AppendLine("   , L240V.TM_HKYOTEI                 ");
                sb.AppendLine("   , L315T.DD_WASHPLAN                ");
                sb.AppendLine("   , L315T.DT_WORKCOMP                ");
                sb.AppendLine("   , L240V.DT_KENTI                   ");
                sb.AppendLine("   , L313T.CD_MAINTSTAT               ");
                sb.AppendLine("   , L313T.DT_MAINTST                 ");
                sb.AppendLine("   , L313T.DT_MAINTED                 ");
                sb.AppendLine("   , L313T.CD_WASHSTAT                ");
                sb.AppendLine("   , L313T.DT_WASHST                  ");
                sb.AppendLine("   , L313T.CD_WIPESTAT                ");
                sb.AppendLine("   , L313T.DT_WIPEST                  ");
                sb.AppendLine("   , L313T.DT_WIPEED                  ");
                sb.AppendLine("   , L240V.DT_TAITEN                  ");
                sb.AppendLine("   FROM TVWL240V L240V                ");
                sb.AppendLine("    LEFT JOIN TVWL306T L306T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L306T.CD_KAISYA   ");
                sb.AppendLine("           AND L240V.CD_VCL      = L306T.CD_VCL     ");
                sb.AppendLine("    LEFT JOIN TVWL313T L313T                        ");
                sb.AppendLine("           ON L306T.CD_KAISYA   = L313T.CD_KAISYA   ");
                sb.AppendLine("           AND L306T.CD_VCL      = L313T.CD_VCL     ");
                sb.AppendLine("           AND L306T.NO_WORKACT  = L313T.NO_WORKACT ");
                sb.AppendLine("    LEFT JOIN TVWL315T L315T                        ");
                sb.AppendLine("           ON L313T.CD_KAISYA   = L315T.CD_KAISYA   ");
                sb.AppendLine("          AND L313T.CD_TENPO    = L315T.CD_TENPO    ");
                sb.AppendLine("          AND L313T.DD_WASHPLAN = L315T.DD_WASHPLAN ");
                sb.AppendLine("          AND L313T.NO_WASH     = L315T.NO_WASH     ");
                sb.AppendLine("          AND L315T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("    LEFT JOIN TVWL101T L101T                        ");
                sb.AppendLine("           ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU   ");
                sb.AppendLine("  WHERE L240V.CD_KAISYA    = :CD_KAISYA             ");
                sb.AppendLine("    AND L240V.CD_TENPO     = :CD_TENPO              ");
                sb.AppendLine("    AND L240V.CD_RTT       = :CD_RTT                ");
                sb.AppendLine("    AND L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI          ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_UMOKUTEKI", mokutekiCd);
                Fill(dt, cmd);

                WorkSequence_DTO dto = new WorkSequence_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }
        #endregion

    }
}
