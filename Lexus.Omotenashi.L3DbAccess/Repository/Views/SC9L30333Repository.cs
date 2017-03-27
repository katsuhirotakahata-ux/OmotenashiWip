using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30333Repository _SC9L30333 = null;
        public ISC9L30333Repository SC9L30333
        {
            get { return _SC9L30333 ?? (_SC9L30333 = new SC9L30333Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public class SC9L30333Repository : L3BaseRepository, ISC9L30333Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// フロアマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public FloorM_DTO GetFloorMaster(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- フロアマスタ取得
                      SELECT
                          L316M.KB_TFLOOR
                        , L316M.MJ_TFLOORP
                        , L316M.MJ_TFLOORA
                        , L316M.KB_MGRTFLR
                        --, L316M.CD_MVTFAREA
                        , L316M.FL_TAITEN
                        , L316M.NO_DISPORDR
                      FROM
                        TVWL316M L316M
                      WHERE
                            L316M.CD_KAISYA = :kaisya
                        AND L316M.CD_TENPO  = :tenpo
                        AND L316M.CD_TFLOOR = :floor";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = new FloorM_DTO();

                CommonUtil.SetDTOValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public SC9L30333_DTO GetVisitor(string funcId, string cdKaisya, string cdTenpo, decimal rttId, int chipNo)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                          L310T.CD_RTT
                        , L310T.CD_TAREA
                        , L310T.CD_TABLENO
                        , L310T.NO_RCHIP
                        , L310T.KB_RCHIP

                        , L240V.CD_KAISYA
                        , L240V.CD_TENPO
                        , L240V.DT_KENTI
                        , L240V.DT_UKETSIKE
                        , L240V.KJ_RIKUSIM
                        , L240V.KB_NOSYASYU
                        , L240V.CD_NOGYOTAI
                        , L240V.NO_NOSEIRI
                        , L240V.CD_GCAMERA
                        , L240V.KB_SYASYU
                        , L240V.KB_INOUT
                        , L240V.MJ_VCLPICNM
                        , L240V.KB_RTT
                        , L240V.CD_CSTMR
                        , L240V.KB_ONAJI
                        , L240V.KN_OKYAKUSE
                        , L240V.KN_OKYAKUME
                        , L240V.KJ_OKYAKUM
                        , L240V.KN_SIYOSEI
                        , L240V.KN_SIYOMEI
                        , L240V.KJ_SIYOM
                        , L240V.CD_VCL
                        , L240V.MJ_SYASYU
                        , L240V.MJ_COLOR
                        , L240V.DT_SHODO
                        , L240V.MJ_KONYUTENPO
                        , L240V.FG_NEW
                        , L240V.FG_YOTEI
                        , L240V.FG_TOHO
                        , L240V.CD_YOYAKU
                        , L240V.DT_YOYAKU
                        , L240V.TM_YOTEI
                        , L240V.MJ_DAISYAME
                        , L240V.FG_YOYAKU
                        , L240V.MJ_RTMOKUTEKI
                        , L240V.CD_TODOID
                        , L240V.FG_RYUUI
                        , L240V.FG_TOKUBETU
                        , L240V.FG_TANJYOBI
                        , L240V.FG_EKEA
                        , L240V.CD_UKEST
                        , L240V.CD_UKESYA
                        , L240V.CD_UMOKUTEKI
                        , L240V.MJ_UMOKUTEKI
                        , L240V.KB_UMATIGAISYUTU
                        , L240V.DD_UMODORI
                        , L240V.TM_UMODORI
                        , L240V.MJ_SNTAGYME
                        , L240V.CD_OUTAISC
                        , L240V.MJ_MEM
                        , L240V.DD_SGYOED
                        , L240V.TM_SGYOED
                        , L240V.NO_WASH
                        , L240V.KB_WASHMOTO
                        , L240V.KB_KYAKUZOKUSEI
                        , L240V.MJ_KYAKUZOKUSEI
                        , L240V.CD_TFLOOR
                        , L240V.DT_TAITEN
                        , L240V.CD_HONCSTMR
                        , L240V.MJ_SKAOIMG
                        , L240V.MJ_LKAOIMG
                        , L240V.MJ_SSKAOIMG
                        , L301M.CD_TFLOOR
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL301T L301T
                      ON
                            L310T.CD_KAISYA = L301T.CD_KAISYA
                        AND L310T.CD_TENPO  = L301T.CD_TENPO
                        AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                      LEFT JOIN
                        TVWL240V L240V
                      ON
                            L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                      LEFT JOIN
                        TVWL301M L301M
                      ON
                            L310T.CD_KAISYA = L301M.CD_KAISYA
                        AND L310T.CD_TENPO  = L301M.CD_TENPO
                        AND L310T.CD_TAREA  = L301M.CD_TAREA
                      WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.CD_RTT    = :rttID
                        AND L310T.NO_RCHIP  = :chipNo
                        AND L310T.DD_TAITEN IS NULL
                        AND L301T.DD_RAITEN = :NOW_DATE";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rttId", rttId);
                cmd.Add(":chipNo", chipNo);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new SC9L30333_DTO();

                CommonUtil.SetDTOValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333_DTO> GetVisitorInFloor(string funcId, string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- 来店者情報取得(SC9L30333)
                    SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID
                         , L240V.CD_CSTMR    AS CD_MCSTMR                       -- 来店通知の顧客ID(名義人)
                         , L241V.MJ_SKAOIMG  AS MJ_SKAOIMG                      -- チップの顔画像
                         , NVL(L240V.KJ_SIYOM, L240V.KJ_OKYAKUM) AS KJ_OKYAKUM  -- お客様名
                         , L240V.FG_NEW      AS FG_NEW                          -- 新規フラグ
                         , TRIM (L240V.MJ_SYASYU)   AS MJ_SYASYU                -- 車種
                         , L240V.NO_NOSEIRI  AS NO_NOSEIRI                      -- 登録番号
                         , L240V.CD_OUTAISC  AS CD_OUTAISC                      -- 応対SC社員コード
                         , L224V.KJ_SYAINMEI AS KJ_SYAINMEI                     -- 応対SC社員コード
                         , CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2) 
                                WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)
                                WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || '/' || TRIM (L240V.KJ_KYAYOBI2)
                           ELSE NULL END NOTE                                   -- 特記事項
                         , L240V.MJ_UMOKUTEKI AS MJ_UMOKUTEKI                   -- 来店目的
                         , L240V.DT_UKETSIKE  AS DT_UKETSIKE                    -- 受付時間
                    
                         , CASE WHEN L301M.KB_TAREA = '03' THEN '1' ELSE '0' END AS FL_RETURN                     -- 外出フラグ
                         
                         , L240V.DD_UMODORI AS DD_UMODORI  -- 戻り日      
                         , L240V.TM_UMODORI AS TM_UMODORI  -- 戻り時間
                         
                         , L240V.DD_HKYOTEI AS DD_HKYOTEI  -- 引き渡し予定日
                         , L240V.TM_HKYOTEI AS TM_HKYOTEI  -- 引き渡し予定時間
                         
                         , CASE WHEN L306T.CD_STTSWORK = '32' THEN '1' ELSE '0' END AS WORK_COMP                  -- 作業完了フラグ
                         , CASE WHEN L240V.FG_RYUUI = '1' OR 
                                     L240V.FG_TANJYOBI = '1' OR 
                                     L240V.FG_EKEA = '1' OR 
                                     ( L240V.CD_TODOID IS NOT NULL AND L240V.CD_TODOID <> 0) OR 
                                     L240V.MJ_SNTAGYME IS NOT NULL THEN '1' ELSE '0' END AS CSTMR_COLOR           -- お客様名色変更フラグ
                    
                         , L310T.CD_CSTMR    AS CD_CCSTMR                       -- お客様チップの顧客ID
                         , L310T.KB_RCHIP    AS KB_RCHIP                        -- チップ区分                                  
                         , L310T.NO_RCHIP    AS NO_RCHIP                        -- チップ番号
                         , L310T.KB_TSIJI    AS KB_TSIJI                        -- 呈茶指示
                         , L310T.DT_NTEICYA  AS DT_NTEICYA                      -- 次回呈茶時間
                         , L301M.CD_TFLOOR   AS CD_TFLOOR                       -- フロアコード
                         , L310T.CD_TAREA    AS CD_TAREA                        -- エリアコード
                         , L310T.CD_TABLENO  AS CD_TABLENO                      -- テーブルNo
                         , CASE WHEN COMPANION.CNT IS NULL THEN 0
                                ELSE COMPANION.CNT END COMPANION_CNT　　　　　　-- 同伴者人数
                         , CASE WHEN COMPANION.HISSU_SUM IS NULL OR COMPANION.HISSU_SUM > 0 THEN 1
                                ELSE 0 END TEICYA_HUYO                          -- 呈茶フラグ
                         , NVL(L307T.KB_YOTEI ,'0') AS KB_YOTEI                 -- 作業遅れフラグ
                         , NVL(L307T.KB_KANRYO ,'0') AS KB_KANRYO               -- 作業完了フラグ
                      FROM TVWL240V L240V
                    INNER JOIN TVWL310T L310T
                        ON L240V.CD_RTT = L310T.CD_RTT
                    LEFT JOIN TVWL301M L301M
                        ON L310T.CD_KAISYA = L301M.CD_KAISYA
                       AND L310T.CD_TENPO  = L301M.CD_TENPO
                       AND L310T.CD_TAREA  = L301M.CD_TAREA
                    LEFT JOIN TVWL301T L301T
                        ON L310T.CD_KAISYA = L301T.CD_KAISYA
                       AND L310T.CD_TENPO  = L301T.CD_TENPO
                       AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                       AND DD_RAITEN       = :NOW_DATE
                    LEFT JOIN TVWL224V L224V 
                        ON L240V.CD_KAISYA  = L224V.CD_KAISYA
                       AND L240V.CD_TENPO   = L224V.CD_TENPO
                       AND L240V.CD_OUTAISC = L224V.CD_SYAIN
                    LEFT JOIN TVWL306T L306T
                        ON L240V.CD_KAISYA = L306T.CD_KAISYA 
                       AND L240V.CD_VCL    = L306T.CD_VCL
                       AND L240V.CD_RTT    = L306T.CD_RTT
                    LEFT JOIN TVWL241V L241V
                        ON L241V.CD_RTT    = L310T.CD_RTT
                       AND L241V.CD_CSTMR  = L301T.CD_CSTMR
                    LEFT JOIN TVWL315T L315T
                        ON L240V.CD_RTT    = L315T.CD_RTT
                    LEFT JOIN TVWL307T L307T
                        ON L240V.CD_KAISYA = L307T.CD_KAISYA
                       AND L240V.CD_TENPO  = L307T.CD_TENPO
                       AND L240V.CD_RTT    = L307T.CD_RTT
                    LEFT JOIN ( SELECT L227T.CD_RTT
                                     , COUNT(1) AS CNT
                                     , SUM(CASE WHEN L301T.KB_THUYO = '0' THEN 1 
                                           ELSE 0 END) AS HISSU_SUM 
                                  FROM TVWL227T L227T
                             LEFT JOIN TVWL301T L301T
                                    ON L227T.CD_CSTMR = L301T.CD_CSTMR
                                   AND TO_CHAR(L227T.DT_SAKUSEI,'YYYY-MM-DD') = DD_RAITEN
                                   AND TO_CHAR(SYSTIMESTAMP,'YYYY-MM-DD')     = DD_RAITEN
                              GROUP BY L227T.CD_RTT) COMPANION
                         ON L240V.CD_RTT = COMPANION.CD_RTT
                    WHERE
                          L240V.CD_KAISYA = :kaisya
                      AND L240V.CD_TENPO  = :tenpo
                      AND L301M.CD_TFLOOR = :floor";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new List<SC9L30333_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333_DTO> GetVisitorInArea(string funcId, string cdKaisya, string cdTenpo, string cdArea)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                          L310T.CD_RTT
                        , L310T.CD_TAREA
                        , L310T.CD_TABLENO
                        , L310T.NO_RCHIP
                        , L310T.KB_RCHIP

                        , L240V.CD_KAISYA
                        , L240V.CD_TENPO
                        , L240V.DT_KENTI
                        , L240V.DT_UKETSIKE
                        , L240V.KJ_RIKUSIM
                        , L240V.KB_NOSYASYU
                        , L240V.CD_NOGYOTAI
                        , L240V.NO_NOSEIRI
                        , L240V.CD_GCAMERA
                        , L240V.KB_SYASYU
                        , L240V.KB_INOUT
                        , L240V.MJ_VCLPICNM
                        , L240V.KB_RTT
                        , L240V.CD_CSTMR
                        , L240V.KB_ONAJI
                        , L240V.KN_OKYAKUSE
                        , L240V.KN_OKYAKUME
                        , L240V.KJ_OKYAKUM
                        , L240V.KN_SIYOSEI
                        , L240V.KN_SIYOMEI
                        , L240V.KJ_SIYOM
                        , L240V.CD_VCL
                        , L240V.MJ_SYASYU
                        , L240V.MJ_COLOR
                        , L240V.DT_SHODO
                        , L240V.MJ_KONYUTENPO
                        , L240V.FG_NEW
                        , L240V.FG_YOTEI
                        , L240V.FG_TOHO
                        , L240V.CD_YOYAKU
                        , L240V.DT_YOYAKU
                        , L240V.TM_YOTEI
                        , L240V.MJ_DAISYAME
                        , L240V.FG_YOYAKU
                        , L240V.MJ_RTMOKUTEKI
                        , L240V.CD_TODOID
                        , L240V.FG_RYUUI
                        , L240V.FG_TOKUBETU
                        , L240V.FG_TANJYOBI
                        , L240V.FG_EKEA
                        , L240V.CD_UKEST
                        , L240V.CD_UKESYA
                        , L240V.CD_UMOKUTEKI
                        , L240V.MJ_UMOKUTEKI
                        , L240V.KB_UMATIGAISYUTU
                        , L240V.DD_UMODORI
                        , L240V.TM_UMODORI
                        , L240V.MJ_SNTAGYME
                        , L240V.CD_OUTAISC
                        , L240V.MJ_MEM
                        , L240V.DD_SGYOED
                        , L240V.TM_SGYOED
                        , L240V.NO_WASH
                        , L240V.KB_WASHMOTO
                        , L240V.KB_KYAKUZOKUSEI
                        , L240V.MJ_KYAKUZOKUSEI
                        , L240V.CD_TFLOOR
                        , L240V.DT_TAITEN
                        , L240V.CD_HONCSTMR
                        , L240V.MJ_SKAOIMG
                        , L240V.MJ_LKAOIMG
                        , L240V.MJ_SSKAOIMG
                        , L301M.CD_TFLOOR
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL301T L301T
                      ON
                            L310T.CD_KAISYA = L301T.CD_KAISYA
                        AND L310T.CD_TENPO  = L301T.CD_TENPO
                        AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                      LEFT JOIN
                        TVWL240V L240V
                      ON
                            L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                      LEFT JOIN
                        TVWL301M L301M
                      ON
                            L310T.CD_KAISYA = L301M.CD_KAISYA
                        AND L310T.CD_TENPO  = L301M.CD_TENPO
                        AND L310T.CD_TAREA  = L301M.CD_TAREA
                      WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.DD_TAITEN IS NULL
                        AND L301T.DD_RAITEN = :NOW_DATE
                        AND L301M.CD_TAREA  = :area";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":area", cdArea);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new List<SC9L30333_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }
    }
}
