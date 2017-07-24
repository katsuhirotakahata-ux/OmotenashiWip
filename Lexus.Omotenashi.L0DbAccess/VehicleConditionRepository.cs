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

                sb.AppendLine("-- 作業進捗予実の取得(AC9L30507)                       ");
                sb.AppendLine(" SELECT                                             ");
                sb.AppendLine("     PRESENT.CD_SMBYOYAKU     P_CD_SMBYOYAKU        ");
                sb.AppendLine("   , PRESENT.CD_UMOKUTEKI     P_CD_UMOKUTEKI        ");
                sb.AppendLine("   , PRESENT.DT_YOYAKU        P_DT_YOYAKU           ");
                sb.AppendLine("   , PRESENT.TM_YOTEI         P_TM_YOTEI            ");
                sb.AppendLine("   , PRESENT.DD_SGYOST        P_DD_SGYOST           ");
                sb.AppendLine("   , PRESENT.TM_SGYOST        P_TM_SGYOST           ");
                sb.AppendLine("   , PRESENT.DD_SGYOED        P_DD_SGYOED           ");
                sb.AppendLine("   , PRESENT.TM_SGYOED        P_TM_SGYOED           ");
                sb.AppendLine("   , PRESENT.DD_HKYOTEI       P_DD_HKYOTEI          ");
                sb.AppendLine("   , PRESENT.TM_HKYOTEI       P_TM_HKYOTEI          ");
                sb.AppendLine("   , PRESENT.DD_UMODORI       P_DD_UMODORI          ");
                sb.AppendLine("   , PRESENT.TM_UMODORI       P_TM_UMODORI          ");
                sb.AppendLine("   , PRESENT.DD_WASHPLAN      P_DD_WASHPLAN         ");
                sb.AppendLine("   , PRESENT.DT_WORKCOMP      P_DT_WORKCOMP         ");
                sb.AppendLine("   , PRESENT.DT_KENTI         P_DT_KENTI            ");
                sb.AppendLine("   , PRESENT.CD_MAINTSTAT     P_CD_MAINTSTAT        ");
                sb.AppendLine("   , PRESENT.DT_MAINTST       P_DT_MAINTST          ");
                sb.AppendLine("   , PRESENT.DT_MAINTED       P_DT_MAINTED          ");
                sb.AppendLine("   , PRESENT.CD_WASHSTAT      P_CD_WASHSTAT         ");
                sb.AppendLine("   , PRESENT.DT_WASHST        P_DT_WASHST           ");
                sb.AppendLine("   , PRESENT.CD_WIPESTAT      P_CD_WIPESTAT         ");
                sb.AppendLine("   , PRESENT.DT_WIPEST        P_DT_WIPEST           ");
                sb.AppendLine("   , PRESENT.DT_WIPEED        P_DT_WIPEED           ");
                sb.AppendLine("   , PRESENT.DT_TAITEN        P_DT_TAITEN           ");
                sb.AppendLine("   , PRESENT.DT_DISABLED      P_DT_DISABLED         ");
                sb.AppendLine("   , PRESENT.KB_LINK          P_KB_LINK             ");
                sb.AppendLine("   , PRESENT.KB_RESERV        P_KB_RESERV           ");
                sb.AppendLine("   , OTHER.CD_SMBYOYAKU       O_CD_SMBYOYAKU        ");
                sb.AppendLine("   , OTHER.CD_UMOKUTEKI       O_CD_UMOKUTEKI        ");
                sb.AppendLine("   , OTHER.DT_YOYAKU          O_DT_YOYAKU           ");
                sb.AppendLine("   , OTHER.TM_YOTEI           O_TM_YOTEI            ");
                sb.AppendLine("   , OTHER.DD_SGYOST          O_DD_SGYOST           ");
                sb.AppendLine("   , OTHER.TM_SGYOST          O_TM_SGYOST           ");
                sb.AppendLine("   , OTHER.DD_SGYOED          O_DD_SGYOED           ");
                sb.AppendLine("   , OTHER.TM_SGYOED          O_TM_SGYOED           ");
                sb.AppendLine("   , OTHER.DD_HKYOTEI         O_DD_HKYOTEI          ");
                sb.AppendLine("   , OTHER.TM_HKYOTEI         O_TM_HKYOTEI          ");
                sb.AppendLine("   , OTHER.DD_UMODORI         O_DD_UMODORI          ");
                sb.AppendLine("   , OTHER.TM_UMODORI         O_TM_UMODORI          ");
                sb.AppendLine("   , OTHER.DD_WASHPLAN        O_DD_WASHPLAN         ");
                sb.AppendLine("   , OTHER.DT_WORKCOMP        O_DT_WORKCOMP         ");
                sb.AppendLine("   , OTHER.DT_KENTI           O_DT_KENTI            ");
                sb.AppendLine("   , OTHER.CD_MAINTSTAT       O_CD_MAINTSTAT        ");
                sb.AppendLine("   , OTHER.DT_MAINTST         O_DT_MAINTST          ");
                sb.AppendLine("   , OTHER.DT_MAINTED         O_DT_MAINTED          ");
                sb.AppendLine("   , OTHER.CD_WASHSTAT        O_CD_WASHSTAT         ");
                sb.AppendLine("   , OTHER.DT_WASHST          O_DT_WASHST           ");
                sb.AppendLine("   , OTHER.CD_WIPESTAT        O_CD_WIPESTAT         ");
                sb.AppendLine("   , OTHER.DT_WIPEST          O_DT_WIPEST           ");
                sb.AppendLine("   , OTHER.DT_WIPEED          O_DT_WIPEED           ");
                sb.AppendLine("   , OTHER.DT_TAITEN          O_DT_TAITEN           ");
                sb.AppendLine("   , OTHER.DT_DISABLED        O_DT_DISABLED         ");
                sb.AppendLine("   , OTHER.KB_LINK            O_KB_LINK             ");
                sb.AppendLine("   , OTHER.KB_RESERV          O_KB_RESERV           ");
                sb.AppendLine(" FROM                                               ");
                sb.AppendLine(" (SELECT                                            ");
                sb.AppendLine("     L101T.CD_SMBYOYAKU                             ");
                sb.AppendLine("   , L240V.CD_UMOKUTEKI                             ");
                sb.AppendLine("   , L240V.DT_YOYAKU                                ");
                sb.AppendLine("   , L240V.TM_YOTEI                                 ");
                sb.AppendLine("   , L101T.DD_SGYOST                                ");
                sb.AppendLine("   , L101T.TM_SGYOST                                ");
                sb.AppendLine("   , L101T.DD_SGYOED                                ");
                sb.AppendLine("   , L101T.TM_SGYOED                                ");
                sb.AppendLine("   , L240V.DD_HKYOTEI                               ");
                sb.AppendLine("   , L240V.TM_HKYOTEI                               ");
                sb.AppendLine("   , L240V.DD_UMODORI                               ");
                sb.AppendLine("   , L240V.TM_UMODORI                               ");
                sb.AppendLine("   , L315T.DD_WASHPLAN                              ");
                sb.AppendLine("   , L315T.DT_WORKCOMP                              ");
                sb.AppendLine("   , L240V.DT_KENTI                                 ");
                sb.AppendLine("   , L313T.CD_MAINTSTAT                             ");
                sb.AppendLine("   , L313T.DT_MAINTST                               ");
                sb.AppendLine("   , L313T.DT_MAINTED                               ");
                sb.AppendLine("   , L313T.CD_WASHSTAT                              ");
                sb.AppendLine("   , L313T.DT_WASHST                                ");
                sb.AppendLine("   , L313T.CD_WIPESTAT                              ");
                sb.AppendLine("   , L313T.DT_WIPEST                                ");
                sb.AppendLine("   , L313T.DT_WIPEED                                ");
                sb.AppendLine("   , L310T.DD_TAITEN AS DT_TAITEN                   ");
                sb.AppendLine("   , L315T.DT_DISABLED                              ");
                sb.AppendLine("   , L315T.KB_LINK                                  ");
                sb.AppendLine("   , L315T.KB_RESERV                                ");
                sb.AppendLine("   FROM TVWL240V L240V                              ");
                sb.AppendLine("    LEFT JOIN TVWL310T L310T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L310T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_TENPO    = L310T.CD_TENPO    ");
                sb.AppendLine("          AND L240V.CD_RTT      = L310T.CD_RTT      ");
                sb.AppendLine("          AND L310T.KB_RCHIP    = :KB_RCHIP_PARENT  ");
                sb.AppendLine("    LEFT JOIN TVWL313T L313T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L313T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_VCL     = L313T.CD_VCL       ");
                sb.AppendLine("          AND L240V.CD_RTT     = L313T.CD_RTT       ");
                sb.AppendLine("    LEFT JOIN TVWL315T L315T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L315T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_VCL     = L315T.CD_VCL       ");
                sb.AppendLine("          AND L240V.CD_RTT     = L315T.CD_RTT       ");
                sb.AppendLine("          AND L315T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("    LEFT JOIN TVWL101T L101T                        ");
                sb.AppendLine("           ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU   ");
                sb.AppendLine("          AND L101T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("  WHERE L240V.CD_KAISYA    = :CD_KAISYA             ");
                sb.AppendLine("    AND L240V.CD_TENPO     = :CD_TENPO              ");
                sb.AppendLine("    AND L240V.CD_RTT       = :CD_RTT                ");
                sb.AppendLine("    AND L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI          ");
                sb.AppendLine("    ) PRESENT                                       ");
                sb.AppendLine(" LEFT JOIN                                          ");
                sb.AppendLine(" (SELECT                                            ");
                sb.AppendLine("     L101T.CD_SMBYOYAKU                             ");
                sb.AppendLine("   , L240V.CD_UMOKUTEKI                             ");
                sb.AppendLine("   , L240V.DT_YOYAKU                                ");
                sb.AppendLine("   , L240V.TM_YOTEI                                 ");
                sb.AppendLine("   , L101T.DD_SGYOST                                ");
                sb.AppendLine("   , L101T.TM_SGYOST                                ");
                sb.AppendLine("   , L101T.DD_SGYOED                                ");
                sb.AppendLine("   , L101T.TM_SGYOED                                ");
                sb.AppendLine("   , L240V.DD_HKYOTEI                               ");
                sb.AppendLine("   , L240V.TM_HKYOTEI                               ");
                sb.AppendLine("   , L240V.DD_UMODORI                               ");
                sb.AppendLine("   , L240V.TM_UMODORI                               ");
                sb.AppendLine("   , L315T.DD_WASHPLAN                              ");
                sb.AppendLine("   , L315T.DT_WORKCOMP                              ");
                sb.AppendLine("   , L240V.DT_KENTI                                 ");
                sb.AppendLine("   , L313T.CD_MAINTSTAT                             ");
                sb.AppendLine("   , L313T.DT_MAINTST                               ");
                sb.AppendLine("   , L313T.DT_MAINTED                               ");
                sb.AppendLine("   , L313T.CD_WASHSTAT                              ");
                sb.AppendLine("   , L313T.DT_WASHST                                ");
                sb.AppendLine("   , L313T.CD_WIPESTAT                              ");
                sb.AppendLine("   , L313T.DT_WIPEST                                ");
                sb.AppendLine("   , L313T.DT_WIPEED                                ");
                sb.AppendLine("   , L310T.DD_TAITEN AS DT_TAITEN                   ");
                sb.AppendLine("   , L315T.DT_DISABLED                              ");
                sb.AppendLine("   , L315T.KB_LINK                                  ");
                sb.AppendLine("   , L315T.KB_RESERV                                ");
                sb.AppendLine("   FROM TVWL240V L240V                              ");
                sb.AppendLine("    LEFT JOIN TVWL310T L310T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L310T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_TENPO    = L310T.CD_TENPO    ");
                sb.AppendLine("          AND L240V.CD_RTT      = L310T.CD_RTT      ");
                sb.AppendLine("          AND L310T.KB_RCHIP    = :KB_RCHIP_PARENT  ");
                sb.AppendLine("    LEFT JOIN TVWL313T L313T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L313T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_VCL     = L313T.CD_VCL       ");
                sb.AppendLine("          AND L240V.CD_RTT     = L313T.CD_RTT       ");
                sb.AppendLine("    LEFT JOIN TVWL315T L315T                        ");
                sb.AppendLine("           ON L240V.CD_KAISYA   = L315T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_VCL     = L315T.CD_VCL       ");
                sb.AppendLine("          AND L240V.CD_RTT     = L315T.CD_RTT       ");
                sb.AppendLine("          AND L315T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("    LEFT JOIN TVWL101T L101T                        ");
                sb.AppendLine("           ON L240V.CD_YOYAKU   = L101T.CD_YOYAKU   ");
                sb.AppendLine("          AND L101T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("  WHERE L240V.CD_KAISYA    = :CD_KAISYA             ");
                sb.AppendLine("    AND L240V.CD_TENPO     = :CD_TENPO              ");
                sb.AppendLine("    AND L101T.CD_SMBYOYAKU IS NOT NULL              ");
                sb.AppendLine("    AND L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI          ");
                sb.AppendLine("    ) OTHER                                         ");
                sb.AppendLine("    ON DECODE(SUBSTR(PRESENT.CD_SMBYOYAKU,1,1),'9','0','9')||SUBSTR(PRESENT.CD_SMBYOYAKU,2,9) = OTHER.CD_SMBYOYAKU");


                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_UMOKUTEKI", mokutekiCd);
                cmd.Add(":KB_RCHIP_PARENT", L3Constant.DB.KB_RCHIP.PARENT);
                Fill(dt, cmd);

                WorkSequence_DTO dto = new WorkSequence_DTO();
                //CommonUtil.SetDTOValueFromDataTable(dto, dt);
                // 作業進捗を作成する（dt.Rows.Countはあれば1件）
                foreach (DataRow row in dt.Rows)
                {
                    //現在のSMB予約があり頭１桁が"0"もしくはSMB予約がない(無料洗車)場合、現在の予約の作業進捗の値を使う
                    if ((row["P_CD_SMBYOYAKU"] != DBNull.Value && row["P_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "0") || (row["P_CD_SMBYOYAKU"] == DBNull.Value))
                    {
                        dto.DtYoyaku = row["P_DT_YOYAKU"].ToString();
                        dto.TmYotei = row["P_TM_YOTEI"].ToString();
                        if (row["P_DT_KENTI"] != DBNull.Value)
                        {
                            dto.dtKenti = (DateTime)row["P_DT_KENTI"];
                        }
                        dto.cdUmokuteki = row["P_CD_UMOKUTEKI"].ToString();
                        dto.DdSgyost = row["P_DD_SGYOST"].ToString();
                        dto.TmSgyost = row["P_TM_SGYOST"].ToString();
                        dto.DdSgyoed = row["P_DD_SGYOED"].ToString();
                        dto.TmSgyoed = row["P_TM_SGYOED"].ToString();
                        dto.DdWashPlan = row["P_DD_WASHPLAN"].ToString();
                        if (row["P_DT_WORKCOMP"] != DBNull.Value)
                        {
                            dto.DtWorkComp = (DateTime)row["P_DT_WORKCOMP"];
                        }
                        dto.CdMaintStatus = row["P_CD_MAINTSTAT"].ToString();
                        if (row["P_DT_MAINTST"] != DBNull.Value)
                        {
                            dto.DtMaintStart = (DateTime)row["P_DT_MAINTST"];
                        }
                        if (row["P_DT_MAINTED"] != DBNull.Value)
                        {
                            dto.DtMaintEnd = (DateTime)row["P_DT_MAINTED"];
                        }
                        dto.CdWashStatus = row["P_CD_WASHSTAT"].ToString();
                        if (row["P_DT_WASHST"] != DBNull.Value)
                        {
                            dto.DtWashStart = (DateTime)row["P_DT_WASHST"];
                        }
                        dto.CdWipeStatus = row["P_CD_WIPESTAT"].ToString();
                        if (row["P_DT_WIPEST"] != DBNull.Value)
                        {
                            dto.DtWipeStart = (DateTime)row["P_DT_WIPEST"];
                        }
                        if (row["P_DT_WIPEED"] != DBNull.Value)
                        {
                            dto.DtWipeEnd = (DateTime)row["P_DT_WIPEED"];
                        }
                        if (row["P_DT_DISABLED"] != DBNull.Value)
                        {
                            dto.DtDisabled = (DateTime)row["P_DT_DISABLED"];
                        }
                        if (row["P_KB_LINK"] != DBNull.Value)
                        {
                            dto.kbLink = row["P_KB_LINK"].ToString();
                        }
                        if (row["P_KB_RESERV"] != DBNull.Value)
                        {
                            dto.kbReserv = row["P_KB_RESERV"].ToString();
                        }
                        //頭１桁が"9"のSMB予約がある場合、そちらの引き渡し予実の値を使う
                        if (row["O_CD_SMBYOYAKU"] != DBNull.Value && row["O_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "9")
                        {
                            dto.ddHikiYotei = row["O_DD_HKYOTEI"].ToString();
                            dto.tmHikiYotei = row["O_TM_HKYOTEI"].ToString();
                            dto.ddUModori   = row["O_DD_UMODORI"].ToString();
                            dto.tmUModori   = row["O_TM_UMODORI"].ToString();

                            if (row["O_DT_TAITEN"] != DBNull.Value)
                            {
                                dto.DtTaiten = (DateTime)row["O_DT_TAITEN"];
                            }
                        }
                        //それ以外の場合、現在の引き渡し予実の値を使う
                        else
                        {
                            dto.ddHikiYotei = row["P_DD_HKYOTEI"].ToString();
                            dto.tmHikiYotei = row["P_TM_HKYOTEI"].ToString();
                            dto.ddUModori   = row["P_DD_UMODORI"].ToString();
                            dto.tmUModori   = row["P_TM_UMODORI"].ToString();

                            if (row["P_DT_TAITEN"] != DBNull.Value)
                            {
                                dto.DtTaiten = (DateTime)row["P_DT_TAITEN"];
                            }
                        }
                    }
                    //現在のSMB予約があり頭１桁が"9"の場合
                    else if (row["P_CD_SMBYOYAKU"] != DBNull.Value && row["P_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "9")
                    {
                        dto.cdUmokuteki = row["P_CD_UMOKUTEKI"].ToString();
                        dto.DtYoyaku = row["P_DT_YOYAKU"].ToString();
                        dto.TmYotei = row["P_TM_YOTEI"].ToString();
                        //SMB予約の頭１桁が"0"の作業進捗がある場合そちらの値を使う
                        if (row["O_CD_SMBYOYAKU"] != DBNull.Value && row["O_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "0")
                        {
                            dto.DdSgyost = row["O_DD_SGYOST"].ToString();
                            dto.TmSgyost = row["O_TM_SGYOST"].ToString();
                            dto.DdSgyoed = row["O_DD_SGYOED"].ToString();
                            dto.TmSgyoed = row["O_TM_SGYOED"].ToString();
                            dto.DdWashPlan = row["O_DD_WASHPLAN"].ToString();
                            if (row["O_DT_WORKCOMP"] != DBNull.Value)
                            {
                                dto.DtWorkComp = (DateTime)row["O_DT_WORKCOMP"];
                            }
                            dto.CdMaintStatus = row["O_CD_MAINTSTAT"].ToString();
                            if (row["O_DT_MAINTST"] != DBNull.Value)
                            {
                                dto.DtMaintStart = (DateTime)row["O_DT_MAINTST"];
                            }
                            if (row["O_DT_MAINTED"] != DBNull.Value)
                            {
                                dto.DtMaintEnd = (DateTime)row["O_DT_MAINTED"];
                            }
                            dto.CdWashStatus = row["O_CD_WASHSTAT"].ToString();
                            if (row["O_DT_WASHST"] != DBNull.Value)
                            {
                                dto.DtWashStart = (DateTime)row["O_DT_WASHST"];
                            }
                            dto.CdWipeStatus = row["O_CD_WIPESTAT"].ToString();
                            if (row["O_DT_WIPEST"] != DBNull.Value)
                            {
                                dto.DtWipeStart = (DateTime)row["O_DT_WIPEST"];
                            }
                            if (row["O_DT_WIPEED"] != DBNull.Value)
                            {
                                dto.DtWipeEnd = (DateTime)row["O_DT_WIPEED"];
                            }
                        }
                        //SMB予約の頭１桁が"0"の作業進捗がない場合、現在の予約作業進捗の値を使う
                        else
                        {
                            dto.DdSgyost = row["P_DD_SGYOST"].ToString();
                            dto.TmSgyost = row["P_TM_SGYOST"].ToString();
                            dto.DdSgyoed = row["P_DD_SGYOED"].ToString();
                            dto.TmSgyoed = row["P_TM_SGYOED"].ToString();
                            dto.DdWashPlan = row["P_DD_WASHPLAN"].ToString();
                            dto.CdMaintStatus = row["P_CD_MAINTSTAT"].ToString();
                            if (row["P_DT_WORKCOMP"] != DBNull.Value)
                            {
                                dto.DtWorkComp = (DateTime)row["P_DT_WORKCOMP"];
                            }
                            dto.CdMaintStatus = row["P_CD_MAINTSTAT"].ToString();
                            if (row["P_DT_MAINTST"] != DBNull.Value)
                            {
                                dto.DtMaintStart = (DateTime)row["P_DT_MAINTST"];
                            }
                            if (row["P_DT_MAINTED"] != DBNull.Value)
                            {
                                dto.DtMaintEnd = (DateTime)row["P_DT_MAINTED"];
                            }
                            dto.CdWashStatus = row["P_CD_WASHSTAT"].ToString();
                            if (row["P_DT_WASHST"] != DBNull.Value)
                            {
                                dto.DtWashStart = (DateTime)row["P_DT_WASHST"];
                            }
                            dto.CdWipeStatus = row["P_CD_WIPESTAT"].ToString();
                            if (row["P_DT_WIPEST"] != DBNull.Value)
                            {
                                dto.DtWipeStart = (DateTime)row["P_DT_WIPEST"];
                            }
                            if (row["P_DT_WIPEED"] != DBNull.Value)
                            {
                                dto.DtWipeEnd = (DateTime)row["P_DT_WIPEED"];
                            }
                        }
                        if (row["P_DT_KENTI"] != DBNull.Value)
                        {
                            dto.dtKenti = (DateTime)row["P_DT_KENTI"];
                        }
                        dto.ddHikiYotei = row["P_DD_HKYOTEI"].ToString();
                        dto.tmHikiYotei = row["P_TM_HKYOTEI"].ToString();
                        dto.ddUModori   = row["P_DD_UMODORI"].ToString();
                        dto.tmUModori   = row["P_TM_UMODORI"].ToString();

                        if (row["P_DT_TAITEN"] != DBNull.Value)
                        {
                            dto.DtTaiten = (DateTime)row["P_DT_TAITEN"];
                        }

                        if (row["P_DT_DISABLED"] != DBNull.Value)
                        {
                            dto.DtDisabled = (DateTime)row["P_DT_DISABLED"];
                        }

                        if (row["P_KB_LINK"] != DBNull.Value)
                        {
                            dto.kbLink = row["P_KB_LINK"].ToString();
                        }
                        if (row["P_KB_RESERV"] != DBNull.Value)
                        {
                            dto.kbReserv = row["P_KB_RESERV"].ToString();
                        }
                    }
                }

                return dto;
            }
        }
        #endregion

    }
}
