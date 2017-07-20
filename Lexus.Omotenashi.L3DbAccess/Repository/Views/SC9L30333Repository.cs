using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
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
            get { return _SC9L30333 ?? (_SC9L30333 = DbProxy<ISC9L30333Repository>.Create(new SC9L30333Repository(this))); }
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
        private readonly string _sqlBase =
             @"-- 来店者情報取得(SC9L30333)
               SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID
                    , L240V.CD_CSTMR    AS CD_MCSTMR                       -- 来店通知の顧客ID(名義人)
                    , L241V.MJ_SKAOIMG  AS MJ_SKAOIMG                      -- チップの顔画像
                    , L240V.KN_OKYAKUSE        --お客様名カナ姓
                    , L240V.KN_OKYAKUME        --お客様名カナ名
                    , NVL(L240V.KJ_OKYAKUM, L240V.KJ_SIYOM) AS KJ_OKYAKUM  -- お客様名
                    , L240V.FG_NEW      AS FG_NEW                          -- 新規フラグ
                    , TRIM (L240V.MJ_SYASYU)   AS MJ_SYASYU                -- 車種
                    , L240V.NO_NOSEIRI  AS NO_NOSEIRI                      -- 登録番号
                    , L318T_G.SC_CODE  AS CD_OUTAISC                       -- 応対SCコード
                    , L318T_G.SC_NAME  AS KJ_SYAINMEI                      -- 応対SC社員コード
                    , CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2) 
                           WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)
                           WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || '/' || TRIM (L240V.KJ_KYAYOBI2)
                      ELSE NULL END NOTE                                   -- 特記事項
                    , L240V.CD_UMOKUTEKI AS CD_UMOKUTEKI                   -- 来店目的
                    , L240V.MJ_MOKUP AS MJ_UMOKUTEKI                       -- 来店目的
                    , L240V.DT_UKETSIKE  AS DT_UKETSIKE                    -- 受付時間
                    , L240V.DT_GMODORI                                     -- 外出戻り日時
                    , L240V.DT_KENTI     AS DT_KENTI                       -- 検知時間
               
                    , CASE WHEN L301M.KB_TAREA = :TENPO_OUT THEN '1' ELSE '0' END AS FL_RETURN                     -- 外出フラグ

                    , L240V.KB_UMATIGAISYUTU AS KB_UMATIGAISYUTU   -- 受付時待ち外出区分             
                    , L240V.DD_UMODORI AS DD_UMODORI               -- 戻り日      
                    , L240V.TM_UMODORI AS TM_UMODORI               -- 戻り時間
                    , L240V.DD_SGYOED  AS DD_SGYOED                -- 作業完了日                               
                    , L240V.TM_SGYOED  AS TM_SGYOED                -- 作業完了時間                             
                    , L240V.DD_HKYOTEI AS DD_HKYOTEI               -- 引き渡し予定日
                    , L240V.TM_HKYOTEI AS TM_HKYOTEI               -- 引き渡し予定時間
                    , L315T.DT_WORKCOMP AS DT_WORKCOMP             -- 作業完了予定時間 

                    , CASE WHEN L240V.CD_UMOKUTEKI = '10' or L240V.CD_UMOKUTEKI = '20' THEN '1' ELSE '0' END AS FL_WORK  
                    , L313T.CD_MAINTSTAT AS CD_MAINTSTAT  -- 整備ステータス
                    , L313T.CD_WASHSTAT  AS CD_WASHSTAT   -- 洗車ステータス 
                    , L313T.CD_WIPESTAT  AS CD_WIPESTAT   -- 拭上ステータス 
                    , L315T.DT_DISABLED  AS DT_WASHCANCEL -- 洗車キャンセル日時

                    , CASE WHEN (L240V.CD_UMOKUTEKI = '10' AND L313T.CD_MAINTSTAT =  '30' AND L313T.CD_WASHSTAT =  '30' AND L313T.CD_WIPESTAT =  '30')
                             OR (L240V.CD_UMOKUTEKI = '20' AND L313T.CD_WASHSTAT =  '30' AND L313T.CD_WIPESTAT =  '30')  THEN 2             -- 作業完了   
                           WHEN (L240V.CD_UMOKUTEKI = '10' AND L313T.CD_MAINTSTAT <> '01' AND L313T.CD_WASHSTAT <> '01' AND L313T.CD_WIPESTAT <> '01')
                             OR (L240V.CD_UMOKUTEKI = '20' AND L313T.CD_WASHSTAT  <> '01' AND L313T.CD_WIPESTAT <> '01') THEN 1             -- 作業中 
                           ELSE 0                                            -- 待ち       
                      END AS WORK_STATUS          -- 作業完了フラグ  

                    , CASE WHEN L240V.FG_RYUUI = '1' OR 
                                L240V.FG_TANJYOBI = '1' OR 
                                L240V.FG_EKEA = '1' OR 
                                ( L240V.CD_TODOID IS NOT NULL AND L240V.CD_TODOID <> 0) OR 
                                L240V.MJ_SNTAGYME IS NOT NULL THEN '1' ELSE '0' END AS CSTMR_COLOR           -- お客様名色変更フラグ
                    , L240V.CD_TODOID   AS CD_TODOID                       -- 申し送り有無           
                    , L240V.MJ_MOUSI    AS MJ_MOUSI                        -- 申し送り事項            
                    , L240V.CD_VCL      AS CD_VCL                          -- 車両ID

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
                    , NVL(L307T.KB_YOTEI ,'0') AS KB_YOTEI                 -- 作業遅れ報告フラグ
                    , NVL(L307T.KB_KANRYO ,'0') AS KB_KANRYO               -- 作業完了報告フラグ

                    , L310T.FL_TSIJI    AS FL_TSIJI                        -- 再呈茶遅延通知フラグ
                    , L310T.CD_TSIJISC  AS CD_TSIJISC                      -- 再呈茶遅延応対社員コード
                    , L307T.FL_WDELAYPH AS FL_WDELAY                       -- 作業遅延報告通知フラグ
                    , L307T.CD_WDELAYSC AS CD_WDELAYSC                     -- 作業遅延報告社員コード
                    , L307T.FL_WCOMPPH  AS FL_WCOMP                        -- 作業完了報告通知フラグ
                    , L307T.CD_WCOMPSC  AS CD_WCOMPSC                      -- 作業完了報告社員コード
                    , L313T.DT_MAINTED  AS DT_MAINTED                      -- 整備終了実績日時
                    , L313T.DT_WIPEED   AS DT_WIPEED                       -- 拭き上げ終了実績日時
                    , L240V.MJ_RTMEMO   AS MJ_RTMEMO                       -- 呈茶メモ 
                 FROM TVWL240V L240V
           INNER JOIN TVWL310T L310T
                   ON L240V.CD_RTT = L310T.CD_RTT      
                  AND L310T.KB_DELETE = '0'          
                  AND L310T.DD_TAITEN IS NULL        
                  AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
            LEFT JOIN TVWL301M L301M
                   ON L310T.CD_KAISYA = L301M.CD_KAISYA
                  AND L310T.CD_TENPO  = L301M.CD_TENPO
                  AND L310T.CD_TAREA  = L301M.CD_TAREA
            LEFT JOIN TVWL301T L301T
                   ON L310T.CD_KAISYA = L301T.CD_KAISYA
                  AND L310T.CD_TENPO  = L301T.CD_TENPO
                  AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                  AND L301T.DD_RAITEN = :NOW_DATE
            LEFT JOIN (         
                    SELECT CD_KAISYA  
                         , CD_TENPO   
                         , CD_RTT     
                         , LISTAGG(CD_SYAIN, '/') WITHIN GROUP (ORDER BY NO_SEQ) AS SC_CODE 
                         , LISTAGG(MJ_SYAINYAKU, '/') WITHIN GROUP (ORDER BY NO_SEQ) AS SC_NAME  
                      FROM TVWL318T                         
                     GROUP BY CD_KAISYA , CD_TENPO ,CD_RTT  
                      )  L318T_G  
                   ON L240V.CD_RTT = L318T_G.CD_RTT
            LEFT JOIN TVWL307T L307T
                   ON L240V.CD_KAISYA = L307T.CD_KAISYA
                  AND L240V.CD_TENPO  = L307T.CD_TENPO
                  AND L240V.CD_RTT    = L307T.CD_RTT
            LEFT JOIN ( SELECT L241V.CD_RTT
                             , COUNT(1) AS CNT
                             , SUM( CASE WHEN L301T.KB_THUYO = '0' THEN 1 
                               ELSE 0 END) AS HISSU_SUM
                          FROM TVWL241V L241V
                          LEFT JOIN TVWL301T L301T
                            ON L241V.CD_CSTMR = L301T.CD_CSTMR
                           AND TO_CHAR(L241V.DT_SAKUSEI,'YYYY-MM-DD') = DD_RAITEN
                           AND TO_CHAR(SYSTIMESTAMP,'YYYY-MM-DD') = DD_RAITEN
                         GROUP BY L241V.CD_RTT ) COMPANION
                   ON L240V.CD_RTT = COMPANION.CD_RTT
            LEFT JOIN TVWL241V L241V
                   ON L310T.CD_RTT   = L241V.CD_RTT
                  AND L310T.CD_CSTMR = L241V.CD_CSTMR
            LEFT JOIN TVWL313T L313T
                   ON L240V.CD_KAISYA = L313T.CD_KAISYA
                  AND L240V.CD_VCL    = L313T.CD_VCL
                  AND L240V.CD_RTT    = L313T.CD_RTT
            LEFT JOIN TVWL315T L315T
                 ON L315T.CD_KAISYA    = L313T.CD_KAISYA   
                 AND L315T.CD_TENPO    = L313T.CD_TENPO    
                 AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN 
                 AND L315T.NO_WASH     = L313T.NO_WASH     


";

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
        public SC9L30333_DTO GetVisitor(string cdKaisya, string cdTenpo, decimal rttId, int chipNo)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = _sqlBase +
                    @"WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.CD_RTT    = :rttId
                        AND L310T.NO_RCHIP  = :chipNo";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rttId", rttId);
                cmd.Add(":chipNo", chipNo);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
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
        public IEnumerable<SC9L30333_DTO> GetVisitorInFloor(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = _sqlBase +
                    @"WHERE
                            L240V.CD_KAISYA = :kaisya
                        AND L240V.CD_TENPO  = :tenpo
                        AND L301M.CD_TFLOOR = :floor
                      ";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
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
        public IEnumerable<SC9L30333_DTO> GetVisitorInArea(string cdKaisya, string cdTenpo, string cdArea)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = _sqlBase +
                    @"WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L301M.CD_TAREA  = :area";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":area", cdArea);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new List<SC9L30333_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得(グループ単位)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333_DTO> GetVisitorGroup(string cdKaisya, string cdTenpo, decimal rttId)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = _sqlBase +
                    @"WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.CD_RTT    = :rttId";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rttId", rttId);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new List<SC9L30333_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得(テーブル単位)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="area"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333_DTO> GetVisitorInTable(string cdKaisya, string cdTenpo, string area, string table)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = _sqlBase +
                    @"WHERE
                            L310T.CD_KAISYA  = :kaisya
                        AND L310T.CD_TENPO   = :tenpo
                        AND L310T.CD_TAREA   = :tarea
                        AND L310T.CD_TABLENO = :tableNo";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":tarea", area);
                cmd.Add(":tableNo", table);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new List<SC9L30333_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333Companion_DTO> GetCompanionList(string cdKaisya, string cdTenpo, decimal rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- 同伴者ステータス取得(SC9L30333-GetCompanionList)
                          SELECT L241V.CD_RTT
                               , L241V.CD_CSTMR
                               , L241V.MJ_SKAOIMG
                            FROM TVWL241V L241V
                           WHERE L241V.CD_KAISYA = :kaisya
                             AND L241V.CD_TENPO  = :tenpo
                             AND L241V.CD_RTT    = :rtt";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rtt", rttId);
                Fill(dt, cmd);

                var result = new List<SC9L30333Companion_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="includeOut">退店済みも結果に含めるかのフラグ</param>
        /// <returns></returns>
        public SC9L30333_DTO GetAreaCode(string kaisyaCd, string tenpoCd, decimal rttId, int chipNo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                          L310T.CD_TAREA
                        , L310T.CD_TABLENO
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttId
                        AND L310T.NO_RCHIP  = :chipNo
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.KB_DELETE = :noDel";
                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":rttId", rttId);
                cmd.Add(":chipNo", chipNo);
                cmd.Add(":noDel", L3Constant.DB.KB_DELETE.NO_DELETE);

                Fill(dt, cmd);
                var dto = new SC9L30333_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }
    }
}
