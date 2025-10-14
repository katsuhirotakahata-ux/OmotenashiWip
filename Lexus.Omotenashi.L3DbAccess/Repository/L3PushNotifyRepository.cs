using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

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
                         FROM TVWL240V L240V
                        WHERE CD_HANBAITEN = :CD_HANBAITEN
                        AND  CD_RTT = :CD_RTT";

                cmd.Parameters.Add(new OracleParameter(":CD_HANBAITEN", this.HanbaitenCd));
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
                      L240V.KN_OKYAKUSE,  -- お客様名カナ性
                      L240V.KN_OKYAKUME,  -- お客様名カナ名
                      L240V.KJ_OKYAKUM,   -- お客様名漢字
                      L240V.FG_NEW,       -- 新規フラグ
                      L241V.MJ_SSKAOIMG MJ_LKAOIMG,
                      L240V.MJ_SYASYU,
                      L240V.MJ_COLOR,
                      L240V.NO_NOSEIRI,
                      L240V.MJ_RYUUI,
                      CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM(L240V.KJ_KYAYOBI2)
                           WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM(L240V.KJ_KYAYOBI1)
                           WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM(L240V.KJ_KYAYOBI1) || '/' || TRIM(L240V.KJ_KYAYOBI2)
                      ELSE NULL END TOKKI, -- 特記事項
                      L240V.MJ_MOUSI,      -- 申し送り事項
                      L240V.CD_STAFF,      -- スタッフコード
                      L240V.CD_STAFFTEN,   -- スタッフ店舗コード
                      L240V.MJ_WTANTO,     -- 担当SC
                      L240V.KJ_MEKA,       -- 担当TS
                      L240V.MJ_UMOKUTEKI,  -- 来店目的
                      L240V.DT_KENTI,      -- 来店時間
                      L240V.DD_SGYOED,     -- 作業完了予定年月日
                      L240V.TM_SGYOED,     -- 作業完了予定時間
                      L225T.MJ_VCLPICNM,   --車両画像ファイル名
                      L302M.MJ_TABLENO,    -- テーブル名称
                      TRIM(L316M.MJ_TFLOORA || ' ' || L301M.MJ_TANAMEA || ' ' || L302MA.MJ_TABLENO) AS LAST_SEAT --最終座席
                    FROM 
                      TVWL310T L310T
                    LEFT JOIN 
                      TVWL240V L240V
                      ON L310T.CD_HANBAITEN  = L240V.CD_HANBAITEN
                      AND L310T.CD_RTT  = L240V.CD_RTT
                    LEFT JOIN
                      TVWL241V L241V
                      ON L310T.CD_HANBAITEN   = L241V.CD_HANBAITEN
                      AND L310T.CD_RTT   = L241V.CD_RTT
                      AND L310T.CD_CSTMR = L241V.CD_CSTMR
                    LEFT JOIN
                      TVWL225T L225T
                      ON L310T.CD_HANBAITEN = L225T.CD_HANBAITEN
                      AND L310T.CD_RTT = L225T.CD_RTT
                    LEFT JOIN 
                      TVWL302M L302M 
                      ON  L310T.CD_HANBAITEN   = L302M.CD_HANBAITEN
                      AND  L310T.CD_KAISYA   = L302M.CD_KAISYA
                      AND L310T.CD_TENPO    = L302M.CD_TENPO 
                      AND L310T.CD_TAREA    = L302M.CD_TAREA 
                      AND L310T.CD_TABLENO  = L302M.CD_TABLENO
                    LEFT JOIN ( 
                    SELECT
                      CD_HANBAITEN,
                      CD_RTT,
                      CD_TFLOOR,
                      CD_TENPO,
                      CD_TAREA,
                      CD_TABLENO,
                      DT_SAKUSEI,
                      ROW_NUMBER() OVER (PARTITION BY CD_RTT ORDER BY DT_SAKUSEI DESC) AS RN 
                       FROM TVWL321T 
                       WHERE CD_HANBAITEN = :hanbaitenCd 
                       AND KB_RCHIP = '1' 
                       AND KB_TFLOOR = '01' 
                       ORDER BY CD_HANBAITEN, DT_SAKUSEI DESC
                     ) L321T 
                       ON L310T.CD_HANBAITEN = L321T.CD_HANBAITEN
                       AND L310T.CD_RTT = L321T.CD_RTT 
                       AND L321T.RN = 1      
                    LEFT JOIN TVWL316M L316M
                      ON L310T.CD_HANBAITEN = L316M.CD_HANBAITEN
                      AND L310T.CD_KAISYA = L316M.CD_KAISYA
                      AND L310T.CD_TENPO = L316M.CD_TENPO
                      AND L321T.CD_TFLOOR = L316M.CD_TFLOOR
                    LEFT JOIN TVWL301M L301M
                      ON L310T.CD_HANBAITEN = L301M.CD_HANBAITEN
                      AND L310T.CD_KAISYA = L301M.CD_KAISYA
                      AND L310T.CD_TENPO = L301M.CD_TENPO
                      AND L321T.CD_TAREA = L301M.CD_TAREA
                    LEFT JOIN TVWL302M L302MA
                      ON L310T.CD_HANBAITEN = L302MA.CD_HANBAITEN
                      AND L310T.CD_KAISYA = L302MA.CD_KAISYA
                      AND L310T.CD_TENPO = L302MA.CD_TENPO
                      AND L321T.CD_TAREA = L302MA.CD_TAREA
                      AND L321T.CD_TABLENO = L302MA.CD_TABLENO
                    WHERE 
                           L310T.CD_HANBAITEN    = :hanbaitenCd
                       AND L310T.CD_KAISYA    = :kaisyaCd
                       AND L310T.CD_TENPO = :tenpoCd
                       AND L310T.CD_RTT   = :rttId
                       AND L310T.NO_RCHIP = :noChip";

                cmd.Parameters.Add(new OracleParameter(":hanbaitenCd", this.HanbaitenCd));
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":noChip", noChip));

                var dt = new DataTable();
                Fill(dt, cmd);
                var result = new SendOffInfo_DTO();

                if (dt.Rows.Count > 0)
                {
                    result.Number        = dt.Rows[0]["NO_NOSEIRI"].ToString();
                    result.CarName       = dt.Rows[0]["MJ_SYASYU"].ToString();
                    result.Color         = dt.Rows[0]["MJ_COLOR"].ToString();
                    result.Purpose       = dt.Rows[0]["MJ_UMOKUTEKI"].ToString();
                    result.Note          = dt.Rows[0]["MJ_RYUUI"].ToString();
                    result.ImageUrl      = dt.Rows[0]["MJ_LKAOIMG"].ToString();
                    result.oyakuMeiKana  = dt.Rows[0]["KN_OKYAKUSE"].ToString();
                    if (!string.IsNullOrEmpty(dt.Rows[0]["KN_OKYAKUME"].ToString()))
                    {
                        result.oyakuMeiKana += " " + dt.Rows[0]["KN_OKYAKUME"].ToString();
                    }
                    result.oyakuMeiKanji = dt.Rows[0]["KJ_OKYAKUM"].ToString();
                    result.newFlag       = dt.Rows[0]["FG_NEW"].ToString();
                    result.Tokki         = dt.Rows[0]["TOKKI"].ToString();
                    result.Mousiokuri    = dt.Rows[0]["MJ_MOUSI"].ToString();
                    result.CdStaff       = dt.Rows[0]["CD_STAFF"].ToString();
                    result.CdStaffTenpo  = dt.Rows[0]["CD_STAFFTEN"].ToString();
                    result.Tanto         = dt.Rows[0]["MJ_WTANTO"].ToString();
                    result.TantoTS       = dt.Rows[0]["KJ_MEKA"].ToString();
                    result.Raiten        = (DateTime)dt.Rows[0]["DT_KENTI"];
                    result.DdSagyo       = dt.Rows[0]["DD_SGYOED"].ToString();
                    result.TmSagyo       = dt.Rows[0]["TM_SGYOED"].ToString();
                    result.MjTable       = dt.Rows[0]["MJ_TABLENO"].ToString();
                    result.VclImageUrl   =dt.Rows[0]["MJ_VCLPICNM"].ToString();
                    result.LastSeat      = dt.Rows[0]["LAST_SEAT"].ToString();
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
                            L310T.CD_HANBAITEN = :hanbaiten
                        AND L310T.CD_RTT = :rttId
                        AND L310T.CD_CSTMR = :cstmrId";
                cmd.Parameters.Add(new OracleParameter(":hanbaiten", this.HanbaitenCd));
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
                      WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN
                      AND L310T.CD_KAISYA = :CD_KAISYA
                      AND L310T.CD_TENPO    = :CD_TENPO
                      AND L310T.CD_RTT      = :CD_RTT
                      AND L310T.NO_RCHIP    = :NO_RCHIP ";

                cmd.Parameters.Add(new OracleParameter(":CD_HANBAITEN", this.HanbaitenCd));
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
                            L310T.CD_HANBAITEN = :hanbaiten
                        AND L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttId
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.KB_DELETE = :noDelete";
                // AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                // AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                cmd.Parameters.Add(new OracleParameter(":hanbaiten", this.HanbaitenCd));
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":noDelete", L3Constant.DB.KB_DELETE.NO_DELETE));

                var dt = new DataTable();
                Fill(dt, cmd);
                return Convert.ToDecimal(dt.Rows[0][0]);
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
        public PUSH_STAFF_DTO GetSCName(decimal rttId)
        {
            PUSH_STAFF_DTO dto = new PUSH_STAFF_DTO();

            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SC名取得
                    SELECT CD_KAISYA
                         , CD_TENPO 
                         , CD_RTT
                         , LISTAGG(CD_SYAIN, '/') WITHIN GROUP (ORDER BY NO_SEQ)     AS CD_SYAIN
                         , LISTAGG(MJ_SYAINYAKU, '/') WITHIN GROUP (ORDER BY NO_SEQ) AS KJ_SYAINMEI
                      FROM TVWL318T 
                     WHERE CD_HANBAITEN     = :CD_HANBAITEN
                     AND CD_RTT      = :CD_RTT 
                     GROUP BY CD_HANBAITEN, CD_KAISYA , CD_TENPO ,CD_RTT";

                cmd.Parameters.Add(new OracleParameter(":CD_HANBAITEN", this.HanbaitenCd));
                cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttId));

                var dt = new DataTable();
                Fill(dt, cmd);
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }
            return dto;
        }


    }
}
