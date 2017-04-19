using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30341Repository _SC9L30341 = null;
        public ISC9L30341Repository SC9L30341
        {
            get { return _SC9L30341 ?? (_SC9L30341 = new SC9L30341Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(外出客リストタブ)
    /// </summary>
    public class SC9L30341Repository : L3BaseRepository, ISC9L30341Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30341Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド

        /// <summary>
        /// 外出客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<SC9L30341_Visitor_DTO> GetAllClosedCustomer(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                  @"-- 外出客リスト画面(SC9L30341)
                    SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID               
                         , L240V.CD_CSTMR    AS CD_MCSTMR                       -- 来店通知の顧客ID(名義人)  
                         , L310T.NO_RCHIP    AS NO_RCHIP                        -- チップ番号               
                         , L240V.DD_UMODORI  AS DD_UMODORI                      -- 戻り日                   
                         , L240V.TM_UMODORI  AS TM_UMODORI                      -- 戻り時間                 
                         , L240V.KN_SIYOSEI  AS KN_SIYOSEI                      -- お名前（使用者姓)        
                         , L240V.KN_SIYOMEI  AS KN_SIYOMEI                      -- お名前（使用者名)        
                         , L240V.KJ_SIYOM    AS KJ_SIYOM                        -- お名前（使用者名漢字)      
                         , L240V.FG_NEW      AS FG_NEW                          -- お名前（新規フラグ）       
                         , L240V.CD_OUTAISC  AS CD_OUTAISC                      -- 応対SC社員コード          
                         , L224V.KJ_SYAINMEI AS KJ_SYAINMEI                     -- 応対SC社員コード          
                         , TRIM (L240V.MJ_SYASYU)   AS MJ_SYASYU                -- 車種                     
                         , L240V.MJ_COLOR   AS MJ_COLOR                         -- 車色                     
                         , L240V.KJ_RIKUSIM  AS KJ_RIKUSIM                      -- 登録NO（陸支名称）        
                         , L240V.KB_NOSYASYU AS KB_NOSYASYU                     -- 登録NO（車種区分）        
                         , L240V.CD_NOGYOTAI AS CD_NOGYOTAI                     -- 登録NO（業態コード）      
                         , L240V.NO_NOSEIRI  AS NO_NOSEIRI                      -- 登録NO（整理番号）        
                         , L240V.MJ_UMOKUTEKI AS MJ_UMOKUTEKI                   -- 来店目的                 
                         , L240V.CD_UMOKUTEKI AS CD_UMOKUTEKI                   -- 来店目的コード            

                         --, CASE WHEN L306T.CD_STTSWORK =  '32' THEN 2           -- 作業完了                 
                         --       WHEN L306T.CD_STTSWORK <> '01'                                             
                         --        AND L306T.CD_STTSWORK <> '10'                                             
                         --        AND L306T.CD_STTSWORK IS NOT NULL THEN 1       -- 作業中                  
                         --       ELSE 0                                          -- 待ち                    
                         --       END AS WORK_STATUS                              -- 作業完了フラグ           
                         , L306T.CD_STTSWORK AS CD_STTSWORK                     -- 作業ステータスコード
                         , L240V.CD_TAREA_SHOKI                                 -- 初期店内行先

                      FROM TVWL240V L240V
                    INNER JOIN TVWL310T L310T                
                         ON L240V.CD_RTT = L310T.CD_RTT      
                         AND L310T.KB_DELETE = :KB_DELETE           
                         AND L310T.NO_RCHIP =  :KB_PARENT_CHIP           
                         AND L310T.DD_TAITEN IS NULL         
                         AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')    
                    LEFT JOIN TVWL301M L301M
                         ON L310T.CD_KAISYA = L301M.CD_KAISYA
                         AND L310T.CD_TENPO = L301M.CD_TENPO
                         AND L310T.CD_TAREA = L301M.CD_TAREA
                    LEFT JOIN TVWL224V L224V 
                         ON L240V.CD_KAISYA = L224V.CD_KAISYA
                         AND L240V.CD_TENPO = L224V.CD_TENPO
                         AND L240V.CD_OUTAISC = L224V.CD_SYAIN
                    LEFT JOIN TVWL306T L306T
                         ON L240V.CD_KAISYA = L306T.CD_KAISYA 
                         AND L240V.CD_VCL = L306T.CD_VCL
                         AND L240V.CD_RTT = L306T.CD_RTT
                    WHERE L240V.CD_KAISYA = :CD_KAISYA
                        AND L240V.CD_TENPO  = :CD_TENPO
                        AND L301M.KB_TAREA = :TENPO_OUT
                    ORDER BY L240V.DD_UMODORI
                           , L240V.TM_UMODORI";

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);

                this.Fill(dt, cmd);

                var list = new List<SC9L30341_Visitor_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30341_Visitor_DTO>(list, dt);

                return list;
            }
        }

        #endregion
    }
}
