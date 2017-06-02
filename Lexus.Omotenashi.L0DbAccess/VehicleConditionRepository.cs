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
                sb.AppendLine("     PRESENT.CD_UMOKUTEKI     P_CD_UMOKUTEKI        ");
                sb.AppendLine("   , PRESENT.DT_YOYAKU        P_DT_YOYAKU        ");
                sb.AppendLine("   , PRESENT.TM_YOTEI         P_TM_YOTEI        ");
                sb.AppendLine("   , PRESENT.DD_SGYOST        P_DD_SGYOST        ");
                sb.AppendLine("   , PRESENT.TM_SGYOST        P_TM_SGYOST        ");
                sb.AppendLine("   , PRESENT.DD_SGYOED        P_DD_SGYOED        ");
                sb.AppendLine("   , PRESENT.TM_SGYOED        P_TM_SGYOED        ");
                sb.AppendLine("   , PRESENT.DD_HKYOTEI       P_DD_HKYOTEI        ");
                sb.AppendLine("   , PRESENT.TM_HKYOTEI       P_TM_HKYOTEI        ");
                sb.AppendLine("   , PRESENT.DD_WASHPLAN      P_DD_WASHPLAN        ");
                sb.AppendLine("   , PRESENT.DT_WORKCOMP      P_DT_WORKCOMP        ");
                sb.AppendLine("   , PRESENT.DT_KENTI         P_DT_KENTI        ");
                sb.AppendLine("   , PRESENT.CD_MAINTSTAT     P_CD_MAINTSTAT        ");
                sb.AppendLine("   , PRESENT.DT_MAINTST       P_DT_MAINTST        ");
                sb.AppendLine("   , PRESENT.DT_MAINTED       P_DT_MAINTED        ");
                sb.AppendLine("   , PRESENT.CD_WASHSTAT      P_CD_WASHSTAT        ");
                sb.AppendLine("   , PRESENT.DT_WASHST        P_DT_WASHST        ");
                sb.AppendLine("   , PRESENT.CD_WIPESTAT      P_CD_WIPESTAT        ");
                sb.AppendLine("   , PRESENT.DT_WIPEST        P_DT_WIPEST        ");
                sb.AppendLine("   , PRESENT.DT_WIPEED        P_DT_WIPEED        ");
                sb.AppendLine("   , PRESENT.DT_TAITEN        P_DT_TAITEN        ");
                sb.AppendLine("   , BEFORE.CD_UMOKUTEKI      B_CD_UMOKUTEKI        ");
                sb.AppendLine("   , BEFORE.DT_YOYAKU         B_DT_YOYAKU        ");
                sb.AppendLine("   , BEFORE.TM_YOTEI          B_TM_YOTEI        ");
                sb.AppendLine("   , BEFORE.DD_SGYOST         B_DD_SGYOST        ");
                sb.AppendLine("   , BEFORE.TM_SGYOST         B_TM_SGYOST        ");
                sb.AppendLine("   , BEFORE.DD_SGYOED         B_DD_SGYOED        ");
                sb.AppendLine("   , BEFORE.TM_SGYOED         B_TM_SGYOED        ");
                sb.AppendLine("   , BEFORE.DD_HKYOTEI        B_DD_HKYOTEI        ");
                sb.AppendLine("   , BEFORE.TM_HKYOTEI        B_TM_HKYOTEI        ");
                sb.AppendLine("   , BEFORE.DD_WASHPLAN       B_DD_WASHPLAN        ");
                sb.AppendLine("   , BEFORE.DT_WORKCOMP       B_DT_WORKCOMP        ");
                sb.AppendLine("   , BEFORE.DT_KENTI          B_DT_KENTI        ");
                sb.AppendLine("   , BEFORE.CD_MAINTSTAT      B_CD_MAINTSTAT        ");
                sb.AppendLine("   , BEFORE.DT_MAINTST        B_DT_MAINTST        ");
                sb.AppendLine("   , BEFORE.DT_MAINTED        B_DT_MAINTED        ");
                sb.AppendLine("   , BEFORE.CD_WASHSTAT       B_CD_WASHSTAT        ");
                sb.AppendLine("   , BEFORE.DT_WASHST         B_DT_WASHST        ");
                sb.AppendLine("   , BEFORE.CD_WIPESTAT       B_CD_WIPESTAT        ");
                sb.AppendLine("   , BEFORE.DT_WIPEST         B_DT_WIPEST        ");
                sb.AppendLine("   , BEFORE.DT_WIPEED         B_DT_WIPEED        ");
                sb.AppendLine("   , BEFORE.DT_TAITEN         B_DT_TAITEN        ");
                sb.AppendLine(" FROM                                 ");
                sb.AppendLine(" (SELECT                              ");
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
                sb.AppendLine("           ON L240V.CD_KAISYA   = L313T.CD_KAISYA   ");
                sb.AppendLine("           AND L240V.CD_VCL     = L313T.CD_VCL      ");
                sb.AppendLine("           AND L240V.CD_RTT     = L313T.CD_RTT      ");
                sb.AppendLine("    LEFT JOIN TVWL315T L315T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L315T.CD_KAISYA   ");
                sb.AppendLine("           AND L240V.CD_VCL     = L315T.CD_VCL      ");
                sb.AppendLine("           AND L240V.CD_RTT     = L315T.CD_RTT      ");
                sb.AppendLine("          AND L315T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("    LEFT JOIN TVWL101T L101T                        ");
                sb.AppendLine("           ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU   ");
                sb.AppendLine("  WHERE L240V.CD_KAISYA    = :CD_KAISYA             ");
                sb.AppendLine("    AND L240V.CD_TENPO     = :CD_TENPO              ");
                sb.AppendLine("    AND L240V.CD_RTT       = :CD_RTT                ");
                sb.AppendLine("    AND L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI          ");
                sb.AppendLine("    ) PRESENT                                       ");
                sb.AppendLine(" LEFT JOIN                            ");
                sb.AppendLine(" (SELECT                              ");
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
                sb.AppendLine("           ON L240V.CD_KAISYA   = L313T.CD_KAISYA   ");
                sb.AppendLine("           AND L240V.CD_VCL     = L313T.CD_VCL      ");
                sb.AppendLine("           AND L240V.CD_RTT     = L313T.CD_RTT      ");
                sb.AppendLine("    LEFT JOIN TVWL315T L315T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L315T.CD_KAISYA   ");
                sb.AppendLine("           AND L240V.CD_VCL     = L315T.CD_VCL      ");
                sb.AppendLine("           AND L240V.CD_RTT     = L315T.CD_RTT      ");
                sb.AppendLine("          AND L315T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("    LEFT JOIN TVWL101T L101T                        ");
                sb.AppendLine("           ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU   ");
                sb.AppendLine("  WHERE L240V.CD_KAISYA    = :CD_KAISYA             ");
                sb.AppendLine("    AND L240V.CD_TENPO     = :CD_TENPO              ");
                sb.AppendLine("    AND L101T.CD_SMBYOYAKU IS NOT NULL              ");
                sb.AppendLine("    AND L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI          ");
                sb.AppendLine("    ) BEFORE                                       ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_UMOKUTEKI", mokutekiCd);
                Fill(dt, cmd);

                WorkSequence_DTO dto = new WorkSequence_DTO();
                // 作業進捗を作成する
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["B_CD_UMOKUTEKI"] != DBNull.Value)
                    {
                        dto.cdUmokuteki = dt.Rows[i]["B_CD_UMOKUTEKI"].ToString();
                        dto.DtYoyaku = dt.Rows[i]["B_DT_YOYAKU"].ToString();
                        dto.TmYotei = dt.Rows[i]["B_TM_YOTEI"].ToString();
                        dto.DdSgyost = dt.Rows[i]["B_DD_SGYOST"].ToString();
                        dto.TmSgyost = dt.Rows[i]["B_TM_SGYOST"].ToString();
                        dto.DdSgyoed = dt.Rows[i]["B_DD_SGYOED"].ToString();
                        dto.TmSgyoed = dt.Rows[i]["B_TM_SGYOED"].ToString();
                        dto.ddHikiYotei = dt.Rows[i]["B_DD_HKYOTEI"].ToString();
                        dto.tmHikiYotei = dt.Rows[i]["B_TM_HKYOTEI"].ToString();
                        dto.DdWashPlan = dt.Rows[i]["B_DD_WASHPLAN"].ToString();
                        dto.DtWorkComp = (DateTime)dt.Rows[i]["B_DT_WORKCOMP"];
                        if (dt.Rows[i]["B_DT_KENTI"] != DBNull.Value)
                        {
                            dto.dtKenti = (DateTime)dt.Rows[i]["B_DT_KENTI"];
                        }
                        dto.CdMaintStatus = dt.Rows[i]["B_CD_MAINTSTAT"].ToString();
                        if (dt.Rows[i]["B_DT_MAINTST"] != DBNull.Value)
                        {
                            dto.DtMaintStart = (DateTime)dt.Rows[i]["B_DT_MAINTST"];
                        }
                        if (dt.Rows[i]["B_DT_MAINTED"] != DBNull.Value)
                        {
                            dto.DtMaintEnd = (DateTime)dt.Rows[i]["B_DT_MAINTED"];
                        }
                        dto.CdWashStatus = dt.Rows[i]["B_CD_WASHSTAT"].ToString();
                        if (dt.Rows[i]["B_DT_WASHST"] != DBNull.Value)
                        {
                            dto.DtMaintStart = (DateTime)dt.Rows[i]["B_DT_WASHST"];
                        }

                    }
                    
                }

                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }
        #endregion

    }
}
