using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.Common.Constant;
using System.Text;
using System;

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
        public List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                  @"-- 外出客リスト画面(SC9L30341)
                    SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID               
                         , L240V.CD_CSTMR    AS CD_CSTMR                        -- 来店通知の顧客ID(名義人)  
                         , L310T.NO_RCHIP    AS NO_RCHIP                        -- チップ番号               
                         , L240V.DT_KENTI    AS DT_KENTI                        -- 来店時間（検知日時）
                         , L240V.DD_UMODORI  AS DD_UMODORI                      -- 戻り日                   
                         , L240V.TM_UMODORI  AS TM_UMODORI                      -- 戻り時間
                         , L240V.DD_HKYOTEI  AS DD_HKYOTEI                      -- 引渡予定年月日
                         , L240V.TM_HKYOTEI  AS TM_HKYOTEI                      -- 引渡予定時間
                         , L240V.KN_SIYOSEI  AS KN_SIYOSEI                      -- お名前（使用者姓)        
                         , L240V.KN_SIYOMEI  AS KN_SIYOMEI                      -- お名前（使用者名)        
                         , L240V.KJ_SIYOM    AS KJ_SIYOM                        -- お名前（使用者名漢字)      
                         , L240V.KJ_TANSCMEI AS KJ_TANSCMEI                     -- 担当SC名
                         , TRIM (L240V.MJ_SYASYU)   AS MJ_SYASYU                -- 車種                     
                         , L240V.MJ_COLOR   AS MJ_COLOR                         -- 車色                     
                         , L240V.KJ_RIKUSIM  AS KJ_RIKUSIM                      -- 登録NO（陸支名称）        
                         , L240V.KB_NOSYASYU AS KB_NOSYASYU                     -- 登録NO（車種区分）        
                         , L240V.CD_NOGYOTAI AS CD_NOGYOTAI                     -- 登録NO（業態コード）      
                         , L240V.NO_NOSEIRI  AS NO_NOSEIRI                      -- 登録NO（整理番号）        
                         , L240V.MJ_UMOKUTEKI AS MJ_UMOKUTEKI                   -- 来店目的                 
                         , L240V.CD_UMOKUTEKI AS CD_UMOKUTEKI                   -- 来店目的コード            
                         , L313T.CD_MAINTSTAT AS CD_MAINTSTAT                   -- 整備ステータス
                         , L313T.CD_WASHSTAT AS CD_WASHSTAT                     -- 洗車ステータス
                         , L313T.CD_WIPESTAT AS CD_WIPESTAT                     -- 拭上ステータス
                         , L240V.CD_TAREA_SHOKI AS CD_TAREA_SHOKI               -- 戻り時店内エリアコード
                         , L306T.CD_PAREA    AS CD_PAREA                        -- 駐車エリアコード
                         , L319M.MJ_PANAMEP    AS MJ_PANAMEP                    -- 駐車場名称(PC表示名称)
                         , L306T.KB_VEKEY    KB_VEKEY                           -- 鍵ステータス
                         , L240V.MJ_MOUSI    AS MJ_BIKO                         -- メモ
                         , L240V.CD_VCL    AS CD_VCL                            -- 車両ID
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
                    LEFT JOIN TVWL313T L313T
                         ON L240V.CD_KAISYA = L313T.CD_KAISYA 
                         AND L240V.CD_RTT = L313T.CD_RTT
                    LEFT JOIN TVWL306T L306T
                         ON L240V.CD_KAISYA = L306T.CD_KAISYA 
                         AND L240V.CD_TENPO = L306T.CD_TENPO
                         AND L240V.CD_RTT = L306T.CD_RTT
                    LEFT JOIN TVWL319M L319M
                         ON L306T.CD_KAISYA = L319M.CD_KAISYA 
                         AND L306T.CD_TENPO = L319M.CD_TENPO
                         AND L306T.CD_PAREA = L319M.CD_PAREA
                    LEFT JOIN TVWL319M L319M
                         ON L306T.CD_KAISYA = L319M.CD_KAISYA 
                         AND L306T.CD_TENPO = L319M.CD_TENPO
                         AND L306T.CD_PAREA = L319M.CD_PAREA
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


        /// <summary>
        /// 外出エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public SC9L30341_TENPO_OUT_DTO GetOutTenpo(string kaisyaCd, string tenpoCd) 
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 外出エリアコード(AC9L30312) ");
            sb.AppendLine("    SELECT L301M.CD_TAREA,                       ");
            sb.AppendLine("           L301M.CD_TFLOOR                       ");
            sb.AppendLine("      FROM TVWL301M L301M                        ");
            sb.AppendLine("  WHERE                                          ");
            sb.AppendLine("        L301M.CD_KAISYA = :CD_KAISYA             ");
            sb.AppendLine("    AND L301M.CD_TENPO  = :CD_TENPO              ");
            sb.AppendLine("    AND L301M.KB_TAREA  = :KB_TAREA              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":KB_TAREA", L3Constant.DB.KB_TAREA.TENPO_OUT);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    SC9L30341_TENPO_OUT_DTO data = new SC9L30341_TENPO_OUT_DTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }

        /// <summary>
        /// 戻り先エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public SC9L30341_TENPO_OUT_DTO GetReturnTAreaCd(string kaisyaCd, string tenpoCd, string returnTAreaCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 入口エリアコード(AC9L30312)                               ");
            sb.AppendLine("SELECT L301M.CD_TAREA,                                        ");
            sb.AppendLine("       L301M.CD_TFLOOR                                        ");
            sb.AppendLine("  FROM TVWL301M L301M                                         ");
            sb.AppendLine(" WHERE L301M.CD_KAISYA = :CD_KAISYA                           ");
            sb.AppendLine("   AND L301M.CD_TENPO  = :CD_TENPO                            ");
            sb.AppendLine("   AND L301M.KB_TAREA  = :ENTRANCE                            ");
            sb.AppendLine("   AND L301M.CD_TFLOOR = (SELECT L301M.CD_TFLOOR              ");
            sb.AppendLine("                            FROM TVWL301M L301M               ");
            sb.AppendLine("                           WHERE L301M.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("                             AND L301M.CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("                             AND L301M.CD_TAREA  = :CD_TAREA) ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":ENTRANCE", L3Constant.DB.KB_TAREA.ENTRANCE);
                cmd.Add(":CD_TAREA", returnTAreaCd);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    SC9L30341_TENPO_OUT_DTO data = new SC9L30341_TENPO_OUT_DTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }


        /// <summary>
        /// 駐車エリアマスタ取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<SC9L30341_PAREA_DTO> GetPAreaMaster(string kaisyaCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 駐車エリアマスタ取得(SC9L30341)                           ");
            sb.AppendLine("SELECT L319M.CD_PAREA,                                        ");
            sb.AppendLine("       L319M.MJ_PANAMEP                                       ");
            sb.AppendLine("  FROM TVWL319M L319M                                         ");
            sb.AppendLine(" WHERE L319M.CD_KAISYA   = :CD_KAISYA                         ");
            sb.AppendLine("   AND L319M.CD_TENPO    = :CD_TENPO                          ");
            sb.AppendLine("   AND L319M.FL_OUTAREA  = :DISP                              ");
            sb.AppendLine(" ORDER BY NO_OUTAREA ASC                                      ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":DISP", L3Constant.DB.FL_OUTAREA.DISP);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    List<SC9L30341_PAREA_DTO> dataList = new List<SC9L30341_PAREA_DTO>();
                    CommonUtil.SetDTOListValueFromDataTable<SC9L30341_PAREA_DTO>(dataList, dt);

                    return dataList;
                }
            }
        }

        #endregion

        #region カギ、駐車エリアコード更新
        /// <summary>
        /// カギ、駐車エリアコード更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象区分</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int UpdateVehicleData(string kaisyaCd, string tenpoCd, decimal rttId, int updateClm, string param)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- カギ、駐車エリアコード更新(SC9L30341) --");
            sb.AppendLine(" UPDATE TVWL306T");
            sb.AppendLine("   SET");
            switch (updateClm)
            {
                case 0:
                    //鍵区分を更新
                    sb.AppendLine("    KB_VEKEY   = :VALUE");
                    break;
                case 1:
                    //駐車エリアコード
                    sb.AppendLine("    CD_PAREA   = :VALUE");
                    break;
                default:
                    break;
            }
            sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("   AND CD_RTT      = :CD_RTT");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":VALUE", param);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }
        #endregion
    }
}
