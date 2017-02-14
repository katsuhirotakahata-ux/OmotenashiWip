using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class VehicleWashRepository : BaseRepository, IVehicleWashRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleWashRepository(L0DbAccessContext context)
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

        #region メソッド

        /// <summary>
        /// 洗車番号採番
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="ddWashPlan"></param>
        /// <returns></returns>
        public int GetMaxWashNoAssign(string kaisyaCd, string tenpoCd, string ddWashPlan)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --洗車番号採番(AC9L30914)         ");
            sb.AppendLine(" SELECT MAX(NO_WASH) AS NO_WASH    ");
            sb.AppendLine("   FROM TVWL315T                   ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA     ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO      ");
            sb.AppendLine("    AND DD_WASHPLAN = :DD_WASHPLAN ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);

                using (DataTable dt = new DataTable())
                {
                    this.Fill(dt, cmd);
                    if (dt.Rows[0][0] == DBNull.Value)
                    {
                        return 1;
                    }
                    else 
                    {
                        return int.Parse(dt.Rows[0][0].ToString());
                    }
                }
            }
        }

        /// <summary>
        /// 現在の作業実績番号を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        public int? GetNowWorkActNo(string kaisyaCd, decimal cdVcl)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --現在の作業実績番号を取得する(AC9L30914)  ");
            sb.AppendLine(" SELECT NO_WORKACT                          ");
            sb.AppendLine("   FROM TVWL306T                            ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA              ");
            sb.AppendLine("    AND CD_VCL    = :CD_VCL                 ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", cdVcl);

                using (DataTable dt = new DataTable())
                {
                    this.Fill(dt, cmd);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0][0] == DBNull.Value)
                        {
                            return null;
                        }
                        else
                        {
                            return int.Parse(dt.Rows[0][0].ToString());
                        }
                    }
                    else 
                    {
                        return null;
                    }
                }
            }
        }
        /// <summary>
        /// 洗車予約を登録する
        /// </summary>
        /// <returns></returns>
        public int SetReserv(TVWL315T_DTO data)
        {
            int ret = 0;
            try
            {
                using (DbCommand cmd = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" INSERT ");
                    sql.AppendLine("   INTO TVWL315T (   ");
                    sql.AppendLine("        CD_KAISYA    ");
                    sql.AppendLine("      , CD_TENPO     ");
                    sql.AppendLine("      , DD_WASHPLAN  ");
                    sql.AppendLine("      , NO_WASH      ");
                    sql.AppendLine("      , CD_VCL       ");
                    sql.AppendLine("      , CD_YOYAKU    ");
                    sql.AppendLine("      , CD_RTT       ");
                    sql.AppendLine("      , KB_RESERV    ");
                    sql.AppendLine("      , KB_LINK      ");
                    sql.AppendLine("      , KB_SCSUPPORT ");
                    sql.AppendLine("      , DT_WORKCOMP  ");
                    sql.AppendLine("      , KB_DELETE    ");
                    sql.AppendLine("      , DD_SGYOED    ");
                    sql.AppendLine("      , TM_SGYOED   ");
                    sql.AppendLine("      , DT_SAKUSEI   ");
                    sql.AppendLine("      , DT_KOSIN     ");
                    sql.AppendLine("      , CD_SKSISYA   ");
                    sql.AppendLine("      , CD_KSNSYA    ");
                    sql.AppendLine("      , CD_SKSIKINO  ");
                    sql.AppendLine("      , CD_KSNKINO   ");
                    sql.AppendLine(" ) ");
                    sql.AppendLine(" VALUES ( ");
                    sql.AppendLine("        :CD_KAISYA    ");
                    sql.AppendLine("      , :CD_TENPO     ");
                    sql.AppendLine("      , :DD_WASHPLAN  ");
                    sql.AppendLine("      , :NO_WASH      ");
                    sql.AppendLine("      , :CD_VCL       ");
                    sql.AppendLine("      , :CD_YOYAKU    ");
                    sql.AppendLine("      , :CD_RTT       ");
                    sql.AppendLine("      , :KB_RESERV    ");
                    sql.AppendLine("      , :KB_LINK      ");
                    sql.AppendLine("      , :KB_SCSUPPORT ");
                    sql.AppendLine("      , :DT_WORKCOMP  ");
                    sql.AppendLine("      , :KB_DELETE    ");
                    sql.AppendLine("      , :DD_SGYOED    ");
                    sql.AppendLine("      , :TM_SGYOED    ");
                    sql.AppendLine("      , SYSDATE       ");
                    sql.AppendLine("      , SYSDATE       ");
                    sql.AppendLine("      , :CD_SKSISYA   ");
                    sql.AppendLine("      , :CD_KSNSYA    ");
                    sql.AppendLine("      , :CD_SKSIKINO  ");
                    sql.AppendLine("      , :CD_KSNKINO ) ");

                    cmd.CommandText = sql.ToString();

                    // パラメータ構築
                    cmd.Add(":CD_KAISYA", data.CdKaisya);
                    cmd.Add(":CD_TENPO", data.CdTenpo);
                    cmd.Add(":DD_WASHPLAN", data.DdWashPlan);
                    cmd.Add(":NO_WASH", data.NoWash);
                    cmd.Add(":CD_VCL", data.CdVcl);
                    cmd.Add(":KB_RESERV", data.KbReserv);
                    cmd.Add(":KB_LINK", data.KbLink);
                    cmd.Add(":KB_SCSUPPORT", data.KbScSupport);
                    cmd.Add(":DT_WORKCOMP", data.DtWorkComp);
                    cmd.Add(":KB_DELETE", data.KbDelete);
                    if (data.ddSeibiComp != null)
                    {
                        cmd.Add(":DD_SGYOED", data.ddSeibiComp);
                    }
                    else 
                    {
                        cmd.Add(":DD_SGYOED", DBNull.Value);
                    }
                    if (data.tmSeibiComp != null)
                    {
                        cmd.Add(":TM_SGYOED", data.tmSeibiComp);
                    }
                    else 
                    {
                        cmd.Add(":TM_SGYOED", DBNull.Value);
                    }

                    if (data.CdYoyaku != null)
                    {
                        cmd.Add(":CD_YOYAKU", data.CdYoyaku);
                    }
                    else
                    {
                        cmd.Add(":CD_YOYAKU", DBNull.Value);
                    }
                    if (data.CdRtt != null)
                    {
                        cmd.Add(":CD_RTT", data.CdRtt);
                    }
                    else
                    {
                        cmd.Add(":CD_RTT", DBNull.Value);
                    }

                    cmd.Add(":CD_SKSISYA", this.UserId);
                    cmd.Add(":CD_KSNSYA", this.UserId);
                    cmd.Add(":CD_SKSIKINO", this.ProgramId);
                    cmd.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(cmd);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL315T Insert Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 予約を変更する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int UpdateReserv(TVWL315T_DTO dto)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();
            sb.AppendLine(" -- 予約をキャンセルする(AC9L30914)   ");
            sb.AppendLine(" UPDATE TVWL315T                      ");
            sb.AppendLine("    SET KB_DELETE    = :KB_DELETE     ");
            sb.AppendLine("      , KB_RESERV    = :KB_RESERV     ");
            sb.AppendLine("      , KB_LINK      = :KB_LINK       ");
            sb.AppendLine("      , KB_SCSUPPORT = :KB_SCSUPPORT  ");
            sb.AppendLine("      , DT_KOSIN   = SYSTIMESTAMP  ");
            sb.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA    ");
            sb.AppendLine("      , CD_KSNKINO = :CD_KSNKINO   ");
            if (dto.CdYoyaku != null) 
            {
                sb.AppendLine("      , CD_YOYAKU = :CD_YOYAKU    ");
                cmd.Add(":CD_YOYAKU", dto.CdYoyaku);
            }
            if (dto.CdRtt != null)
            {
                sb.AppendLine("      , CD_RTT    = :CD_RTT       ");
                cmd.Add(":CD_RTT", dto.CdRtt);
            }
            sb.AppendLine("  WHERE CD_KAISYA    = :CD_KAISYA  ");
            sb.AppendLine("      , CD_TENPO     = :CD_TENPO  ");
            sb.AppendLine("      , CD_VCL       = :CD_VCL  ");

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_VCL", dto.CdVcl);
            cmd.Add(":KB_DELETE", dto.KbDelete);
            cmd.Add(":KB_RESERV", dto.KbReserv);
            cmd.Add(":KB_LINK", dto.KbLink);
            cmd.Add(":KB_SCSUPPORT", dto.KbScSupport);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// 予約をキャンセルする
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int UpdateReservCancel(string kaisyaCd, string tenpoCd, string div, string washPlan ,int? no_wash, decimal? cdYoyaku, decimal? rttId)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();
            sb.AppendLine(" -- 予約をキャンセルする(AC9L30914) --");
            sb.AppendLine(" UPDATE TVWL315T");
            sb.AppendLine("   SET KB_DELETE   = :KB_DELETE");
            sb.AppendLine("      , DT_KOSIN   = SYSTIMESTAMP  ");
            sb.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA    ");
            sb.AppendLine("      , CD_KSNKINO = :CD_KSNKINO   ");
            sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("   AND KB_DELETE   = :KB_DELETE_NONE");
            switch (div)
            {
                case "0":
                    sb.AppendLine("   AND DD_WASHPLAN = :DD_WASHPLAN");
                    sb.AppendLine("   AND NO_WASH     = :NO_WASH");
                    cmd.Add(":DD_WASHPLAN", washPlan);
                    cmd.Add(":NO_WASH", no_wash);
                    break;
                case "1":
                    sb.AppendLine("   AND CD_YOYAKU   = :CD_YOYAKU");
                    cmd.Add(":CD_YOYAKU", cdYoyaku);
                    break;
                case "2":
                    sb.AppendLine("   AND CD_RTT      = :CD_RTT");
                    cmd.Add(":CD_RTT", rttId);
                    break;
            }

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":KB_DELETE", "1");
            cmd.Add(":KB_DELETE_NONE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// 洗車拭上実績を登録する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdStatus">ステータスコード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="statusFlg">ステータスフラグ</param>
        /// <returns></returns>
        public int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain, string statusFlg)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();
            sb.AppendLine(" -- 洗車拭上実績を登録する(AC9L30909) --");
            sb.AppendLine(" UPDATE TVWL313T");
            sb.AppendLine("   SET");
            string DT_TIME = string.Empty;
            switch (cdStatus)
            {
                case "01":
                    break;
                case "10":
                    DT_TIME = "ST";
                    break;
                case "30":
                    DT_TIME = "ED";
                    break;
            }
            switch (statusFlg)
            {
                case "1":
                    sb.AppendLine("    CD_MAINTSTAT   = :CD_STATUS,");
                    if (!string.IsNullOrEmpty(DT_TIME))
                    {
                        sb.AppendLine("    DT_MAIN" + DT_TIME + " = SYSDATE,");
                    }
                    break;
                case "2":
                    sb.AppendLine("    CD_WASHSTAT   = :CD_STATUS,");
                    sb.AppendLine("    CD_WASHSYAIN   = :CD_SYAIN,");
                    if (!string.IsNullOrEmpty(DT_TIME))
                    {
                        sb.AppendLine("    DT_WASH" + DT_TIME + " = SYSDATE,");
                    }
                    break;
                case "3":
                    sb.AppendLine("    CD_WIPESTAT   = :CD_STATUS,");
                    sb.AppendLine("    CD_WIPESYAIN   = :CD_SYAIN,");
                    if (!string.IsNullOrEmpty(DT_TIME))
                    {
                        sb.AppendLine("    DT_WIPE" + DT_TIME + " = SYSDATE,");
                    }
                    break;
            }

            sb.AppendLine("    DT_KOSIN = SYSDATE,");
            sb.AppendLine("    CD_KSNSYA = 'AC9L30909',");
            sb.AppendLine("    CD_KSNKINO = 'AC9L30909'");

            sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_VCL      = :CD_VCL");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("   AND CD_RTT      = :CD_RTT");
            sb.AppendLine("   AND NO_WORKACT  = (SELECT NO_WORKACT FROM TVWL306T WHERE CD_KAISYA = :CD_KAISYA AND AND CD_VCL = :CD_VCL)");
            switch (statusFlg)
            {
                case "2":
                    sb.AppendLine("   AND (CD_WASHSYAIN IS NULL OR Trim(CD_WASHSYAIN) = :CD_SYAIN)");
                    break;
                case "3":
                    sb.AppendLine("   AND (CD_WIPESYAIN IS NULL OR Trim(CD_WIPESYAIN) = :CD_SYAIN)");
                    break;
            }

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_VCL", cdVcl);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":CD_RTT", rttId);
            cmd.Add(":CD_STATUS", cdStatus);
            if (statusFlg == "2" || statusFlg == "3")
            {
                cmd.Add(":CD_SYAIN", cdSyain);
            }

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }


       /// <summary>
       /// 洗車計画リストを取得する
       /// </summary>
       /// <param name="cdKaisya">会社コード</param>
       /// <param name="cdTenpo">店舗コード</param>
       /// <param name="ddWashPlan">洗車計画日</param>
       /// <returns></returns>
       public List<WashInfoDTO> SelectCarWashList(string cdKaisya, string cdTenpo, string ddWashPlan)
       {
           StringBuilder sb = new StringBuilder();
           sb.AppendLine(" SELECT L315T.DD_WASHPLAN,   ");
           sb.AppendLine("        L315T.NO_WASH,   ");
           sb.AppendLine("        L315T.CD_VCL,   ");
           sb.AppendLine("        L315T.CD_YOYAKU,   ");
           sb.AppendLine("        L315T.CD_RTT,   ");
           sb.AppendLine("        L315T.KB_RESERV,   ");
           sb.AppendLine("        L315T.DT_WORKCOMP   ");
           sb.AppendLine("   FROM TVWL315T L315T   ");
           sb.AppendLine("   LEFT JOIN TVWL313T L313T   ");
           sb.AppendLine("     ON L315T.CD_KAISYA    = L313T.CD_KAISYA   ");
           sb.AppendLine("    AND L315T.CD_VCL       = L313T.CD_VCL   ");
           sb.AppendLine("    AND L315T.DD_WASHPLAN  = L313T.DD_WASHPLAN      ");
           sb.AppendLine("    AND L315T.NO_WASH      = L313T.NO_WASH     ");
           sb.AppendLine("  WHERE L315T.CD_KAISYA    = :CD_KAISYA       ");
           sb.AppendLine("    AND L315T.CD_TENPO     = :CD_TENPO       ");
           sb.AppendLine("    AND L315T.DD_WASHPLAN  = :DD_WASHPLAN       ");
           sb.AppendLine("    AND L315T.KB_DELETE    = :KB_DELETE       ");
           sb.AppendLine("    AND (L313T.CD_WASHSTAT = :CD_WASHSTAT OR L313T.CD_WASHSTAT IS NULL)  ");

           using (DbCommand cmd = Connection.CreateCommand())
           {
               cmd.CommandText = sb.ToString();
               cmd.Add(":CD_KAISYA", cdKaisya);
               cmd.Add(":CD_TENPO", cdTenpo);
               cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
               cmd.Add(":CD_WASHSTAT", L3Constant.DB.CD_WASHSTAT.WAIT);
               cmd.Add(":DD_WASHPLAN", ddWashPlan);

               using (DataTable dt = new DataTable())
               {
                   this.Fill(dt, cmd);
                   var dto = new List<WashInfoDTO>();
                   CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                   return dto;
               }
           }
       }

#if DEBUG
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        public IEnumerable<TVWL313T_DTO> GetVehicleWash(string cdKaisya, string cdTenpo, string cdSyain)
        {
            var sb = new StringBuilder();
            sb.AppendLine("SELECT                                  ");
            sb.AppendLine("  L306T.CD_RTT,                         ");
            sb.AppendLine("  L306T.CD_VCL                          ");
            sb.AppendLine("FROM                                    ");
            sb.AppendLine("  TVWL306T L306T                        ");
            sb.AppendLine("LEFT JOIN                               ");
            sb.AppendLine("  TVWL313T L313T                        ");
            sb.AppendLine("ON                                      ");
            sb.AppendLine("      L313T.CD_KAISYA = L306T.CD_KAISYA ");
            sb.AppendLine("  AND L313T.CD_VCL    = L306T.CD_VCL    ");
            sb.AppendLine("WHERE                                   ");
            sb.AppendLine("      L306T.CD_KAISYA = :cdKaisya       ");
            sb.AppendLine("  AND L306T.CD_TENPO  = :cdTenpo        ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":cdKaisya", cdKaisya);
                cmd.Add(":cdTenpo", cdTenpo);

                Fill(dt, cmd);
                var dto = new List<TVWL313T_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }
#else
#endif
        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public List<WashInfoDTO> GetWashInfoListAW(string kaisyaCd, string tenpoCd, string targetDate, string syainCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- AppleWatchに表示する洗車のリスト ");
            sb.AppendLine("  SELECT ");
            sb.AppendLine("    L315T.DD_WASHPLAN,  -- 洗車計画日  ");
            sb.AppendLine("    L315T.NO_WASH,      -- 洗車No  ");
            sb.AppendLine("    L315T.CD_VCL,       -- 車両ID  ");
            sb.AppendLine("    L315T.CD_YOYAKU,    -- 予約ID  ");
            sb.AppendLine("    L315T.CD_RTT,       -- 来店通知ID  ");
            sb.AppendLine("    L315T.KB_RESERV,    -- 予約区分  ");
            sb.AppendLine("    L315T.DT_WORKCOMP,   -- 作業完了予定時間  ");
            sb.AppendLine("     ");
            sb.AppendLine("    L313T.CD_WASHSTAT,      -- 作業ステータス ");
            sb.AppendLine("    L225T.KN_OKYAKUSE,      -- お客様姓  ");
            sb.AppendLine("    L225T.KN_OKYAKUME,      -- お客様名  ");
            sb.AppendLine("    L225T.KN_SIYOSEI,       -- 使用者姓  ");
            sb.AppendLine("    L225T.KN_SIYOMEI,       -- 使用者名  ");
            sb.AppendLine("    L225T.DD_SGYOED,        -- 作業完了時間  ");
            sb.AppendLine("    L225T.TM_SGYOED,        -- 作業完了時間  ");
            sb.AppendLine("    L225T.MJ_SYASYU,        -- 車種  ");
            sb.AppendLine("    L225T.MJ_COLOR,         -- 車色  ");
            sb.AppendLine("    L225T.NO_NOSEIRI,       -- 車番  ");
            sb.AppendLine("    L012T.MJ_RYUUI,         -- 留意事項  ");
            sb.AppendLine("    L225T.MJ_SNTAGYME,      -- 受付時その他ご用命 ");
            sb.AppendLine("    CASE WHEN L225T.CD_UMOKUTEKI = '21'          -- 21:洗車(車内清掃)  ");
            sb.AppendLine("      THEN '1' ELSE '' END FG_SEISO,  -- 室内清掃のみフラグ  ");
            sb.AppendLine("    CASE WHEN L225T.CD_UMOKUTEKI = '10' OR         -- 10:サービス  ");
            sb.AppendLine("              L225T.CD_UMOKUTEKI = '40'  -- 40:サービス飛込  ");
            sb.AppendLine("      THEN '1' ELSE '' END FG_SERVICE -- サービス判断フラグ  ");
            sb.AppendLine("  FROM ");
            sb.AppendLine("    TVWL315T L315T  ");
            sb.AppendLine("  LEFT  JOIN TVWL306T L306T  -- 車両ステータス  ");
            sb.AppendLine("         ON L315T.CD_KAISYA    = L306T.CD_KAISYA  ");
            sb.AppendLine("        AND L315T.CD_TENPO     = L306T.CD_TENPO  ");
            sb.AppendLine("        AND L315T.CD_VCL       = L306T.CD_VCL  ");
            sb.AppendLine("  LEFT JOIN  TVWL225T L225T -- 来店通知  ");
            sb.AppendLine("         ON L306T.CD_RTT     = L225T.CD_RTT ");
            sb.AppendLine("  LEFT JOIN TVWL012T L012T       ");
            sb.AppendLine("         ON L225T.CD_KAISYA  = L012T.CD_KAISYA    ");
            sb.AppendLine("        AND L225T.CD_TENPO   = L012T.CD_TENPO    ");
            sb.AppendLine("        AND L225T.CD_CSTMR   = L012T.CD_CSTMR    ");
            sb.AppendLine("        AND L225T.CD_VCL     = L012T.CD_VCL    ");
            sb.AppendLine("        AND L012T.CD_KOTEI   = '5'    ");
            sb.AppendLine("  LEFT JOIN TVWL313T L313T  -- 車両作業実績  ");
            sb.AppendLine("         ON L306T.CD_KAISYA   = L313T.CD_KAISYA  ");
            sb.AppendLine("        AND L306T.CD_VCL      = L313T.CD_VCL  ");
            sb.AppendLine("        AND L306T.NO_WORKACT  = L313T.NO_WORKACT  ");
            sb.AppendLine("  WHERE  ");
            sb.AppendLine("        L315T.CD_KAISYA    = :CD_KAISYA  ");
            sb.AppendLine("    AND L315T.CD_TENPO     = :CD_TENPO ");
            sb.AppendLine("    AND L315T.DD_WASHPLAN  = :DD_WASHPLAN ");
            sb.AppendLine("    AND L315T.KB_DELETE    = :KB_DELETE   -- 0:使用  ");
            sb.AppendLine("    AND (     L313T.CD_WASHSTAT      = :CD_WASHSTAT_WAIT  ");
            sb.AppendLine("         OR ( L313T.CD_WASHSTAT     = :CD_WASHSTAT_WORK AND L313T.CD_WASHSYAIN = :CD_WASHSYAIN) )   -- 0:使用 ");
            sb.AppendLine("    AND L315T.CD_RTT IS NOT NULL  ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", targetDate);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WASHSTAT_WORK", L3Constant.DB.CD_WASHSTAT.WORKING);
                cmd.Add(":CD_WASHSYAIN", syainCd);

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                for (int i = 0; i < dt.Rows.Count; i++) 
                {
                    // 洗車リスト並び替え情報
                    WashInfoDTO work = new WashInfoDTO();
                    work.DD_WASHPLAN = dt.Rows[i]["DD_WASHPLAN"].ToString();
                    work.NO_WASH = int.Parse(dt.Rows[i]["NO_WASH"].ToString());
                    work.CD_VCL = decimal.Parse(dt.Rows[i]["CD_VCL"].ToString());
                    if (dt.Rows[i]["CD_YOYAKU"] != DBNull.Value) 
                    {
                        work.CD_YOYAKU = (decimal?)dt.Rows[i]["CD_YOYAKU"];
                    }
                    if (dt.Rows[i]["CD_RTT"] != DBNull.Value)
                    {
                        work.CD_RTT = (decimal?)dt.Rows[i]["CD_RTT"];
                    }
                    work.KB_RESERV = dt.Rows[i]["KB_RESERV"].ToString();
                    work.DT_WORKCOMP = (DateTime)dt.Rows[i]["DT_WORKCOMP"];

                    WashCustomerInfo wCstmr = new WashCustomerInfo();
                    wCstmr.cdVcl = work.CD_VCL;
                    wCstmr.cdRtt = (decimal)work.CD_RTT;
                    wCstmr.cdWashStat = dt.Rows[i]["CD_WASHSTAT"].ToString();
                    wCstmr.knOkyakume = dt.Rows[i]["KN_OKYAKUME"].ToString();
                    wCstmr.knOkyakuse = dt.Rows[i]["KN_OKYAKUSE"].ToString();
                    wCstmr.knSiyosei = dt.Rows[i]["KN_SIYOSEI"].ToString();
                    wCstmr.knSiyomei = dt.Rows[i]["KN_SIYOMEI"].ToString();
                    wCstmr.mjSyasyu = dt.Rows[i]["MJ_SYASYU"].ToString();
                    wCstmr.mjColor = dt.Rows[i]["MJ_COLOR"].ToString();
                    wCstmr.noNoseiri = dt.Rows[i]["NO_NOSEIRI"].ToString();
                    wCstmr.fgRyuui = dt.Rows[i]["MJ_RYUUI"].ToString();
                    wCstmr.mjSntagyme = dt.Rows[i]["MJ_SNTAGYME"].ToString();

                    if (dt.Rows[i]["DD_SGYOED"] != DBNull.Value) 
                    {
                        wCstmr.dtWorkStat = dt.Rows[i]["DD_SGYOED"].ToString().Substring(0, 4) + "/" + dt.Rows[i]["DD_SGYOED"].ToString().Substring(4, 2) + "/" + dt.Rows[i]["DD_SGYOED"].ToString().Substring(6, 2);
                    }
                    if (dt.Rows[i]["TM_SGYOED"] != DBNull.Value)
                    {
                        wCstmr.dtWorkStat += " " + dt.Rows[i]["TM_SGYOED"].ToString().Substring(0, 2) + ":" + dt.Rows[i]["TM_SGYOED"].ToString().Substring(2, 2);
                    }
                    wCstmr.fgSeiso = dt.Rows[i]["FG_SEISO"].ToString();
                    wCstmr.fgService = dt.Rows[i]["FG_SERVICE"].ToString();
                    work.cstmrInfo = wCstmr;
                    dtoList.Add(work);
                }
                 
                return dtoList;
            }
        }

        /// <summary>
        /// 洗車待ち車両と作業員が作業中の車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetDate">洗車予定日</param>
        /// <returns>洗車並び替え情報</returns>
        public List<WashInfoDTO> GetWashInfoList(string kaisyaCd, string tenpoCd, string targetDate, string syainCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 洗車計画日に該当する洗車待ちの車両リスト取得(AC9L30XXX) ");
            sb.AppendLine(" SELECT ");
            sb.AppendLine("   L315T.DD_WASHPLAN,  -- 洗車計画日 ");
            sb.AppendLine("   L315T.NO_WASH,      -- 洗車No ");
            sb.AppendLine("   L315T.CD_VCL,       -- 車両ID ");
            sb.AppendLine("   L315T.CD_YOYAKU,    -- 予約ID ");
            sb.AppendLine("   L315T.CD_RTT,       -- 来店通知ID ");
            sb.AppendLine("   L315T.KB_RESERV,    -- 予約区分 ");
            sb.AppendLine("   L315T.DT_WORKCOMP,   -- 作業完了予定時間 ");
            sb.AppendLine("    ");
            sb.AppendLine("    ");
            sb.AppendLine("    ");
            sb.AppendLine("    ");
            sb.AppendLine("    ");
            sb.AppendLine(" FROM ");
            sb.AppendLine("   TVWL315T L315T ");
            sb.AppendLine(" LEFT  JOIN TVWL306T L306T  -- 車両ステータス ");
            sb.AppendLine("        ON L315T.CD_KAISYA    = L306T.CD_KAISYA ");
            sb.AppendLine("       AND L315T.CD_TENPO     = L306T.CD_TENPO ");
            sb.AppendLine("       AND L315T.CD_VCL       = L306T.CD_VCL ");
            sb.AppendLine(" LEFT JOIN TVWL313T L313T  -- 車両作業実績 ");
            sb.AppendLine("         ON L306T.CD_KAISYA   = L313T.CD_KAISYA ");
            sb.AppendLine("        AND L306T.CD_VCL      = L313T.CD_VCL ");
            sb.AppendLine("        AND L306T.NO_WORKACT  = L313T.NO_WORKACT ");
            sb.AppendLine("   LEFT JOIN  TVWL225T L225T -- 来店通知     ");
            sb.AppendLine("          ON L306T.CD_RTT     = L225T.CD_RTT    ");
            sb.AppendLine("   LEFT JOIN TVWL012T L012T          ");
            sb.AppendLine("          ON L225T.CD_KAISYA  = L012T.CD_KAISYA      ");
            sb.AppendLine("         AND L225T.CD_TENPO   = L012T.CD_TENPO       ");
            sb.AppendLine("         AND L225T.CD_CSTMR   = L012T.CD_CSTMR       ");
            sb.AppendLine("         AND L225T.CD_VCL     = L012T.CD_VCL      ");
            sb.AppendLine("         AND L012T.CD_KOTEI   = '5'          ");
            sb.AppendLine("    ");
            sb.AppendLine("    ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("       L315T.CD_KAISYA    = :CD_KAISYA ");
            sb.AppendLine("   AND L315T.CD_TENPO     = :CD_TENPO ");
            sb.AppendLine("   AND L315T.DD_WASHPLAN  = :DD_WASHPLAN ");
            sb.AppendLine("   AND L315T.KB_DELETE    = :KB_DELETE    -- 0:使用 ");
            sb.AppendLine("   AND (L313T.CD_WASHSTAT  = :CD_WASHSTAT_WAIT -- 洗車ステータス(待ち:01) ");
            sb.AppendLine("        OR ");
            sb.AppendLine("        (L313T.CD_WASHSTAT      = :CD_WASHSTAT_WORK -- 洗車ステータス(作業中:10) ");
            sb.AppendLine("         AND L313T.CD_WASHSYAIN = :CD_WASHSYAIN))   -- 洗車社員コード ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", targetDate);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WASHSTAT_WORK", L3Constant.DB.CD_WASHSTAT.WORKING);
                cmd.Add(":CD_WASHSYAIN", syainCd);

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    // 洗車リスト並び替え情報
                    WashInfoDTO work = new WashInfoDTO();
                    work.DD_WASHPLAN = dt.Rows[i]["DD_WASHPLAN"].ToString();
                    work.NO_WASH = int.Parse(dt.Rows[i]["NO_WASH"].ToString());
                    work.CD_VCL = decimal.Parse(dt.Rows[i]["CD_VCL"].ToString());
                    if (dt.Rows[i]["CD_YOYAKU"] != DBNull.Value)
                    {
                        work.CD_YOYAKU = (decimal?)dt.Rows[i]["CD_YOYAKU"];
                    }
                    if (dt.Rows[i]["CD_RTT"] != DBNull.Value)
                    {
                        work.CD_RTT = (decimal?)dt.Rows[i]["CD_RTT"];
                    }
                    work.KB_RESERV = dt.Rows[i]["KB_RESERV"].ToString();
                    work.DT_WORKCOMP = (DateTime)dt.Rows[i]["DT_WORKCOMP"];

                    WashCustomerInfo wCstmr = new WashCustomerInfo();
                    wCstmr.cdVcl = work.CD_VCL;
                    wCstmr.cdRtt = (decimal)work.CD_RTT;
                    wCstmr.cdWashStat = dt.Rows[i]["CD_WASHSTAT"].ToString();
                    wCstmr.knOkyakume = dt.Rows[i]["KN_OKYAKUME"].ToString();
                    wCstmr.knOkyakuse = dt.Rows[i]["KN_OKYAKUSE"].ToString();
                    wCstmr.knSiyosei = dt.Rows[i]["KN_SIYOSEI"].ToString();
                    wCstmr.knSiyomei = dt.Rows[i]["KN_SIYOMEI"].ToString();
                    wCstmr.mjSyasyu = dt.Rows[i]["MJ_SYASYU"].ToString();
                    wCstmr.mjColor = dt.Rows[i]["MJ_COLOR"].ToString();
                    wCstmr.noNoseiri = dt.Rows[i]["NO_NOSEIRI"].ToString();
                    wCstmr.fgRyuui = dt.Rows[i]["MJ_RYUUI"].ToString();
                    wCstmr.mjSntagyme = dt.Rows[i]["MJ_SNTAGYME"].ToString();

                    if (dt.Rows[i]["DD_SGYOED"] != DBNull.Value)
                    {
                        wCstmr.dtWorkStat = dt.Rows[i]["DD_SGYOED"].ToString().Substring(0, 4) + "/" + dt.Rows[i]["DD_SGYOED"].ToString().Substring(4, 2) + "/" + dt.Rows[i]["DD_SGYOED"].ToString().Substring(6, 2);
                    }
                    if (dt.Rows[i]["TM_SGYOED"] != DBNull.Value)
                    {
                        wCstmr.dtWorkStat += " " + dt.Rows[i]["TM_SGYOED"].ToString().Substring(0, 2) + ":" + dt.Rows[i]["TM_SGYOED"].ToString().Substring(2, 2);
                    }
                    wCstmr.fgSeiso = dt.Rows[i]["FG_SEISO"].ToString();
                    wCstmr.fgService = dt.Rows[i]["FG_SERVICE"].ToString();
                    work.cstmrInfo = wCstmr;
                    dtoList.Add(work);
                }

                return dtoList;
            }

        }

        /// <summary>
        /// 拭上待ち車両と作業員が作業中の車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetDate">洗車予定日</param>
        /// <returns>洗車並び替え情報</returns>
        public List<WashInfoDTO> GetWipeInfoList(string kaisyaCd, string tenpoCd, string targetDate, string syainCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 洗車計画日に該当する洗車待ちの車両リスト取得(AC9L30XXX) ");
            sb.AppendLine(" SELECT ");
            sb.AppendLine("   L315T.DD_WASHPLAN,  -- 洗車計画日 ");
            sb.AppendLine("   L315T.NO_WASH,      -- 洗車No ");
            sb.AppendLine("   L315T.CD_VCL,       -- 車両ID ");
            sb.AppendLine("   L315T.CD_YOYAKU,    -- 予約ID ");
            sb.AppendLine("   L315T.CD_RTT,       -- 来店通知ID ");
            sb.AppendLine("   L315T.KB_RESERV,    -- 予約区分 ");
            sb.AppendLine("   L315T.DT_WORKCOMP,  -- 作業完了予定時間 ");


            sb.AppendLine("   L313T.CD_WASHSTAT,      -- 作業ステータス  ");
            sb.AppendLine("   L225T.KN_OKYAKUSE,      -- お客様姓   ");
            sb.AppendLine("   L225T.KN_OKYAKUME,      -- お客様名   ");
            sb.AppendLine("   L225T.KN_SIYOSEI,       -- 使用者姓   ");
            sb.AppendLine("   L225T.KN_SIYOMEI,       -- 使用者名   ");
            sb.AppendLine("   L225T.DD_SGYOED,        -- 作業完了時間   ");
            sb.AppendLine("   L225T.TM_SGYOED,        -- 作業完了時間   ");
            sb.AppendLine("   L225T.MJ_SYASYU,        -- 車種   ");
            sb.AppendLine("   L225T.MJ_COLOR,         -- 車色   ");
            sb.AppendLine("   L225T.NO_NOSEIRI,       -- 車番   ");
            sb.AppendLine("   L012T.MJ_RYUUI,         -- 留意事項   ");
            sb.AppendLine("   L225T.MJ_SNTAGYME,      -- 受付時その他ご用命  ");
            sb.AppendLine("   CASE WHEN L225T.CD_UMOKUTEKI = '21'          -- 21:洗車(車内清掃)  ");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SEISO,  -- 室内清掃のみフラグ   ");
            sb.AppendLine("   CASE WHEN L225T.CD_UMOKUTEKI = '10' OR         -- 10:サービス   ");
            sb.AppendLine("             L225T.CD_UMOKUTEKI = '40'  -- 40:サービス飛込   ");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SERVICE -- サービス判断フラグ   ");


            sb.AppendLine(" FROM ");
            sb.AppendLine("   TVWL315T L315T ");
            sb.AppendLine(" LEFT  JOIN TVWL306T L306T  -- 車両ステータス ");
            sb.AppendLine("         ON L315T.CD_KAISYA    = L306T.CD_KAISYA ");
            sb.AppendLine("        AND L315T.CD_TENPO     = L306T.CD_TENPO ");
            sb.AppendLine("        AND L315T.CD_VCL       = L306T.CD_VCL ");
            sb.AppendLine("  LEFT JOIN TVWL225T L225T   -- 来店通知 ");
            sb.AppendLine("         ON L306T.CD_KAISYA     = L225T.CD_KAISYA ");
            sb.AppendLine("        AND L306T.CD_TENPO      = L225T.CD_TENPO ");
            sb.AppendLine("        AND L306T.CD_RTT        = L225T.CD_RTT ");
            sb.AppendLine("  LEFT JOIN TVWL012T L012T   -- おもてなし_留意事項 ");
            sb.AppendLine("         ON L225T.CD_CSTMR      = L012T.CD_CSTMR ");
            sb.AppendLine("        AND L225T.CD_KAISYA     = L012T.CD_KAISYA ");
            sb.AppendLine("        AND L012T.CD_KOTEI      = :KYOTSU ");
            sb.AppendLine("  LEFT JOIN TVWL313T L313T  -- 車両作業実績 ");
            sb.AppendLine("         ON L306T.CD_KAISYA   = L313T.CD_KAISYA ");
            sb.AppendLine("        AND L306T.CD_VCL      = L313T.CD_VCL ");
            sb.AppendLine("        AND L306T.NO_WORKACT  = L313T.NO_WORKACT ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("       L315T.CD_KAISYA    = :CD_KAISYA ");
            sb.AppendLine("   AND L315T.CD_TENPO     = :CD_TENPO ");
            sb.AppendLine("   AND L315T.DD_WASHPLAN  = :DD_WASHPLAN ");
            sb.AppendLine("   AND L315T.KB_DELETE    = :KB_DELETE    -- 0:使用 ");
            sb.AppendLine("   AND (( L313T.CD_WIPESTAT  = :CD_WIPESTAT_WAIT) -- 洗車ステータス(待ち:01) ");
            sb.AppendLine("       OR ");
            sb.AppendLine("        (L313T.CD_WIPESTAT      = :CD_WIPESTAT_WORK -- 洗車ステータス(作業中:10) ");
            sb.AppendLine("         AND L313T.CD_WIPESYAIN = :CD_WIPESYAIN))   -- 洗車社員コード ");
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", targetDate);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_WIPESTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WIPESTAT_WORK", L3Constant.DB.CD_WASHSTAT.WORKING);
                cmd.Add(":CD_WIPESYAIN", syainCd);
                cmd.Add(":KYOTSU", "5");

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    // 洗車リスト並び替え情報
                    WashInfoDTO work = new WashInfoDTO();
                    work.DD_WASHPLAN = dt.Rows[i]["DD_WASHPLAN"].ToString();
                    work.NO_WASH = int.Parse(dt.Rows[i]["NO_WASH"].ToString());
                    work.CD_VCL = decimal.Parse(dt.Rows[i]["CD_VCL"].ToString());
                    if (dt.Rows[i]["CD_YOYAKU"] != DBNull.Value)
                    {
                        work.CD_YOYAKU = (decimal?)dt.Rows[i]["CD_YOYAKU"];
                    }
                    if (dt.Rows[i]["CD_RTT"] != DBNull.Value)
                    {
                        work.CD_RTT = (decimal?)dt.Rows[i]["CD_RTT"];
                    }
                    work.KB_RESERV = dt.Rows[i]["KB_RESERV"].ToString();
                    work.DT_WORKCOMP = (DateTime)dt.Rows[i]["DT_WORKCOMP"];

                    WashCustomerInfo wCstmr = new WashCustomerInfo();
                    wCstmr.cdVcl = work.CD_VCL;
                    wCstmr.cdRtt = (decimal)work.CD_RTT;
                    wCstmr.cdWashStat = dt.Rows[i]["CD_WASHSTAT"].ToString();
                    wCstmr.knOkyakume = dt.Rows[i]["KN_OKYAKUME"].ToString();
                    wCstmr.knOkyakuse = dt.Rows[i]["KN_OKYAKUSE"].ToString();
                    wCstmr.knSiyosei = dt.Rows[i]["KN_SIYOSEI"].ToString();
                    wCstmr.knSiyomei = dt.Rows[i]["KN_SIYOMEI"].ToString();
                    wCstmr.mjSyasyu = dt.Rows[i]["MJ_SYASYU"].ToString();
                    wCstmr.mjColor = dt.Rows[i]["MJ_COLOR"].ToString();
                    wCstmr.noNoseiri = dt.Rows[i]["NO_NOSEIRI"].ToString();
                    wCstmr.fgRyuui = dt.Rows[i]["MJ_RYUUI"].ToString();
                    wCstmr.mjSntagyme = dt.Rows[i]["MJ_SNTAGYME"].ToString();

                    if (dt.Rows[i]["DD_SGYOED"] != DBNull.Value)
                    {
                        wCstmr.dtWorkStat = dt.Rows[i]["DD_SGYOED"].ToString().Substring(0, 4) + "/" + dt.Rows[i]["DD_SGYOED"].ToString().Substring(4, 2) + "/" + dt.Rows[i]["DD_SGYOED"].ToString().Substring(6, 2);
                    }
                    if (dt.Rows[i]["TM_SGYOED"] != DBNull.Value)
                    {
                        wCstmr.dtWorkStat += " " + dt.Rows[i]["TM_SGYOED"].ToString().Substring(0, 2) + ":" + dt.Rows[i]["TM_SGYOED"].ToString().Substring(2, 2);
                    }
                    wCstmr.fgSeiso = dt.Rows[i]["FG_SEISO"].ToString();
                    wCstmr.fgService = dt.Rows[i]["FG_SERVICE"].ToString();
                    work.cstmrInfo = wCstmr;
                    dtoList.Add(work);
                }

                return dtoList;
            }
        }

        /// <summary>
        /// 指定された洗車車両の個人情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetDate">洗車予定日</param>
        /// <param name="washNo">洗車No</param>
        /// <returns>洗車車両の顧客情報</returns>
        public WashCustomerInfo GetWashVehicleCustomerInfo(string kaisyaCd, string tenpoCd, string targetDate, decimal washNo)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車車両の個人情報取得(AC9L30XXX)");
            sb.AppendLine(" SELECT ");
            sb.AppendLine("   L315T.CD_VCL,           -- 車両ID ");
            sb.AppendLine("   L315T.CD_RTT,           -- 来店通知ID ");
            sb.AppendLine("   L313T.CD_WASHSTAT,      -- 作業ステータスコード ");
            sb.AppendLine("   L225T.KN_OKYAKUSE,      -- お客様姓 ");
            sb.AppendLine("   L225T.KN_OKYAKUME,      -- お客様名 ");
            sb.AppendLine("   L225T.KN_SIYOSEI,       -- 使用者姓 ");
            sb.AppendLine("   L225T.KN_SIYOMEI,       -- 使用者名 ");
            sb.AppendLine("    -- 作業開始時間 ");
            sb.AppendLine("   L315T.DT_WORKCOMP,      -- 作業完了時間 ");
            sb.AppendLine("   L225T.MJ_SYASYU,        -- 車種 ");
            sb.AppendLine("   L225T.MJ_COLOR,         -- 車色 ");
            sb.AppendLine("   L225T.NO_NOSEIRI,       -- 車番 ");
            sb.AppendLine("   L225T.FG_RYUUI,         -- 留意事項 ");
            sb.AppendLine("   L225T.MJ_SNTAGYME,      -- 受付時その他ご用命 ");
            sb.AppendLine("   CASE WHEN L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_CLEANING           -- 21:洗車(車内清掃) ");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SEISO,  -- 室内清掃のみフラグ ");
            sb.AppendLine("   CASE WHEN L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE OR         -- 10:サービス ");
            sb.AppendLine("             L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERVICE_INTERRUPT  -- 40:サービス飛込 ");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SERVICE -- サービス判断フラグ ");
            sb.AppendLine(" FROM TVWL315T L315T ");
            sb.AppendLine(" LEFT  JOIN TVWL306T L306T  -- 車両ステータス ");
            sb.AppendLine("         ON L315T.CD_KAISYA  = L306T.CD_KAISYA ");
            sb.AppendLine("        AND L315T.CD_VCL     = L306T.CD_VCL ");
            sb.AppendLine(" INNER JOIN TVWL313T L313T -- 車両作業実績 ");
            sb.AppendLine("         ON L306T.CD_KAISYA  = L313T.CD_KAISYA ");
            sb.AppendLine("        AND L306T.CD_VCL     = L313T.CD_VCL ");
            sb.AppendLine("        AND L306T.NO_WORKACT = L313T.NO_WORKACT ");
            sb.AppendLine(" LEFT  JOIN TVWL225T L225T -- 来店通知 ");
            sb.AppendLine("         ON L315T.CD_RTT     = L225T.CD_RTT ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("       L315T.CD_KAISYA       = :CD_KAISYA ");
            sb.AppendLine("   AND L315T.CD_TENPO        = :CD_TENPO ");
            sb.AppendLine("   AND L315T.DD_WASHPLAN     = :DD_WASHPLAN ");
            sb.AppendLine("   AND L315T.NO_WASH         = :NO_WASH ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", targetDate);
                cmd.Add(":NO_WASH", washNo);

                cmd.Add(":CD_UMOKUTEKI_CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                cmd.Add(":CD_UMOKUTEKI_SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":CD_UMOKUTEKI_SERVICE_INTERRUPT", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);

                Fill(dt, cmd);
                var dto = new WashCustomerInfo();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        #endregion

        #region 洗車計画

        /// <summary>
        /// 1時間あたりに処理できる台数のマスタを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public List<WashHourMasterDTO> GetOneHourParameter(string kaisyaCd, string tenpoCd, string targetDate)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("-- 1時間あたりに処理できる台数のマスタを取得(AC9L30914) --");
            sb.AppendLine("SELECT TRIM(DD_WASHPLAN) AS DD_WASHPLAN ");
            sb.AppendLine("     , TM_WASHHOUR ");
            sb.AppendLine("     , NO_HOURSPEC ");
            sb.AppendLine("  FROM TVWL314M ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA  ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("   AND TRIM(DD_WASHPLAN) IN (:ANYONE , :TARGET_DATE) ");
            sb.AppendLine("  ORDER BY CD_KAISYA , CD_TENPO , DD_WASHPLAN , TM_WASHHOUR ");

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":ANYONE", "*");
            cmd.Add(":TARGET_DATE", targetDate);

            List<WashHourMasterDTO> Common = new List<WashHourMasterDTO>();
            List<WashHourMasterDTO> target = new List<WashHourMasterDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            CommonUtil.SetDTOListValueFromDataTable<WashHourMasterDTO>(Common, dt.Select("DD_WASHPLAN = '*'"));
            CommonUtil.SetDTOListValueFromDataTable<WashHourMasterDTO>(target, dt.Select("DD_WASHPLAN = '" + targetDate + "'"));

            if (target.Count > 0)
            {
                // 対象日のパラメータを返す
                return target;
            }
            else 
            {
                // 共通のパラメータを返す
                return Common;
            }
        }

        /// <summary>
        /// 洗車計画対象のデータを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public List<WashInfoDTO> GetWashVehicleList(string kaisyaCd, string tenpoCd, string targetDate)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("-- 洗車計画対象のデータを取得(AC9L30914) --");
            sb.AppendLine("SELECT L315T.DD_WASHPLAN ");
            sb.AppendLine("     , L315T.NO_WASH     ");
            sb.AppendLine("     , L315T.CD_VCL      ");
            sb.AppendLine("     , L315T.CD_YOYAKU   ");
            sb.AppendLine("     , L315T.CD_RTT      ");
            sb.AppendLine("     , L315T.KB_RESERV   ");
            sb.AppendLine("     , L315T.DT_WORKCOMP ");
            sb.AppendLine("  FROM TVWL315T L315T    ");
            sb.AppendLine("  LEFT JOIN TVWL306T L306T ");
            sb.AppendLine("         ON L315T.CD_KAISYA = L306T.CD_KAISYA     ");
            sb.AppendLine("        AND L315T.CD_TENPO  = L306T.CD_TENPO      ");
            sb.AppendLine("        AND L315T.CD_VCL    = L306T.CD_VCL        ");
            sb.AppendLine("  LEFT JOIN TVWL313T L313T                        ");
            sb.AppendLine("         ON L306T.CD_KAISYA   = L313T.CD_KAISYA   ");
            sb.AppendLine("        AND L306T.CD_TENPO    = L313T.CD_TENPO    ");
            sb.AppendLine("        AND L306T.CD_VCL      = L313T.CD_VCL      ");
            sb.AppendLine("        AND L306T.DD_WASHPLAN = L313T.DD_WASHPLAN ");
            sb.AppendLine("        AND L306T.NO_WASH     = L313T.NO_WASH     ");

            cmd.CommandText = sb.ToString();
            List<WashInfoDTO> list = new List<WashInfoDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            CommonUtil.SetDTOListValueFromDataTable<WashInfoDTO>(list, dt);

            return list;
        }


        /// <summary>
        /// 洗車計画対象のデータを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public List<SystemSettingDTO> GetSettingMaster(string kaisyaCd, string tenpoCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("-- 設定値マスタのデータ取得(AC9L30914) --");
            sb.AppendLine(" SELECT CD_GMBLOCK  ");
            sb.AppendLine("      , CD_SETTING  ");
            sb.AppendLine("      , MJ_SETTING  ");
            sb.AppendLine("      , MJ_SETVALUE  ");
            sb.AppendLine("   FROM TVWL003M   ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA  ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("    AND (   (CD_GMBLOCK = :CD_GMBLOCK_L03 AND CD_SETTING = :WASH_START) ");
            sb.AppendLine("         OR (CD_GMBLOCK = :CD_GMBLOCK_L03 AND CD_SETTING = :WASH_END))  ");

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_GMBLOCK_L03", "L03");
            cmd.Add(":WASH_START", L3Constant.CD_SETTING.WASH_START);
            cmd.Add(":WASH_END", L3Constant.CD_SETTING.WASH_END);

            cmd.CommandText = sb.ToString();
            List<SystemSettingDTO> list = new List<SystemSettingDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            CommonUtil.SetDTOListValueFromDataTable<SystemSettingDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// 洗車予約が既にあるか確認する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public int GetWashVehicleIsPlan(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("-- 洗車計画対象が(AC9L30914) --");
            sb.AppendLine(" SELECT COUNT(1) AS CNT ");
            sb.AppendLine("   FROM TVWL315T ");
            sb.AppendLine("  WHERE CD_KAISYA  = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO   = :CD_TENPO ");
            sb.AppendLine("    AND CD_VCL     = :CD_VCL ");
            sb.AppendLine("    AND KB_DELETE  = '0' ");
            if (cdYoyaku != null)
            {
                sb.AppendLine("    AND CD_YOYAKU  = :CD_YOYAKU ");
                cmd.Add(":CD_YOYAKU", cdYoyaku);
            }
            if (rttId != null)
            {
                sb.AppendLine("    AND CD_RTT  = :CD_RTT ");
                cmd.Add(":CD_RTT", rttId);
            }

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_VCL", cdVcl);
            cmd.CommandText = sb.ToString();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            int cnt = 0;
            if (dt.Rows.Count > 0) 
            {
                if (dt.Rows[0][0] == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return int.Parse(dt.Rows[0][0].ToString());
                }
            }

            return dt.Rows.Count;
        }

        /// <summary>
        /// 車両ステータスの洗車計画を登録/削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="div">1:登録、2:削除</param>
        /// <param name="cdVcl"></param>
        /// <param name="washPlan"></param>
        /// <param name="no_wash"></param>
        /// <returns></returns>
        public int UpdateReservCancelVehicleStatus(string kaisyaCd, string tenpoCd, string div, decimal cdVcl, decimal? rttId,  string washPlan, int? no_wash)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();
            sb.AppendLine(" -- 車両ステータスの洗車計画を登録/削除する(AC9L30914) --");
            sb.AppendLine(" UPDATE TVWL306T                   ");
            sb.AppendLine("    SET DD_WASHPLAN = :DD_WASHPLAN ");
            sb.AppendLine("      , NO_WASH    = :NO_WASH      ");
            sb.AppendLine("      , DT_KOSIN   = SYSTIMESTAMP  ");
            sb.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA    ");
            sb.AppendLine("      , CD_KSNKINO = :CD_KSNKINO   ");
            sb.AppendLine("  WHERE CD_KAISYA  = :CD_KAISYA    ");
            sb.AppendLine("    AND CD_VCL     = :CD_VCL       ");
            if ( rttId != null )
            {
                sb.AppendLine("    AND CD_RTT     = :CD_RTT       ");
                cmd.Add(":CD_RTT", rttId);
            }

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", cdVcl);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            switch (div) 
            { 
                case "1":  // 登録
                    cmd.Add(":DD_WASHPLAN", washPlan);
                    cmd.Add(":NO_WASH", no_wash);
                    break;
                case "2":  // 削除
                    cmd.Add(":DD_WASHPLAN", DBNull.Value);
                    cmd.Add(":NO_WASH", DBNull.Value);
                    break;
                default:   // パラメータエラー
                    return 0;
            }


            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// 車両作業実績の洗車計画を登録/削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="div">1:登録、2:削除</param>
        /// <param name="cdVcl"></param>
        /// <param name="washPlan"></param>
        /// <param name="no_wash"></param>
        /// <returns></returns>
        public int UpdateReservCancelWorkActual(string kaisyaCd, string tenpoCd, string div, decimal cdVcl, int workAct, string washPlan, int? no_wash)
        {
            StringBuilder sb = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();
            sb.AppendLine(" -- 車両作業実績の洗車計画を登録/削除する(AC9L30914) --");
            sb.AppendLine(" UPDATE TVWL313T                   ");
            sb.AppendLine("    SET DD_WASHPLAN = :DD_WASHPLAN ");
            sb.AppendLine("      , NO_WASH     = :NO_WASH     ");
            sb.AppendLine("      , DT_KOSIN    = SYSTIMESTAMP ");
            sb.AppendLine("      , CD_KSNSYA   = :CD_KSNSYA   ");
            sb.AppendLine("      , CD_KSNKINO  = :CD_KSNKINO  ");
            sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA   ");
            sb.AppendLine("    AND CD_VCL      = :CD_VCL      ");
            sb.AppendLine("    AND NO_WORKACT  = :NO_WORKACT  ");

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", cdVcl);
            cmd.Add(":NO_WORKACT", workAct);

            switch (div)
            {
                case "1":  // 登録
                    cmd.Add(":DD_WASHPLAN", washPlan);
                    cmd.Add(":NO_WASH", no_wash);
                    break;
                case "2":  // 削除
                    cmd.Add(":DD_WASHPLAN", DBNull.Value);
                    cmd.Add(":NO_WASH", DBNull.Value);
                    break;
                default:   // パラメータエラー
                    return 0;
            }
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        #endregion

        public string GetMatiGaishutsu(string cdKaisya, string cdTenpo, decimal rttId)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 待ち外出区分取得(AC9L30914) --");
            sb.AppendLine(" SELECT                           ");
            sb.AppendLine("   L225T.KB_UMATIGAISYUTU         ");
            sb.AppendLine(" FROM                             ");
            sb.AppendLine("   TVWL225T L225T                 ");
            sb.AppendLine(" WHERE                            ");
            sb.AppendLine("       L225T.CD_KAISYA = :kaisya  ");
            sb.AppendLine("   AND L225T.CD_TENPO  = :tenpo   ");
            sb.AppendLine("   AND L225T.CD_RTT    = :rtt     ");
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rtt", rttId);

                Fill(dt, cmd);

                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0] == DBNull.Value ? null : (string)dt.Rows[0][0];
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
