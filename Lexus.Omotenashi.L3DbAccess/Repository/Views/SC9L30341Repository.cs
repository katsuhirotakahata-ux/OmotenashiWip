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
                           , L240V.KN_OKYAKUSE AS KN_OKYAKUSE                     -- お名前（お客様カナ姓)        
                           , L240V.KN_OKYAKUME AS KN_OKYAKUME                     -- お名前（お客様カナ名)        
                           , L240V.KJ_OKYAKUM  AS KJ_OKYAKUM                      -- お名前（お客さま名漢字)      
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
                        FROM TVWL310T L310T
                       INNER JOIN TVWL240V L240V
                             ON  L310T.CD_RTT   =  L240V.CD_RTT
                             AND L310T.CD_KAISYA = L240V.CD_KAISYA
                             AND L310T.CD_TENPO =  L240V.CD_TENPO
                       INNER JOIN TVWL301M L301M
                             ON L310T.CD_KAISYA  = L301M.CD_KAISYA
                             AND L310T.CD_TENPO  = L301M.CD_TENPO
                             AND L310T.CD_TAREA  = L301M.CD_TAREA
                             AND L301M.KB_TAREA  = :TENPO_OUT
                        LEFT JOIN TVWL313T L313T
                             ON  L240V.CD_KAISYA = L313T.CD_KAISYA 
                             AND L240V.CD_TENPO  = L313T.CD_TENPO
                             AND L240V.CD_VCL    = L313T.CD_VCL
                             AND L240V.CD_RTT    = L313T.CD_RTT
                        LEFT JOIN TVWL306T L306T
                             ON L240V.CD_KAISYA  = L306T.CD_KAISYA 
                             AND L240V.CD_TENPO  = L306T.CD_TENPO
                             AND L240V.CD_RTT    = L306T.CD_RTT
                        LEFT JOIN TVWL319M L319M
                             ON L306T.CD_KAISYA  = L319M.CD_KAISYA 
                             AND L306T.CD_TENPO  = L319M.CD_TENPO
                             AND L306T.CD_PAREA  = L319M.CD_PAREA
                       WHERE L310T.CD_KAISYA    = :CD_KAISYA
                             AND L310T.CD_TENPO   = :CD_TENPO
                             AND L310T.KB_RCHIP   = :KB_PARENT_CHIP
                             AND L310T.KB_DELETE  = :KB_DELETE           
                             AND L310T.DD_TAITEN IS NULL
                       ORDER BY NVL(L240V.DD_UMODORI,'00000000')
                              , NVL(L240V.TM_UMODORI,'-999')
                              , L240V.CD_RTT";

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
        /// 外出客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <returns></returns>
        public List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd, int target, string word)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {

                //検索設定
                string condition = "";
                switch (target)
                {
                    case 1:
                        //名前検索の場合
                        condition = "   AND L240V.KJ_OKYAKUM    LIKE :WORD                         ";
                        break;
                    case 2:
                        //車番検索の場合
                        condition = "   AND L240V.NO_NOSEIRI    LIKE :WORD                         ";
                        break;
                    default:
                        break;
                }

                cmd.CommandText =
                  @"-- 外出客リスト画面(SC9L30341)
                      SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID               
                           , L240V.CD_CSTMR    AS CD_CSTMR                        -- 来店通知の顧客ID(名義人)  
                           , L310T.NO_RCHIP    AS NO_RCHIP                        -- チップ番号               
                           , L240V.DT_KENTI    AS DT_KENTI                        -- 来店時間（検知日時）
                           , NVL(L240V.DD_UMODORI,'00000000')  AS DD_UMODORI      -- 戻り日                   
                           , NVL(L240V.TM_UMODORI,'-999')      AS TM_UMODORI      -- 戻り時間
                           , L240V.DD_HKYOTEI  AS DD_HKYOTEI                      -- 引渡予定年月日
                           , L240V.TM_HKYOTEI  AS TM_HKYOTEI                      -- 引渡予定時間
                           , L240V.KN_OKYAKUSE AS KN_OKYAKUSE                     -- お名前（お客様カナ姓)        
                           , L240V.KN_OKYAKUME AS KN_OKYAKUME                     -- お名前（お客様カナ名)        
                           , L240V.KJ_OKYAKUM  AS KJ_OKYAKUM                      -- お名前（お客さま名漢字)      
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
                        FROM TVWL310T L310T
                       INNER JOIN TVWL240V L240V
                             ON  L310T.CD_RTT   =  L240V.CD_RTT
                             AND L310T.CD_KAISYA = L240V.CD_KAISYA
                             AND L310T.CD_TENPO =  L240V.CD_TENPO
                       INNER JOIN TVWL301M L301M
                             ON L310T.CD_KAISYA  = L301M.CD_KAISYA
                             AND L310T.CD_TENPO  = L301M.CD_TENPO
                             AND L310T.CD_TAREA  = L301M.CD_TAREA
                             AND L301M.KB_TAREA  = :TENPO_OUT
                        LEFT JOIN TVWL313T L313T
                             ON  L240V.CD_KAISYA = L313T.CD_KAISYA 
                             AND L240V.CD_TENPO  = L313T.CD_TENPO
                             AND L240V.CD_VCL    = L313T.CD_VCL
                             AND L240V.CD_RTT    = L313T.CD_RTT
                        LEFT JOIN TVWL306T L306T
                             ON L240V.CD_KAISYA  = L306T.CD_KAISYA 
                             AND L240V.CD_TENPO  = L306T.CD_TENPO
                             AND L240V.CD_RTT    = L306T.CD_RTT
                        LEFT JOIN TVWL319M L319M
                             ON L306T.CD_KAISYA  = L319M.CD_KAISYA 
                             AND L306T.CD_TENPO  = L319M.CD_TENPO
                             AND L306T.CD_PAREA  = L319M.CD_PAREA
                       WHERE L310T.CD_KAISYA    = :CD_KAISYA
                             AND L310T.CD_TENPO   = :CD_TENPO
                             AND L310T.KB_RCHIP   = :KB_PARENT_CHIP
                             AND L310T.KB_DELETE  = :KB_DELETE           
                             AND L310T.DD_TAITEN IS NULL
                        " + condition + @"
                       ORDER BY L240V.DD_UMODORI
                              , L240V.TM_UMODORI
                              , L240V.CD_RTT";

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
                cmd.Add(":WORD", word);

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
            sb.AppendLine("   AND (L301M.KB_TAREA = :NYUTEN                              ");
            sb.AppendLine("     OR L301M.KB_TAREA = :RAITEN)                             ");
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
                cmd.Add(":NYUTEN", L3Constant.DB.KB_TAREA.RAITEN);
                cmd.Add(":RAITEN", L3Constant.DB.KB_TAREA.ENTRANCE);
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
        /// 車両ステータスデータ存在確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        public decimal SelectVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- カギ、駐車エリアコード更新(SC9L30341) --");
            sb.AppendLine(" SELECT CD_RTT                              ");
            sb.AppendLine("   FROM TVWL306T L306T                      ");
            sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA            ");
            sb.AppendLine("    AND CD_VCL      = :CD_VCL               ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                decimal rttId = 0;
                if (0 == dt.Rows.Count)
                {
                    rttId = -1;
                }
                else if (dt.Rows[0][0] == DBNull.Value)
                {
                    rttId = 0;
                }
                else
                {
                    rttId = decimal.Parse(dt.Rows[0][0].ToString());
                }


                return rttId;
            }
        }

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

        /// <summary>
        /// 車両ステータス作成
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="setClm">設定対象区分</param>
        /// <param name="param">設定値</param>
        /// <returns></returns>
        public int InsertVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd, decimal rttId, int setClm, string param)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス追加(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL306T                              ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     CD_KAISYA,                                    ");
            sb.AppendLine("     CD_VCL,                                       ");
            sb.AppendLine("     CD_TENPO,                                     ");
            sb.AppendLine("     CD_RTT,                                       ");
            sb.AppendLine("     KB_KAISOST,                                   ");
            sb.AppendLine("     DT_DELIVERY,                                  ");
            sb.AppendLine("     DT_KSIJI,                                     ");
            sb.AppendLine("     CD_ORGPAREA,                                  ");
            sb.AppendLine("     CD_DSTPAREA,                                  ");
            sb.AppendLine("     CD_KASYAIN,                                   ");
            sb.AppendLine("     KB_SMBLINK,                                   ");
            sb.AppendLine("     NO_WORKACT,                                   ");
            sb.AppendLine("     CD_PAREA,                                     ");
            sb.AppendLine("     KB_VEKEY,                                     ");
            sb.AppendLine("     DT_SAKUSEI,                                   ");
            sb.AppendLine("     DT_KOSIN,                                     ");
            sb.AppendLine("     CD_SKSISYA,                                   ");
            sb.AppendLine("     CD_KSNSYA,                                    ");
            sb.AppendLine("     CD_SKSIKINO,                                  ");
            sb.AppendLine("     CD_KSNKINO                                    ");
            sb.AppendLine("   )                                               ");
            sb.AppendLine(" VALUES                                            ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     :CD_KAISYA,                                   ");
            sb.AppendLine("     :CD_VCL,                                      ");
            sb.AppendLine("     :CD_TENPO,                                    ");
            sb.AppendLine("     :CD_RTT,                                      ");
            sb.AppendLine("     :KB_KAISOST,                                  ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     :KB_SMBLINK,                                  ");
            sb.AppendLine("     '0',                                          ");

            switch (setClm)
            {
                case 0: // 鍵区分を更新
                    sb.AppendLine("    NULL,                     ");       // 駐車エリアコードにNULL
                    sb.AppendLine("    :VALUE,                   ");       // 鍵区分に設定値
                    break;
                case 1:
                    //駐車エリアコード
                    sb.AppendLine("    :VALUE,                   ");       // 駐車エリアコードに設定値
                    sb.AppendLine("    :NONE,                    ");       // 鍵区分にNULL
                    break;
                default:
                    break;
            }

            sb.AppendLine("     SYSTIMESTAMP,                                 ");
            sb.AppendLine("     SYSTIMESTAMP,                                 ");
            sb.AppendLine("     :USER_ID,                                     ");
            sb.AppendLine("     :USER_ID,                                     ");
            sb.AppendLine("     :PROGRAM_ID,                                  ");
            sb.AppendLine("     :PROGRAM_ID                                   ");
            sb.AppendLine("   )                                               ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":CD_RTT", rttId);
                switch (setClm)
                {
                    case 0:
                        //鍵区分を更新
                        break;
                    case 1:
                        //駐車エリアコード
                        cmd.Add(":NONE", L3Constant.DB.KB_VEKEY.NONE);
                        break;
                    default:
                        break;
                }
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);
                cmd.Add(":VALUE", param);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両ステータス初期化
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象区分</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int ReSetVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd, decimal rttId, int updateClm, string param)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス更新(AC9L30312) ");
            sb.AppendLine(" UPDATE                                             ");
            sb.AppendLine("   TVWL306T                                         ");
            sb.AppendLine(" SET                                                ");
            sb.AppendLine("   CD_TENPO    = :CD_TENPO,                         ");
            sb.AppendLine("   CD_RTT      = :CD_RTT,                           ");
            sb.AppendLine("   KB_KAISOST  = :KB_KAISOST,                       ");
            sb.AppendLine("   DT_DELIVERY = NULL,                              ");
            sb.AppendLine("   DT_KSIJI    = NULL,                              ");
            sb.AppendLine("   CD_KASYAIN  = NULL,                              ");
            sb.AppendLine("   CD_ORGPAREA = NULL,                              ");
            sb.AppendLine("   CD_DSTPAREA = NULL,                              ");
            sb.AppendLine("   KB_SMBLINK  = :KB_SMBLINK,                       ");
            sb.AppendLine("   NO_WORKACT  = '0',                               ");
            switch (updateClm)
            {
                case 0:
                    //鍵区分を更新
                    sb.AppendLine("    KB_VEKEY   = :VALUE,                    ");
                    sb.AppendLine("    CD_PAREA   = NULL,                      ");
                    break;
                case 1:
                    //駐車エリアコード
                    sb.AppendLine("    KB_VEKEY   = :NONE,                     ");
                    sb.AppendLine("    CD_PAREA   = :VALUE,                    ");
                    break;
                default:
                    break;
            }
            sb.AppendLine("   DT_KOSIN    = SYSTIMESTAMP,                      ");
            sb.AppendLine("   CD_KSNSYA   = :USER_ID,                          ");
            sb.AppendLine("   CD_KSNKINO  = :PROGRAM_ID                        ");
            sb.AppendLine(" WHERE                                              ");
            sb.AppendLine("       CD_KAISYA = :CD_KAISYA                       ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                          ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                switch (updateClm)
                {
                    case 0:
                        //鍵区分を更新
                        break;
                    case 1:
                        //駐車エリアコード
                        cmd.Add(":NONE", L3Constant.DB.KB_VEKEY.NONE);
                        break;
                    default:
                        break;
                }
                cmd.Add(":VALUE", param);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }


        #endregion
    }
}
