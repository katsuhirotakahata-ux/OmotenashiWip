using System;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;
using Lexus.Omotenashi.L3DbAccess.Repository.Common;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IL3PushNotifyRepository _L3PushNotify = null;
        public IL3PushNotifyRepository L3PushNotify
        {
            get { return _L3PushNotify ?? (_L3PushNotify = new L3PushNotifyRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Common
{
    public class L3PushNotifyRepository : L3BaseRepository, IL3PushNotifyRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public L3PushNotifyRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ゲートカメラコードを取得
        /// </summary>
        /// <param name="rttID"></param>
        /// <returns></returns>
        public string GetGateCameraCode(decimal rttID)
        {
            string ret = "";
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 通知処理(GetGateCameraCode) 
                       SELECT CD_GCAMERA
                         FROM TVWL225T L225T
                        WHERE CD_RTT = :CD_RTT";

                cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttID));

                var dt = new DataTable();
                this.Fill(dt, cmd);

                // ゲートカメラコードを取得する
                if (dt != null && dt.Rows.Count > 0) 
                {
                    ret = dt.Rows[0][0].ToString();
                }
            }
            return ret;
        }



        /// <summary>
        /// お見送り表示用顧客情報取得
        /// </summary>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        public SendOffInfo_DTO GetSendOffCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal noChip, decimal cstmrId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 退店通知情報取得
　　　　　　　　　　　   SELECT 
　　　　　　　　　　　      CASE L225T.FG_NEW WHEN '1'  THEN '新規お客様'
　　　　　　　　　　　           ELSE L225T.KN_OKYAKUSE 
　　　　　　　　　　　           END KN_OKYAKUSE,
　　　　　　　　　　　      CASE L225T.FG_NEW WHEN '1'  
　　　　　　　　　　　           THEN NULL
　　　　　　　　　　　           ELSE L225T.KN_OKYAKUME END KN_OKYAKUME,
　　　　　　　　　　　      CASE L225T.FG_NEW WHEN '1'  THEN NULL
　　　　　　　　　　　           ELSE L225T.KN_SIYOSEI  
　　　　　　　　　　　           END KN_SIYOSEI,
　　　　　　　　　　　      CASE L225T.FG_NEW WHEN '1'  THEN NULL
　　　　　　　　　　　           ELSE L225T.KN_SIYOMEI 
　　　　　　　　　　　           END KN_SIYOMEI,
　　　　　　　　　　　      L226T.MJ_SSKAOIMG MJ_LKAOIMG,
　　　　　　　　　　　      L103M.MJ_MOKUA,
　　　　　　　　　　　      L225T.MJ_SYASYU,
　　　　　　　　　　　      L225T.MJ_COLOR,
　　　　　　　　　　　      L225T.NO_NOSEIRI,
                            CASE WHEN L012T1.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN concat(L012T1.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))  
                                 WHEN L012T1.MJ_RYUUI IS NOT NULL THEN L012T1.MJ_RYUUI
                                 ELSE L012T2.MJ_RYUUI
                                 END MJ_RYUUI   
　　　　　　　　　　　   FROM 
　　　　　　　　　　　      TVWL310T L310T
　　　　　　　　　　　   LEFT JOIN 
　　　　　　　　　　　      TVWL225T L225T
　　　　　　　　　　　      ON L310T.CD_RTT  = L225T.CD_RTT
　　　　　　　　　　　   LEFT JOIN
　　　　　　　　　　　      TVWL227T L227T
　　　　　　　　　　　      ON L310T.CD_RTT   = L227T.CD_RTT
　　　　　　　　　　　     AND L310T.CD_CSTMR = L227T.CD_CSTMR
　　　　　　　　　　　   LEFT JOIN
　　　　　　　　　　　      TVWL226T L226T
　　　　　　　　　　　      ON L227T.CD_KAOTUTI = L226T.CD_KAOTUTI
　　　　　　　　　　　   LEFT JOIN
　　　　　　　　　　　      TVWL103M L103M
　　　　　　　　　　　      ON L225T.MJ_UMOKUTEKI = L103M.MJ_MOKUP
　　　　　　　　　　　   LEFT JOIN
　　　　　　　　　　　      TVWL012T L012T1
　　　　　　　　　　　      ON L225T.CD_CSTMR = L012T1.CD_CSTMR
　　　　　　　　　　　      AND L012T1.CD_KAISYA = :kaisyaCd
　　　　　　　　　　　　　  AND L012T1.CD_KOTEI = :HIKIWATASHI
　　　　　　　　　　　   LEFT JOIN
　　　　　　　　　　　      TVWL012T L012T2
　　　　　　　　　　　      ON L225T.CD_CSTMR = L012T2.CD_CSTMR
　　　　　　　　　　　      AND L012T2.CD_KAISYA = :kaisyaCd
　　　　　　　　　　　　　  AND L012T2.CD_KOTEI = :KYOTSU
　　　　　　　　　　　   WHERE 
　　　　　　　　　　　      L310T.CD_KAISYA    = :kaisyaCd
　　　　　　　　　　　      AND L310T.CD_TENPO = :tenpoCd
　　　　　　　　　　　      AND L310T.CD_RTT   = :rttId
　　　　　　　　　　　      AND L310T.NO_RCHIP = :noChip　　　　　
　　　　　　　　　　　";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":noChip", noChip));
                cmd.Parameters.Add(new OracleParameter(":HIKIWATASHI", L0Constant.TVWL012TConst.CD_KOTEI.HIKIWATASHI));
                cmd.Parameters.Add(new OracleParameter(":KYOTSU", L0Constant.TVWL012TConst.CD_KOTEI.KYOTSU));

                var dt = new DataTable();
                Fill(dt, cmd);
                var result = new SendOffInfo_DTO();

                if (dt.Rows.Count > 0)
                {
                    result.okyakuMei = dt.Rows[0]["KN_OKYAKUME"].ToString();
                    result.okyakuSei = dt.Rows[0]["KN_OKYAKUSE"].ToString();
                    result.siyoMei = dt.Rows[0]["KN_SIYOMEI"].ToString();
                    result.siyoSei = dt.Rows[0]["KN_SIYOSEI"].ToString();
                    result.Number = dt.Rows[0]["NO_NOSEIRI"].ToString();
                    result.CarName = dt.Rows[0]["MJ_SYASYU"].ToString();
                    result.Color = dt.Rows[0]["MJ_COLOR"].ToString();
                    result.Purpose = dt.Rows[0]["MJ_MOKUA"].ToString();
                    result.Note = dt.Rows[0]["MJ_RYUUI"].ToString();
                    result.ImageUrl = dt.Rows[0]["MJ_LKAOIMG"].ToString();
                }

                return result;
            }
        }

        public string GetChipType(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- チップ区分取得
                      SELECT
                        L310T.KB_RCHIP
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_RTT = :rttId
                        AND L310T.CD_CSTMR = :cstmrId";
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":cstmrId", cstmrId));

                var dt = new DataTable();
                Fill(dt, cmd);
                return dt.Rows[0][0].ToString();
            }
        }

        public decimal CountCustomer(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- チップ区分取得
                      SELECT
                        COUNT(1) AS CNT
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttId
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.KB_DELETE = :noDelete";
                        // AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        // AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":noDelete", L3Constant.DB.KB_DELETE.NO_DELETE));

                var dt = new DataTable();
                Fill(dt, cmd);
                return (decimal)dt.Rows[0][0];
            }
        }

        /// <summary>
        /// 回送通知情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        public KaisoInfo_DTO GetKaisoInfo(string kaisyaCd, string tenpoCd, decimal vclId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT L011T.MJ_SYAMEI
                           , L011T.MJ_COLOR
                           , L011T.KJ_RIKUSIM
                           , L011T.KB_NOSYASYU
                           , L011T.CD_NOGYOTAID
                           , L011T.NO_NOSEIRI
                           , L306T.CD_VCL
                           , L306T.CD_RTT
                           , L306T.CD_ORGPAREA
                           , L306T.KB_KAISOST
                           , L306M_ORG.MJ_PANAMEP AS ORG_PA_NAME
                           , L306T.CD_DSTPAREA
                           , L306M_DST.MJ_PANAMEP AS DST_PA_NAME
                           , L225T.DD_UMODORI
                           , L225T.TM_UMODORI
                           , TO_CHAR(L306T.DT_KSIJI, 'MM/DD HH24:MI') AS KAISO_SIJI
                           , L306T.CD_KASYAIN
                           , L224V.KJ_SYAINMEI
                           , LISTAGG(L012T.MJ_RYUUI, ',') WITHIN GROUP (order by L012T.CD_KOTEI) as MJ_RYUUI
                        FROM TVWL306T L306T
                   LEFT JOIN TVWL225T L225T
                          ON L225T.CD_RTT      = L306T.CD_RTT
                   LEFT JOIN TVWL306M L306M_ORG
                          ON L306T.CD_KAISYA   = L306M_ORG.CD_KAISYA
                         AND L306T.CD_TENPO    = L306M_ORG.CD_TENPO
                         AND L306T.CD_ORGPAREA = L306M_ORG.CD_PAREA
                   LEFT JOIN TVWL306M L306M_DST
                          ON L306T.CD_KAISYA   = L306M_DST.CD_KAISYA
                         AND L306T.CD_TENPO    = L306M_DST.CD_TENPO
                         AND L306T.CD_DSTPAREA = L306M_DST.CD_PAREA
                   LEFT JOIN TVWL224V L224V
                          ON L306T.CD_KAISYA   = L224V.CD_KAISYA
                         AND L306T.CD_TENPO    = L224V.CD_TENPO
                         AND L306T.CD_KASYAIN  = L224V.CD_SYAIN
                   LEFT JOIN TVWL011T L011T
                          ON L306T.CD_VCL      = L011T.CD_VCL
                   LEFT JOIN TVWL012T L012T
                          ON L012T.CD_VCL      = L011T.CD_VCL
                         AND   ( L012T.CD_KOTEI = :common
                              OR L012T.CD_KOTEI = :kaiso )
                       WHERE L306T.CD_KAISYA   = :kaisyaCd
                         AND L306T.CD_TENPO    = :tenpoCd
                         AND L306T.CD_VCL      = :vclId
                    GROUP BY L306T.CD_VCL
                        , L011T.MJ_SYAMEI
                        , L011T.MJ_COLOR
                        , L011T.KJ_RIKUSIM
                        , L011T.KB_NOSYASYU
                        , L011T.CD_NOGYOTAID
                        , L011T.NO_NOSEIRI
                        , L306T.CD_VCL
                        , L306T.CD_RTT
                        , L306T.CD_ORGPAREA
                        , L306T.KB_KAISOST
                        , L306M_ORG.MJ_PANAMEP
                        , L306T.CD_DSTPAREA
                        , L306M_DST.MJ_PANAMEP
                        , L225T.DD_UMODORI
                        , L225T.TM_UMODORI
                        , L306T.DT_KSIJI
                        , L306T.CD_KASYAIN
                        , L224V.KJ_SYAINMEI";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":vclId", vclId));
                cmd.Parameters.Add(new OracleParameter(":common", L0Constant.TVWL012TConst.CD_KOTEI.KYOTSU));
                cmd.Parameters.Add(new OracleParameter(":kaiso", L0Constant.TVWL012TConst.CD_KOTEI.KAISO));

                var dt = new DataTable();
                Fill(dt, cmd);

                var dto = new KaisoInfo_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }
    }
}
