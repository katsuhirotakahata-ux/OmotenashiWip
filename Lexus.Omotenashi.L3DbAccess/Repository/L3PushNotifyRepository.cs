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
                      L240V.KN_SIYOSEI,   -- 使用者名カナ性
                      L240V.KN_SIYOMEI,   -- 使用者名カナ名
                      L240V.KJ_SIYOM,     -- 使用者名漢字
                      L240V.FG_NEW,       -- 新規フラグ
                      L226T.MJ_SSKAOIMG MJ_LKAOIMG,
                      L103M.MJ_MOKUA,
                      L240V.MJ_SYASYU,
                      L240V.MJ_COLOR,
                      L240V.NO_NOSEIRI,
                      CASE WHEN L012T1.MJ_RYUUI IS NOT NULL AND L012T2.MJ_RYUUI IS NOT NULL THEN concat(L012T1.MJ_RYUUI,concat(',',L012T2.MJ_RYUUI))  
                           WHEN L012T1.MJ_RYUUI IS NOT NULL THEN L012T1.MJ_RYUUI
                           ELSE L012T2.MJ_RYUUI
                      END MJ_RYUUI,
                      CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)    
                           WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)    
                           WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || '/' || TRIM (L240V.KJ_KYAYOBI2)
                      ELSE NULL END TOKKI, -- 特記事項
                      L240V.MJ_UMOKUTEKI  -- 来店目的
                    FROM 
                      TVWL310T L310T
                    LEFT JOIN 
                      TVWL240V L240V
                      ON L310T.CD_RTT  = L240V.CD_RTT
                    LEFT JOIN
                      TVWL227T L227T
                      ON L310T.CD_RTT   = L227T.CD_RTT
                      AND L310T.CD_CSTMR = L227T.CD_CSTMR
                    LEFT JOIN
                      TVWL226T L226T
                      ON L227T.CD_KAOTUTI = L226T.CD_KAOTUTI
                    LEFT JOIN
                      TVWL103M L103M
                      ON L240V.MJ_UMOKUTEKI = L103M.MJ_MOKUP
                    LEFT JOIN
                      TVWL012T L012T1
                      ON L240V.CD_CSTMR = L012T1.CD_CSTMR
                      AND L012T1.CD_KAISYA = :kaisyaCd
                     AND L012T1.CD_KOTEI = :HIKIWATASHI
                    LEFT JOIN
                      TVWL012T L012T2
                      ON L240V.CD_CSTMR = L012T2.CD_CSTMR
                      AND L012T2.CD_KAISYA = :kaisyaCd
                     AND L012T2.CD_KOTEI = :KYOTSU
                    WHERE 
                           L310T.CD_KAISYA    = :kaisyaCd
                       AND L310T.CD_TENPO = :tenpoCd
                       AND L310T.CD_RTT   = :rttId
                       AND L310T.NO_RCHIP = :noChip";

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
                    result.Number = dt.Rows[0]["NO_NOSEIRI"].ToString();
                    result.CarName = dt.Rows[0]["MJ_SYASYU"].ToString();
                    result.Color = dt.Rows[0]["MJ_COLOR"].ToString();
                    result.Purpose = dt.Rows[0]["MJ_MOKUA"].ToString();
                    result.Note = dt.Rows[0]["MJ_RYUUI"].ToString();
                    result.ImageUrl = dt.Rows[0]["MJ_LKAOIMG"].ToString();
                    result.siyoMeiKana = dt.Rows[0]["KN_SIYOSEI"].ToString();
                    if (!string.IsNullOrEmpty(dt.Rows[0]["KN_SIYOMEI"].ToString()))
                    {
                        result.siyoMeiKana += " " + dt.Rows[0]["KN_SIYOMEI"].ToString();
                    }
                    result.siyoMeiKanji = dt.Rows[0]["KJ_SIYOM"].ToString();
                    result.newFlag = dt.Rows[0]["FG_NEW"].ToString();
                    result.Tokki = dt.Rows[0]["TOKKI"].ToString();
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

        /// <summary>
        /// チップの情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public CHIP_INFO_DTO GetChipInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- チップ区分取得
                      SELECT 
                         NO_RCHIP
                       , CD_CSTMR
                       , KB_RCHIP
                       , CD_TAREA
                       , CD_TAREA
                       , KB_TSIJI
                       , DT_NTEICYA
                      FROM TVWL310T L310T
                      WHERE L310T.CD_KAISYA = :CD_KAISYA
                      AND L310T.CD_TENPO    = :CD_TENPO
                      AND L310T.CD_RTT      = :CD_RTT
                      AND L310T.NO_RCHIP    = :NO_RCHIP ";

                cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttId));
                cmd.Parameters.Add(new OracleParameter(":NO_RCHIP", chipNo));

                var dt = new DataTable();
                this.Fill(dt, cmd);
                CHIP_INFO_DTO dto = new CHIP_INFO_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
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
        /// 応対SCの名前を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        public string GetSCName(decimal rttId)
        {
            string ret = "";
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SC名取得
                        SELECT L224V.KJ_SYAINMEI
                          FROM TVWL240V L240V
                     LEFT JOIN TVWL224V L224V
                            ON L240V.CD_KAISYA   = L224V.CD_KAISYA 
                           AND L240V.CD_TENPO    = L224V.CD_TENPO
                           AND L240V.CD_OUTAISC  = L224V.CD_SYAIN
                         WHERE L240V.CD_RTT      = :CD_RTT ";
                cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttId));

                var dt = new DataTable();
                Fill(dt, cmd);
                if (dt.Rows.Count > 0) 
                {
                    ret = dt.Rows[0][0].ToString();
                }
            }
            return ret;
        }


    }
}
