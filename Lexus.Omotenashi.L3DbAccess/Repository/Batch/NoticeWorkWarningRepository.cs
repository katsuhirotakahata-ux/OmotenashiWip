using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private INoticeWorkWarningRepository _NoticeWorkWarning = null;
        public INoticeWorkWarningRepository NoticeWorkWarning
        {
            get { return _NoticeWorkWarning ?? (_NoticeWorkWarning = new NoticeWorkWarningRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class NoticeWorkWarningRepository : L3BaseRepository, INoticeWorkWarningRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public NoticeWorkWarningRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 作業警告通知

        /// <summary>
        /// 再呈茶時刻超過取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<MC9L30340DTO> SelectTeicyaWarning(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                     SELECT L240V.CD_KAISYA,
                            L240V.CD_TENPO,
                            L240V.CD_RTT,
                            L240V.CD_VCL,
                            L240V.CD_CSTMR,
                            L240V.KN_SIYOSEI,
                            L240V.KN_SIYOMEI,
                            L240V.KJ_SIYOM,
                            L240V.MJ_SYASYU,
                            L240V.NO_NOSEIRI,
                            L240V.MJ_UMOKUTEKI,
                            L240V.KJ_TANSCMEI,
                            
                            L240V.DD_SGYOED,
                            L240V.TM_SGYOED,
                            L310T.CD_TAREA,
                            L301M.MJ_TANAMEA,
                            L310T.CD_TABLENO
                          , CASE WHEN COMPANION.HISSU_SUM IS NULL OR 
                                      COMPANION.HISSU_SUM > 0 THEN 1          
                                 ELSE 0 END TEICYA_HUYO                          -- 呈茶フラグ

                          , NVL(L307T.KB_YOTEI ,'0') AS KB_YOTEI                 -- 作業遅れ報告フラグ
                          , NVL(L307T.KB_KANRYO ,'0') AS KB_KANRYO               -- 作業完了報告フラグ
                           
                          , L240V.DD_UMODORI AS DD_UMODORI  -- 戻り日      
                          , L240V.TM_UMODORI AS TM_UMODORI  -- 戻り時間
                          
                          , L240V.DD_HKYOTEI AS DD_HKYOTEI  -- 引き渡し予定日
                          , L240V.TM_HKYOTEI AS TM_HKYOTEI  -- 引き渡し予定時間

                       FROM TVWL240V L240V
                      INNER JOIN TVWL310T L310T
                         ON L240V.CD_RTT = L310T.CD_RTT
                        AND L240V.CD_KAISYA = L310T.CD_KAISYA
                        AND L240V.CD_TENPO = L310T.CD_TENPO
                       LEFT JOIN TVWL301M L301M
                         ON L310T.CD_KAISYA = L301M.CD_KAISYA
                        AND L310T.CD_TENPO = L301M.CD_TENPO
                        AND L310T.CD_TAREA = L301M.CD_TAREA
                       LEFT JOIN TVWL307T L307T
                         ON L240V.CD_KAISYA = L307T.CD_KAISYA
                        AND L240V.CD_TENPO  = L307T.CD_TENPO
                        AND L240V.CD_RTT    = L307T.CD_RTT
                       LEFT JOIN ( SELECT L241V.CD_RTT
                                        , SUM( CASE WHEN L301T.KB_THUYO = '0' THEN 1 
                                                    ELSE 0 END) AS HISSU_SUM 
                                     FROM TVWL241V L241V
                                     LEFT JOIN TVWL301T L301T
                                       ON L241V.CD_CSTMR = L301T.CD_CSTMR
                                      AND TO_CHAR(L241V.DT_SAKUSEI,'YYYY-MM-DD') = DD_RAITEN
                                      AND TO_CHAR(SYSTIMESTAMP,'YYYY-MM-DD') = DD_RAITEN
                                    GROUP BY L241V.CD_RTT ) COMPANION
                         ON L240V.CD_RTT = COMPANION.CD_RTT
                      WHERE L301M.CD_KAISYA = '02'
                        AND L301M.CD_TENPO = '108'
                        AND L301M.KB_TAREA = 01
                        AND L310T.KB_DELETE = '0'          
                        AND L310T.DD_TAITEN IS NULL        
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    ";

                // パラメータ設定
                /*
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);
                */ 

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30340DTO> teicyaWarningList = new List<MC9L30340DTO>();
                CommonUtil.SetDTOListValueFromDataTable(teicyaWarningList, dt);

                return teicyaWarningList;
            }
        }


        #endregion
    }
}
