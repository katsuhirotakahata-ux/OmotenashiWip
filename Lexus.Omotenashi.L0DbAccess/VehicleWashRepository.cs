using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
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

        public const string VEHICLE_MAINTE = "1";    /*  整 備  */
        public const string VEHICLE_WASH = "2";      /*  洗 車  */
        public const string VEHICLE_WIPE = "3";      /*  拭 上  */
        #endregion

        #region 来店情報取得
        /// <summary>
        /// 予約IDから洗車計画を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public TVWL240V_DTO GetRttInfoYoyaku(string kaisyaCd, string tenpoCd, decimal cdYoyaku)
        {
            return GetRttInfo(kaisyaCd, tenpoCd, null, cdYoyaku);
        }

        /// <summary>
        /// 来店IDから洗車計画を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public TVWL240V_DTO GetRttInfo(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            return GetRttInfo(kaisyaCd, tenpoCd, rttId, null);
        }

        /// <summary>
        /// 来店情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private TVWL240V_DTO GetRttInfo(string kaisyaCd, string tenpoCd, decimal? rttId, decimal? cdYoyaku)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine(" SELECT                        ");
                sb.AppendLine("     CD_UKEST                  ");
                sb.AppendLine("   , CD_YOYAKU                 ");
                sb.AppendLine("   FROM TVWL240V               ");
                sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
                if (rttId != null)
                {
                    sb.AppendLine(" AND CD_RTT    = :CD_RTT ");
                    cmd.Add(":CD_RTT", rttId);
                }

                if (cdYoyaku != null)
                {
                    sb.AppendLine(" AND CD_YOYAKU = :CD_YOYAKU ");
                    cmd.Add(":CD_RTT", cdYoyaku);
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                Fill(dt, cmd);

                TVWL240V_DTO dto = new TVWL240V_DTO();
                dto.RecodeCount = dt.Rows.Count;
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 来店通知IDから来店者情報を取得する
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public VisitorInfoDTO GetVisitorInfo(decimal rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 来店者情報の取得");
                sb.AppendLine("SELECT");
                sb.AppendLine("  L240V.CD_UMOKUTEKI,");
                sb.AppendLine("  L240V.KB_UMATIGAISYUTU,");
                sb.AppendLine("  L240V.CD_VCL,");
                sb.AppendLine("  L240V.DD_SGYOED,");
                sb.AppendLine("  L240V.TM_SGYOED,");
                sb.AppendLine("  L315T.KB_RESERV,");
                sb.AppendLine("  L315T.KB_LINK");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL240V L240V");
                sb.AppendLine("LEFT JOIN TVWL315T L315T");
                sb.AppendLine("       ON L240V.CD_RTT = L315T.CD_RTT");
                sb.AppendLine("WHERE");
                sb.AppendLine("      L240V.CD_RTT    = :CD_RTT");

                cmd.Add(":CD_RTT", rttId);
                cmd.CommandText = sb.ToString();
                Fill(dt, cmd);

                VisitorInfoDTO dto = new VisitorInfoDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        #endregion

        #region 洗車計画情報取得
        /// <summary>
        /// 予約IDから洗車計画を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public TVWL315T_DTO GetVehicleWashPlanYoyaku(string kaisyaCd, string tenpoCd, decimal cdYoyaku)
        {
            return GetVehicleWashPlan(kaisyaCd, tenpoCd, null, cdYoyaku, null, null);
        }

        /// <summary>
        /// 来店IDから洗車計画を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public TVWL315T_DTO GetVehicleWashPlanRtt(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            return GetVehicleWashPlan(kaisyaCd, tenpoCd, rttId, null, null, null);
        }

        /// <summary>
        /// 洗車計画から洗車計画を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public TVWL315T_DTO GetVehicleWashPlan(string kaisyaCd, string tenpoCd, string ddWashPlan, int noWash)
        {
            return GetVehicleWashPlan(kaisyaCd, tenpoCd, null, null, ddWashPlan, noWash);
        }
        
        /// <summary>
        /// 洗車計画情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public List<TVWL315T_DTO> GetVehicleWashPlanRttOrYoyaku(string kaisyaCd, string tenpoCd,
                                                                decimal? rttId,
                                                                decimal? cdYoyaku)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine(" SELECT               ");
                sb.AppendLine("     CD_KAISYA        ");
                sb.AppendLine("   , CD_TENPO         ");
                sb.AppendLine("   , DD_WASHPLAN      ");
                sb.AppendLine("   , NO_WASH          ");
                sb.AppendLine("   , CD_VCL           ");
                sb.AppendLine("   , CD_YOYAKU        ");
                sb.AppendLine("   , CD_RTT           ");
                sb.AppendLine("   , KB_RESERV        ");
                sb.AppendLine("   , KB_LINK          ");
                sb.AppendLine("   , KB_SCSUPPORT     ");
                sb.AppendLine("   , DT_WORKCOMP      ");
                sb.AppendLine("   , KB_DELETE        ");
                sb.AppendLine("   , DD_SGYOED        ");
                sb.AppendLine("   , TM_SGYOED        ");
                sb.AppendLine("   , DT_SETEXPR       ");
                sb.AppendLine("   , DT_SAKUSEI       ");
                sb.AppendLine("   , DT_KOSIN         ");
                sb.AppendLine("   , CD_SKSISYA       ");
                sb.AppendLine("   , CD_KSNSYA        ");
                sb.AppendLine("   , CD_SKSIKINO      ");
                sb.AppendLine("   , CD_KSNKINO       ");
                sb.AppendLine("   FROM TVWL315T      ");
                sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
                sb.AppendLine("    AND KB_DELETE = :KB_DELETE ");

                if (rttId.HasValue && cdYoyaku.HasValue)
                {
                    sb.AppendLine("    AND ( CD_RTT = :CD_RTT OR CD_YOYAKU = :CD_YOYAKU ) ");
                    cmd.Add(":CD_RTT", rttId.Value);
                    cmd.Add(":CD_YOYAKU", cdYoyaku.Value);
                }
                else if (rttId.HasValue)
                {
                    sb.AppendLine("    AND CD_RTT = :CD_RTT ");
                    cmd.Add(":CD_RTT", rttId.Value);
                }
                else if (cdYoyaku.HasValue)
                {
                    sb.AppendLine("    AND CD_YOYAKU = :CD_YOYAKU ");
                    cmd.Add(":CD_YOYAKU", cdYoyaku.Value);
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                Fill(dt, cmd);

                List<TVWL315T_DTO> dto = new List<TVWL315T_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 洗車計画情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        private TVWL315T_DTO GetVehicleWashPlan(string kaisyaCd, string tenpoCd,
                                                decimal? rttId,
                                                decimal? cdYoyaku,
                                                string ddWashPlan, int? noWash)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine(" SELECT               ");
                sb.AppendLine("     CD_KAISYA        ");
                sb.AppendLine("   , CD_TENPO         ");
                sb.AppendLine("   , DD_WASHPLAN      ");
                sb.AppendLine("   , NO_WASH          ");
                sb.AppendLine("   , CD_VCL           ");
                sb.AppendLine("   , CD_YOYAKU        ");
                sb.AppendLine("   , CD_RTT           ");
                sb.AppendLine("   , KB_RESERV        ");
                sb.AppendLine("   , KB_LINK          ");
                sb.AppendLine("   , KB_SCSUPPORT     ");
                sb.AppendLine("   , DT_WORKCOMP      ");
                sb.AppendLine("   , KB_DELETE        ");
                sb.AppendLine("   , DD_SGYOED        ");
                sb.AppendLine("   , TM_SGYOED        ");
                sb.AppendLine("   , DT_SAKUSEI       ");
                sb.AppendLine("   , DT_KOSIN         ");
                sb.AppendLine("   , CD_SKSISYA       ");
                sb.AppendLine("   , CD_KSNSYA        ");
                sb.AppendLine("   , CD_SKSIKINO      ");
                sb.AppendLine("   , CD_KSNKINO       ");
                sb.AppendLine("   FROM TVWL315T      ");
                sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
                sb.AppendLine("    AND KB_DELETE = :KB_DELETE ");
                if (rttId.HasValue)
                {
                    sb.AppendLine("    AND CD_RTT    = :CD_RTT ");
                    cmd.Add(":CD_RTT", rttId.Value);
                }

                if (cdYoyaku.HasValue)
                {
                    sb.AppendLine("    AND CD_YOYAKU = :CD_YOYAKU ");
                    cmd.Add(":CD_YOYAKU", cdYoyaku.Value);
                }

                if (ddWashPlan != null && noWash.HasValue)
                {
                    sb.AppendLine("    AND DD_WASHPLAN = :DD_WASHPLAN ");
                    sb.AppendLine("    AND NO_WASH = :NO_WASH ");
                    cmd.Add(":DD_WASHPLAN", ddWashPlan);
                    cmd.Add(":NO_WASH", noWash.Value);
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                Fill(dt, cmd);

                TVWL315T_DTO dto = new TVWL315T_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
                dto.RecordCount = dt.Rows.Count;

                return dto;
            }
        }
        #endregion

        #region 洗車予約内容変更
        /// <summary>
        /// 作業完了時間変更
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="workComp"></param>
        /// <param name="ddWashPlan"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        public int UpdateReservWorkComp(string kaisyaCd, string tenpoCd, string washPlan, int washNo, DateTime workComp, string SCSupport, string ddWashPlan, int noWash)
        {

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" -- 作業完了時間の変更(AC9L30914) -- ");
                sb.AppendLine(" UPDATE TVWL313T                     ");
                sb.AppendLine("    SET DT_WORKCOMP  = :DT_WORKCOMP  ");
                sb.AppendLine("      , KB_SCSUPPORT = :KB_SCSUPPORT ");
                sb.AppendLine("      , DT_KOSIN     =  SYSTIMESTAMP ");
                sb.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA    ");
                sb.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO   ");
                sb.AppendLine("  WHERE CD_KAISYA    = :CD_KAISYA    ");
                sb.AppendLine("    AND CD_TENPO     = :CD_TENPO     ");
                sb.AppendLine("    AND DD_WASHPLAN  = :DD_WASHPLAN  ");
                sb.AppendLine("    AND NO_WASH      = :NO_WASH      ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_SCSUPPORT", SCSupport);
                cmd.Add(":DT_WORKCOMP", workComp);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);
                cmd.Add(":NO_WASH", noWash);

                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 特急時間設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="workComp"></param>
        /// <param name="ddWashPlan"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        public int UpdateReservExpress(string kaisyaCd, string tenpoCd, string washPlan, int washNo)
        {

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" -- 作業完了時間の変更(AC9L30914) -- ");
                sb.AppendLine(" UPDATE TVWL315T                     ");
                sb.AppendLine("    SET DT_SETEXPR   =  SYSTIMESTAMP ");
                sb.AppendLine("      , KB_SCSUPPORT = :KB_SCSUPPORT ");
                sb.AppendLine("      , DT_KOSIN     =  SYSTIMESTAMP ");
                sb.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA    ");
                sb.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO   ");
                sb.AppendLine("  WHERE CD_KAISYA    = :CD_KAISYA    ");
                sb.AppendLine("    AND CD_TENPO     = :CD_TENPO     ");
                sb.AppendLine("    AND DD_WASHPLAN  = :DD_WASHPLAN  ");
                sb.AppendLine("    AND NO_WASH      = :NO_WASH      ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_SCSUPPORT", L3Constant.DB.KB_SCSUPPORT.NECESSARY);
                cmd.Add(":DD_WASHPLAN", washPlan);
                cmd.Add(":NO_WASH", washNo);

                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        #endregion

        #region 洗車実績取得
        /// <summary>
        /// 来店通知から洗車実績を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public TVWL313T_DTO GetVehicleWashActual(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal rttId)
        {
            return GetVehicleWashActualDB(kaisyaCd, tenpoCd, cdVcl, rttId);
        }

        /// <summary>
        /// 洗車実績取得を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private TVWL313T_DTO GetVehicleWashActualDB(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal? rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("   SELECT                  ");
                sb.AppendLine("        L313T.CD_KAISYA    ");
                sb.AppendLine("      , L313T.CD_VCL       ");
                sb.AppendLine("      , L313T.CD_TENPO     ");
                sb.AppendLine("      , L313T.CD_YOYAKU    ");
                sb.AppendLine("      , L313T.CD_RTT       ");
                sb.AppendLine("      , L313T.DT_MAINTST   ");
                sb.AppendLine("      , L313T.DT_MAINTED   ");
                sb.AppendLine("      , L313T.CD_MAINTSTAT ");
                sb.AppendLine("      , L313T.DD_WASHPLAN  ");
                sb.AppendLine("      , L313T.NO_WASH      ");
                sb.AppendLine("      , L313T.DT_WASHST    ");
                sb.AppendLine("      , L313T.DT_WASHED    ");
                sb.AppendLine("      , L313T.CD_WASHSTAT  ");
                sb.AppendLine("      , L313T.CD_WASHSYAIN ");
                sb.AppendLine("      , L313T.DT_WIPEST    ");
                sb.AppendLine("      , L313T.DT_WIPEED    ");
                sb.AppendLine("      , L313T.CD_WIPESTAT  ");
                sb.AppendLine("      , L313T.CD_WIPESYAIN ");
                sb.AppendLine("      , L313T.DT_SAKUSEI   ");
                sb.AppendLine("      , L313T.DT_KOSIN     ");
                sb.AppendLine("      , L313T.CD_SKSISYA   ");
                sb.AppendLine("      , L313T.CD_KSNSYA    ");
                sb.AppendLine("      , L313T.CD_SKSIKINO  ");
                sb.AppendLine("      , L313T.CD_KSNKINO   ");
                sb.AppendLine("   FROM TVWL313T L313T     ");
                sb.AppendLine("   WHERE L313T.CD_KAISYA     = :CD_KAISYA ");
                sb.AppendLine("     AND L313T.CD_VCL        = :CD_VCL    ");
                if (rttId != null)
                {
                    sb.AppendLine("  AND L313T.CD_RTT         = :CD_RTT ");
                    cmd.Add(":CD_RTT", rttId);
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", cdVcl);
                Fill(dt, cmd);

                TVWL313T_DTO dto = new TVWL313T_DTO();
                dto.RecordCount = dt.Rows.Count;
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }
        #endregion

        #region 車両情報取得
        /// <summary>
        /// 車両作業実績の作業実績Noの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int GetVehicleMaxActual(string kaisyaCd, decimal cdVcl, decimal rttId)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 作業実績Noの最大値を取得  ");
            sb.AppendLine(" SELECT                       ");
            sb.AppendLine("   NO_WORKACT                 ");
            sb.AppendLine(" FROM                         ");
            sb.AppendLine("   TVWL313T                   ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL    ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT    ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", cdVcl);
            cmd.Add(":CD_RTT", rttId);

            var dt = new DataTable();
            Fill(dt, cmd);

            if (dt.Rows.Count > 0)
            {
                return int.Parse(dt.Rows[0][0].ToString());
            }

            return 0;
        }

        /// <summary>
        /// 車両ステータスの洗車計画を紐づける
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="befRttId"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        public int SetVehicleStatusLinkWashPlan(string kaisyaCd, decimal vclCd, string washPlan, int? noWash, bool Link)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE                           ");
            sb.AppendLine("    TVWL306T                      ");
            sb.AppendLine(" SET                              ");
            sb.AppendLine("    DD_WASHPLAN  = :DD_WASHPLAN   ");
            sb.AppendLine("  , NO_WASH      = :NO_WASH       ");
            sb.AppendLine("  , DT_KOSIN     = :NOW           ");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("     CD_KAISYA   = :CD_KAISYA     ");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL        ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);

                cmd.Add(":NOW", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                if (Link)
                {
                    cmd.Add(":DD_WASHPLAN", washPlan);
                    cmd.Add(":NO_WASH", noWash);
                }
                else 
                {
                    cmd.Add(":DD_WASHPLAN", DBNull.Value);
                    cmd.Add(":NO_WASH", DBNull.Value);
                }

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両ステータスの洗車計画を紐づける
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="befRttId"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        public int SetVehicleActualLinkWashPlan(string kaisyaCd, decimal vclCd, int noWorkAct, string washPlan, int? noWash, bool Link)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE                           ");
            sb.AppendLine("    TVWL313T                      ");
            sb.AppendLine(" SET                              ");
            sb.AppendLine("    DD_WASHPLAN  = :DD_WASHPLAN   ");
            sb.AppendLine("  , NO_WASH      = :NO_WASH       ");
            sb.AppendLine("  , DT_KOSIN     = :NOW           ");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("     CD_KAISYA   = :CD_KAISYA     ");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL        ");
            sb.AppendLine(" AND NO_WORKACT  = :NO_WORKACT    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":NO_WORKACT", noWorkAct);

                cmd.Add(":NOW", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                if (Link)
                {
                    cmd.Add(":DD_WASHPLAN", washPlan);
                    cmd.Add(":NO_WASH", noWash);
                }
                else
                {
                    cmd.Add(":DD_WASHPLAN", DBNull.Value);
                    cmd.Add(":NO_WASH", DBNull.Value);
                }

                return ExecuteNonQuery(cmd);
            }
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
            var sb = new StringBuilder();
            sb.AppendLine(" --洗車番号採番(AC9L30914)         ");
            sb.AppendLine(" SELECT MAX(NO_WASH) AS NO_WASH    ");
            sb.AppendLine("   FROM TVWL315T                   ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA     ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO      ");
            sb.AppendLine("    AND DD_WASHPLAN = :DD_WASHPLAN ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);

                Fill(dt, cmd);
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

        /// <summary>
        /// 予約が車両実績と紐づいているか確認し作業実績番号を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="cdVcl"></param>
        /// <param name="ddWarkPlan"></param>
        /// <param name="WorkNo"></param>
        /// <returns></returns>
        public int? GetNowWashPlanWorkActNo(string kaisyaCd, decimal cdVcl, string ddWarkPlan, int WorkNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" --現在の作業実績番号を取得する(AC9L30914)  ");
            sb.AppendLine(" SELECT NO_WORKACT                  ");
            sb.AppendLine("   FROM TVWL306T                    ");
            sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA    ");
            sb.AppendLine("    AND CD_VCL      = :CD_VCL       ");
            sb.AppendLine("    AND DD_WASHPLAN = :DD_WASHPLAN  ");
            sb.AppendLine("    AND NO_WASH     = :NO_WASH      ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.Add(":DD_WASHPLAN", ddWarkPlan);
                cmd.Add(":NO_WASH", WorkNo);

                int? ret = null;
                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        ret = int.Parse(dt.Rows[0][0].ToString());
                    }
                }
                return ret;
            }
        }

        /// <summary>
        /// 洗車予約を登録する
        /// </summary>
        /// <returns></returns>
        public int SetReserv(TVWL315T_DTO data)
        {
            int ret = 0;
            // SQL構築
            var sql = new StringBuilder();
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
            sql.AppendLine("      , DT_SETEXPR   ");
            sql.AppendLine("      , DD_HKYOTEI   ");
            sql.AppendLine("      , TM_HKYOTEI   ");
            sql.AppendLine("      , CD_JISEKIST  ");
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
            sql.AppendLine("      , :CD_KSNKINO   ");
            sql.AppendLine("      , :DT_SETEXPR   ");
            sql.AppendLine("      , :DD_HKYOTEI   ");
            sql.AppendLine("      , :TM_HKYOTEI   ");
            sql.AppendLine("      , :CD_JISEKIST  ");
            sql.AppendLine("      )               ");

            try
            {
                using (DbCommand cmd = this.Connection.CreateCommand())
                {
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

                    if (data.CdYoyaku.HasValue)
                    {
                        cmd.Add(":CD_YOYAKU", data.CdYoyaku.Value);
                    }
                    else
                    {
                        cmd.Add(":CD_YOYAKU", DBNull.Value);
                    }

                    if (data.CdRtt.HasValue)
                    {
                        cmd.Add(":CD_RTT", data.CdRtt.Value);
                    }
                    else
                    {
                        cmd.Add(":CD_RTT", DBNull.Value);
                    }

                    cmd.Add(":CD_SKSISYA", this.UserId);
                    cmd.Add(":CD_KSNSYA", this.UserId);
                    cmd.Add(":CD_SKSIKINO", this.ProgramId);
                    cmd.Add(":CD_KSNKINO", this.ProgramId);

                    if (data.dtSetExpr != null)
                    {
                        cmd.Add(":DT_SETEXPR", data.dtSetExpr);
                    }
                    else
                    {
                        cmd.Add(":DT_SETEXPR", DBNull.Value);
                    }

                    if (data.ddHYotei != null)
                    {
                        cmd.Add(":DD_HKYOTEI", data.ddHYotei);
                    }
                    else
                    {
                        cmd.Add(":DD_HKYOTEI", DBNull.Value);
                    }
                    if (data.tmHYotei != null)
                    {
                        cmd.Add(":TM_HKYOTEI", data.tmHYotei);
                    }
                    else
                    {
                        cmd.Add(":TM_HKYOTEI", DBNull.Value);
                    }
                    if (data.cdJisekiSt != null)
                    {
                        cmd.Add(":CD_JISEKIST", data.cdJisekiSt);
                    }
                    else
                    {
                        cmd.Add(":CD_JISEKIST", DBNull.Value);
                    }

                    ret = this.ExecuteNonQuery(cmd);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL315T Insert Error " +
                    string.Format("CD_KAISYA={0}, "
                    + "CD_TENPO={1}, "
                    + "DD_WASHPLAN={2}, "
                    + "NO_WASH={3}, "
                    + "CD_VCL={4}, "
                    + "KB_RESERV={5}, "
                    + "KB_LINK={6}, "
                    + "KB_SCSUPPORT={7}, "
                    + "DT_WORKCOMP={8}, "
                    + "KB_DELETE={9}, "
                    + "DD_SGYOED={10}, "
                    + "CD_YOYAKU={11}, "
                    + "CD_RTT={12}, "
                    + "CD_SKSISYA={13}, "
                    + "CD_KSNSYA={14}, "
                    + "CD_SKSIKINO={15}, "
                    + "CD_KSNKINO={16}, "
                    + "DT_SETEXPR={17}, "
                    + "DD_HKYOTEI={18}, "
                    + "TM_HKYOTEI={19}, "
                    + "CD_JISEKIST={20} ",
                    data.CdKaisya,
                    data.CdTenpo,
                    data.DdWashPlan,
                    data.NoWash.ToString(),
                    data.CdVcl.ToString(),
                    data.KbReserv,
                    data.KbLink,
                    data.KbScSupport,
                    data.DtWorkComp.ToString(),
                    data.KbDelete,
                    ((data.ddSeibiComp != null) ? data.ddSeibiComp : "NULL"),
                    ((data.CdYoyaku.HasValue) ? data.CdYoyaku.ToString() : "NULL"),
                    ((data.CdRtt.HasValue) ? data.CdRtt.ToString() : "NULL"),
                    this.UserId,
                    this.UserId,
                    this.ProgramId,
                    this.ProgramId,
                    ((data.dtSetExpr != null) ? data.dtSetExpr.ToString() : "NULL"),
                    ((data.ddHYotei != null) ? data.ddHYotei : "NULL"),
                    ((data.tmHYotei != null) ? data.tmHYotei : "NULL"),
                    ((data.cdJisekiSt != null) ? data.cdJisekiSt : "NULL")
                    ), ex);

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
            var sb = new StringBuilder();
            sb.AppendLine(" -- 予約をキャンセルする(AC9L30914)   ");
            sb.AppendLine(" UPDATE TVWL315T                      ");
            sb.AppendLine("    SET KB_DELETE    = :KB_DELETE     ");
            sb.AppendLine("      , KB_RESERV    = :KB_RESERV     ");
            sb.AppendLine("      , KB_LINK      = :KB_LINK       ");
            sb.AppendLine("      , KB_SCSUPPORT = :KB_SCSUPPORT  ");
            sb.AppendLine("      , DT_KOSIN   = SYSTIMESTAMP  ");
            sb.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA    ");
            sb.AppendLine("      , CD_KSNKINO = :CD_KSNKINO   ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                if (dto.CdYoyaku.HasValue)
                {
                    sb.AppendLine("      , CD_YOYAKU = :CD_YOYAKU    ");
                    cmd.Add(":CD_YOYAKU", dto.CdYoyaku.Value);
                }
                if (dto.CdRtt.HasValue)
                {
                    sb.AppendLine("      , CD_RTT    = :CD_RTT       ");
                    cmd.Add(":CD_RTT", dto.CdRtt.Value);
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

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdVcl"></param>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        public int UpdateVehicleStatus(string kaisyaCd, string tenpoCd, decimal cdVcl, string washPlan, int washNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 車両ステータスを登録する(IC9L30909) --");
            sb.AppendLine(" UPDATE TVWL306T                ");
            sb.AppendLine("    SET DD_WASHPLAN = :DD_WASHPLAN ");
            sb.AppendLine("      , NO_WASH     = :NO_WASH     ");
            sb.AppendLine("      , DT_KOSIN    = SYSDATE      ");
            sb.AppendLine("      , CD_KSNSYA   = :CD_KSNSYA   ");
            sb.AppendLine("      , CD_KSNKINO  = :CD_KSNKINO  ");
            sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("    AND CD_VCL      = :CD_VCL    ");
            sb.AppendLine("    AND CD_TENPO    = :CD_TENPO  ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", washPlan);
                cmd.Add(":NO_WASH", washNo);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 作業実績紐付け
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int UpdateWorkActual(string cdKaisya, string cdTenpo, decimal yoyakuId, string beforePlan, int beforeNo, string afterPlan, int afterNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 作業実績を紐付けしなおす(AC9L30914) ");
            sb.AppendLine(" UPDATE TVWL313T                        ");
            sb.AppendLine("    SET DD_WASHPLAN = :AFTER_PLAN       ");
            sb.AppendLine("      , NO_WASH     = :AFTER_NO         ");
            sb.AppendLine("      , CD_YOYAKU   = :CD_YOYAKU        ");
            sb.AppendLine("      , DT_KOSIN    = SYSTIMESTAMP      ");
            sb.AppendLine("      , CD_KSNSYA   = :CD_KSNSYA        ");
            sb.AppendLine("      , CD_KSNKINO  = :CD_KSNKINO       ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA   ");
                sb.AppendLine("    AND CD_TENPO    = :CD_TENPO    ");
                sb.AppendLine("    AND DD_WASHPLAN = :BEFORE_PLAN ");
                sb.AppendLine("    AND NO_WASH     = :BEFORE_NO   ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_YOYAKU", yoyakuId);
                cmd.Add(":BEFORE_PLAN", beforePlan);
                cmd.Add(":BEFORE_NO", beforeNo);
                cmd.Add(":AFTER_PLAN", afterPlan);
                cmd.Add(":AFTER_NO", afterNo);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 洗車実績の初期化
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int UpdateWorkActualWashClear(string cdKaisya, string cdTenpo, string ddwashPlan, int noWash)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 作業実績を紐付け、洗車実績を初期化(AC9L30914) ");
            sb.AppendLine(" UPDATE TVWL313T                         ");
            sb.AppendLine("    SET DT_WASHST    = NULL              ");
            sb.AppendLine("      , DT_WASHED    = NULL              ");
            sb.AppendLine("      , CD_WASHSTAT  = :WASH_WAIT        ");
            sb.AppendLine("      , CD_WASHSYAIN = NULL              ");
            sb.AppendLine("      , DT_WIPEST    = NULL              ");
            sb.AppendLine("      , DT_WIPEED    = NULL              ");
            sb.AppendLine("      , CD_WIPESTAT  = :WIPE_WAIT        ");
            sb.AppendLine("      , CD_WIPESYAIN = NULL              ");
            sb.AppendLine("      , DT_KOSIN     = SYSTIMESTAMP      ");
            sb.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA        ");
            sb.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO       ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA   ");
                sb.AppendLine("    AND CD_TENPO    = :CD_TENPO    ");
                sb.AppendLine("    AND DD_WASHPLAN = :DD_WASHPLAN ");
                sb.AppendLine("    AND NO_WASH     = :NO_WASH     ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":DD_WASHPLAN", ddwashPlan);
                cmd.Add(":NO_WASH", noWash);
                cmd.Add(":WASH_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":WIPE_WAIT", L3Constant.DB.CD_WIPESTAT.WAIT);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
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
        public int UpdateReservCancel(string kaisyaCd, string tenpoCd, string div, string washPlan, int? no_wash, decimal? cdYoyaku, decimal? rttId)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 予約をキャンセルする(AC9L30914) --");
            sb.AppendLine(" UPDATE TVWL315T");
            sb.AppendLine("   SET KB_DELETE   = :KB_DELETE");
            sb.AppendLine("      , DT_KOSIN   = SYSTIMESTAMP  ");
            sb.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA    ");
            sb.AppendLine("      , CD_KSNKINO = :CD_KSNKINO   ");
            sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("   AND KB_DELETE   = :KB_DELETE_NONE");
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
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

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 洗車拭上実績を登録する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdStatusDB">ステータスコード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdStatus">ステータスコード</param>
        /// <returns></returns>
        public int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService)
        {
            var sb = new StringBuilder();
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                sb.AppendLine(" -- 洗車拭上実績を登録する(AC9L30909) --");
                sb.AppendLine(" UPDATE TVWL313T");
                sb.AppendLine("   SET");
                string DT_TIME = string.Empty;
                switch (cdStatusDB)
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
                        sb.AppendLine("    CD_MAINTSTAT   = :CD_STATUSDB,");
                        if (!string.IsNullOrEmpty(DT_TIME))
                        {
                            sb.AppendLine("    DT_MAINT" + DT_TIME + " = SYSDATE,");
                        }
                        break;
                    case "2":
                        sb.AppendLine("    CD_WASHSTAT   = :CD_STATUSDB,");

                        // 洗車ステータスが"待ち"に変わる場合
                        if (cdStatusDB == "01")
                        {
                            // 社員コードをNULLとする
                            sb.AppendLine("    CD_WASHSYAIN   = NULL,");
                        }
                        else
                        {
                            sb.AppendLine("    CD_WASHSYAIN   = :CD_SYAIN,");
                        }

                        if (!string.IsNullOrEmpty(DT_TIME))
                        {
                            sb.AppendLine("    DT_WASH" + DT_TIME + " = SYSDATE,");
                        }
                        else
                        {
                            sb.AppendLine("    DT_WASHST = NULL,");
                        }
                        break;
                    case "3":
                        sb.AppendLine("    CD_WIPESTAT   = :CD_STATUSDB,");

                        // 拭上ステータスが"待ち"に変わる場合
                        if (cdStatusDB == "01")
                        {
                            // 社員コードをNULLとする
                            sb.AppendLine("    CD_WIPESYAIN   = NULL,");
                        }
                        else
                        {
                            sb.AppendLine("    CD_WIPESYAIN   = :CD_SYAIN,");
                        }

                        if (!string.IsNullOrEmpty(DT_TIME))
                        {
                            sb.AppendLine("    DT_WIPE" + DT_TIME + " = SYSDATE,");
                        }
                        else
                        {
                            sb.AppendLine("    DT_WIPEST = NULL,");
                        }
                        break;
                }
                if (isService)
                {
                    sb.AppendLine("   CD_STTSWORK = CASE WHEN CD_STTSWORK = :MAINTE_COMP THEN CD_STTSWORK   ");
                    sb.AppendLine("                 ELSE :CD_STATUS END,                                    ");
                    cmd.Add(":MAINTE_COMP", L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE);
                }
                else 
                {
                    sb.AppendLine("   CD_STTSWORK = :CD_STATUS,");
                }
                sb.AppendLine("    DT_KOSIN = SYSDATE,");
                sb.AppendLine("    CD_KSNSYA = 'AC9L30909',");
                sb.AppendLine("    CD_KSNKINO = 'AC9L30909'");

                sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
                sb.AppendLine("   AND CD_VCL      = :CD_VCL");
                sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
                sb.AppendLine("   AND CD_RTT      = :CD_RTT");
                sb.AppendLine("   AND NO_WORKACT  = (SELECT NO_WORKACT FROM TVWL306T WHERE CD_KAISYA = :CD_KAISYA AND CD_VCL = :CD_VCL)");
                switch (statusFlg)
                {
                    case "2":
                        sb.AppendLine("   AND (CD_WASHSYAIN IS NULL OR CD_WASHSYAIN = :CD_SYAIN)");
                        break;
                    case "3":
                        sb.AppendLine("   AND (CD_WIPESYAIN IS NULL OR CD_WIPESYAIN = :CD_SYAIN)");
                        break;
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":CD_STATUS", cdStatus);
                cmd.Add(":CD_STATUSDB", cdStatusDB);
                if (statusFlg == "2" || statusFlg == "3")
                {
                    cmd.Add(":CD_SYAIN", cdSyain.PadRight(6, ' '));
                }

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }
        
        /// <summary>
        /// 洗車実績登録
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rtt"></param>
        /// <param name="cdStatusDB"></param>
        /// <param name="cdSyain"></param>
        /// <param name="statusFlg"></param>
        /// <param name="cdStatus"></param>
        /// <param name="isService"></param>
        /// <param name="workProcess">洗車工程区分</param>
        /// <returns></returns>
        public int UpdateCarWashWipeUpRtt(string cdKaisya, string cdTenpo, decimal cdVcl, decimal rtt, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService, string workProcess)
        {
            return UpdateCarWashWipeUp(cdKaisya, cdTenpo, cdVcl, rtt, null, null, cdStatusDB, cdSyain, statusFlg, cdStatus, isService, workProcess);
        }
        public int UpdateCarWashWipeUpPlan(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int? washNo, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService, string workProcess) 
        { 
            return UpdateCarWashWipeUp(cdKaisya, cdTenpo, cdVcl, null, washPlan, washNo, cdStatusDB, cdSyain, statusFlg, cdStatus, isService, workProcess);
        }
         /// <summary>
        /// 洗車拭上実績を登録する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdStatusDB">ステータスコード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdStatus">ステータスコード</param>
        /// <returns></returns>
        private int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rtt, string washPlan, int? washNo, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService, string workProcess)
        {
            var sb = new StringBuilder();
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                sb.AppendLine(" -- 洗車拭上実績を登録する(AC9L30909) --");
                sb.AppendLine(" UPDATE TVWL313T");
                sb.AppendLine("   SET");
                if (isService)
                {
                    sb.AppendLine("   CD_STTSWORK = CASE WHEN CD_STTSWORK = :MAINTE_COMP THEN CD_STTSWORK   ");
                    sb.AppendLine("                 ELSE :CD_STATUS END,                                    ");
                    cmd.Add(":MAINTE_COMP", L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE);
                }
                else
                {
                    sb.AppendLine("   CD_STTSWORK = :CD_STATUS,  ");
                }

                // 洗車工程別処理
                switch (workProcess)
                {
                    // 洗車工程区分が標準値のとき
                    case L3Constant.DB.KB_WPROCESS.DEFAULT:
                        switch (statusFlg)
                        {
                            case VEHICLE_MAINTE:   /* 整備の実績登録 */
                                break;
                            case VEHICLE_WASH:     /* 洗車の実績登録 */

                                sb.AppendLine("    CD_WASHSTAT   = :CD_STATUSDB,");
                                switch (cdStatusDB)
                                {
                                    case L3Constant.DB.CD_WASHSTAT.WAIT:        /* 待ち */
                                        sb.AppendLine(" CD_WASHSYAIN = NULL,      ");
                                        sb.AppendLine(" DT_WASHST    = NULL,      ");
                                        break;
                                    case L3Constant.DB.CD_WASHSTAT.WORKING:     /* 開始 */
                                        sb.AppendLine(" DT_WASHST    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WASHSYAIN = :CD_SYAIN, ");
                                        break;
                                    case L3Constant.DB.CD_WASHSTAT.COMPLETE:    /* 完了 */
                                        sb.AppendLine(" DT_WASHED    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WASHSYAIN = :CD_SYAIN, ");
                                        break;
                                }
                                break;
                            case VEHICLE_WIPE:     /* 拭上の実績登録 */

                                sb.AppendLine("    CD_WIPESTAT   = :CD_STATUSDB,");
                                switch (cdStatusDB)
                                {
                                    case L3Constant.DB.CD_WIPESTAT.WAIT:        /* 待ち */
                                        sb.AppendLine(" DT_WIPEST    = NULL,      ");
                                        sb.AppendLine(" CD_WIPESYAIN = NULL,      ");
                                        break;
                                    case L3Constant.DB.CD_WIPESTAT.WORKING:     /* 開始 */
                                        sb.AppendLine(" DT_WIPEST    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WIPESYAIN = :CD_SYAIN, ");
                                        break;
                                    case L3Constant.DB.CD_WIPESTAT.COMPLETE:    /* 完了 */
                                        sb.AppendLine(" DT_WIPEED    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WIPESYAIN = :CD_SYAIN, ");
                                        break;
                                }
                                break;
                        }
                        break;
                    // 洗車工程区分が1工程のとき
                    case L3Constant.DB.KB_WPROCESS.SINGLE:
                        switch (statusFlg)
                        {
                            case VEHICLE_MAINTE:   /* 整備の実績登録 */
                                break;
                            case VEHICLE_WASH:     /* 洗車の実績登録 */

                                sb.AppendLine("    CD_WASHSTAT   = :CD_STATUSDB,");
                                switch (cdStatusDB)
                                {
                                    case L3Constant.DB.CD_WASHSTAT.WAIT:        /* 待ち */
                                        sb.AppendLine(" CD_WASHSYAIN = NULL,      ");
                                        sb.AppendLine(" DT_WASHST    = NULL,      ");
                                        break;
                                    case L3Constant.DB.CD_WASHSTAT.WORKING:     /* 開始 */
                                        sb.AppendLine(" DT_WASHST    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WASHSYAIN = :CD_SYAIN, ");
                                        break;
                                    case L3Constant.DB.CD_WASHSTAT.COMPLETE:    /* 完了 */
                                        // 洗車完了時に拭上完了までステータスを進める
                                        sb.AppendLine(" DT_WASHED    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WASHSYAIN = :CD_SYAIN, ");
                                        sb.AppendLine("    CD_WIPESTAT   = :CD_STATUSDB,");
                                        sb.AppendLine(" DT_WIPEST    =  SYSDATE,  ");
                                        sb.AppendLine(" DT_WIPEED    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WIPESYAIN = :CD_SYAIN, ");
                                        break;
                                }
                                break;
                            case VEHICLE_WIPE:     /* 拭上の実績登録 */
                                // オペレーション上、通らない想定
                                sb.AppendLine("    CD_WIPESTAT   = :CD_STATUSDB,");
                                switch (cdStatusDB)
                                {
                                    case L3Constant.DB.CD_WIPESTAT.WAIT:        /* 待ち */
                                        sb.AppendLine(" DT_WIPEST    = NULL,      ");
                                        sb.AppendLine(" CD_WIPESYAIN = NULL,      ");
                                        break;
                                    case L3Constant.DB.CD_WIPESTAT.WORKING:     /* 開始 */
                                        sb.AppendLine(" DT_WIPEST    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WIPESYAIN = :CD_SYAIN, ");
                                        break;
                                    case L3Constant.DB.CD_WIPESTAT.COMPLETE:    /* 完了 */
                                        sb.AppendLine(" DT_WIPEED    =  SYSDATE,  ");
                                        sb.AppendLine(" CD_WIPESYAIN = :CD_SYAIN, ");
                                        break;
                                }
                                break;
                        }
                        break;
                }
                sb.AppendLine("    DT_KOSIN       = SYSDATE,    ");
                sb.AppendLine("    CD_KSNSYA      = :CD_SYAIN,  ");
                sb.AppendLine("    CD_KSNKINO     = 'AC9L30909' ");
                                                                
                sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA  ");
                sb.AppendLine("   AND CD_VCL      = :CD_VCL     ");
                sb.AppendLine("   AND CD_TENPO    = :CD_TENPO   ");
                if (rtt != null) 
                {
                    sb.AppendLine(" AND CD_RTT  = :CD_RTT       ");
                    cmd.Add(":CD_RTT", rtt);
                }
                if (washPlan != null && washNo != null)
                {
                    sb.AppendLine(" AND NO_WASH     = :NO_WASH  ");
                    sb.AppendLine(" AND DD_WASHPLAN = :DD_WASHPLAN ");
                    cmd.Add(":DD_WASHPLAN", washPlan);
                    cmd.Add(":NO_WASH", washNo);

                }

                // 洗車工程別処理
                switch (workProcess)
                {
                    // 洗車工程区分が標準値のとき
                    case L3Constant.DB.KB_WPROCESS.DEFAULT:
                        switch (statusFlg)
                        {
                            case VEHICLE_WASH:     /* 洗車の実績登録 */
                                sb.AppendLine("   AND ( CD_WASHSYAIN IS NULL OR CD_WASHSYAIN = :CD_SYAIN)");
                                break;
                            case VEHICLE_WIPE:     /* 拭上の実績登録 */
                                sb.AppendLine("   AND ( CD_WIPESYAIN IS NULL OR CD_WIPESYAIN = :CD_SYAIN)");
                                break;
                        }
                        break;
                    // 洗車工程区分が1工程のとき
                    case L3Constant.DB.KB_WPROCESS.SINGLE:
                        if (statusFlg == VEHICLE_WASH)
                                    sb.AppendLine("   AND ( CD_WASHSYAIN IS NULL OR CD_WASHSYAIN = :CD_SYAIN)");
                        break;
                }
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_VCL", cdVcl);

                cmd.Add(":CD_STATUS", cdStatus);
                cmd.Add(":CD_STATUSDB", cdStatusDB);
                cmd.Add(":CD_SYAIN", cdSyain.PadRight(6, ' '));

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 車両ステータスを登録する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rttId"></param>
        /// <param name="cdStatus"></param>
        /// <returns></returns>
        public int UpdateCarStatusWork(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 車両ステータスを登録する(IC9L30909) --");
            sb.AppendLine(" UPDATE TVWL306T");
            sb.AppendLine("   SET");
            sb.AppendLine("    DT_KOSIN = SYSDATE,");
            sb.AppendLine("    CD_KSNSYA = 'IC9L30909',");
            sb.AppendLine("    CD_KSNKINO = 'IC9L30909'");
            sb.AppendLine(" WHERE CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_VCL      = :CD_VCL");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("   AND CD_RTT      = :CD_RTT");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", rttId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// PIM/Watch用洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得モデルDTOリスト</returns>
        public List<WashInfoDTO> GetWaitWashList(string kaisyaCd, string tenpoCd)
        {
            var cmd = Connection.CreateCommand();

            var sb = new StringBuilder();

            sb.AppendLine("--PIM/Watch用洗車待ち時間取得-1                                                                      ");
            sb.AppendLine("SELECT                                                                                               ");
            sb.AppendLine("      L315T.DD_WASHPLAN  --洗車計画日                                                                ");
            sb.AppendLine("     ,L315T.NO_WASH      --洗車No                                                                    ");
            sb.AppendLine("     ,L315T.CD_VCL       --車両ID                                                                    ");
            sb.AppendLine("     ,L315T.CD_YOYAKU    --予約ID                                                                    ");
            sb.AppendLine("     ,L315T.CD_RTT       --来店通知ID                                                                ");
            sb.AppendLine("     ,L315T.KB_RESERV    --予約区分                                                                  ");
            sb.AppendLine("     ,L315T.KB_LINK      --連携区分                                                                  ");
            sb.AppendLine("     ,CASE WHEN L315T.KB_LINK = :KB_LINK_OMOTENASHI THEN L315T.DT_RFIDLINK                           ");
            sb.AppendLine("         ELSE L315T.DT_WORKCOMP                                                                      ");
            sb.AppendLine("      END AS DT_WORKCOMP     --作業完了予定日(おもてなしはセルフ洗車紐付け日時)                      ");
            sb.AppendLine("     ,L315T.DT_RFIDLINK  --セルフ洗車紐付け日時                                                      ");
            sb.AppendLine("     ,L315T.MJ_TAGINFO   --洗車RFタグ情報                                                            ");
            sb.AppendLine("     ,L105M.MJ_NYUSYUKKO --入出庫区分名称                                                            ");
            sb.AppendLine("     ,SUBSTR(L101T.CD_SMBYOYAKU,2) AS CD_SMBYOYAKU  --SMB予約ID                                      ");
            sb.AppendLine("     ,L315T.DD_HKYOTEI  --引渡年月日                                                                 ");
            sb.AppendLine("     ,L315T.TM_HKYOTEI  --引渡時間                                                                   ");
            sb.AppendLine("FROM TVWL315T L315T                                                                                  ");
            sb.AppendLine("LEFT JOIN TVWL313T L313T                                                                             ");
            sb.AppendLine("     ON L315T.CD_KAISYA = L313T.CD_KAISYA                                                            ");
            sb.AppendLine("     AND L315T.CD_TENPO = L313T.CD_TENPO                                                             ");
            sb.AppendLine("     AND L315T.NO_WASH = L313T.NO_WASH                                                               ");
            sb.AppendLine("     AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                                       ");
            sb.AppendLine("LEFT JOIN TVWL101T L101T                                                                             ");
            sb.AppendLine("     ON L315T.CD_KAISYA = L101T.CD_KAISYA                                                            ");
            sb.AppendLine("     AND L315T.CD_TENPO = L101T.CD_TENPO                                                             ");
            sb.AppendLine("     AND L315T.CD_YOYAKU = L101T.CD_YOYAKU                                                           ");
            sb.AppendLine("LEFT JOIN TVWL105M L105M                                                                             ");
            sb.AppendLine("     ON L101T.CD_KAISYA = L105M.CD_KAISYA                                                            ");
            sb.AppendLine("     AND L101T.CD_TENPO = L105M.CD_TENPO                                                             ");
            sb.AppendLine("     AND L101T.CD_NYUSYUKKO = L105M.CD_NYUSYUKKO                                                     ");
            sb.AppendLine("LEFT JOIN TVWL026M L026M                                                                             ");
            sb.AppendLine("     ON L101T.CD_KAISYA = L026M.CD_KAISYA                                                            ");
            sb.AppendLine("     AND L101T.CD_TENPO = L026M.CD_TENPO                                                             ");
            sb.AppendLine("     AND L101T.CD_JISEKIST = L026M.CD_JISEKIST                                                       ");
            sb.AppendLine("WHERE                                                                                                ");
            sb.AppendLine("     L315T.CD_KAISYA = :CD_KAISYA                                                                    ");
            sb.AppendLine("     AND L315T.CD_TENPO = :CD_TENPO                                                                  ");
            sb.AppendLine("     AND L315T.DD_WASHPLAN = TO_CHAR(SYSDATE,   'YYYYMMDD')                                          ");
            sb.AppendLine("     AND (L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR L313T.CD_WASHSTAT IS NULL)                        ");
            sb.AppendLine("     AND L315T.KB_DELETE = :KB_DELETE                                                                ");
            sb.AppendLine("     AND (                                                                                           ");
            sb.AppendLine("             (                                                                                       ");
            sb.AppendLine("                 L315T.KB_LINK = :KB_LINK_OMOTENASHI                                                 ");
            sb.AppendLine("                 AND L315T.DT_RFIDLINK >= :DT_TODAY                                                  ");
            sb.AppendLine("                 AND L315T.DT_RFIDLINK < :DT_NEXTDAY                                                 ");
            sb.AppendLine("             )                                                                                       ");
            sb.AppendLine("             OR (                                                                                    ");
            sb.AppendLine("                      L315T.KB_LINK = :KB_LINK_SMB                                                   ");
            sb.AppendLine("                      AND (                                                                          ");
            sb.AppendLine("                                  L026M.FL_VEWASH = :FL_VEWASH_ON                                    ");
            sb.AppendLine("                                  OR         L026M.FL_VEWASH IS NULL                                 ");
            sb.AppendLine("                           )                                                                         ");
            sb.AppendLine("                )                                                                                    ");
            sb.AppendLine("        )                                                                                            ");
            sb.AppendLine("     AND L315T.DT_DISABLED IS NULL      -- 削除指定日時がNULL ");

            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":KB_LINK_OMOTENASHI", L3Constant.DB.KB_LINK.OMOTENASHI);
            cmd.Add(":KB_LINK_SMB", L3Constant.DB.KB_LINK.SMB);
            cmd.Add(":FL_VEWASH_ON", L0Constant.TVWL026MConst.FL_VEWASH.ON);
            cmd.Add(":DT_TODAY", DateTime.Today);
            cmd.Add(":DT_NEXTDAY", DateTime.Today.AddDays(1));

            var dt = new DataTable();
            Fill(dt, cmd);

            var listDTO = new List<WashInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<WashInfoDTO>(listDTO, dt);
            return listDTO;
        }


        /// <summary>
        /// SMB実績ステータス一覧取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="washInfoList"></param>
        /// <returns></returns>
        public List<SMBINFODTO> GetVehicleSMBStatusList(string kaisyaCd, string tenpoCd, List<WashInfoDTO> washInfoList)
        {
            var cmd = Connection.CreateCommand();
            var sb = new StringBuilder();
            string cdSmbYoYaKu = string.Empty;

            // SQL用の条件用文字列作成
            foreach (WashInfoDTO dtoData in washInfoList)
            {
                if (dtoData.KbLink == L3Constant.DB.KB_LINK.SMB && !string.IsNullOrEmpty(dtoData.CdSmbYoYaKu))
                {
                    cdSmbYoYaKu += "," + int.Parse(dtoData.CdSmbYoYaKu).ToString();
                }
            }

            if (string.IsNullOrEmpty(cdSmbYoYaKu)) return null;

            sb.AppendLine("--SMBの実績ステータス取得");
            sb.AppendLine("  SELECT ");
            sb.AppendLine("             TBSA001G.CD_KAISYA");
            sb.AppendLine("  ,          TBSA001G.CD_TENPO");
            sb.AppendLine("  ,          LPAD(TBSA001G.NO_YOYAKUID, 9, '0') AS NO_YOYAKUID");
            sb.AppendLine("  ,          TBSA005G.CD_JISEKIST");
            sb.AppendLine("  FROM       TBSA001G@ai21j TBSA001G");
            sb.AppendLine("  INNER JOIN TBSA005G@ai21j TBSA005G");
            sb.AppendLine("  ON         TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID");
            sb.AppendLine("  AND        TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA");
            sb.AppendLine("  AND        TBSA001G.CD_TENPO = TBSA005G.CD_TENPO");
            sb.AppendLine("  AND        TBSA005G.MJ_SAKUJYO = :NOT_DELETE");
            sb.AppendLine("  AND        TBSA005G.NO_SAGYJUN = '1'");
            sb.AppendLine("  WHERE      TBSA001G.MJ_SAKUJYO = :NOT_DELETE");
            sb.AppendLine("  AND        TBSA001G.CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine("  AND        TBSA001G.CD_TENPO   = :CD_TENPO");
            sb.AppendLine("  AND        TBSA001G.NO_YOYAKUID IN (" + cdSmbYoYaKu.Substring(1) + ")");
            sb.AppendLine("  ORDER BY   TBSA005G.NO_YOYAKUID");
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":NOT_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

            var dt = new DataTable();
            Fill(dt, cmd);

            var listDTO = new List<SMBINFODTO>();
            CommonUtil.SetDTOListValueFromDataTable<SMBINFODTO>(listDTO, dt);
            return listDTO;
        }


        #endregion

        #region 洗車/拭上リスト取得 アンドン取得
        /// <summary>
        /// 洗車計画リストを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddWashPlan">洗車計画日</param>
        /// <returns></returns>
        public List<WashInfoDTO> SelectCarWashList(string cdKaisya, string cdTenpo, string ddWashPlan)
        {
            var sb = new StringBuilder();
            sb.AppendLine("   SELECT L315T.DD_WASHPLAN                      ");
            sb.AppendLine("        , L315T.NO_WASH                          ");
            sb.AppendLine("        , L315T.CD_VCL                           ");
            sb.AppendLine("        , L315T.CD_YOYAKU                        ");
            sb.AppendLine("        , L315T.CD_RTT                           ");
            sb.AppendLine("        , L315T.KB_RESERV                        ");
            sb.AppendLine("        , L315T.KB_LINK                          ");
            sb.AppendLine("        , L315T.DT_WORKCOMP                      ");
            sb.AppendLine("     FROM TVWL315T L315T                         ");
            sb.AppendLine("LEFT JOIN TVWL313T L313T                         ");
            sb.AppendLine("       ON L315T.NO_WASH     = L313T.NO_WASH      ");
            sb.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN  ");
            sb.AppendLine("      AND L315T.CD_KAISYA   = L313T.CD_KAISYA    ");
            sb.AppendLine("      AND L315T.CD_TENPO    = L313T.CD_TENPO     ");
            sb.AppendLine("LEFT JOIN TVWL101T L101T      -- 来店予定リスト     ");
            sb.AppendLine("       ON L101T.CD_YOYAKU   = L315T.CD_YOYAKU    ");
            sb.AppendLine("      AND L101T.KB_DELETE   = '0'                ");
            sb.AppendLine("LEFT JOIN TVWL026M L026M                         ");
            sb.AppendLine("       ON L101T.CD_KAISYA   = L026M.CD_KAISYA    ");
            sb.AppendLine("      AND L101T.CD_TENPO    = L026M.CD_TENPO     ");
            sb.AppendLine("      AND L101T.CD_JISEKIST = L026M.CD_JISEKIST  ");
            sb.AppendLine("    WHERE L315T.CD_KAISYA    = :CD_KAISYA        ");
            sb.AppendLine("      AND L315T.CD_TENPO     = :CD_TENPO         ");
            sb.AppendLine("      AND L315T.DD_WASHPLAN  = :DD_WASHPLAN      ");
            sb.AppendLine("      AND L315T.KB_DELETE    = '0'               ");
            sb.AppendLine("      AND (L313T.CD_WIPESTAT IN (:WIPE_WAIT, :WIPE_IN) ");
            sb.AppendLine("           OR L313T.CD_WIPESTAT IS NULL)               ");
            sb.AppendLine("-- SMBのサブエリア以外か無料洗車                      ");
            sb.AppendLine("     AND ((L315T.KB_LINK = '01' AND (L026M.FL_VEWASH = '0' OR L026M.FL_VEWASH IS NULL)) OR L315T.KB_LINK = '02')");
            sb.AppendLine("-- 削除指定日時がNULL                               ");
            sb.AppendLine("     AND L315T.DT_DISABLED IS NULL               ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);
                cmd.Add(":WIPE_WAIT", L3Constant.DB.CD_WIPESTAT.WAIT);
                cmd.Add(":WIPE_IN", L3Constant.DB.CD_WIPESTAT.WORKING);

                Fill(dt, cmd);
                var dto = new List<WashInfoDTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }


        /// <summary>
        /// アンドン情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddWashPlan">洗車計画日</param>
        /// <returns></returns>
        public WASH_ANDON_DTO GetWashAndon(string cdKaisya, string cdTenpo, string ddTarget)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" ");
            sb.AppendLine("  -- 洗車アンドン(GetWashAndon) ");
            sb.AppendLine("    SELECT -- 無料待ち          ");
            sb.AppendLine("       SUM(CASE WHEN (L315V.KB_LINK          = :KB_LINK_OMOTENASHI ");
            sb.AppendLine("                      AND L315V.CD_WASHSTAT  = :CD_WASHSTAT_WAIT ");
            //sb.AppendLine("                      AND L240V.NO_UMOKUTEKI <= 1 )");
            sb.AppendLine("                OR   (L315V.KB_LINK          = :KB_LINK_SMB ");
            sb.AppendLine("                      AND (L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR L315V.CD_WASHSTAT IS NULL) ");
            sb.AppendLine("                      AND L315V.Y_CD_MOKUTEKI = :Y_CD_MOKUTEKI_WASH ))");
            sb.AppendLine("                THEN 1          ");
            sb.AppendLine("                ELSE 0 END) AS WAIT_OMOTENASHI                ");
            sb.AppendLine("                ");
            sb.AppendLine("       -- サービス待ち      ");
            sb.AppendLine("     , SUM(CASE WHEN L315V.KB_LINK        = :KB_LINK_SMB ");
            sb.AppendLine("                 AND (L315V.CD_WASHSTAT   = :CD_WASHSTAT_WAIT OR L315V.CD_WASHSTAT IS NULL) ");
            sb.AppendLine("                 AND (L240V.NO_UMOKUTEKI <= 1 OR YOYAKU.NO_UMOKUTEKI <= 1 ) ");
            //sb.AppendLine("                 AND L315V.Y_CD_MOKUTEKI = :Y_CD_MOKUTEKI_SERVICE ");
            sb.AppendLine("                 AND L315V.Y_CD_MOKUTEKI <> :Y_CD_MOKUTEKI_WASH ");
            sb.AppendLine("                THEN 1          ");
            sb.AppendLine("                ELSE 0 END) AS WAIT_SMB ");
            sb.AppendLine("                ");
            sb.AppendLine("       -- 複数目的待ち      ");
            sb.AppendLine("     , SUM(CASE  ");
          //  sb.AppendLine("     , SUM(CASE -- サービス洗車 ");
          //  sb.AppendLine("                WHEN  L315V.KB_LINK       = :KB_LINK_SMB ");
          //  sb.AppendLine("                  AND (L315V.CD_WASHSTAT  = :CD_WASHSTAT_WAIT OR L315V.CD_WASHSTAT IS NULL) ");
          //  sb.AppendLine("                  AND (L240V.NO_UMOKUTEKI > 1 OR YOYAKU.NO_UMOKUTEKI > 1 ) ");
          ////sb.AppendLine("                  AND  L315V.Y_CD_MOKUTEKI IN (:Y_CD_MOKUTEKI_NEGOTIATION, :Y_CD_MOKUTEKI_OTHER ) ");
          //  sb.AppendLine("                  AND  L315V.Y_CD_MOKUTEKI NOT IN (:Y_CD_MOKUTEKI_SERVICE, :Y_CD_MOKUTEKI_WASH ) ");
          //  sb.AppendLine("                THEN 1 "); 
            sb.AppendLine("                -- 無料洗車 ");
            sb.AppendLine("                WHEN   L315V.KB_LINK      = :KB_LINK_OMOTENASHI ");
            sb.AppendLine("                  AND (L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR L315V.CD_WASHSTAT IS NULL) ");
            sb.AppendLine("                  AND  L315V.Y_CD_MOKUTEKI <> :Y_CD_MOKUTEKI_WASH ");
            //sb.AppendLine("                  AND  L240V.NO_UMOKUTEKI > 1  ");
            //sb.AppendLine("                OR   (L315V.KB_LINK      = :KB_LINK_SMB ");
            //sb.AppendLine("                  AND L315V.CD_WASHSTAT  = :CD_WASHSTAT_WAIT ");
            //sb.AppendLine("                  AND L315V.Y_CD_MOKUTEKI= :Y_CD_MOKUTEKI_WASH )");
            sb.AppendLine("                  THEN 1 ");
            sb.AppendLine("                ELSE 0 END) AS WAIT_MULTI ");
            sb.AppendLine("                  ");
            sb.AppendLine("        -- 無料完了        ");
            sb.AppendLine("     , SUM(CASE WHEN  L315V.KB_LINK IN (:KB_LINK_SMB, :KB_LINK_OMOTENASHI) ");
            sb.AppendLine("                  AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP ");
            sb.AppendLine("                  AND L315V.Y_CD_MOKUTEKI = :Y_CD_MOKUTEKI_WASH ");
            //sb.AppendLine("     , SUM(CASE WHEN (L315V.KB_LINK       = :KB_LINK_OMOTENASHI ");
            //sb.AppendLine("                  AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP ");
            //sb.AppendLine("                  AND L240V.NO_UMOKUTEKI <= 1 )");
            //sb.AppendLine("                OR   (L315V.KB_LINK       = :KB_LINK_SMB ");
            //sb.AppendLine("                  AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP ");
            //sb.AppendLine("                  AND L315V.Y_CD_MOKUTEKI = :Y_CD_MOKUTEKI_WASH )");
            sb.AppendLine("                THEN 1 ");
            sb.AppendLine("                ELSE 0 END) AS COMP_OMOTENASHI ");
            sb.AppendLine("                  ");
            sb.AppendLine("        -- サービス完了   ");
            sb.AppendLine("     , SUM(CASE WHEN   L315V.KB_LINK       = :KB_LINK_SMB ");
            sb.AppendLine("                  AND  L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP ");
          //sb.AppendLine("                  AND (L240V.NO_UMOKUTEKI <= 1 OR YOYAKU.NO_UMOKUTEKI <= 1 ) ");
          //sb.AppendLine("                  AND  L315V.Y_CD_MOKUTEKI = :Y_CD_MOKUTEKI_SERVICE ");
            sb.AppendLine("                  AND  L315V.Y_CD_MOKUTEKI <> :Y_CD_MOKUTEKI_WASH ");
            sb.AppendLine("                THEN 1 ");
            sb.AppendLine("                ELSE 0 END) AS COMP_SMB ");
            sb.AppendLine("                  ");
            sb.AppendLine("        -- 複数目的完了 ");
            sb.AppendLine("     , SUM(CASE  ");
          //  sb.AppendLine("     , SUM(CASE -- サービス洗車 ");
          //  sb.AppendLine("                WHEN L315V.KB_LINK        = :KB_LINK_SMB ");
          //  sb.AppendLine("                  AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP ");
          //  sb.AppendLine("                  AND (L240V.NO_UMOKUTEKI > 1 OR YOYAKU.NO_UMOKUTEKI > 1 ) ");
          ////sb.AppendLine("                  AND L315V.Y_CD_MOKUTEKI IN (:Y_CD_MOKUTEKI_NEGOTIATION, :Y_CD_MOKUTEKI_OTHER)");
          //  sb.AppendLine("                  AND L315V.Y_CD_MOKUTEKI NOT IN (:Y_CD_MOKUTEKI_SERVICE, :Y_CD_MOKUTEKI_WASH)");
          //  sb.AppendLine("                THEN 1 ");
            sb.AppendLine("                -- 無料洗車     ");
            sb.AppendLine("                WHEN  L315V.KB_LINK       = :KB_LINK_OMOTENASHI ");
            sb.AppendLine("                  AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP ");
            sb.AppendLine("                  AND (L315V.Y_CD_MOKUTEKI <> :Y_CD_MOKUTEKI_WASH OR L315V.Y_CD_MOKUTEKI IS NULL) ");
            //sb.AppendLine("                  AND L240V.NO_UMOKUTEKI  > 1 ) ");
            //sb.AppendLine("                OR   (L315V.KB_LINK       = :KB_LINK_SMB ");
            //sb.AppendLine("                  AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP ");
            //sb.AppendLine("                  AND L315V.Y_CD_MOKUTEKI = :Y_CD_MOKUTEKI_WASH ) ");
            sb.AppendLine("                THEN 1 ");
            sb.AppendLine("                ELSE 0 END) AS COMP_MULTI ");

            #region del
            //sb.AppendLine("           SUM(CASE WHEN L315V.KB_LINK      = :KB_LINK_OMOTENASHI ");
            //sb.AppendLine("                     AND L315V.CD_WASHSTAT  = :CD_WASHSTAT_WAIT   ");
            //sb.AppendLine("                     AND L240V.NO_UMOKUTEKI <= 1  THEN 1          ");
            //sb.AppendLine("                    ELSE 0 END) AS WAIT_OMOTENASHI                ");
            //sb.AppendLine("                    ");
            //sb.AppendLine("           -- サービス待ち      ");
            //sb.AppendLine("         , SUM(CASE WHEN L315V.KB_LINK        = :KB_LINK_SMB                                    ");
            //sb.AppendLine("                     AND (L315V.CD_WASHSTAT   = :CD_WASHSTAT_WAIT OR L315V.CD_WASHSTAT IS NULL) ");
            //sb.AppendLine("                     AND ( L240V.NO_UMOKUTEKI <= 1 OR YOYAKU.NO_UMOKUTEKI <= 1 ) THEN 1         ");
            //sb.AppendLine("                    ELSE 0 END) AS WAIT_SMB ");
            //sb.AppendLine("                    ");
            //sb.AppendLine("           -- 複数目的待ち      ");
            //sb.AppendLine("         , SUM(CASE -- サービス洗車 ");
            //sb.AppendLine("                    WHEN  L315V.KB_LINK       = :KB_LINK_SMB                                    ");
            //sb.AppendLine("                      AND (L315V.CD_WASHSTAT  = :CD_WASHSTAT_WAIT OR L315V.CD_WASHSTAT IS NULL) ");
            //sb.AppendLine("                      AND (L240V.NO_UMOKUTEKI > 1 OR YOYAKU.NO_UMOKUTEKI > 1 ) THEN 1           ");
            //sb.AppendLine("                    -- 無料洗車 ");
            //sb.AppendLine("                    WHEN  L315V.KB_LINK      = :KB_LINK_OMOTENASHI ");
            //sb.AppendLine("                      AND L315V.CD_WASHSTAT  = :CD_WASHSTAT_WAIT   ");
            //sb.AppendLine("                      AND L240V.NO_UMOKUTEKI > 1  THEN 1           ");
            //sb.AppendLine("                    ELSE 0 END) AS WAIT_MULTI                      ");
            //sb.AppendLine("                      ");
            //sb.AppendLine("            -- 無料完了        ");
            //sb.AppendLine("         , SUM(CASE WHEN L315V.KB_LINK       = :KB_LINK_OMOTENASHI ");
            //sb.AppendLine("                     AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP   ");
            //sb.AppendLine("                     AND L240V.NO_UMOKUTEKI <= 1  THEN 1           ");
            //sb.AppendLine("                    ELSE 0 END) AS COMP_OMOTENASHI                 ");
            //sb.AppendLine("            -- サービス完了   ");
            //sb.AppendLine("         , SUM(CASE WHEN L315V.KB_LINK         = :KB_LINK_SMB                           ");
            //sb.AppendLine("                     AND L315V.CD_WIPESTAT     = :CD_WIPESTAT_COMP                      ");
            //sb.AppendLine("                     AND ( L240V.NO_UMOKUTEKI <= 1 OR YOYAKU.NO_UMOKUTEKI <= 1 ) THEN 1 ");
            //sb.AppendLine("                    ELSE 0 END) AS COMP_SMB                                             ");
            //sb.AppendLine("            -- 複数目的完了 ");
            //sb.AppendLine("         , SUM(CASE -- サービス洗車 ");
            //sb.AppendLine("                    WHEN L315V.KB_LINK       = :KB_LINK_SMB                             ");
            //sb.AppendLine("                     AND L315V.CD_WIPESTAT   = :CD_WIPESTAT_COMP                        ");
            //sb.AppendLine("                     AND (L240V.NO_UMOKUTEKI > 1 OR YOYAKU.NO_UMOKUTEKI > 1 ) THEN 1    ");
            //sb.AppendLine("                    -- 無料洗車     ");
            //sb.AppendLine("                    WHEN L315V.KB_LINK      = :KB_LINK_OMOTENASHI ");
            //sb.AppendLine("                     AND L315V.CD_WIPESTAT  = :CD_WIPESTAT_COMP   ");
            //sb.AppendLine("                     AND L240V.NO_UMOKUTEKI > 1 THEN 1            ");
            //sb.AppendLine("                    ELSE 0 END) AS COMP_MULTI                     ");
            #endregion
            sb.AppendLine("  ");
            sb.AppendLine("    FROM TVWL315V L315V ");
            sb.AppendLine("      LEFT JOIN TVWL240V L240V ");
            sb.AppendLine("             ON L315V.P_CD_RTT    = L240V.CD_RTT ");
            sb.AppendLine("            AND L315V.CD_KAISYA = L240V.CD_KAISYA ");
            sb.AppendLine("            AND L315V.CD_TENPO  = L240V.CD_TENPO ");
            sb.AppendLine("      LEFT JOIN ( ");
            sb.AppendLine("                  SELECT CD_YOYAKU, YOYAKU_WORK.CNT NO_UMOKUTEKI ");
            sb.AppendLine("                    FROM TVWL101T L101T ");
            sb.AppendLine("                   INNER JOIN ");
            sb.AppendLine("                         ( ");
            sb.AppendLine("                            SELECT L101T.CD_KAISYA, L101T.CD_TENPO, L101T.DT_YOYAKU, ");
            sb.AppendLine("                                   L101T.TM_YOTEI, L101T.CD_VCL, L101T.CD_CSTMR, COUNT(1) CNT ");
            sb.AppendLine("                              FROM TVWL101T L101T ");
            sb.AppendLine("                             WHERE L101T.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("                               AND L101T.CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("                               AND L101T.KB_DELETE = '0' ");
            sb.AppendLine("                             GROUP BY L101T.CD_KAISYA, L101T.CD_TENPO, L101T.DT_YOYAKU, ");
            sb.AppendLine("                                      L101T.TM_YOTEI, L101T.CD_VCL, L101T.CD_CSTMR ");
            sb.AppendLine("                         ) YOYAKU_WORK ");
            sb.AppendLine("                      ON L101T.CD_KAISYA = YOYAKU_WORK.CD_KAISYA ");
            sb.AppendLine("                     AND L101T.CD_TENPO  = YOYAKU_WORK.CD_TENPO ");
            sb.AppendLine("                     AND L101T.DT_YOYAKU = YOYAKU_WORK.DT_YOYAKU ");
            sb.AppendLine("                     AND L101T.TM_YOTEI  = YOYAKU_WORK.TM_YOTEI ");
            sb.AppendLine("                     AND L101T.CD_VCL    = YOYAKU_WORK.CD_VCL ");
            sb.AppendLine("                     AND L101T.CD_CSTMR  = YOYAKU_WORK.CD_CSTMR ");
            sb.AppendLine("                     AND L101T.KB_DELETE = '0' ");
            sb.AppendLine("               ) YOYAKU ");
            sb.AppendLine("        ON L315V.P_CD_YOYAKU = YOYAKU.CD_YOYAKU ");
            sb.AppendLine("     WHERE L315V.CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("       AND L315V.CD_TENPO    = :CD_TENPO ");
            sb.AppendLine("       AND ((     L315V.KB_LINK     = :KB_LINK_OMOTENASHI   -- 無料洗車");
            sb.AppendLine("             AND (L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR L315V.CD_WIPESTAT = :CD_WIPESTAT_COMP)");
            sb.AppendLine("             AND  L240V.CD_UKEST IN (:CD_UKEST , :CD_TAITEN)) ");
            sb.AppendLine("         OR (     L315V.KB_LINK = :KB_LINK_SMB ");
            sb.AppendLine("             AND (L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR L315V.CD_WIPESTAT = :CD_WIPESTAT_COMP OR L315V.CD_WASHSTAT IS NULL))) ");
            sb.AppendLine("        ");
            sb.AppendLine("       AND L315V.DT_DISABLED IS NULL ");
            sb.AppendLine("     GROUP BY L315V.CD_KAISYA , L315V.CD_TENPO ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_UKEST", L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE);
                cmd.Add(":CD_TAITEN", L3Constant.DB_L2.CD_UKEST.CD_TAITEN);
                cmd.Add(":KB_LINK_OMOTENASHI", L3Constant.DB.KB_LINK.OMOTENASHI);
                cmd.Add(":KB_LINK_SMB", L3Constant.DB.KB_LINK.SMB);
                cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WIPESTAT_COMP", L3Constant.DB.CD_WIPESTAT.COMPLETE);
                //cmd.Add(":Y_CD_MOKUTEKI_SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);        //来店目的CD 10:サービス
                cmd.Add(":Y_CD_MOKUTEKI_WASH", L3Constant.DB_L2.CD_MOKUTEKI.WASH);              //来店目的CD 20:洗車
                //cmd.Add(":Y_CD_MOKUTEKI_NEGOTIATION", L3Constant.DB_L2.CD_MOKUTEKI.NEGOTIATION);//来店目的CD 30:商談
                //cmd.Add(":Y_CD_MOKUTEKI_OTHER", L3Constant.DB_L2.CD_MOKUTEKI.OTHER);            //来店目的CD 99:その他

                Fill(dt, cmd);
                var dto = new WASH_ANDON_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <param name="kbTanmatsu"></param>
        /// <param name="kbKanryo"></param>
        /// <returns></returns>
        public List<WashInfoDTO> GetWashInfoListAW(string kaisyaCd, string tenpoCd, string targetDate, string syainCd, string kbTanmatsu, string kbKanryo)
        {
            var sb = new StringBuilder();
            sb.AppendLine("-- 洗車計画日に該当する洗車待ちの車両リスト取得(IC9L30907)");
            sb.AppendLine("-- 来店通知ID由来の洗車待ちリスト");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L315V.DD_WASHPLAN,            -- 01.洗車計画日");
            sb.AppendLine("  L315V.NO_WASH,                -- 02.洗車No");
            sb.AppendLine("  L315V.P_CD_VCL CD_VCL,        -- 03.車両ID");
            sb.AppendLine("  L315V.P_CD_YOYAKU CD_YOYAKU,  -- 04.予約ID");
            sb.AppendLine("  L315V.P_CD_RTT CD_RTT,        -- 05.来店通知ID");
            sb.AppendLine("  L315V.KB_RESERV,              -- 06.予約区分");
            sb.AppendLine("  L315V.KB_LINK,                -- 07.連携区分");
            sb.AppendLine("  L315V.DT_WORKCOMP,            -- 08.作業完了予定時間");
            sb.AppendLine("  L315V.CD_WASHSTAT,            -- 09.作業ステータス");
            sb.AppendLine("  L240V.KN_OKYAKUSE,            -- 10.お客様姓");
            sb.AppendLine("  L240V.KN_OKYAKUME,            -- 11.お客様名");
            sb.AppendLine("  L240V.KJ_OKYAKUM,             -- 36.お客様姓名");
            sb.AppendLine("  L240V.KN_SIYOSEI,             -- 12.使用者姓");
            sb.AppendLine("  L240V.KN_SIYOMEI,             -- 13.使用者名");
            sb.AppendLine("  L240V.KJ_SIYOM,               -- 14.使用者姓名");
            sb.AppendLine("  L240V.DT_KENTI,               -- 15.検知時間");
            sb.AppendLine("  L240V.DD_SGYOED,              -- 16.作業完了時間");
            sb.AppendLine("  L240V.TM_SGYOED,              -- 17.作業完了時間");
            sb.AppendLine("  L315V.DT_WASHST,              -- 18.作業開始実績時間");
            sb.AppendLine("  L240V.MJ_SYASYU,              -- 19.車種");
            sb.AppendLine("  L240V.MJ_COLOR,               -- 20.車色");
            sb.AppendLine("  L240V.KJ_RIKUSIM,             -- 21.登録ＮＯ陸支名称");
            sb.AppendLine("  L240V.KB_NOSYASYU,            -- 22.登録ＮＯ車種区分");
            sb.AppendLine("  L240V.CD_NOGYOTAI,            -- 23.登録ＮＯ業態コード");
            sb.AppendLine("  L240V.NO_NOSEIRI,             -- 24.車番");
            sb.AppendLine("  L240V.MJ_RYUUI,               -- 25.留意事項");
            sb.AppendLine("  L240V.MJ_SNTAGYME,            -- 26.受付時その他ご用命");
            sb.AppendLine("  CASE WHEN L240V.NO_UMOKUTEKI > 1 THEN 'その他'");
            sb.AppendLine("       WHEN L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH   THEN '洗車'");
            sb.AppendLine("  ELSE '整備' END MJ_SENSYA,    -- 27.洗車ステータス");
            sb.AppendLine("   L240V.DD_HKYOTEI,            -- 28.引渡予定日");
            sb.AppendLine("   L240V.TM_HKYOTEI,            -- 29.引渡予定時間");
            sb.AppendLine("CASE WHEN L315V.KB_LINK = :LINK_SMB                    THEN L105M.MJ_NYUSYUKKO -- 01:SMB   ");
            sb.AppendLine("     WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_WAIT THEN '待ち'   ");
            sb.AppendLine("     WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_OUT  THEN '外出'   ");
            sb.AppendLine("     ELSE ''   ");
            sb.AppendLine("     END MJ_UMATIGAISYUTU,  -- 待ち外出区分名称   ");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :CLEANING -- 21:洗車(車内清掃)");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SEISO,  -- 31.室内清掃のみフラグ");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :SERVICE OR        -- 10:サービス");
            sb.AppendLine("             L240V.CD_UMOKUTEKI = :SERVICE_INTERRUPT -- 40:サービス飛込");
            sb.AppendLine("        THEN '1' ELSE '' END FG_SERVICE,                -- 32.サービス判断フラグ");
            sb.AppendLine("   CASE WHEN L315V.DT_SETEXPR IS NOT NULL            -- 33.特急車フラグ");
            sb.AppendLine("        THEN L315V.DT_SETEXPR ELSE NULL END FG_EXPRESS,");
            sb.AppendLine("   CASE WHEN L315V.CD_WASHSTAT =  '10'      -- 34.ソート条件作成");
            sb.AppendLine("        THEN 1  ELSE 2 END ODR_STATUS,");
            sb.AppendLine("   L240V.CD_NYUSYUKKO, -- 35.入出庫区分");
            sb.AppendLine("   L240V.DD_UMODORI,   -- 37.受付時戻り予定日");
            sb.AppendLine("   L240V.TM_UMODORI,   -- 38.受付時戻り予定時間");
            sb.AppendLine("   CASE WHEN L315V.P_CD_RTT IS NULL AND L315V.A_CD_RTT IS NULL AND L315V.CD_MAINTSTAT IS NULL ");
            sb.AppendLine("        THEN '0' ");
            sb.AppendLine("        ELSE '1' END FG_NYUKO, -- 39.入庫状態フラグ");
            //sb.AppendLine("   CASE WHEN L315V.Y_CD_MOKUTEKI = '10' ");
            //sb.AppendLine("		   THEN '1' ");
            //sb.AppendLine("        ELSE '0' END FG_SEIBI, -- 40.整備洗車フラグ");
            sb.AppendLine("   CASE WHEN L315V.KB_LINK = :LINK_SMB AND L315V.Y_CD_MOKUTEKI <> :CD_UMOKUTEKI_WASH ");   //KB_LINK = '01' Y_CD_MOKUTEKI <> '20'
            sb.AppendLine("		   THEN '1' ");
            sb.AppendLine("        ELSE '0' END FG_SEIBI, -- 40.整備洗車フラグ");
            sb.AppendLine("   L315V.DT_WIPEED             -- 41.作業完了実績時間(拭上終了実績日時)");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL315V L315V");
            sb.AppendLine("LEFT JOIN TVWL240V L240V");
            sb.AppendLine("       ON L315V.P_CD_RTT = L240V.CD_RTT");
            sb.AppendLine("LEFT JOIN TVWL105M L105M  -- 入出庫区分名称マスタ");
            sb.AppendLine("       ON L240V.CD_KAISYA      = L105M.CD_KAISYA");
            sb.AppendLine("      AND L240V.CD_TENPO       = L105M.CD_TENPO");
            sb.AppendLine("      AND L240V.CD_NYUSYUKKO   = L105M.CD_NYUSYUKKO");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L315V.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("  AND L315V.CD_TENPO  = :CD_TENPO  ");
            
            if (kbKanryo.Equals("0"))
            {
                //0:洗車リスト
                sb.AppendLine("  AND L315V.CD_WIPESTAT <> :CD_WIPESTAT_COMP    ");
            }
            else
            {
                //1:洗車拭上完了リスト
                sb.AppendLine("  AND L315V.CD_WIPESTAT = :CD_WIPESTAT_COMP    ");
            }
            sb.AppendLine("  AND L240V.CD_UKEST IN (:CD_UKEST , :CD_TAITEN  )  -- 30:受付完了 or 60:退店");
            sb.AppendLine("  AND L315V.DT_DISABLED IS NULL ");
            sb.AppendLine("UNION");
            sb.AppendLine("-- 予約IDから辿ることができる洗車情報");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L315V.DD_WASHPLAN,                         -- 01.洗車計画日");
            sb.AppendLine("  L315V.NO_WASH,                             -- 02.洗車No");
            sb.AppendLine("  L315V.P_CD_VCL    CD_VCL,                  -- 03.車両ID");
            sb.AppendLine("  L315V.P_CD_YOYAKU CD_YOYAKU,               -- 04.予約ID");
            sb.AppendLine("  L315V.P_CD_RTT    CD_RTT,                  -- 05.来店通知ID");
            sb.AppendLine("  L315V.KB_RESERV,                           -- 06.予約区分");
            sb.AppendLine("  L315V.KB_LINK,                             -- 07.連携区分");
            sb.AppendLine("  L315V.DT_WORKCOMP,                         -- 08.作業完了予定時間");
            sb.AppendLine("  NVL(L315V.CD_WASHSTAT, '01') CD_WASHSTAT,   -- 09.作業ステータス");
            sb.AppendLine("  L315V.Y_KN_OKYAKUSE  KN_OKYAKUSE,          -- 10.お客様姓");
            sb.AppendLine("  L315V.Y_KN_OKYAKUME  KN_OKYAKUME,          -- 11.お客様名");
            sb.AppendLine("  LTRIM(RTRIM(L315V.Y_KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(L315V.Y_KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM,");
            sb.AppendLine("  L010T.KN_OKYAKUSE    KN_SIYOSEI,           -- 12.使用者姓");
            sb.AppendLine("  L010T.KN_OKYAKUME    KN_SIYOMEI,           -- 13.使用者名");
            sb.AppendLine("  L010T.KJ_OKYAKUM     KJ_SIYOM,             -- 14.使用者姓名");
            sb.AppendLine("  NULL                 DT_KENTI,             -- 15.検知時間");
            sb.AppendLine("  L315V.Y_TM_SGYOED    TM_SGYOED,            -- 16.作業完了時間");
            sb.AppendLine("  L315V.Y_TM_SGYOED    TM_SGYOED,            -- 17.作業完了時間");
            sb.AppendLine("  L315V.DT_WASHST,                           -- 18.作業開始実績時間");
            sb.AppendLine("  L315V.Y_MJ_SYASYU    MJ_SYASYU,            -- 19.車種");
            sb.AppendLine("  L315V.Y_MJ_COLOR     MJ_COLOR,             -- 20.車色");
            sb.AppendLine("  L315V.Y_KJ_RIKUSIM   KJ_RIKUSIM,           -- 21.登録ＮＯ陸支名称");
            sb.AppendLine("  L315V.Y_KB_NOSYASYU  KB_NOSYASYU,          -- 22.登録ＮＯ車種区分");
            sb.AppendLine("  L315V.Y_CD_NOGYOTAID CD_NOGYOTAID,         -- 23.登録ＮＯ業態コード");
            sb.AppendLine("  L315V.Y_NO_NOSEIRI   NO_NOSEIRI,           -- 24.車番");
            sb.AppendLine("  (SELECT");
            sb.AppendLine("          LISTAGG(");
            sb.AppendLine("              REPLACE( L012T.MJ_RYUUI, ',', '&#44;' ),");
            sb.AppendLine("              ','");
            sb.AppendLine("          ) WITHIN GROUP(");
            sb.AppendLine("          ORDER BY");
            sb.AppendLine("              L012T.CD_RYUI");
            sb.AppendLine("          ) MJ_RYUUI");
            sb.AppendLine("      FROM");
            sb.AppendLine("          TVWL012T L012T");
            sb.AppendLine("      WHERE");
            sb.AppendLine("              L012T.CD_KAISYA = L315V.CD_KAISYA");
            sb.AppendLine("          AND L012T.CD_TENPO  = L315V.CD_TENPO");
            sb.AppendLine("          AND L012T.CD_CSTMR  = L315V.Y_CD_CSTMR");
            sb.AppendLine("          AND L012T.CD_VCL    = L315V.P_CD_VCL");
            sb.AppendLine("  ) MJ_RYUUI,                                -- 25.留意事項");
            sb.AppendLine("  L315V.Y_MJ_SNTAGYME,                       -- 26.受付時その他ご用命");
            sb.AppendLine("  CASE WHEN YOYAKU.NO_UMOKUTEKI > 1");
            sb.AppendLine("       THEN 'その他'");
            sb.AppendLine("       WHEN YOYAKU.CD_MOKUTEKI = :CD_UMOKUTEKI_WASH THEN '洗車'");
            sb.AppendLine("       ELSE '整備' END AS MJ_SENSYA,         -- 27.洗車ステータス");
            sb.AppendLine("   L315V.Y_DD_HKYOTEI,                       -- 28.引渡予定日");
            sb.AppendLine("   L315V.Y_TM_HKYOTEI,                       -- 29.引渡予定時間");
            sb.AppendLine("   L315V.Y_MJ_NYUSYUKKO MJ_UMATIGAISYUTU,    -- 30.待ち外出区分名称");
            sb.AppendLine("   '' AS FG_SEISO,                           -- 31.室内清掃のみフラグ");
            sb.AppendLine("   '1' AS FG_SERVICE,                        -- 32.サービス判断フラグ");
            sb.AppendLine("   CASE WHEN L315V.DT_SETEXPR IS NOT NULL");
            sb.AppendLine("        THEN L315V.DT_SETEXPR");
            sb.AppendLine("        ELSE NULL END FG_EXPRESS,            -- 33.特急車フラグ");
            sb.AppendLine("   CASE WHEN L315V.CD_WASHSTAT =  '10'");
            sb.AppendLine("        THEN 1  ELSE 2 END ODR_STATUS,       -- 34.ソート条件作成");
            sb.AppendLine("   L315V.Y_CD_NYUSYUKKO CD_NYUSYUKKO,        -- 35.入出庫区分");
            sb.AppendLine("   NULL DD_UMODORI,                          -- 37.受付時戻り予定日");
            sb.AppendLine("   NULL TM_UMODORI,                          -- 38.受付時戻り予定時間");
            sb.AppendLine("   CASE WHEN L315V.P_CD_RTT IS NULL AND L315V.A_CD_RTT IS NULL AND (L315V.CD_MAINTSTAT IS NULL OR L315V.CD_MAINTSTAT = :CD_MAINSTAT_WAIT) ");
            sb.AppendLine("        THEN '0' ");
            sb.AppendLine("        ELSE '1' END FG_NYUKO,               -- 39.入庫状態フラグ");
            //sb.AppendLine("   CASE WHEN YOYAKU.CD_MOKUTEKI = '10' ");
            //sb.AppendLine("        THEN '1' ");
            //sb.AppendLine("        ELSE '0' END FG_SEIBI,               -- 40.整備洗車フラグ");
            sb.AppendLine("   CASE WHEN YOYAKU.CD_MOKUTEKI <> :CD_UMOKUTEKI_WASH ");        //YOYAKU.CD_MOKUTEKI <> '20'
            sb.AppendLine("        THEN '1' ");
            sb.AppendLine("        ELSE '0' END FG_SEIBI,               -- 40.整備洗車フラグ");
            sb.AppendLine("   L315V.DT_WIPEED                           -- 41.作業完了実績時間(拭上終了実績日時)");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL315V L315V");
            sb.AppendLine("LEFT JOIN TVWL013T L013T");
            sb.AppendLine("       ON L315V.Y_CD_CSTMR  = L013T.CD_CSTMR");
            sb.AppendLine("      AND L315V.P_CD_VCL    = L013T.CD_VCL");
            sb.AppendLine("      AND L013T.KB_ZOKUGARA = :KB_ZOKUGARA");
            sb.AppendLine("LEFT JOIN TVWL010T L010T");
            sb.AppendLine("       ON L013T.CD_KANRENCSTMR = L010T.CD_CSTMR");
            sb.AppendLine("--予約テーブルより来店目的数を算出");
            sb.AppendLine("LEFT JOIN");
            sb.AppendLine("    (SELECT");
            sb.AppendLine("      CD_YOYAKU,");
            sb.AppendLine("      CD_MOKUTEKI,");
            sb.AppendLine("      YOYAKU_WORK.CNT NO_UMOKUTEKI");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL101T L101T");
            sb.AppendLine("    INNER JOIN");
            sb.AppendLine("        (SELECT");
            sb.AppendLine("            L101T.CD_KAISYA");
            sb.AppendLine("          , L101T.CD_TENPO");
            sb.AppendLine("          , L101T.DT_YOYAKU");
            sb.AppendLine("          , L101T.TM_YOTEI");
            sb.AppendLine("          , L101T.CD_VCL");
            sb.AppendLine("          , L101T.CD_CSTMR");
            sb.AppendLine("          , COUNT(1) CNT");
            sb.AppendLine("        FROM");
            sb.AppendLine("          TVWL101T L101T");
            sb.AppendLine("        WHERE");
            sb.AppendLine("              L101T.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("          AND L101T.CD_TENPO  = :CD_TENPO");
            sb.AppendLine("        GROUP BY");
            sb.AppendLine("              L101T.CD_KAISYA");
            sb.AppendLine("            , L101T.CD_TENPO");
            sb.AppendLine("            , L101T.DT_YOYAKU");
            sb.AppendLine("            , L101T.TM_YOTEI");
            sb.AppendLine("            , L101T.CD_VCL");
            sb.AppendLine("            , L101T.CD_CSTMR");
            sb.AppendLine("        ) YOYAKU_WORK");
            sb.AppendLine("      ON L101T.CD_KAISYA = YOYAKU_WORK.CD_KAISYA");
            sb.AppendLine("     AND L101T.CD_TENPO  = YOYAKU_WORK.CD_TENPO");
            sb.AppendLine("     AND L101T.DT_YOYAKU = YOYAKU_WORK.DT_YOYAKU");
            sb.AppendLine("     AND L101T.TM_YOTEI  = YOYAKU_WORK.TM_YOTEI");
            sb.AppendLine("     AND L101T.CD_VCL    = YOYAKU_WORK.CD_VCL");
            sb.AppendLine("     AND L101T.CD_CSTMR  = YOYAKU_WORK.CD_CSTMR");
            sb.AppendLine("    ) YOYAKU");
            sb.AppendLine("     ON L315V.P_CD_YOYAKU = YOYAKU.CD_YOYAKU");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L315V.CD_KAISYA       = :CD_KAISYA");
            sb.AppendLine("  AND L315V.CD_TENPO        = :CD_TENPO");
            sb.AppendLine("  AND L315V.KB_LINK         = :KB_LINK");
            sb.AppendLine("  AND L315V.P_CD_RTT          IS NULL");
            if (kbKanryo.Equals("0"))
            {
                //0:洗車リスト
                sb.AppendLine("  AND (L315V.CD_WIPESTAT <> :CD_WIPESTAT_COMP OR L315V.CD_WIPESTAT IS NULL) ");
            }
            else
            {
                //1:洗車完了拭上完了リスト
                sb.AppendLine("  AND L315V.CD_WIPESTAT = :CD_WIPESTAT_COMP ");
            }
            
            sb.AppendLine("  AND L315V.DT_DISABLED IS NULL ");
  
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_MAINSTAT_WAIT", L3Constant.DB.CD_MAINTSTAT.WAIT);
                cmd.Add(":CD_WIPESTAT_COMP", L3Constant.DB.CD_WIPESTAT.COMPLETE);
                cmd.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                cmd.Add(":CD_TAITEN", L3Constant.DB_L2.CD_UKEST.CD_TAITEN);
                cmd.Add(":CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":SERVICE_INTERRUPT", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);
                cmd.Add(":KB_LINK", L3Constant.DB.KB_LINK.SMB);
                cmd.Add(":KB_ZOKUGARA", "0");
                cmd.Add(":CD_UMOKUTEKI_WASH", L3Constant.DB_L2.CD_MOKUTEKI.WASH);
                cmd.Add(":UMATIGAISYUTU_WAIT", L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT);
                cmd.Add(":UMATIGAISYUTU_OUT", L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT);
                cmd.Add(":LINK_SMB", L3Constant.DB.KB_LINK.SMB);

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                foreach (DataRow row in dt.Rows)
                {
                    // 洗車リスト並び替え情報
                    var work = new WashInfoDTO();
                    work.DdWashplan = row["DD_WASHPLAN"].ToString();
                    work.NoWash = int.Parse(row["NO_WASH"].ToString());
                    work.CdVcl = decimal.Parse(row["CD_VCL"].ToString());
                    if (row["CD_YOYAKU"] != DBNull.Value)
                    {
                        work.CdYoyaku = (decimal?)row["CD_YOYAKU"];
                    }
                    if (row["CD_RTT"] != DBNull.Value)
                    {
                        work.CdRtt = (decimal?)row["CD_RTT"];
                    }
                    work.KbReserv = row["KB_RESERV"].ToString();
                    work.KbLink = row["KB_LINK"].ToString();
                    work.DtWorkComp = (DateTime)row["DT_WORKCOMP"];
                    if (row["DT_WASHST"] != DBNull.Value)
                    {
                        work.DT_WASH_START = (DateTime)row["DT_WASHST"];
                    }
                    if (row["DT_WIPEED"] != DBNull.Value) work.wipeEndTime = (DateTime)row["DT_WIPEED"];

                    // 特急車対応  20170420追加
                    if (row["FG_EXPRESS"] != DBNull.Value)
                    {
                        work.setExpressTime = (DateTime)row["FG_EXPRESS"];
                    }
                    work.DdUmodori = row["DD_UMODORI"] != DBNull.Value ? row["DD_UMODORI"].ToString() : null;
                    work.TmUmodori = row["TM_UMODORI"] != DBNull.Value ? row["TM_UMODORI"].ToString() : null;
                    var wCstmr = new WashCustomerInfo();
                    wCstmr.CdVcl = work.CdVcl;
                    wCstmr.CdRtt = work.CdRtt;
                    wCstmr.CdWashStat = row["CD_WASHSTAT"].ToString();
                    wCstmr.KnOkyakume = row["KN_OKYAKUME"].ToString();
                    wCstmr.KnOkyakuse = row["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyosei = row["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyomei = row["KN_OKYAKUME"].ToString();
                    wCstmr.knSiyosya = row["KJ_OKYAKUM"].ToString();       // 使用者
                    wCstmr.MjSyasyu = row["MJ_SYASYU"].ToString();
                    wCstmr.kjRikusim = row["KJ_RIKUSIM"].ToString();     // 登録ＮＯ陸支名称
                    wCstmr.kbNosyasyu = row["KB_NOSYASYU"].ToString();   // 登録ＮＯ車種区分
                    wCstmr.cdNogyotai = row["CD_NOGYOTAI"].ToString();   // 登録ＮＯ業態コード

                    wCstmr.mjSensya = row["MJ_SENSYA"].ToString();  // 来店目的
                    wCstmr.CdNyusyukko = row["CD_NYUSYUKKO"].ToString(); // 入出庫区分
                    wCstmr.mjMatigaisyutsu = row["MJ_UMATIGAISYUTU"].ToString(); // 入出庫区分名称

                    wCstmr.ddHikiYotei = row["DD_HKYOTEI"].ToString();   // 引き渡し日
                    wCstmr.tmHikiYotei = row["TM_HKYOTEI"].ToString();   // 引き渡し時間

                    wCstmr.MjColor = row["MJ_COLOR"].ToString();
                    wCstmr.NoNoseiri = row["NO_NOSEIRI"].ToString();
                    wCstmr.FgRyuui = row["MJ_RYUUI"].ToString();
                    wCstmr.MjSntagyme = row["MJ_SNTAGYME"].ToString();

                    wCstmr.FgSeiso = row["FG_SEISO"].ToString();
                    wCstmr.FgService = row["FG_SERVICE"].ToString();
                    if (row["DT_KENTI"] != DBNull.Value)
                    {
                        wCstmr.kentiTime = (DateTime)row["DT_KENTI"];
                    }
                    else
                    {
                        wCstmr.kentiTime = null;
                    }

                    // 特急車対応  20170420追加
                    if (row["FG_EXPRESS"] != DBNull.Value)
                    {
                        wCstmr.FgExpress = "1";
                    }
                    else
                    {
                        wCstmr.FgExpress = "0";
                    }

                    wCstmr.fgNyuko = row["FG_NYUKO"].ToString();    //入庫状態フラグ
                    wCstmr.fgSeibi = row["FG_SEIBI"].ToString();    //整備洗車フラグ

                    work.CstmrInfo = wCstmr;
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
        /// <param name="syainCd">洗車予定日</param>
        /// <param name="kbTanmatsu">洗車予定日</param>
        /// <param name="kbKanryo">取得リスト区分</param>
        /// <returns>洗車並び替え情報</returns>
        public List<WashInfoDTO> GetWipeInfoList(string kaisyaCd, string tenpoCd, string targetDate, string syainCd, string kbTanmatsu, string kbKanryo)
        {
            var sb = new StringBuilder();
            sb.AppendLine("-- 洗車計画日に該当する拭上待ちの車両リスト取得(IC9L30907)                               ");
            sb.AppendLine("SELECT                                                                                   ");
            sb.AppendLine("  L315T.DD_WASHPLAN,  -- 洗車計画日                                                      ");
            sb.AppendLine("  L315T.NO_WASH,      -- 洗車No                                                          ");
            sb.AppendLine("  L315T.CD_VCL,       -- 車両ID                                                          ");
            sb.AppendLine("  L315T.CD_YOYAKU,    -- 予約ID                                                          ");
            sb.AppendLine("  L315T.CD_RTT,       -- 来店通知ID                                                      ");
            sb.AppendLine("  L315T.KB_RESERV,    -- 予約区分                                                        ");
            sb.AppendLine("  L315T.KB_LINK,      -- 連携区分                                                        ");
            sb.AppendLine("  L315T.DT_WORKCOMP,  -- 作業完了予定時間                                                ");
            sb.AppendLine("  L313T.CD_WIPESTAT  AS CD_WASHSTAT,  -- 作業ステータス                                  ");
            sb.AppendLine("  L240V.KN_OKYAKUSE,  -- お客様姓                                                        ");
            sb.AppendLine("  L240V.KN_OKYAKUME,  -- お客様名                                                        ");
            sb.AppendLine("  L240V.KJ_OKYAKUM,   -- お客様名漢字                                                    ");
            sb.AppendLine("  L240V.KN_SIYOSEI,   -- 使用者姓                                                        ");
            sb.AppendLine("  L240V.KN_SIYOMEI,   -- 使用者名                                                        ");
            sb.AppendLine("  L240V.KJ_SIYOM,     -- 使用者姓名         (追加)                                       ");
            sb.AppendLine("  L240V.DD_SGYOED,    -- 作業完了時間                                                    ");
            sb.AppendLine("  L313T.DT_WASHST,    -- 作業開始実績時間	(洗車)							");
            sb.AppendLine("  L313T.DT_WIPEST,    -- 作業開始実績時間	(拭き上げ)					");
            sb.AppendLine("  L313T.DT_WIPEED,    -- 作業完了実績時間	(拭き上げ)					");
            sb.AppendLine("  L313T.DT_WASHED,    -- 洗車終了時間                                                    ");
            sb.AppendLine("  L240V.TM_SGYOED,    -- 作業完了時間                                                    ");
            sb.AppendLine("  L240V.MJ_SYASYU,    -- 車種                                                            ");
            sb.AppendLine("  L240V.MJ_COLOR,     -- 車色                                                            ");
            sb.AppendLine("  L240V.KJ_RIKUSIM,   -- 登録ＮＯ陸支名称   (追加)                                       ");
            sb.AppendLine("  L240V.KB_NOSYASYU,  -- 登録ＮＯ車種区分   (追加)                                       ");
            sb.AppendLine("  L240V.CD_NOGYOTAI,  -- 登録ＮＯ業態コード (追加)                                       ");
            sb.AppendLine("  L240V.NO_NOSEIRI,   -- 車番                                                            ");
            sb.AppendLine("  L240V.MJ_RYUUI,     -- 留意事項                                                        ");
            sb.AppendLine("  L240V.MJ_SNTAGYME,  -- 受付時その他ご用命                                              ");
            sb.AppendLine("  CASE WHEN L240V.NO_UMOKUTEKI > 1 THEN 'その他'                                         ");
            sb.AppendLine("       WHEN L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH THEN '洗車'                          ");
            sb.AppendLine("  ELSE '整備' END MJ_SENSYA,                                                             ");
            sb.AppendLine("  L240V.DD_HKYOTEI,   -- 引渡予定日         (追加)                                       ");
            sb.AppendLine("  L240V.TM_HKYOTEI,   -- 引渡予定時間       (追加)                                       ");
            sb.AppendLine("   CASE WHEN L315T.KB_LINK = :LINK_SMB -- 01:SMB                                         ");
            sb.AppendLine("     THEN MJ_NYUSYUKKO   -- 入出庫区分名称                                               ");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_WAIT  -- 1:待ち              ");
            sb.AppendLine("     THEN '待ち'                                                                         ");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_OUT   -- 2:外出              ");
            sb.AppendLine("     THEN '外出' ELSE '' END END END MJ_UMATIGAISYUTU,  -- 待ち外出区分名称              ");
            sb.AppendLine("  CASE WHEN L240V.CD_UMOKUTEKI = :CLEANING -- 21:洗車(車内清掃)                          ");
            sb.AppendLine("    THEN '1' ELSE '' END FG_SEISO,  -- 室内清掃のみフラグ                                ");
            sb.AppendLine("  CASE WHEN L240V.CD_UMOKUTEKI = :SERVICE OR        -- 10:サービス                       ");
            sb.AppendLine("            L240V.CD_UMOKUTEKI = :SERVICE_INTERRUPT -- 40:サービス飛込                   ");
            sb.AppendLine("    THEN '1' ELSE '' END FG_SERVICE,      -- サービス判断フラグ                          ");
            sb.AppendLine("  CASE WHEN L315T.DT_SETEXPR IS NOT NULL   --特急フラグ                                  ");
            sb.AppendLine("       THEN L315T.DT_SETEXPR ELSE NULL END FG_EXPRESS, --その他                          ");
            sb.AppendLine("  L240V.DD_UMODORI,                                                                      ");
            sb.AppendLine("  L240V.TM_UMODORI,                                                                      ");
            sb.AppendLine("  '1' FG_NYUKO,              -- 入庫状態フラグ                                           ");
            sb.AppendLine("  CASE WHEN L315T.KB_RESERV = '01'                                                       ");
            sb.AppendLine("       THEN '0'                                                                          ");
            sb.AppendLine("       ELSE '1' END FG_SEIBI -- 整備洗車フラグ                                           ");
            sb.AppendLine("FROM                                                                                     ");
            sb.AppendLine("  TVWL315T L315T                                                                         ");
            sb.AppendLine(" INNER JOIN  TVWL240V L240V -- 来店通知View                                              ");
            sb.AppendLine("        ON L315T.CD_RTT        = L240V.CD_RTT                                            ");
            sb.AppendLine(" LEFT JOIN TVWL313T L313T  -- 車両作業実績                                               ");
            sb.AppendLine("        ON L315T.CD_KAISYA   = L313T.CD_KAISYA                                           ");
            sb.AppendLine("       AND L315T.CD_TENPO    = L313T.CD_TENPO                                            ");
            sb.AppendLine("       AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                         ");
            sb.AppendLine("       AND L315T.NO_WASH     = L313T.NO_WASH                                             ");
            sb.AppendLine("LEFT JOIN TVWL105M L105M  -- 入出庫区分名称マスタ                                        ");
            sb.AppendLine("       ON L240V.CD_KAISYA      = L105M.CD_KAISYA                                         ");
            sb.AppendLine("      AND L240V.CD_TENPO       = L105M.CD_TENPO                                          ");
            sb.AppendLine("      AND L240V.CD_NYUSYUKKO   = L105M.CD_NYUSYUKKO                                      ");
            sb.AppendLine("WHERE                                                                                    ");
            sb.AppendLine("      L315T.CD_KAISYA    = :CD_KAISYA                                                    ");
            sb.AppendLine("  AND L315T.CD_TENPO     = :CD_TENPO                                                     ");
            sb.AppendLine("  AND L315T.DD_WASHPLAN  = :DD_WASHPLAN                                                  ");
            sb.AppendLine("  AND L315T.KB_DELETE    = :KB_DELETE    -- 0:使用                                       ");
            sb.AppendLine("  AND L313T.CD_WASHSTAT  = :CD_WASHSTAT_COMP    -- 30:洗車完了                           ");
            if (kbKanryo.Equals("0"))
            {
                sb.AppendLine("  AND (( L313T.CD_WIPESTAT  = :CD_WIPESTAT_WAIT) -- 01:待ち                          ");
                sb.AppendLine("      OR                                                                             ");
                sb.AppendLine("       (L313T.CD_WIPESTAT      = :CD_WIPESTAT_WORK -- 10:作業中                      ");
                sb.AppendLine("        AND L313T.CD_WIPESYAIN = :CD_WIPESYAIN))   -- 拭上社員コード                 ");
            }
            else
            {
                sb.AppendLine("  AND L313T.CD_WIPESTAT  = :CD_WIPESTAT_COMP    -- 30:洗車完了                       ");
            }
            sb.AppendLine("  AND L315T.DT_DISABLED IS NULL ");
            sb.AppendLine("                                                                                         ");
            sb.AppendLine(" UNION                                                                                   ");
            sb.AppendLine("                                                                                         ");
            sb.AppendLine(" -- 洗車計画日に該当する拭上待ちの車両リスト取得(IC9L30907-2)           					");
            sb.AppendLine(" -- 整備洗車かつ未来店												   					");
            sb.AppendLine(" SELECT																					");
            sb.AppendLine("     L315T.DD_WASHPLAN,					-- 洗車計画日                                   ");
            sb.AppendLine("     L315T.NO_WASH,						-- 洗車No                                       ");
            sb.AppendLine("     L315T.CD_VCL,						-- 車両ID                                       ");
            sb.AppendLine("     L315T.CD_YOYAKU,					-- 予約ID                                       ");
            sb.AppendLine("     L315T.CD_RTT,						-- 来店通知ID                                   ");
            sb.AppendLine("     L315T.KB_RESERV,					-- 予約区分                                     ");
            sb.AppendLine("     L315T.KB_LINK,						-- 連携区分                                     ");
            sb.AppendLine("     L315T.DT_WORKCOMP,					-- 作業完了予定時間                             ");
            sb.AppendLine("     L313T.CD_WIPESTAT AS CD_WASHSTAT,	-- 作業ステータス                				");
            sb.AppendLine("     L101T.KN_OKYAKUSE,					-- 10.お客様姓                   				");
            sb.AppendLine("     L101T.KN_OKYAKUME, 					-- 11.お客様名                   				");
            sb.AppendLine("     LTRIM(RTRIM(L101T.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(L101T.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM,");
            sb.AppendLine("     L010T.KN_OKYAKUSE AS KN_SIYOSEI, 	-- 12.使用者姓                   				");
            sb.AppendLine("     L010T.KN_OKYAKUME AS KN_SIYOMEI, 	-- 13.使用者名                   				");
            sb.AppendLine("     L010T.KJ_OKYAKUM AS KJ_SIYOM, 		-- 14.使用者姓名                 				");
            sb.AppendLine("     L101T.DD_SGYOED, 					-- 作業完了時間                                 ");
            sb.AppendLine("     L313T.DT_WASHST,             		-- 作業開始実績時間	(洗車)							");
            sb.AppendLine("     L313T.DT_WIPEST,             		-- 作業開始実績時間	(拭き上げ)					");
            sb.AppendLine("     L313T.DT_WIPEED,                    -- 作業完了実績時間	(拭き上げ)					");
            sb.AppendLine("     L313T.DT_WASHED, 					-- 洗車終了時間                                 ");
            sb.AppendLine("     L101T.TM_SGYOED, 					-- 作業完了時間									");
            sb.AppendLine("     L101T.MJ_SYAMEI as MJ_SYASYU, 		-- 車種											");
            sb.AppendLine("     L101T.KJ_COLOR as MJ_COLOR, 		-- 車色											");
            sb.AppendLine("     L101T.KJ_RIKUSIM, 					-- 登録ＮＯ陸支名称								");
            sb.AppendLine("     L101T.KB_NOSYASYU, 					-- 登録ＮＯ車種区分								");
            sb.AppendLine("     L101T.CD_NOGYOTAI, 					-- 登録ＮＯ業態コード							");
            sb.AppendLine("     L101T.NO_NOSEIRI, 					-- 車番											");
            sb.AppendLine("     (   SELECT																			");
            sb.AppendLine("             LISTAGG(REPLACE(L012T.MJ_RYUUI, ',', '&#44;'), ',') 						");
            sb.AppendLine("				WITHIN GROUP(ORDER BY L012T.CD_RYUI) MJ_RYUUI								");
            sb.AppendLine("         FROM																			");
            sb.AppendLine("             TVWL012T L012T																");
            sb.AppendLine("         WHERE																			");
            sb.AppendLine("             L012T.CD_KAISYA = L101T.CD_KAISYA											");
            sb.AppendLine("         AND L012T.CD_TENPO = L101T.CD_TENPO												");
            sb.AppendLine("         AND L012T.CD_CSTMR = L101T.CD_CSTMR												");
            sb.AppendLine("         AND L012T.CD_VCL = L101T.CD_VCL													");
            sb.AppendLine("     ) MJ_RYUUI,	    				-- 25.留意事項										");
            sb.AppendLine("     L242V.MJ_VALUE AS MJ_SNTAGYME, 	-- 26.受付時その他ご用命							");
            sb.AppendLine("     CASE WHEN YOYAKU.NO_UMOKUTEKI > 1 THEN 'その他'										");
            sb.AppendLine("          WHEN YOYAKU.CD_MOKUTEKI = :CD_UMOKUTEKI_WASH   THEN '洗車'                     ");
            sb.AppendLine("          ELSE '整備'																	");
            sb.AppendLine("     END MJ_SENSYA,				-- 来店目的												");
            sb.AppendLine("     L101T.DD_HKYOTEI, 			-- 引渡予定日  											");
            sb.AppendLine("     L101T.TM_HKYOTEI, 			-- 引渡予定時間											");
            sb.AppendLine("     MJ_NYUSYUKKO AS MJ_UMATIGAISYUTU,   -- 待ち外出                                     ");
            sb.AppendLine("     ''  AS FG_SEISO, 			-- 室内清掃のみフラグ									");
            sb.AppendLine("     '1' AS FG_SERVICE, 			-- サービス判断フラグ									");
            sb.AppendLine("     CASE WHEN L315T.DT_SETEXPR IS NOT NULL        THEN L315T.DT_SETEXPR        			");
            sb.AppendLine("          ELSE NULL																		");
            sb.AppendLine("     END FG_EXPRESS,				-- 特急車フラグ											");
            sb.AppendLine("     NULL DD_UMODORI,            -- 受付時戻り予定日                                     ");
            sb.AppendLine("     NULL TM_UMODORI,            -- 受付時戻り予定時間                                   ");
            sb.AppendLine("     '1'  FG_NYUKO,              -- 入庫状態フラグ                                       ");
            sb.AppendLine("     CASE WHEN L101T.CD_MOKUTEKI = '10'                                                  ");
            sb.AppendLine("		     THEN '1'                                                                       ");
            sb.AppendLine("          ELSE '0' END FG_SEIBI  -- 整備洗車フラグ                                       ");
            sb.AppendLine(" FROM																					");
            sb.AppendLine("     TVWL315T L315T																		");
            sb.AppendLine("     LEFT JOIN																			");
            sb.AppendLine("         TVWL101T L101T        -- 来店予定リスト                           				");
            sb.AppendLine("     ON  L315T.CD_YOYAKU = L101T.CD_YOYAKU												");
            sb.AppendLine("     LEFT JOIN																			");
            sb.AppendLine("         TVWL242V L242V        -- ご用命                        				            ");
            sb.AppendLine("     ON  L242V.CD_KAISYA    = L101T.CD_KAISYA                                            ");
            sb.AppendLine("    AND  L242V.CD_TENPO     = L101T.CD_TENPO                                             ");
            sb.AppendLine("    AND  L242V.CD_CSTMR     = L101T.CD_CSTMR                                             ");
            sb.AppendLine("    AND  L242V.CD_VCL       = L101T.CD_VCL                                               ");
            sb.AppendLine("    AND  L242V.DT_YOYAKU    = L101T.DT_YOYAKU                                            ");
            sb.AppendLine("    AND  L242V.TM_YOTEI     = L101T.TM_YOTEI                                             ");
            sb.AppendLine("     LEFT JOIN																			");
            sb.AppendLine("         TVWL013T L013T        -- 顧客関連性                    				            ");
            sb.AppendLine("     ON  L013T.KB_ZOKUGARA  = :KB_ZOKUGARA												");
            sb.AppendLine("    AND  L013T.CD_CSTMR     = L101T.CD_CSTMR												");
            sb.AppendLine("    AND  L013T.CD_VCL       = L101T.CD_VCL												");
            sb.AppendLine("     LEFT JOIN																			");
            sb.AppendLine("         TVWL010T L010T        -- おもてなし_顧客基本                       				");
            sb.AppendLine("     ON  L010T.CD_CSTMR = L013T.CD_CSTMR												    ");
            sb.AppendLine("     LEFT JOIN	--予約テーブルより来店目的数を算出										");
            sb.AppendLine("         (   SELECT																		");
            sb.AppendLine("                 CD_YOYAKU, CD_MOKUTEKI, YOYAKU_WORK.CNT NO_UMOKUTEKI	                ");
            sb.AppendLine("             FROM																		");
            sb.AppendLine("                 TVWL101T L101T															");
            sb.AppendLine("                 INNER JOIN																");
            sb.AppendLine("                     (   SELECT															");
            sb.AppendLine("                             L101T.CD_KAISYA,L101T.CD_TENPO, L101T.DT_YOYAKU,			");
            sb.AppendLine("                             L101T.TM_YOTEI, L101T.CD_VCL, L101T.CD_CSTMR, COUNT(1) CNT	");
            sb.AppendLine("                         FROM															");
            sb.AppendLine("                             TVWL101T L101T												");
            sb.AppendLine("                         WHERE															");
            sb.AppendLine("                             L101T.CD_KAISYA = :CD_KAISYA								");
            sb.AppendLine("                         AND L101T.CD_TENPO = :CD_TENPO									");
            sb.AppendLine("                         GROUP BY														");
            sb.AppendLine("                             L101T.CD_KAISYA, L101T.CD_TENPO, L101T.DT_YOYAKU,			");
            sb.AppendLine("                             L101T.TM_YOTEI, L101T.CD_VCL, L101T.CD_CSTMR				");
            sb.AppendLine("                     ) YOYAKU_WORK														");
            sb.AppendLine("                 ON  L101T.CD_KAISYA = YOYAKU_WORK.CD_KAISYA								");
            sb.AppendLine("                 AND L101T.CD_TENPO = YOYAKU_WORK.CD_TENPO								");
            sb.AppendLine("                 AND L101T.DT_YOYAKU = YOYAKU_WORK.DT_YOYAKU								");
            sb.AppendLine("                 AND L101T.TM_YOTEI = YOYAKU_WORK.TM_YOTEI								");
            sb.AppendLine("                 AND L101T.CD_VCL = YOYAKU_WORK.CD_VCL									");
            sb.AppendLine("                 AND L101T.CD_CSTMR = YOYAKU_WORK.CD_CSTMR								");
            sb.AppendLine("         ) YOYAKU																		");
            sb.AppendLine("     ON  L315T.CD_YOYAKU = YOYAKU.CD_YOYAKU												");
            sb.AppendLine("LEFT JOIN TVWL313T L313T        -- 車両作業実績             								");
            sb.AppendLine("       ON L315T.CD_KAISYA = L313T.CD_KAISYA												");
            sb.AppendLine("      AND L315T.CD_TENPO = L313T.CD_TENPO											    ");
            sb.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN											");
            sb.AppendLine("      AND L315T.NO_WASH = L313T.NO_WASH													");
            sb.AppendLine("LEFT JOIN TVWL105M L105M  -- 入出庫区分名称マスタ                                            ");
            sb.AppendLine("       ON L101T.CD_KAISYA      = L105M.CD_KAISYA                                         ");
            sb.AppendLine("      AND L101T.CD_TENPO       = L105M.CD_TENPO                                          ");
            sb.AppendLine("      AND L101T.CD_NYUSYUKKO   = L105M.CD_NYUSYUKKO                                      ");
            sb.AppendLine(" WHERE																					");
            sb.AppendLine("     L315T.CD_KAISYA = :CD_KAISYA														");
            sb.AppendLine(" AND L315T.CD_TENPO = :CD_TENPO															");
            sb.AppendLine(" AND L315T.DD_WASHPLAN = :DD_WASHPLAN													");
            sb.AppendLine(" AND L315T.CD_RTT IS NULL																");
            sb.AppendLine(" AND L315T.KB_DELETE = :KB_DELETE    -- 0:使用                     						");
            sb.AppendLine(" AND L315T.KB_LINK = :KB_LINK															");
            sb.AppendLine(" AND L313T.CD_WASHSTAT = :CD_WASHSTAT_COMP    -- 30:洗車完了         					");

            if (kbKanryo.Equals("0"))
            {
                sb.AppendLine(" AND (																					");
                sb.AppendLine("         (																				");
                sb.AppendLine("             L313T.CD_WIPESTAT = :CD_WIPESTAT_WAIT        -- 01:待ち            			");
                sb.AppendLine("         )																				");
                sb.AppendLine("     OR  (																				");
                sb.AppendLine("             L313T.CD_WIPESTAT = :CD_WIPESTAT_WORK            -- 10:作業中        		");
                sb.AppendLine("         AND L313T.CD_WIPESYAIN = :CD_WIPESYAIN               -- 拭上社員コード			");
                sb.AppendLine("         )																				");
                sb.AppendLine("     )																					");
            }
            else
            {
                sb.AppendLine("  AND L313T.CD_WIPESTAT  = :CD_WIPESTAT_COMP    -- 30:洗車完了                       ");
            }

            sb.AppendLine("  AND L315T.DT_DISABLED IS NULL ");
            sb.AppendLine(" ORDER BY ");
            sb.AppendLine("     18 ASC NULLS LAST, 35 ASC, 19 ASC");
            sb.AppendLine(" ");


            //switch (kbTanmatsu)
            //{
            //    case "0":
            //        sb.AppendLine(" ORDER BY L315T.DT_WORKCOMP ASC                                ");
            //        break;
            //    //case "1":
            //    //    sb.AppendLine(" ORDER BY ODR_STATUS, L313T.DT_WIPEST, L315T.DT_WORKCOMP ASC   ");
            //    //    break;
            //}
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", targetDate);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_WASHSTAT_COMP", L3Constant.DB.CD_WASHSTAT.COMPLETE);
                if (kbKanryo.Equals("0"))
                {
                    cmd.Add(":CD_WIPESTAT_WAIT", L3Constant.DB.CD_WIPESTAT.WAIT);
                    cmd.Add(":CD_WIPESTAT_WORK", L3Constant.DB.CD_WIPESTAT.WORKING);
                    cmd.Add(":CD_WIPESYAIN", syainCd);
                }
                else
                {
                    cmd.Add(":CD_WIPESTAT_COMP", L3Constant.DB.CD_WIPESTAT.COMPLETE);
                }
                cmd.Add(":CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":SERVICE_INTERRUPT", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);
                cmd.Add(":KB_LINK", L3Constant.DB.KB_LINK.SMB);
                cmd.Add(":KB_ZOKUGARA", "0");
                cmd.Add(":CD_UMOKUTEKI_WASH", L3Constant.DB_L2.CD_MOKUTEKI.WASH);
                cmd.Add(":UMATIGAISYUTU_WAIT", L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT);
                cmd.Add(":UMATIGAISYUTU_OUT", L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT);
                cmd.Add(":LINK_SMB", L3Constant.DB.KB_LINK.SMB);

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>(dt.Rows.Count);

                // 洗車リストを作成する
                foreach (DataRow row in dt.Rows.AsParallel().AsOrdered())
                {
                    // 洗車リスト並び替え情報
                    var work = new WashInfoDTO();
                    work.DdWashplan = row["DD_WASHPLAN"].ToString();
                    work.NoWash = int.Parse(row["NO_WASH"].ToString());
                    work.CdVcl = decimal.Parse(row["CD_VCL"].ToString());
                    if (row["CD_YOYAKU"] != DBNull.Value)
                    {
                        work.CdYoyaku = (decimal?)row["CD_YOYAKU"];
                    }
                    if (row["CD_RTT"] != DBNull.Value)
                    {
                        work.CdRtt = (decimal?)row["CD_RTT"];
                    }
                    work.KbReserv = row["KB_RESERV"].ToString();
                    work.DtWorkComp = (DateTime)row["DT_WORKCOMP"];
                    if (row["DT_WASHST"] != DBNull.Value)
                    {
                        work.DT_WASH_START = (DateTime)row["DT_WASHST"];
                    }
                    if (row["DT_WIPEST"] != DBNull.Value)
                    {
                        work.DT_WIPE_START = (DateTime)row["DT_WIPEST"];
                    }
                    if (row["DT_WIPEED"] != DBNull.Value) work.wipeEndTime = (DateTime)row["DT_WIPEED"];
                    work.washEndTime = (DateTime)row["DT_WASHED"];

                    work.DdUmodori = row["DD_UMODORI"] != DBNull.Value ? row["DD_UMODORI"].ToString() : null;
                    work.TmUmodori = row["TM_UMODORI"] != DBNull.Value ? row["TM_UMODORI"].ToString() : null;

                    var wCstmr = new WashCustomerInfo();
                    // 特急車対応 20170420追加
                    if (row["FG_EXPRESS"] != DBNull.Value)
                    {
                        work.setExpressTime = (DateTime)row["FG_EXPRESS"];
                    }
                    work.KbLink = row["KB_LINK"].ToString();
                    wCstmr.CdVcl = work.CdVcl;
                    if (work.CdRtt != null)
                    {
                        wCstmr.CdRtt = (decimal)work.CdRtt;
                    }
                    wCstmr.CdWashStat = row["CD_WASHSTAT"].ToString();
                    wCstmr.KnOkyakume = row["KN_OKYAKUME"].ToString();
                    wCstmr.KnOkyakuse = row["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyosei = row["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyomei = row["KN_OKYAKUME"].ToString();
                    wCstmr.knSiyosya = row["KJ_OKYAKUM"].ToString();       // 使用者

                    wCstmr.MjSyasyu = row["MJ_SYASYU"].ToString();
                    wCstmr.kjRikusim = row["KJ_RIKUSIM"].ToString();    // 登録ＮＯ陸支名称
                    wCstmr.kbNosyasyu = row["KB_NOSYASYU"].ToString();   // 登録ＮＯ車種区分
                    wCstmr.cdNogyotai = row["CD_NOGYOTAI"].ToString();   // 登録ＮＯ業態コード

                    wCstmr.mjSensya = row["MJ_SENSYA"].ToString();  // 来店目的
                    wCstmr.mjMatigaisyutsu = row["MJ_UMATIGAISYUTU"].ToString(); // 入出庫区分名称

                    wCstmr.ddHikiYotei = row["DD_HKYOTEI"].ToString(); // 引き渡し日
                    wCstmr.tmHikiYotei = row["TM_HKYOTEI"].ToString(); // 引き渡し時間

                    wCstmr.MjColor = row["MJ_COLOR"].ToString();
                    wCstmr.NoNoseiri = row["NO_NOSEIRI"].ToString();
                    wCstmr.FgRyuui = row["MJ_RYUUI"].ToString();
                    wCstmr.MjSntagyme = row["MJ_SNTAGYME"].ToString();

                    wCstmr.FgSeiso = row["FG_SEISO"].ToString();
                    wCstmr.FgService = row["FG_SERVICE"].ToString();

                    // 特急車対応 20170420追加
                    if (row["FG_EXPRESS"] != DBNull.Value)
                    {
                        wCstmr.FgExpress = "1";
                    }
                    else
                    {
                        wCstmr.FgExpress = "0";
                    }

                    wCstmr.fgNyuko = row["FG_NYUKO"].ToString();    //入庫状態フラグ
                    wCstmr.fgSeibi = row["FG_SEIBI"].ToString();    //整備洗車フラグ

                    work.CstmrInfo = wCstmr;
                    dtoList.Add(work);
                }

                return dtoList;
            }
        }

        /// <summary>
        /// 洗車一覧リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public List<WashInfoDTO> GetWashInfoList(string kaisyaCd, string tenpoCd, string targetDate)
        {
            var sb = new StringBuilder();

            sb.AppendLine("(");

            sb.AppendLine("-- 洗車計画日に該当する洗車の車両リスト取得(IC9L30907)");
            sb.AppendLine(" SELECT                                          ");
            sb.AppendLine("   L315V.DD_WASHPLAN,  -- 洗車計画日             ");
            sb.AppendLine("   L315V.NO_WASH,      -- 洗車No                 ");
            sb.AppendLine("   L315V.P_CD_VCL    CD_VCL,       -- 車両ID     ");
            sb.AppendLine("   L315V.P_CD_YOYAKU CD_YOYAKU,    -- 予約ID     ");
            sb.AppendLine("   L315V.P_CD_RTT    CD_RTT,       -- 来店通知ID ");
            sb.AppendLine("   L315V.KB_RESERV,    -- 予約区分               ");
            sb.AppendLine("   L315V.KB_LINK,      -- 連携区分               ");
            sb.AppendLine("   L315V.DT_WORKCOMP,  -- 作業完了予定時間       ");
            sb.AppendLine("   L315V.CD_WASHSTAT||L315V.CD_WIPESTAT CD_STATUS,  -- ステータスコード");
            sb.AppendLine("   L240V.KN_OKYAKUSE,  -- お客様姓");
            sb.AppendLine("   L240V.KN_OKYAKUME,  -- お客様名");
            sb.AppendLine("   L240V.KN_SIYOSEI,   -- 使用者姓");
            sb.AppendLine("   L240V.KN_SIYOMEI,   -- 使用者名");
            sb.AppendLine("   L240V.KJ_OKYAKUM,   -- お客さま名漢字");
            sb.AppendLine("   L240V.DD_SGYOED,    -- 作業完了時間");
            sb.AppendLine("   L240V.TM_SGYOED,    -- 作業完了時間");
            sb.AppendLine("   L315V.DT_WASHST,    -- 作業開始実績時間");
            sb.AppendLine("   L315V.DT_WIPEED,    -- 拭き上げ終了実績日時");
            sb.AppendLine("   L240V.MJ_SYASYU,    -- 車種");
            sb.AppendLine("   L240V.MJ_COLOR,     -- 車色");
            sb.AppendLine("   L240V.KJ_RIKUSIM,   -- 登録ＮＯ陸支名称");
            sb.AppendLine("   L240V.KB_NOSYASYU,  -- 登録ＮＯ車種区分");
            sb.AppendLine("   L240V.CD_NOGYOTAI,  -- 登録ＮＯ業態コード");
            sb.AppendLine("   L240V.NO_NOSEIRI,   -- 車番");
            sb.AppendLine("   L240V.MJ_RYUUI,     -- 留意事項");
            sb.AppendLine("   L240V.MJ_UMOKUTEKI, -- 受付時来店目的名称");
            sb.AppendLine("   L240V.KB_UMATIGAISYUTU, -- 受付時待ち外出区分 ");
            sb.AppendLine("   L240V.DD_UMODORI,       -- 戻り時間(日)       ");
            sb.AppendLine("   L240V.TM_UMODORI,       -- 戻り時間(時分)     ");
            sb.AppendLine("   L240V.MJ_SNTAGYME,  -- 受付時その他ご用命");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH");
            sb.AppendLine("     THEN '洗車' ELSE '整備' END MJ_SENSYA,");
            sb.AppendLine("   L240V.DD_HKYOTEI,   -- 引渡予定日");
            sb.AppendLine("   L240V.TM_HKYOTEI,   -- 引渡予定時間");
            sb.AppendLine("   CASE WHEN L315V.KB_LINK = :LINK_SMB -- 01:SMB");
            sb.AppendLine("     THEN MJ_NYUSYUKKO   -- 入出庫区分名称");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_WAIT  -- 1:待ち");
            sb.AppendLine("     THEN '待ち'");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_OUT   -- 2:外出");
            sb.AppendLine("     THEN '外出' ELSE '' END END END MJ_MATIGAISYUTSU,  -- 待ち外出区分名称");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :CLEANING -- 21:洗車(車内清掃)");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SEISO,  -- 室内清掃のみフラグ");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :SERVICE OR        -- 10:サービス");
            sb.AppendLine("             L240V.CD_UMOKUTEKI = :SERVICE_INTERRUPT -- 40:サービス飛込");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SERVICE,                -- サービス判断フラグ");
            sb.AppendLine("   L240V.DT_KENTI,     -- 検知日時");
            sb.AppendLine("   L240V.DT_UKETSIKE,  -- 受付日時");
            sb.AppendLine("   L315V.A_NO_WORKACT NO_WORKACT,   -- 作業実績Ｎｏ");
            sb.AppendLine("   L315V.DT_MAINTST,   -- 整備開始実績日時         ");
            sb.AppendLine("   L315V.DT_MAINTED,   -- 整備終了実績日時         ");
            sb.AppendLine("   L315V.DT_WASHED,    -- 洗車終了実績日時         ");
            sb.AppendLine("   L315V.DT_WIPEST,    -- 拭き上げ開始実績日時     ");
            sb.AppendLine("   CASE WHEN L315V.DT_SETEXPR IS NULL              ");
            sb.AppendLine("     THEN '0' ELSE '1' END FG_EXPRESS,               -- 特急フラグ");
            sb.AppendLine("   L315V.DT_SETEXPR,    -- 特急設定時間");
            sb.AppendLine("   CASE WHEN L315V.DT_DISABLED IS NOT NULL THEN 6         -- 削除指定");
            sb.AppendLine("        WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_IN   THEN 1 -- 洗車中");
            sb.AppendLine("        WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_COMP AND       -- 洗車完～");
            sb.AppendLine("             L315V.CD_WIPESTAT <> :CD_WIPESTAT_COMP   THEN 2 -- 拭上中");
            sb.AppendLine("        WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT AND");
            sb.AppendLine("             L315V.DT_SETEXPR IS NOT NULL THEN 3          -- 特急");
            sb.AppendLine("        WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT THEN 4 -- 洗車待ち");
            sb.AppendLine("        ELSE 5                                            -- 完了");
            sb.AppendLine("        END ODR_STATUS                                    -- ソート条件");
            sb.AppendLine(" , L315V.DT_DISABLED                                      -- 削除指定日時");
            sb.AppendLine(" , L315V.FL_RESTORE                                       -- 復元フラグ");
            sb.AppendLine(" FROM");
            sb.AppendLine("  TVWL315V L315V");
            sb.AppendLine(" LEFT JOIN  TVWL240V L240V -- 来店通知View");
            sb.AppendLine("        ON L315V.P_CD_RTT        = L240V.CD_RTT");
            sb.AppendLine(" LEFT JOIN  TVWL105M L105M  -- 入出庫区分名称マスタ");
            sb.AppendLine("        ON L240V.CD_KAISYA     = L105M.CD_KAISYA");
            sb.AppendLine("       AND L240V.CD_TENPO      = L105M.CD_TENPO");
            sb.AppendLine("       AND L240V.CD_NYUSYUKKO  = L105M.CD_NYUSYUKKO");
            sb.AppendLine(" WHERE");
            sb.AppendLine("       L315V.CD_KAISYA         = :CD_KAISYA");
            sb.AppendLine("   AND L315V.CD_TENPO          = :CD_TENPO");
            sb.AppendLine("   AND (     L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT   -- 01:待ち");
            sb.AppendLine("        OR   L315V.CD_WASHSTAT = :CD_WASHSTAT_WORK   -- 10:作業中");
            sb.AppendLine("        OR   L315V.CD_WASHSTAT = :CD_WASHSTAT_COMP ) -- 30:完了");
            sb.AppendLine("   AND L315V.P_CD_RTT IS NOT NULL");
            sb.AppendLine("   AND L240V.CD_UKEST IN (:CD_UKEST , :CD_TAITEN  )  -- 30:受付完了 or 60:退店");

            sb.AppendLine(")UNION(");

            sb.AppendLine("-- 洗車計画日に該当する洗車の車両リスト取得(AC9L30914)");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L315V.DD_WASHPLAN,  -- 洗車計画日");
            sb.AppendLine("  L315V.NO_WASH,      -- 洗車No");
            sb.AppendLine("  L315V.P_CD_VCL    CD_VCL,       -- 車両ID");
            sb.AppendLine("  L315V.P_CD_YOYAKU CD_YOYAKU,    -- 予約ID");
            sb.AppendLine("  L315V.P_CD_RTT    CD_RTT,       -- 来店通知ID");
            sb.AppendLine("  L315V.KB_RESERV,    -- 予約区分");
            sb.AppendLine("  L315V.KB_LINK,      -- 連携区分");
            sb.AppendLine("  L315V.DT_WORKCOMP,  -- 作業完了予定時間");
            sb.AppendLine("  NVL(L315V.CD_WASHSTAT||L315V.CD_WIPESTAT, '0101') CD_STATUS,  -- ステータスコード");
            sb.AppendLine("  L315V.Y_KN_OKYAKUSE KN_OKYAKUSE,  -- お客様姓");
            sb.AppendLine("  L315V.Y_KN_OKYAKUME KN_OKYAKUME,  -- お客様名");
            sb.AppendLine("  L010T.KN_OKYAKUSE KN_SIYOSEI, -- 使用者姓");
            sb.AppendLine("  L010T.KN_OKYAKUME KN_SIYOMEI, -- 使用者名");
            sb.AppendLine("  LTRIM(RTRIM(L315V.Y_KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(L315V.Y_KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM,   -- お客さま名漢字");
            sb.AppendLine("  L315V.Y_DD_SGYOED DD_SGYOED,    -- 作業完了時間");
            sb.AppendLine("  L315V.Y_TM_SGYOED TM_SGYOED,    -- 作業完了時間");
            sb.AppendLine("  L315V.DT_WASHST,    -- 作業開始実績時間");
            sb.AppendLine("  L315V.DT_WIPEED,    -- 拭き上げ終了実績日時");
            sb.AppendLine("  L315V.Y_MJ_SYASYU    MJ_SYASYU,    -- 車種");
            sb.AppendLine("  L315V.Y_MJ_COLOR     MJ_COLOR,     -- 車色");
            sb.AppendLine("  L315V.Y_KJ_RIKUSIM   KJ_RIKUSIM,   -- 登録ＮＯ陸支名称");
            sb.AppendLine("  L315V.Y_KB_NOSYASYU  KB_NOSYASYU,  -- 登録ＮＯ車種区分");
            sb.AppendLine("  L315V.Y_CD_NOGYOTAID CD_NOGYOTAID, -- 登録ＮＯ業態コード");
            sb.AppendLine("  L315V.Y_NO_NOSEIRI   NO_NOSEIRI,   -- 車番");
            sb.AppendLine("  (");
            sb.AppendLine("    SELECT LISTAGG(REPLACE(L012T.MJ_RYUUI,',','&#44;'),',') WITHIN GROUP(ORDER BY L012T.CD_RYUI) MJ_RYUUI");
            sb.AppendLine("    FROM TVWL012T L012T");
            sb.AppendLine("    WHERE    L012T.CD_KAISYA = L315V.CD_KAISYA");
            sb.AppendLine("    AND      L012T.CD_TENPO  = L315V.CD_TENPO");
            sb.AppendLine("    AND      L012T.CD_CSTMR  = L315V.Y_CD_CSTMR");
            sb.AppendLine("    AND      L012T.CD_VCL    = L315V.P_CD_VCL");
            sb.AppendLine("  ) MJ_RYUUI,         -- 留意事項");
            sb.AppendLine("  L315V.Y_MJ_UMOKUTEKI MJ_UMOKUTEKI, -- 予約時来店目的名称");
            sb.AppendLine("  L315V.Y_MJ_SNTAGYME  MJ_SNTAGYME,  -- 予約時その他ご用命");
            sb.AppendLine("  '' KB_UMATIGAISYUTU,               -- 受付時待ち外出区分   ");
            sb.AppendLine("  '' DD_UMODORI,                     -- 受付時戻り時間(日)   ");
            sb.AppendLine("  '' TM_UMODORI,                     -- 受付時戻り時間(時分) ");
            sb.AppendLine("  CASE WHEN L315V.KB_LINK = :LINK_OMOTENASHI");
            sb.AppendLine("    THEN '洗車' ELSE '整備' END MJ_SENSYA,");
            sb.AppendLine("  L315V.Y_DD_HKYOTEI DD_HKYOTEI,         -- 引渡予定日");
            sb.AppendLine("  L315V.Y_TM_HKYOTEI TM_HKYOTEI,         -- 引渡予定時間");
            sb.AppendLine("  L315V.Y_MJ_NYUSYUKKO MJ_MATIGAISYUTSU, -- 待ち外出区分名称");
            sb.AppendLine("  ''  FG_SEISO,         -- 室内清掃のみフラグ");
            sb.AppendLine("  '1' FG_SERVICE,       -- サービス判断フラグ");
            sb.AppendLine("  NULL DT_KENTI,        -- 検知日時");
            sb.AppendLine("  NULL DT_UKETSIKE,     -- 受付日時");
            sb.AppendLine("  L315V.A_NO_WORKACT NO_WORKACT,     -- 作業実績Ｎｏ");
            sb.AppendLine("  L315V.DT_MAINTST,     -- 整備開始実績日時");
            sb.AppendLine("  L315V.DT_MAINTED,     -- 整備終了実績日時");
            sb.AppendLine("  L315V.DT_WASHED,      -- 洗車終了実績日時");
            sb.AppendLine("  L315V.DT_WIPEST,      -- 拭き上げ開始実績日時");
            sb.AppendLine("  CASE WHEN L315V.DT_SETEXPR IS NULL");
            sb.AppendLine("    THEN '0' ELSE '1' END FG_EXPRESS, -- 特急フラグ");
            sb.AppendLine("  L315V.DT_SETEXPR,     -- 特急設定時間");
            sb.AppendLine("  CASE WHEN L315V.DT_DISABLED IS NOT NULL             THEN 6 -- 削除指定");
            sb.AppendLine("       WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_IN       THEN 1 -- 洗車中");
            sb.AppendLine("       WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_COMP AND        -- 洗車完～");
            sb.AppendLine("            L315V.CD_WIPESTAT <> :CD_WIPESTAT_COMP    THEN 2 -- 拭上中");
            sb.AppendLine("       WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT AND");
            sb.AppendLine("            L315V.DT_SETEXPR IS NOT NULL              THEN 3 -- 特急");
            sb.AppendLine("       WHEN L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR");
            sb.AppendLine("            L315V.CD_WASHSTAT IS NULL                 THEN 4 -- 洗車待ち");
            sb.AppendLine("       ELSE 5                                                -- 完了");
            sb.AppendLine("       END ODR_STATUS                                        -- ソート条件");
            sb.AppendLine(" , L315V.DT_DISABLED                                         -- 削除指定日時");
            sb.AppendLine(" , L315V.FL_RESTORE                                          -- 復元フラグ");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL315V L315V");
            sb.AppendLine("-- LEFT JOIN TVWL101T L101T  -- 来店予定リストDB");
            sb.AppendLine("--        ON L315V.P_CD_YOYAKU      = L101T.CD_YOYAKU");
            sb.AppendLine("LEFT JOIN TVWL013T L013T  -- 顧客関連性");
            sb.AppendLine("       ON L315V.Y_CD_CSTMR       = L013T.CD_CSTMR");
            sb.AppendLine("      AND L315V.P_CD_VCL         = L013T.CD_VCL");
            sb.AppendLine("      AND L013T.KB_ZOKUGARA    = '0' -- 0:ご本人");
            sb.AppendLine("LEFT JOIN TVWL010T L010T  -- おもてなし_顧客基本");
            sb.AppendLine("       ON L013T.CD_KANRENCSTMR = L010T.CD_CSTMR");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L315V.CD_KAISYA    = :CD_KAISYA");
            sb.AppendLine("  AND L315V.CD_TENPO     = :CD_TENPO");
            sb.AppendLine("  AND (     L315V.CD_WASHSTAT = :CD_WASHSTAT_WAIT   -- 01:待ち");
            sb.AppendLine("       OR   L315V.CD_WASHSTAT = :CD_WASHSTAT_WORK   -- 10:作業中");
            sb.AppendLine("       OR   L315V.CD_WASHSTAT = :CD_WASHSTAT_COMP   -- 30:完了");
            sb.AppendLine("       OR   (L315V.CD_WASHSTAT IS NULL");
            sb.AppendLine("         AND L315V.KB_LINK = :LINK_SMB))");
            sb.AppendLine("  AND L315V.P_CD_YOYAKU    IS NOT NULL");
            sb.AppendLine("  AND L315V.P_CD_RTT       IS NULL");

            sb.AppendLine(")");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_WASHSTAT_WORK", L3Constant.DB.CD_WASHSTAT.WORKING);
                cmd.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                cmd.Add(":CD_TAITEN", L3Constant.DB_L2.CD_UKEST.CD_TAITEN);
                cmd.Add(":CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":SERVICE_INTERRUPT", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);
                cmd.Add(":LINK_OMOTENASHI", L3Constant.DB.KB_LINK.OMOTENASHI);
                cmd.Add(":LINK_SMB", L3Constant.DB.KB_LINK.SMB);
                cmd.Add(":CD_UMOKUTEKI_WASH", L3Constant.DB_L2.CD_MOKUTEKI.WASH);
                cmd.Add(":UMATIGAISYUTU_WAIT", L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT);
                cmd.Add(":UMATIGAISYUTU_OUT", L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT);
                cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WASHSTAT_IN", L3Constant.DB.CD_WASHSTAT.WORKING);
                cmd.Add(":CD_WASHSTAT_COMP", L3Constant.DB.CD_WASHSTAT.COMPLETE);
                cmd.Add(":CD_WIPESTAT_COMP", L3Constant.DB.CD_WIPESTAT.COMPLETE);

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                foreach (DataRow row in dt.Rows)
                {
                    var getNullable = new Func<string, object>(name => {
                        if (row[name] != DBNull.Value)
                            return row[name];
                        else
                            return null;
                    });

                    // 洗車リスト並び替え情報
                    var work = new WashInfoDTO();
                    work.DdWashplan = row["DD_WASHPLAN"].ToString();
                    work.NoWash = int.Parse(row["NO_WASH"].ToString());
                    work.CdVcl = decimal.Parse(row["CD_VCL"].ToString());
                    work.CdYoyaku = (decimal?)getNullable("CD_YOYAKU");
                    work.CdRtt = (decimal?)getNullable("CD_RTT");
                    work.KbReserv = row["KB_RESERV"].ToString();
                    work.KbLink = row["KB_LINK"].ToString();

                    work.DtWorkComp = (DateTime)row["DT_WORKCOMP"];
                    work.DT_WASH_START = (DateTime?)getNullable("DT_WASHST");
                    work.odrStatus = row["ODR_STATUS"].ToString();
                    work.washEndTime = (DateTime?)getNullable("DT_WASHED");
                    work.wipeStartTime = (DateTime?)getNullable("DT_WIPEST");
                    work.wipeEndTime = (DateTime?)getNullable("DT_WIPEED");
                    work.setExpressTime = (DateTime?)getNullable("DT_SETEXPR");
                    work.DtDisabled = (DateTime?)getNullable("DT_DISABLED");
                    work.FlRestore = row["FL_RESTORE"].ToString();

                    var wCstmr = new WashCustomerInfo();
                    wCstmr.CdRtt = (decimal?)getNullable("CD_RTT");
                    wCstmr.CdWashStat = row["CD_STATUS"].ToString().Substring(0, 2);
                    wCstmr.CdWipeStat = row["CD_STATUS"].ToString().Substring(2, 2);
                    switch (row["CD_STATUS"].ToString())
                    {
                        case L3Constant.DB.CD_WASHSTAT.WAIT + L3Constant.DB.CD_WIPESTAT.WAIT:
                            wCstmr.MjStatus = "着工待ち";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.WORKING + L3Constant.DB.CD_WIPESTAT.WAIT:
                            wCstmr.MjStatus = "洗車中";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WASH_IN;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.COMPLETE + L3Constant.DB.CD_WIPESTAT.WAIT:
                            wCstmr.MjStatus = "洗車完了";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WASH_COMP;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.COMPLETE + L3Constant.DB.CD_WIPESTAT.WORKING:
                            wCstmr.MjStatus = "拭き上げ中";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WIPE_IN;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.COMPLETE + L3Constant.DB.CD_WIPESTAT.COMPLETE:
                            wCstmr.MjStatus = "完了";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WIPE_COMP;
                            break;
                        default:
                            wCstmr.MjStatus = "";
                            wCstmr.CdStatus = "";
                            break;
                    }
                    wCstmr.KnOkyakume = row["KN_OKYAKUME"].ToString();
                    wCstmr.KnOkyakuse = row["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyosei = row["KN_SIYOSEI"].ToString();
                    wCstmr.KnSiyomei = row["KN_SIYOMEI"].ToString();
                    wCstmr.knSiyosya = row["KJ_OKYAKUM"].ToString();              // お客様名
                    wCstmr.MjSyasyu = row["MJ_SYASYU"].ToString();
                    wCstmr.kjRikusim = row["KJ_RIKUSIM"].ToString();              // 登録ＮＯ陸支名称
                    wCstmr.kbNosyasyu = row["KB_NOSYASYU"].ToString();            // 登録ＮＯ車種区分
                    wCstmr.cdNogyotai = row["CD_NOGYOTAI"].ToString();            // 登録ＮＯ業態コード

                    wCstmr.mjSensya = row["MJ_SENSYA"].ToString();                // 洗車名称
                    wCstmr.kbMatigaisyutsu = row["KB_UMATIGAISYUTU"].ToString();  // 受付時待ち外出区分
                    wCstmr.ddUModori = row["DD_UMODORI"].ToString();              // 受付時戻り時間日付
                    wCstmr.tmUModori = row["TM_UMODORI"].ToString();              // 受付時戻り時間日付

                    wCstmr.mjMatigaisyutsu = row["MJ_MATIGAISYUTSU"].ToString();  // 待ち外出区分名称

                    wCstmr.ddHikiYotei = row["DD_HKYOTEI"].ToString();            // 引き渡し日
                    wCstmr.tmHikiYotei = row["TM_HKYOTEI"].ToString();            // 引き渡し時間

                    wCstmr.MjColor = row["MJ_COLOR"].ToString();
                    wCstmr.NoNoseiri = row["NO_NOSEIRI"].ToString();
                    wCstmr.FgRyuui = row["MJ_RYUUI"].ToString();
                    wCstmr.MjSntagyme = row["MJ_SNTAGYME"].ToString();

                    wCstmr.FgSeiso = row["FG_SEISO"].ToString();
                    wCstmr.FgService = row["FG_SERVICE"].ToString();
                    wCstmr.FgExpress = row["FG_EXPRESS"].ToString();
                    wCstmr.kentiTime = (DateTime?)getNullable("DT_KENTI");
                    wCstmr.uketsukeTime = (DateTime?)getNullable("DT_UKETSIKE");
                    wCstmr.workActStartTime = (DateTime?)getNullable("DT_WASHST");
                    wCstmr.workActEndTime = (DateTime?)getNullable("DT_WIPEED");
                    wCstmr.mjMokuteki = row["MJ_UMOKUTEKI"].ToString();
                    wCstmr.noWorkact = row["NO_WORKACT"].ToString();
                    wCstmr.maintStartTime = (DateTime?)getNullable("DT_MAINTST");
                    wCstmr.maintEndTime = (DateTime?)getNullable("DT_MAINTED");
                    wCstmr.washStartTime = (DateTime?)getNullable("DT_WASHST");
                    
                    work.CstmrInfo = wCstmr;
                    dtoList.Add(work);
                }

                return dtoList;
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
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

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

                var Common = new List<WashHourMasterDTO>();
                var target = new List<WashHourMasterDTO>();
                Fill(dt, cmd);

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
        }

        /// <summary>
        /// 洗車予約が既にあるか確認する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku">
        /// <param name="rttId"></param>
        /// <returns></returns>
        public int GetWashVehicleIsPlan(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine("-- 洗車計画対象が存在するか確認(AC9L30914) --");
                sb.AppendLine(" SELECT COUNT(1) AS CNT         ");
                sb.AppendLine("   FROM TVWL315T                ");
                sb.AppendLine("  WHERE CD_KAISYA  = :CD_KAISYA ");
                sb.AppendLine("    AND CD_TENPO   = :CD_TENPO  ");
                sb.AppendLine("    AND KB_DELETE  = :KB_DELETE ");
                sb.AppendLine("    AND DT_DISABLED IS NULL     ");
                if (cdYoyaku.HasValue)
                {
                    sb.AppendLine("    AND CD_YOYAKU  = :CD_YOYAKU ");
                    cmd.Add(":CD_YOYAKU", cdYoyaku);
                }
                if (rttId.HasValue)
                {
                    sb.AppendLine("    AND CD_RTT  = :CD_RTT ");
                    cmd.Add(":CD_RTT", rttId);
                }

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.CommandText = sb.ToString();
                this.Fill(dt, cmd);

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
        public int UpdateReservCancelVehicleStatus(string kaisyaCd, string tenpoCd, string div, decimal cdVcl, decimal? rttId, string washPlan, int? no_wash)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" -- 車両ステータスの洗車計画を登録/削除する(AC9L30914) --");
                sb.AppendLine(" UPDATE TVWL306T                   ");
                sb.AppendLine("    SET DD_WASHPLAN = :DD_WASHPLAN ");
                sb.AppendLine("      , NO_WASH    = :NO_WASH      ");
                sb.AppendLine("      , DT_KOSIN   = SYSTIMESTAMP  ");
                sb.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA    ");
                sb.AppendLine("      , CD_KSNKINO = :CD_KSNKINO   ");
                sb.AppendLine("  WHERE CD_KAISYA  = :CD_KAISYA    ");
                sb.AppendLine("    AND CD_VCL     = :CD_VCL       ");
                if (rttId.HasValue)
                {
                    sb.AppendLine("    AND CD_RTT     = :CD_RTT       ");
                    cmd.Add(":CD_RTT", rttId.Value);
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


                int count = ExecuteNonQuery(cmd);
                return count;
            }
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
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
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

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 車両作業実績の洗車計画を削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="div">1:登録、2:削除</param>
        /// <param name="cdVcl"></param>
        /// <param name="washPlan"></param>
        /// <param name="no_wash"></param>
        /// <returns></returns>
        public int UpdateReservCancelWorkActual(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal cdYoyaku)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" -- 車両作業実績の洗車計画を削除する(AC9L30914) --");
                sb.AppendLine(" UPDATE TVWL313T                   ");
                sb.AppendLine("    SET DD_WASHPLAN = :DD_WASHPLAN ");
                sb.AppendLine("      , NO_WASH     = :NO_WASH     ");
                sb.AppendLine("      , DT_KOSIN    = SYSTIMESTAMP ");
                sb.AppendLine("      , CD_KSNSYA   = :CD_KSNSYA   ");
                sb.AppendLine("      , CD_KSNKINO  = :CD_KSNKINO  ");
                sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA   ");
                sb.AppendLine("    AND CD_VCL      = :CD_VCL      ");
                sb.AppendLine("    AND CD_YOYAKU   = :CD_YOYAKU   ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.Add(":CD_YOYAKU", cdYoyaku);
                cmd.Add(":DD_WASHPLAN", DBNull.Value);
                cmd.Add(":NO_WASH", DBNull.Value);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        #endregion

        /// <summary>
        /// 車両から既存予約を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public TVWL315T_DTO GetWashNo(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 洗車予約取得(AC9L30414) --");
                sb.AppendLine(" SELECT DD_WASHPLAN                ");
                sb.AppendLine("      , NO_WASH                    ");
                sb.AppendLine("      , DT_WORKCOMP                ");
                sb.AppendLine("   FROM TVWL315T                   ");
                sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA   ");
                sb.AppendLine("    AND CD_TENPO    = :CD_TENPO    ");
                sb.AppendLine("    AND CD_VCL      = :CD_VCL      ");
                if (cdYoyaku.HasValue)
                    sb.AppendLine("    AND CD_YOYAKU   = :CD_YOYAKU ");
                if (rttId.HasValue)
                    sb.AppendLine("    AND CD_RTT      = :CD_RTT    ");
                sb.AppendLine("    AND KB_DELETE   = :notDel    ");
                sb.AppendLine("    AND DT_DISABLED IS NULL      ");

                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_VCL", cdVcl);
                if (cdYoyaku.HasValue)
                    cmd.Add(":CD_YOYAKU", cdYoyaku);
                if (rttId.HasValue)
                    cmd.Add(":CD_RTT", rttId);
                cmd.Add(":notDel", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.CommandText = sb.ToString();
                Fill(dt, cmd);

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0] == DBNull.Value)
                    {
                        return null;
                    }
                    else
                    {
                        var dto = new TVWL315T_DTO();
                        dto.DdWashPlan = dt.Rows[0]["DD_WASHPLAN"].ToString();
                        dto.NoWash = (int)(decimal)dt.Rows[0]["NO_WASH"];
                        dto.DtWorkComp = (DateTime)dt.Rows[0]["DT_WORKCOMP"];
                        return dto;
                    }
                }

                return null;
            }
        }

        /// <summary>
        /// 車両ステータス取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public TVWL306TDTO GetVehicleStatus(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 車両ステータス取得(AC9L30414) ");
                sb.AppendLine(" SELECT CD_VCL                   ");
                sb.AppendLine("      , CD_RTT                   ");
                //sb.AppendLine("      , CD_STTSWORK              ");
                sb.AppendLine("      , CD_KAISYA                ");
                sb.AppendLine("      , CD_VCL                   ");
                sb.AppendLine("      , CD_TENPO                 ");
                sb.AppendLine("      , CD_RTT                   ");
                sb.AppendLine("      , CD_PAREA                 ");
                //sb.AppendLine("      , CD_STTSWORK              ");
                sb.AppendLine("      , KB_KAISOST               ");
                sb.AppendLine("      , CD_PANOUSYA              ");
                sb.AppendLine("      , DT_DELIVERY              ");
                sb.AppendLine("      , DT_KSIJI                 ");
                sb.AppendLine("      , CD_ORGPAREA              ");
                sb.AppendLine("      , CD_DSTPAREA              ");
                sb.AppendLine("      , CD_KASYAIN               ");
                sb.AppendLine("      , KB_SMBLINK               ");
                sb.AppendLine("      , NO_WORKACT               ");
                sb.AppendLine("      , DD_WASHPLAN              ");
                sb.AppendLine("      , NO_WASH                  ");
                sb.AppendLine("   FROM TVWL306T                 ");
                sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA ");
                sb.AppendLine("    AND CD_TENPO    = :CD_TENPO  ");
                sb.AppendLine("    AND CD_VCL      = :CD_VCL    ");
                if (rttId.HasValue)
                {
                    sb.AppendLine("    AND CD_RTT      = :CD_RTT    ");
                    cmd.Add(":CD_RTT", rttId);
                }
                
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.CommandText = sb.ToString();
                Fill(dt, cmd);

                if (dt.Rows.Count > 0)
                {
                    var dto = new TVWL306TDTO();
                    CommonUtil.SetDTOValueFromDataTable(dto, dt);
                    return dto;
                }

                return null;
            }
        }
    }
}
