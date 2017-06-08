using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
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
                sb.AppendLine("  CD_UMOKUTEKI,");
                sb.AppendLine("  KB_UMATIGAISYUTU,");
                sb.AppendLine("  CD_VCL,");
                sb.AppendLine("  DD_SGYOED,");
                sb.AppendLine("  TM_SGYOED");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL240V");
                sb.AppendLine("WHERE");
                sb.AppendLine("      CD_RTT = :CD_RTT");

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

        ///// <summary>
        ///// 現在の作業実績番号を取得する
        ///// </summary>
        ///// <param name="kaisyaCd"></param>
        ///// <param name="cdVcl"></param>
        ///// <returns></returns>
        //public int? GetNowWorkActNo(string kaisyaCd, decimal cdVcl)
        //{
        //    var sb = new StringBuilder();
        //    sb.AppendLine(" --現在の作業実績番号を取得する(AC9L30914)  ");
        //    sb.AppendLine(" SELECT NO_WORKACT                          ");
        //    sb.AppendLine("   FROM TVWL306T                            ");
        //    sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA              ");
        //    sb.AppendLine("    AND CD_VCL    = :CD_VCL                 ");

        //    using (DbCommand cmd = Connection.CreateCommand())
        //    using (var dt = new DataTable())
        //    {
        //        cmd.CommandText = sb.ToString();
        //        cmd.Add(":CD_KAISYA", kaisyaCd);
        //        cmd.Add(":CD_VCL", cdVcl);

        //        Fill(dt, cmd);
        //        if (dt.Rows.Count > 0)
        //        {
        //            if (dt.Rows[0][0] == DBNull.Value)
        //            {
        //                return null;
        //            }
        //            else
        //            {
        //                return int.Parse(dt.Rows[0][0].ToString());
        //            }
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //}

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
            sql.AppendLine("      , :DT_SETEXPR ) ");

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
        /// <returns></returns>
        public int UpdateCarWashWipeUpRtt(string cdKaisya, string cdTenpo, decimal cdVcl, decimal rtt, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService)
        {
            return UpdateCarWashWipeUp(cdKaisya, cdTenpo, cdVcl, rtt, null, null, cdStatusDB, cdSyain, statusFlg, cdStatus, isService);
        }
        public int UpdateCarWashWipeUpPlan(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int? washNo, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService) 
        { 
            return UpdateCarWashWipeUp( cdKaisya,  cdTenpo,  cdVcl, null, washPlan, washNo, cdStatusDB, cdSyain, statusFlg, cdStatus, isService);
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
        private int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rtt, string washPlan, int? washNo, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService)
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
                switch (statusFlg)
                {
                    case VEHICLE_WASH:     /* 洗車の実績登録 */
                        sb.AppendLine("   AND ( CD_WASHSYAIN IS NULL OR CD_WASHSYAIN = :CD_SYAIN)");
                        break;
                    case VEHICLE_WIPE:     /* 拭上の実績登録 */
                        sb.AppendLine("   AND ( CD_WIPESYAIN IS NULL OR CD_WIPESYAIN = :CD_SYAIN)");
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
        /// 洗車計画リストを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddWashPlan">洗車計画日</param>
        /// <returns></returns>
        public List<WashInfoDTO> SelectCarWashList(string cdKaisya, string cdTenpo, string ddWashPlan)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" SELECT L315T.DD_WASHPLAN,   ");
            sb.AppendLine("        L315T.NO_WASH,   ");
            sb.AppendLine("        L315T.CD_VCL,   ");
            sb.AppendLine("        L315T.CD_YOYAKU,   ");
            sb.AppendLine("        L315T.CD_RTT,   ");
            sb.AppendLine("        L315T.KB_RESERV,   ");
            sb.AppendLine("        L315T.KB_LINK,   ");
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
            sb.AppendLine("    AND (L313T.CD_WIPESTAT IN (:WIPE_WAIT, :WIPE_IN) OR L313T.CD_WIPESTAT IS NULL) ");

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":WIPE_WAIT", L3Constant.DB.CD_WIPESTAT.WAIT);
                cmd.Add(":WIPE_IN", L3Constant.DB.CD_WIPESTAT.WORKING);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);

                Fill(dt, cmd);
                var dto = new List<WashInfoDTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }

        #endregion

        #region 洗車/拭上リスト取得 アンドン取得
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
            //sb.AppendLine("          /*【無料洗車待ち（単数来店目的）】*/                                                                             ");
            sb.AppendLine("   SELECT SUM(CASE WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT            -- 洗車ステータスが「洗車待ち」                     ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_OMOTENASHI               -- おもてなしにて洗車予約作成                       ");
            sb.AppendLine("                   AND L240V.CD_UKEST   IN (:CD_UKEST , :CD_TAITEN)      -- 受付完了 OR 退店                                 ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI <= 1  THEN 1                   -- 単数来店目的                                     ");
            sb.AppendLine("                   ELSE 0 END) AS WAIT_OMOTENASHI                                                                            ");
            //sb.AppendLine("          /*【整備洗車待ち（単数来店目的）】*/                                                                             ");
            //sb.AppendLine("                 /* 来店済 */                                                                                              ");
            sb.AppendLine("        , SUM(CASE WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT            --洗車ステータスが「洗車待ち」                      ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                      --整備洗車                                          ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI <= 1  THEN 1                   --単数来店目的                                      ");
            //sb.AppendLine("                 /* 未来店・作業未着手 */                                                                                  ");
            sb.AppendLine("                   WHEN L313T.CD_WASHSTAT IS NULL                        --洗車ステータスがNULL                              ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                      --整備洗車                                          ");
            sb.AppendLine("                   AND YOYAKU.NO_UMOKUTEKI <= 1  THEN 1                  --単数来店目的                                      ");
            //sb.AppendLine("               　/* 未来店・洗車待ち */                                                                                    ");
            sb.AppendLine("                   WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT            --洗車ステータスがNULL                              ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                      --整備洗車                                          ");
            sb.AppendLine("                   AND YOYAKU.NO_UMOKUTEKI <= 1  THEN 1                  --単数来店目的                                      ");
            sb.AppendLine("                   ELSE 0 END) AS WAIT_SMB                                                                                   ");
            //sb.AppendLine("          /*【無料洗車待ち（複数来店目的）】*/                                                                             ");
            sb.AppendLine("        , SUM(CASE WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT            -- 洗車ステータスが「洗車待ち」                     ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_OMOTENASHI               -- おもてなしにて洗車予約作成                       ");
            sb.AppendLine("                   AND L240V.CD_UKEST   IN (:CD_UKEST , :CD_TAITEN)      -- 受付完了 OR 退店                                 ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI > 1  THEN 1                    -- 複数来店目的                                     ");
            sb.AppendLine("                   ELSE 0 END) AS WAIT_OMOTENASHI_MULTI                                                                      ");
            //sb.AppendLine("          /*【整備洗車待ち（単数来店目的）】*/                                                                             ");
            //sb.AppendLine("                 /* 来店済 */                                                                                              ");
            sb.AppendLine("        , SUM(CASE WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT            --洗車ステータスが「洗車待ち」                      ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                      --整備洗車                                          ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI > 1  THEN 1                    --複数来店目的                                      ");
            //sb.AppendLine("                 /* 未来店・作業未着手 */                                                                                  ");
            sb.AppendLine("                   WHEN L313T.CD_WASHSTAT IS NULL                        --洗車ステータスがNULL                              ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                      --整備洗車                                          ");
            sb.AppendLine("                   AND YOYAKU.NO_UMOKUTEKI > 1  THEN 1                   --複数来店目的                                      ");
            //sb.AppendLine("                 /* 未来店・洗車待ち */                                                                                    ");
            sb.AppendLine("                   WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT            --洗車ステータスが「洗車待ち」                      ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                      --整備洗車                                          ");
            sb.AppendLine("                   AND YOYAKU.NO_UMOKUTEKI > 1  THEN 1                   --複数来店目的                                      ");
            sb.AppendLine("                   ELSE 0 END) AS WAIT_SMB_MULTI                                     --                                      ");
            //sb.AppendLine("          /*【無料洗車完了（単数来店目的）】*/                                                                             ");
            sb.AppendLine("        , SUM(CASE WHEN L313T.CD_WIPESTAT = :CD_WIPESTAT_COMP                        -- 洗車ステータスが「拭上完了」         ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_OMOTENASHI                           -- おもてなしにて洗車予約作成           ");
            sb.AppendLine("                   AND L240V.CD_UKEST   IN (:CD_UKEST , :CD_TAITEN)                  -- 受付完了 or 退店                     ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI <= 1  THEN 1                               -- 単数来店目的数                       ");
            sb.AppendLine("                   ELSE 0 END) AS COMP_OMOTENASHI                                                                            ");
            //sb.AppendLine("          /*【整備洗車完了（単数来店目的）】*/                                                                             ");
            //sb.AppendLine("                 /* 来店済 */                                                                                              ");
            sb.AppendLine("        , SUM(CASE WHEN L313T.CD_WIPESTAT = :CD_WIPESTAT_COMP                        -- 洗車ステータスが「拭上完了」         ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                                  -- SMBにて洗車予約作成                  ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI <= 1  THEN 1                               -- 単数来店目的                         ");
            //sb.AppendLine("               　/* 未来店 */                                                                                              ");
            sb.AppendLine("                   WHEN L313T.CD_WIPESTAT = :CD_WIPESTAT_COMP                        -- 洗車ステータスが「拭上完了」         ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                                  -- SMBにて洗車予約作成                  ");
            sb.AppendLine("                   AND L240V.CD_RTT IS NULL                                          -- 未来店                               ");
            sb.AppendLine("                   AND YOYAKU.NO_UMOKUTEKI <= 1  THEN 1                              -- 単数来店目的                         ");
            sb.AppendLine("                   ELSE 0 END) AS COMP_SMB                                                                                   ");
            //sb.AppendLine("          /*【無料洗車完了（複数来店目的）】*/                                                                             ");
            sb.AppendLine("        , SUM(CASE WHEN L313T.CD_WIPESTAT = :CD_WIPESTAT_COMP                        -- 洗車ステータスが「拭上完了」         ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_OMOTENASHI                           -- おもてなしにて洗車予約作成           ");
            sb.AppendLine("                   AND L240V.CD_UKEST   IN (:CD_UKEST , :CD_TAITEN)                  -- 受付完了 or 退店                     ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI > 1  THEN 1                                -- 複数来店目的数                       ");
            sb.AppendLine("                   ELSE 0 END) AS COMP_OMOTENASHI_MULTI                                                                      ");
            //sb.AppendLine("          /*【整備洗車完了（複数来店目的）】*/                                                                             ");
            //sb.AppendLine("                 /* 来店済 */                                                                                              ");
            sb.AppendLine("        , SUM(CASE WHEN L313T.CD_WIPESTAT = :CD_WIPESTAT_COMP                        --洗車ステータスが「拭上完了」          ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                                  --SMBにて洗車予約作成                   ");
            sb.AppendLine("                   AND L240V.NO_UMOKUTEKI > 1  THEN 1                                --単数来店目的                          ");
            //sb.AppendLine("                 /* 未来店 */                                                                                              ");
            sb.AppendLine("                   WHEN L313T.CD_WIPESTAT = :CD_WIPESTAT_COMP                        --洗車ステータスが「拭上完了」          ");
            sb.AppendLine("                   AND L315T.KB_LINK = :KB_LINK_SMB                                  --SMBにて洗車予約作成                   ");
            sb.AppendLine("                   AND L240V.CD_RTT IS NULL                                          --未来店                                ");
            sb.AppendLine("                   AND YOYAKU.NO_UMOKUTEKI > 1  THEN 1                               --複数来店目的                          ");
            sb.AppendLine("                   ELSE 0 END) AS COMP_SMB_MULTI                                                                             ");
            sb.AppendLine("     FROM TVWL315T L315T                                                                                                     ");
            sb.AppendLine("     LEFT JOIN TVWL313T L313T                                                                                                ");
            sb.AppendLine("            ON L315T.CD_KAISYA   = L313T.CD_KAISYA                                                                           ");
            sb.AppendLine("           AND L315T.CD_TENPO    = L313T.CD_TENPO                                                                            ");
            sb.AppendLine("           AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                                                         ");
            sb.AppendLine("           AND L315T.NO_WASH     = L313T.NO_WASH                                                                             ");
            sb.AppendLine("     LEFT JOIN TVWL240V L240V                                                                                                ");
            sb.AppendLine("            ON L315T.CD_RTT    = L240V.CD_RTT                                                                                ");
            sb.AppendLine("           AND L315T.CD_KAISYA = L240V.CD_KAISYA                                                                             ");
            sb.AppendLine("           AND L315T.CD_TENPO  = L240V.CD_TENPO                                                                              ");
            sb.AppendLine("     LEFT JOIN (                                                                         --予約テーブルより来店目的数を算出  ");
            sb.AppendLine("                 SELECT CD_YOYAKU, YOYAKU_WORK.CNT NO_UMOKUTEKI                                                              ");
            sb.AppendLine("                   FROM TVWL101T L101T                                                                                       ");
            sb.AppendLine("                  INNER JOIN                                                                                                 ");
            sb.AppendLine("                        (                                                                                                    ");
            sb.AppendLine("                           SELECT L101T.CD_KAISYA, L101T.CD_TENPO, L101T.DT_YOYAKU,                                          ");
            sb.AppendLine("                                  L101T.TM_YOTEI, L101T.CD_VCL, L101T.CD_CSTMR, COUNT(1) CNT                                 ");
            sb.AppendLine("                             FROM TVWL101T L101T                                                                             ");
            sb.AppendLine("                            WHERE L101T.CD_KAISYA = :CD_KAISYA                                                               ");
            sb.AppendLine("                              AND L101T.CD_TENPO  = :CD_TENPO                                                                ");
            sb.AppendLine("                            GROUP BY L101T.CD_KAISYA, L101T.CD_TENPO, L101T.DT_YOYAKU,                                       ");
            sb.AppendLine("                                     L101T.TM_YOTEI, L101T.CD_VCL, L101T.CD_CSTMR                                            ");
            sb.AppendLine("                        ) YOYAKU_WORK                                                                                        ");
            sb.AppendLine("                     ON L101T.CD_KAISYA = YOYAKU_WORK.CD_KAISYA                                                              ");
            sb.AppendLine("                    AND L101T.CD_TENPO  = YOYAKU_WORK.CD_TENPO                                                               ");
            sb.AppendLine("                    AND L101T.DT_YOYAKU = YOYAKU_WORK.DT_YOYAKU                                                              ");
            sb.AppendLine("                    AND L101T.TM_YOTEI  = YOYAKU_WORK.TM_YOTEI                                                               ");
            sb.AppendLine("                    AND L101T.CD_VCL    = YOYAKU_WORK.CD_VCL                                                                 ");
            sb.AppendLine("                    AND L101T.CD_CSTMR  = YOYAKU_WORK.CD_CSTMR                                                               ");
            sb.AppendLine("              ) YOYAKU                                                                                                       ");
            sb.AppendLine("       ON L315T.CD_YOYAKU = YOYAKU.CD_YOYAKU                                                                                 ");
            sb.AppendLine("    WHERE L315T.CD_KAISYA   = :CD_KAISYA                                                                                     ");
            sb.AppendLine("      AND L315T.CD_TENPO    = :CD_TENPO                                                                                      ");
            sb.AppendLine("      AND L315T.DD_WASHPLAN = :DD_WASHPLAN                                                                                   ");
            sb.AppendLine("      AND L315T.KB_DELETE   = :KB_DELETE                                                                                     ");
            sb.AppendLine("      AND ((L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR                                                                         ");
            sb.AppendLine("            L313T.CD_WIPESTAT = :CD_WIPESTAT_COMP OR                                                                         ");
            sb.AppendLine("            L313T.CD_WASHSTAT IS NULL AND L315T.KB_LINK = :KB_LINK_SMB ) OR                                                  ");
            sb.AppendLine("           L240V.CD_UKEST IN (:CD_UKEST , :CD_TAITEN))                                                                       ");
            sb.AppendLine("    GROUP BY L315T.CD_KAISYA , L315T.CD_TENPO                                                                                ");
            sb.AppendLine(" ");
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":DD_WASHPLAN", ddTarget);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_UKEST", L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE);
                cmd.Add(":CD_TAITEN", L3Constant.DB_L2.CD_UKEST.CD_TAITEN);
                cmd.Add(":KB_LINK_OMOTENASHI", L3Constant.DB.KB_LINK.OMOTENASHI);
                cmd.Add(":KB_LINK_SMB", L3Constant.DB.KB_LINK.SMB);

                cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WIPESTAT_COMP", L3Constant.DB.CD_WIPESTAT.COMPLETE);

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
        /// <returns></returns>
        public List<WashInfoDTO> GetWashInfoListAW(string kaisyaCd, string tenpoCd, string targetDate, string syainCd, string kbTanmatsu)
        {
            var sb = new StringBuilder();
            sb.AppendLine("-- 洗車計画日に該当する洗車待ちの車両リスト取得(IC9L30907)              ");
            sb.AppendLine(" SELECT                                                                          ");
            sb.AppendLine("   L315T.DD_WASHPLAN,  -- 01.洗車計画日                                          ");
            sb.AppendLine("   L315T.NO_WASH,      -- 02.洗車No                                              ");
            sb.AppendLine("   L315T.CD_VCL,       -- 03.車両ID                                              ");
            sb.AppendLine("   L315T.CD_YOYAKU,    -- 04.予約ID                                              ");
            sb.AppendLine("   L315T.CD_RTT,       -- 05.来店通知ID                                          ");
            sb.AppendLine("   L315T.KB_RESERV,    -- 06.予約区分                                            ");
            sb.AppendLine("   L315T.KB_LINK,      -- 07.連携区分                                            ");
            sb.AppendLine("   L315T.DT_WORKCOMP,  -- 08.作業完了予定時間                                    ");
            sb.AppendLine("   L313T.CD_WASHSTAT,  -- 09.作業ステータス                                      ");
            sb.AppendLine("   L240V.KN_OKYAKUSE,  -- 10.お客様姓                                            ");
            sb.AppendLine("   L240V.KN_OKYAKUME,  -- 11.お客様名                                            ");
            sb.AppendLine("   L240V.KN_SIYOSEI,   -- 12.使用者姓                                            ");
            sb.AppendLine("   L240V.KN_SIYOMEI,   -- 13.使用者名                                            ");
            sb.AppendLine("   L240V.KJ_SIYOM,     -- 14.使用者姓名         (追加)                           ");
            sb.AppendLine("   L240V.DT_KENTI,     -- 15.検知時間           (追加)                           ");
            sb.AppendLine("   L240V.DD_SGYOED,    -- 16.作業完了時間                                        ");
            sb.AppendLine("   L240V.TM_SGYOED,    -- 17.作業完了時間                                        ");
            sb.AppendLine("   L313T.DT_WASHST,    -- 18.作業開始実績時間   (追加)                           ");
            sb.AppendLine("   L240V.MJ_SYASYU,    -- 19.車種                                                ");
            sb.AppendLine("   L240V.MJ_COLOR,     -- 20.車色                                                ");
            sb.AppendLine("   L240V.KJ_RIKUSIM,   -- 21.登録ＮＯ陸支名称   (追加)                           ");
            sb.AppendLine("   L240V.KB_NOSYASYU,  -- 22.登録ＮＯ車種区分   (追加)                           ");
            sb.AppendLine("   L240V.CD_NOGYOTAI,  -- 23.登録ＮＯ業態コード (追加)                           ");
            sb.AppendLine("   L240V.NO_NOSEIRI,   -- 24.車番                                                ");
            sb.AppendLine("   L240V.MJ_RYUUI,     -- 25.留意事項                                            "); 
            sb.AppendLine("   L240V.MJ_SNTAGYME,  -- 26.受付時その他ご用命                                  ");
            sb.AppendLine("  CASE WHEN L240V.NO_UMOKUTEKI > 1 THEN 'その他'                                 ");
            sb.AppendLine("       WHEN L315T.KB_LINK = '02'   THEN '無洗'                                   ");
            sb.AppendLine("  ELSE '整備' END MJ_SENSYA, -- 27.洗車ステータス                                ");
            sb.AppendLine("   L240V.DD_HKYOTEI,   -- 28.引渡予定日         (追加)                           ");
            sb.AppendLine("   L240V.TM_HKYOTEI,   -- 29.引渡予定時間       (追加)                           ");
            sb.AppendLine("   CASE WHEN L315T.KB_LINK = :LINK_SMB -- 01:SMB                                 ");
            sb.AppendLine("     THEN MJ_NYUSYUKKO   -- 入出庫区分名称                                       ");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_WAIT  -- 1:待ち      ");
            sb.AppendLine("     THEN '待ち'                                                                 ");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_OUT   -- 2:外出      ");
            sb.AppendLine("     THEN '外出' ELSE '' END END END MJ_UMATIGAISYUTU,  -- 待ち外出区分名称      ");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :CLEANING -- 21:洗車(車内清掃)                 ");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SEISO,  -- 31.室内清掃のみフラグ                    ");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :SERVICE OR        -- 10:サービス              ");
            sb.AppendLine("             L240V.CD_UMOKUTEKI = :SERVICE_INTERRUPT -- 40:サービス飛込          ");
            sb.AppendLine("        THEN '1' ELSE '' END FG_SERVICE,                -- 32.サービス判断フラグ ");
            sb.AppendLine("   CASE WHEN L315T.DT_SETEXPR IS NOT NULL            -- 33.特急車フラグ          ");
            sb.AppendLine("        THEN L315T.DT_SETEXPR ELSE NULL END FG_EXPRESS,   --   (追加)            ");
            sb.AppendLine("   CASE WHEN L313T.CD_WASHSTAT =  '10'      -- 34.ソート条件作成                 ");
            sb.AppendLine("        THEN 1  ELSE 2 END ODR_STATUS,      -- (追加)                            ");
            sb.AppendLine("   L240V.CD_NYUSYUKKO -- 35.入出庫区分                                           ");
            sb.AppendLine(" FROM                                                                            ");
            sb.AppendLine("   TVWL315T L315T                                                                ");
            sb.AppendLine(" LEFT JOIN TVWL240V L240V -- 来店通知View                                        ");
            sb.AppendLine("        ON L315T.CD_RTT        = L240V.CD_RTT                                    ");
            sb.AppendLine(" LEFT JOIN TVWL313T L313T  -- 車両作業実績                                       ");
            sb.AppendLine("        ON L315T.CD_KAISYA   = L313T.CD_KAISYA                                   ");
            sb.AppendLine("       AND L315T.CD_TENPO    = L313T.CD_TENPO                                    ");
            sb.AppendLine("       AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                 ");
            sb.AppendLine("       AND L315T.NO_WASH     = L313T.NO_WASH                                     ");
            sb.AppendLine("LEFT JOIN TVWL105M L105M  -- 入出庫区分名称マスタ                                ");
            sb.AppendLine("       ON L240V.CD_KAISYA      = L105M.CD_KAISYA                                 ");
            sb.AppendLine("      AND L240V.CD_TENPO       = L105M.CD_TENPO                                  ");
            sb.AppendLine("      AND L240V.CD_NYUSYUKKO   = L105M.CD_NYUSYUKKO                              ");
            sb.AppendLine(" WHERE                                                                           ");
            sb.AppendLine("       L315T.CD_KAISYA         = :CD_KAISYA                                      ");
            sb.AppendLine("   AND L315T.CD_TENPO          = :CD_TENPO                                       ");
            sb.AppendLine("   AND L315T.DD_WASHPLAN       = :DD_WASHPLAN                                    ");
            sb.AppendLine("   AND L315T.KB_DELETE         = :KB_DELETE   -- 0:使用                          ");
            sb.AppendLine("   AND ( L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT -- 01:待ち                        ");
            sb.AppendLine("        OR ( L313T.CD_WASHSTAT = :CD_WASHSTAT_WORK                               ");
            sb.AppendLine("             AND L313T.CD_WASHSYAIN = :CD_WASHSYAIN ) ) -- 10:作業中             ");
            sb.AppendLine("   AND L315T.CD_RTT IS NOT NULL                                                  ");
            sb.AppendLine("   AND L240V.CD_UKEST IN (:CD_UKEST , :CD_TAITEN  )  -- 30:受付完了 or 60:退店   ");
            //switch (kbTanmatsu)
            //{
            //    case "0":
            //        sb.AppendLine(" ORDER BY L315T.DT_WORKCOMP ASC                                ");
            //        break;
            //    //case "1":
            //    //    sb.AppendLine(" ORDER BY ODR_STATUS,L313T.DT_WASHST, L315T.DT_WORKCOMP ASC    ");
            //    //    break;
            //}
            sb.AppendLine("    UNION                                                                ");
            sb.AppendLine("    SELECT                                                               ");
            sb.AppendLine("     L315T.DD_WASHPLAN,                  -- 01.洗車計画日                ");
            sb.AppendLine("     L315T.NO_WASH,                      -- 02.洗車No                    ");
            sb.AppendLine("     L315T.CD_VCL,                       -- 03.車両ID                    ");
            sb.AppendLine("     L315T.CD_YOYAKU,                    -- 04.予約ID                    ");
            sb.AppendLine("     L315T.CD_RTT,                       -- 05.来店通知ID                ");
            sb.AppendLine("     L315T.KB_RESERV,                    -- 06.予約区分                  ");
            sb.AppendLine("     L315T.KB_LINK,                      -- 07.連携区分                  ");
            sb.AppendLine("     L315T.DT_WORKCOMP,                  -- 08.作業完了予定時間          ");
            sb.AppendLine("     NVL(L313T.CD_WASHSTAT, '01') AS CD_WASHSTAT, -- 09.作業ステータス   ");
            sb.AppendLine("     L101T.KN_OKYAKUSE,                  -- 10.お客様姓                  ");
            sb.AppendLine("     L101T.KN_OKYAKUME,                  -- 11.お客様名                  ");
            sb.AppendLine("     L010T.KN_OKYAKUSE AS KN_SIYOSEI,    -- 12.使用者姓                  ");
            sb.AppendLine("     L010T.KN_OKYAKUME AS KN_SIYOMEI,    -- 13.使用者名                  ");
            sb.AppendLine("     L010T.KJ_OKYAKUM AS KJ_SIYOM,       -- 14.使用者姓名                ");
            sb.AppendLine("     NULL AS DT_KENTI,                   -- 15.検知時間                  ");
            sb.AppendLine("     L101T.DD_SGYOED,                    -- 16.作業完了時間              ");
            sb.AppendLine("     L101T.TM_SGYOED,                    -- 17.作業完了時間              ");
            sb.AppendLine("     L313T.DT_WASHST AS DT_WASHST,       -- 18.作業開始実績時間          ");
            sb.AppendLine("     L101T.MJ_SYAMEI AS MJ_SYASYU,       -- 19.車種                      ");
            sb.AppendLine("     L101T.KJ_COLOR AS MJ_COLOR,         -- 20.車色                      ");
            sb.AppendLine("     L101T.KJ_RIKUSIM,                   -- 21.登録ＮＯ陸支名称          ");
            sb.AppendLine("     L101T.KB_NOSYASYU,                  -- 22.登録ＮＯ車種区分          ");
            sb.AppendLine("     L101T.CD_NOGYOTAID,                 -- 23.登録ＮＯ業態コード        ");
            sb.AppendLine("     L101T.NO_NOSEIRI,                   -- 24.車番                      ");
            sb.AppendLine("     -- 25.留意事項                                                      ");
            sb.AppendLine("     (SELECT                                                             ");
            sb.AppendLine("             LISTAGG(                                                    ");
            sb.AppendLine("                 REPLACE( L012T.MJ_RYUUI, ',', '&#44;' ),                ");
            sb.AppendLine("                 ','                                                     ");
            sb.AppendLine("             ) WITHIN GROUP(                                             ");
            sb.AppendLine("             ORDER BY                                                    ");
            sb.AppendLine("                 L012T.CD_RYUI                                           ");
            sb.AppendLine("             ) MJ_RYUUI                                                  ");
            sb.AppendLine("         FROM                                                            ");
            sb.AppendLine("             TVWL012T L012T                                              ");
            sb.AppendLine("         WHERE                                                           ");
            sb.AppendLine("             L012T.CD_KAISYA = L101T.CD_KAISYA                           ");
            sb.AppendLine("             AND L012T.CD_TENPO = L101T.CD_TENPO                         ");
            sb.AppendLine("             AND L012T.CD_CSTMR = L101T.CD_CSTMR                         ");
            sb.AppendLine("             AND L012T.CD_VCL = L101T.CD_VCL                             ");
            sb.AppendLine("     ) MJ_RYUUI,                                                         ");
            sb.AppendLine("     L242V.MJ_VALUE AS MJ_SNTAGYME,      -- 26.受付時その他ご用命        ");
            sb.AppendLine("     CASE WHEN YOYAKU.NO_UMOKUTEKI > 1 THEN 'その他'                     ");
            sb.AppendLine("             ELSE '整備' END AS MJ_SENSYA,  -- 27.洗車ステータス         ");
            sb.AppendLine("     L101T.DD_HKYOTEI,                   -- 28.引渡予定日                ");
            sb.AppendLine("     L101T.TM_HKYOTEI,                   -- 29.引渡予定時間              ");
            sb.AppendLine("     MJ_NYUSYUKKO AS MJ_UMATIGAISYUTU,   -- 30.待ち外出                  ");
            sb.AppendLine("     '' AS FG_SEISO,                     -- 31.室内清掃のみフラグ        ");
            sb.AppendLine("     '1' AS FG_SERVICE,                  -- 32.サービス判断フラグ        ");
            sb.AppendLine("     -- 33.特急車フラグ                                                  ");
            sb.AppendLine("     CASE                                                                ");
            sb.AppendLine("         WHEN L315T.DT_SETEXPR IS NOT NULL THEN L315T.DT_SETEXPR         ");
            sb.AppendLine("         ELSE NULL                                                       ");
            sb.AppendLine("     END FG_EXPRESS,                                                     ");
            sb.AppendLine("     -- 34.ソート条件作成                                                ");
            sb.AppendLine("     CASE                                                                ");
            sb.AppendLine("         WHEN L313T.CD_WASHSTAT = '10' THEN 1                            ");
            sb.AppendLine("         ELSE 2                                                          ");
            sb.AppendLine("     END ODR_STATUS,                                                     ");
            sb.AppendLine("     L101T.CD_NYUSYUKKO   -- 35.入出庫区分                               ");
            sb.AppendLine("    FROM                                                                 ");
            sb.AppendLine("     TVWL315T L315T                                                      ");
            sb.AppendLine("    LEFT JOIN TVWL101T L101T ON                                          ");
            sb.AppendLine("     L315T.CD_YOYAKU = L101T.CD_YOYAKU                                   ");
            sb.AppendLine("    LEFT JOIN TVWL313T L313T ON                                          ");
            sb.AppendLine("     L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                               ");
            sb.AppendLine("     AND L315T.NO_WASH = L313T.NO_WASH                                   ");
            sb.AppendLine("    LEFT JOIN TVWL242V L242V ON                                          ");
            sb.AppendLine("     L242V.CD_VCL = L315T.CD_VCL                                         ");
            sb.AppendLine("     AND L242V.DT_YOYAKU = L101T.DT_YOYAKU                               ");
            sb.AppendLine("     AND L242V.TM_YOTEI = L101T.TM_YOTEI                                 ");
            sb.AppendLine("    LEFT JOIN TVWL013T L013T ON                                          ");
            sb.AppendLine("     L013T.KB_ZOKUGARA = :KB_ZOKUGARA                                    ");
            sb.AppendLine("     AND L013T.CD_CSTMR = L101T.CD_CSTMR                                 ");
            sb.AppendLine("     AND L013T.CD_VCL = L101T.CD_VCL                                     ");
            sb.AppendLine("    LEFT JOIN TVWL010T L010T ON                                          ");
            sb.AppendLine("     L010T.CD_CSTMR = L013T.CD_CSTMR                                     ");
            sb.AppendLine("    --予約テーブルより来店目的数を算出                                   ");
            sb.AppendLine("    LEFT JOIN (                                                          ");
            sb.AppendLine("             SELECT CD_YOYAKU, YOYAKU_WORK.CNT NO_UMOKUTEKI              ");
            sb.AppendLine("               FROM TVWL101T L101T                                       ");
            sb.AppendLine("              INNER JOIN                                                 ");
            sb.AppendLine("                    (                                                    ");
            sb.AppendLine("                       SELECT L101T.CD_KAISYA                            ");
            sb.AppendLine("                            , L101T.CD_TENPO                             ");
            sb.AppendLine("                            , L101T.DT_YOYAKU                            ");
            sb.AppendLine("                            , L101T.TM_YOTEI                             ");
            sb.AppendLine("                            , L101T.CD_VCL                               ");
            sb.AppendLine("                            , L101T.CD_CSTMR                             ");
            sb.AppendLine("                            , COUNT(1) CNT                               ");
            sb.AppendLine("                         FROM TVWL101T L101T                             ");
            sb.AppendLine("                        WHERE L101T.CD_KAISYA = :CD_KAISYA               ");
            sb.AppendLine("                          AND L101T.CD_TENPO  = :CD_TENPO                ");
            sb.AppendLine("                        GROUP BY L101T.CD_KAISYA                         ");
            sb.AppendLine("                               , L101T.CD_TENPO                          ");
            sb.AppendLine("                               , L101T.DT_YOYAKU                         ");
            sb.AppendLine("                               , L101T.TM_YOTEI                          ");
            sb.AppendLine("                               , L101T.CD_VCL                            ");
            sb.AppendLine("                               , L101T.CD_CSTMR                          ");
            sb.AppendLine("                    ) YOYAKU_WORK                                        ");
            sb.AppendLine("                 ON L101T.CD_KAISYA = YOYAKU_WORK.CD_KAISYA              ");
            sb.AppendLine("                AND L101T.CD_TENPO  = YOYAKU_WORK.CD_TENPO               ");
            sb.AppendLine("                AND L101T.DT_YOYAKU = YOYAKU_WORK.DT_YOYAKU              ");
            sb.AppendLine("                AND L101T.TM_YOTEI  = YOYAKU_WORK.TM_YOTEI               ");
            sb.AppendLine("                AND L101T.CD_VCL    = YOYAKU_WORK.CD_VCL                 ");
            sb.AppendLine("                AND L101T.CD_CSTMR  = YOYAKU_WORK.CD_CSTMR               ");
            sb.AppendLine("          ) YOYAKU                                                       ");
            sb.AppendLine("      ON L315T.CD_YOYAKU = YOYAKU.CD_YOYAKU                              ");
            sb.AppendLine("LEFT JOIN TVWL105M L105M  -- 入出庫区分名称マスタ                        ");
            sb.AppendLine("       ON L101T.CD_KAISYA      = L105M.CD_KAISYA                         ");
            sb.AppendLine("      AND L101T.CD_TENPO       = L105M.CD_TENPO                          ");
            sb.AppendLine("      AND L101T.CD_NYUSYUKKO   = L105M.CD_NYUSYUKKO                      ");
            sb.AppendLine("    WHERE                                                                ");
            sb.AppendLine("     L315T.CD_KAISYA =:CD_KAISYA                                         ");
            sb.AppendLine("     AND L315T.CD_TENPO =:CD_TENPO                                       ");
            sb.AppendLine("     AND L315T.KB_DELETE = :KB_DELETE                                    ");
            sb.AppendLine("     AND L315T.DD_WASHPLAN = :DD_WASHPLAN                                ");
            sb.AppendLine("     AND L315T.CD_RTT IS NULL                                            ");
            sb.AppendLine("     AND L315T.KB_LINK = :KB_LINK                                        ");
            sb.AppendLine("     AND (   L313T.CD_WASHSTAT IN (:CD_WASHSTAT_WAIT, :CD_WASHSTAT_WORK) ");
            sb.AppendLine("          OR L313T.CD_WASHSTAT IS NULL)                                  ");
            sb.AppendLine("     AND L101T.CD_NYUSYUKKO != '15'                                      ");
            sb.AppendLine("     AND L101T.KB_DELETE != '1'                                          ");
  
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
                cmd.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                cmd.Add(":CD_TAITEN", L3Constant.DB_L2.CD_UKEST.CD_TAITEN);
                cmd.Add(":CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":SERVICE_INTERRUPT", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);
                cmd.Add(":KB_LINK", L3Constant.DB.KB_LINK.SMB);
                cmd.Add(":KB_ZOKUGARA", "0");
                cmd.Add(":UMATIGAISYUTU_WAIT", L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT);
                cmd.Add(":UMATIGAISYUTU_OUT", L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT);
                cmd.Add(":LINK_SMB", L3Constant.DB.KB_LINK.SMB);

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                foreach(DataRow row in dt.Rows)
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
                    // 特急車対応  20170420追加
                    if (row["FG_EXPRESS"] != DBNull.Value)
                    {
                        work.setExpressTime = (DateTime)row["FG_EXPRESS"];
                    }
                    var wCstmr = new WashCustomerInfo();
                    wCstmr.CdVcl = work.CdVcl;
                    wCstmr.CdRtt = work.CdRtt;
                    wCstmr.CdWashStat = row["CD_WASHSTAT"].ToString();
                    wCstmr.KnOkyakume = row["KN_OKYAKUME"].ToString();
                    wCstmr.KnOkyakuse = row["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyosei = row["KN_SIYOSEI"].ToString();
                    wCstmr.KnSiyomei = row["KN_SIYOMEI"].ToString();
                    wCstmr.knSiyosya = row["KJ_SIYOM"].ToString();       // 使用者
                    wCstmr.MjSyasyu = row["MJ_SYASYU"].ToString();
                    wCstmr.kjRikusim = row["KJ_RIKUSIM"].ToString();    // 登録ＮＯ陸支名称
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
        /// <returns>洗車並び替え情報</returns>
        public List<WashInfoDTO> GetWipeInfoList(string kaisyaCd, string tenpoCd, string targetDate, string syainCd, string kbTanmatsu)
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
            sb.AppendLine("  L240V.KN_SIYOSEI,   -- 使用者姓                                                        ");
            sb.AppendLine("  L240V.KN_SIYOMEI,   -- 使用者名                                                        ");
            sb.AppendLine("  L240V.KJ_SIYOM,     -- 使用者姓名         (追加)                                       ");
            sb.AppendLine("  L240V.DD_SGYOED,    -- 作業完了時間                                                    ");
            sb.AppendLine("  L313T.DT_WIPEST AS DT_WASHST,    -- 作業開始実績時間   (追加)                          ");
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
            sb.AppendLine("       WHEN L315T.KB_LINK = '02'   THEN '無洗'                                           ");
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
            sb.AppendLine("       THEN L315T.DT_SETEXPR ELSE NULL END FG_EXPRESS  --その他                          ");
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
            sb.AppendLine("  AND (( L313T.CD_WIPESTAT  = :CD_WIPESTAT_WAIT) -- 01:待ち                              ");
            sb.AppendLine("      OR                                                                                 ");
            sb.AppendLine("       (L313T.CD_WIPESTAT      = :CD_WIPESTAT_WORK -- 10:作業中                          ");
            sb.AppendLine("        AND L313T.CD_WIPESYAIN = :CD_WIPESYAIN))   -- 拭上社員コード                     ");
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
            sb.AppendLine("     L010T.KN_OKYAKUSE AS KN_SIYOSEI, 	-- 12.使用者姓                   				");
            sb.AppendLine("     L010T.KN_OKYAKUME AS KN_SIYOMEI, 	-- 13.使用者名                   				");
            sb.AppendLine("     L010T.KJ_OKYAKUM AS KJ_SIYOM, 		-- 14.使用者姓名                 				");
            sb.AppendLine("     L101T.DD_SGYOED, 					-- 作業完了時間                                 ");
            sb.AppendLine("     L313T.DT_WIPEST AS DT_WASHST,  		-- 作業開始実績時間								");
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
            sb.AppendLine("          ELSE '整備'																	");
            sb.AppendLine("     END MJ_SENSYA,				-- 来店目的												");
            sb.AppendLine("     L101T.DD_HKYOTEI, 			-- 引渡予定日  											");
            sb.AppendLine("     L101T.TM_HKYOTEI, 			-- 引渡予定時間											");
            sb.AppendLine("     MJ_NYUSYUKKO AS MJ_UMATIGAISYUTU,   -- 待ち外出                                     ");
            sb.AppendLine("     ''  AS FG_SEISO, 			-- 室内清掃のみフラグ									");
            sb.AppendLine("     '1' AS FG_SERVICE, 			-- サービス判断フラグ									");
            sb.AppendLine("     CASE WHEN L315T.DT_SETEXPR IS NOT NULL        THEN L315T.DT_SETEXPR        			");
            sb.AppendLine("          ELSE NULL																		");
            sb.AppendLine("     END FG_EXPRESS				-- 特急車フラグ											");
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
            sb.AppendLine("                 CD_YOYAKU, YOYAKU_WORK.CNT NO_UMOKUTEKI									");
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
            sb.AppendLine("     LEFT JOIN																			");
            sb.AppendLine("         TVWL313T L313T        -- 車両作業実績                             				");
            sb.AppendLine("     ON  L315T.CD_KAISYA = L313T.CD_KAISYA												");
            sb.AppendLine("     AND L315T.CD_TENPO = L313T.CD_TENPO													");
            sb.AppendLine("     AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN											");
            sb.AppendLine("     AND L315T.NO_WASH = L313T.NO_WASH													");
            sb.AppendLine("LEFT JOIN TVWL105M L105M  -- 入出庫区分名称マスタ                                        ");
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
            sb.AppendLine(" AND (																					");
            sb.AppendLine("         (																				");
            sb.AppendLine("             L313T.CD_WIPESTAT = :CD_WIPESTAT_WAIT        -- 01:待ち            			");
            sb.AppendLine("         )																				");
            sb.AppendLine("     OR  (																				");
            sb.AppendLine("             L313T.CD_WIPESTAT = :CD_WIPESTAT_WORK            -- 10:作業中        		");
            sb.AppendLine("         AND L313T.CD_WIPESYAIN = :CD_WIPESYAIN               -- 拭上社員コード			");
            sb.AppendLine("         )																				");
            sb.AppendLine("     )																					");
            sb.AppendLine(" ");


            switch (kbTanmatsu)
            {
                case "0":
                    sb.AppendLine(" ORDER BY L315T.DT_WORKCOMP ASC                                ");
                    break;
                //case "1":
                //    sb.AppendLine(" ORDER BY ODR_STATUS, L313T.DT_WIPEST, L315T.DT_WORKCOMP ASC   ");
                //    break;
            }
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", targetDate);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_WASHSTAT_COMP", L3Constant.DB.CD_WASHSTAT.COMPLETE);
                cmd.Add(":CD_WIPESTAT_WAIT", L3Constant.DB.CD_WIPESTAT.WAIT);
                cmd.Add(":CD_WIPESTAT_WORK", L3Constant.DB.CD_WIPESTAT.WORKING);
                cmd.Add(":CD_WIPESYAIN", syainCd);
                cmd.Add(":CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":SERVICE_INTERRUPT", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);
                cmd.Add(":KB_LINK", L3Constant.DB.KB_LINK.SMB);
                cmd.Add(":KB_ZOKUGARA", "0");
                cmd.Add(":UMATIGAISYUTU_WAIT", L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT);
                cmd.Add(":UMATIGAISYUTU_OUT", L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT);
                cmd.Add(":LINK_SMB", L3Constant.DB.KB_LINK.SMB);

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    // 洗車リスト並び替え情報
                    var work = new WashInfoDTO();
                    work.DdWashplan = dt.Rows[i]["DD_WASHPLAN"].ToString();
                    work.NoWash = int.Parse(dt.Rows[i]["NO_WASH"].ToString());
                    work.CdVcl = decimal.Parse(dt.Rows[i]["CD_VCL"].ToString());
                    if (dt.Rows[i]["CD_YOYAKU"] != DBNull.Value)
                    {
                        work.CdYoyaku = (decimal?)dt.Rows[i]["CD_YOYAKU"];
                    }
                    if (dt.Rows[i]["CD_RTT"] != DBNull.Value)
                    {
                        work.CdRtt = (decimal?)dt.Rows[i]["CD_RTT"];
                    }
                    work.KbReserv = dt.Rows[i]["KB_RESERV"].ToString();
                    work.DtWorkComp = (DateTime)dt.Rows[i]["DT_WORKCOMP"];
                    if (dt.Rows[i]["DT_WASHST"] != DBNull.Value)
                    {
                        work.DT_WASH_START = (DateTime)dt.Rows[i]["DT_WASHST"];
                    }
                    work.washEndTime = (DateTime)dt.Rows[i]["DT_WASHED"];
                    var wCstmr = new WashCustomerInfo();
                    // 特急車対応 20170420追加
                    if (dt.Rows[i]["FG_EXPRESS"] != DBNull.Value)
                    {
                        work.setExpressTime = (DateTime)dt.Rows[i]["FG_EXPRESS"];
                    }
                    wCstmr.CdVcl = work.CdVcl;
                    if (work.CdRtt != null)
                    {
                        wCstmr.CdRtt = (decimal)work.CdRtt;
                    }
                    wCstmr.CdWashStat = dt.Rows[i]["CD_WASHSTAT"].ToString();
                    wCstmr.KnOkyakume = dt.Rows[i]["KN_OKYAKUME"].ToString();
                    wCstmr.KnOkyakuse = dt.Rows[i]["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyosei = dt.Rows[i]["KN_SIYOSEI"].ToString();
                    wCstmr.KnSiyomei = dt.Rows[i]["KN_SIYOMEI"].ToString();
                    wCstmr.knSiyosya = dt.Rows[i]["KJ_SIYOM"].ToString();       // 使用者

                    wCstmr.MjSyasyu = dt.Rows[i]["MJ_SYASYU"].ToString();
                    wCstmr.kjRikusim = dt.Rows[i]["KJ_RIKUSIM"].ToString();    // 登録ＮＯ陸支名称
                    wCstmr.kbNosyasyu = dt.Rows[i]["KB_NOSYASYU"].ToString();   // 登録ＮＯ車種区分
                    wCstmr.cdNogyotai = dt.Rows[i]["CD_NOGYOTAI"].ToString();   // 登録ＮＯ業態コード

                    wCstmr.mjSensya = dt.Rows[i]["MJ_SENSYA"].ToString();  // 来店目的
                    wCstmr.mjMatigaisyutsu = dt.Rows[i]["MJ_UMATIGAISYUTU"].ToString(); // 入出庫区分名称

                    wCstmr.ddHikiYotei = dt.Rows[i]["DD_HKYOTEI"].ToString();
                    wCstmr.tmHikiYotei = dt.Rows[i]["TM_HKYOTEI"].ToString();

                    wCstmr.MjColor = dt.Rows[i]["MJ_COLOR"].ToString();
                    wCstmr.NoNoseiri = dt.Rows[i]["NO_NOSEIRI"].ToString();
                    wCstmr.FgRyuui = dt.Rows[i]["MJ_RYUUI"].ToString();
                    wCstmr.MjSntagyme = dt.Rows[i]["MJ_SNTAGYME"].ToString();

                    wCstmr.FgSeiso = dt.Rows[i]["FG_SEISO"].ToString();
                    wCstmr.FgService = dt.Rows[i]["FG_SERVICE"].ToString();

                    // 特急車対応 20170420追加
                    if (dt.Rows[i]["FG_EXPRESS"] != DBNull.Value)
                    {
                        wCstmr.FgExpress = "1";
                    }
                    else
                    {
                        wCstmr.FgExpress = "0";
                    }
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
        public List<WashInfoDTO> GetWashInfoList(string kaisyaCd, string tenpoCd, string targetDate, string user = null, string addNumber = null)
        {
            var sb = new StringBuilder();

            sb.AppendLine("(");

            sb.AppendLine("-- 洗車計画日に該当する洗車の車両リスト取得(IC9L30907)              ");
            sb.AppendLine(" SELECT                                                                 ");
            sb.AppendLine("   L315T.DD_WASHPLAN,  -- 洗車計画日                                    ");
            sb.AppendLine("   L315T.NO_WASH,      -- 洗車No                                        ");
            sb.AppendLine("   L315T.CD_VCL,       -- 車両ID                                        ");
            sb.AppendLine("   L315T.CD_YOYAKU,    -- 予約ID                                        ");
            sb.AppendLine("   L315T.CD_RTT,       -- 来店通知ID                                    ");
            sb.AppendLine("   L315T.KB_RESERV,    -- 予約区分                                      ");
            sb.AppendLine("   L315T.KB_LINK,      -- 連携区分                                      ");
            sb.AppendLine("   L315T.DT_WORKCOMP,  -- 作業完了予定時間                              ");
            //sb.AppendLine("   L313T.CD_WASHSTAT,  -- 洗車ステータス                                ");
            //sb.AppendLine("   L313T.CD_WIPESTAT,  -- 拭き上げステータス (追加)                     ");
            sb.AppendLine("   L313T.CD_WASHSTAT||L313T.CD_WIPESTAT CD_STATUS,  -- ステータスコード ");
            sb.AppendLine("   L240V.KN_OKYAKUSE,  -- お客様姓                                      ");
            sb.AppendLine("   L240V.KN_OKYAKUME,  -- お客様名                                      ");
            sb.AppendLine("   L240V.KN_SIYOSEI,   -- 使用者姓                                      ");
            sb.AppendLine("   L240V.KN_SIYOMEI,   -- 使用者名                                      ");
            sb.AppendLine("   L240V.KJ_OKYAKUM,   -- お客さま名漢字                                ");
            sb.AppendLine("   L240V.DD_SGYOED,    -- 作業完了時間                                  ");
            sb.AppendLine("   L240V.TM_SGYOED,    -- 作業完了時間                                  ");
            sb.AppendLine("   L313T.DT_WASHST,    -- 作業開始実績時間                              ");
            sb.AppendLine("   L313T.DT_WIPEED,    -- 拭き上げ終了実績日時                          ");
            sb.AppendLine("   L240V.MJ_SYASYU,    -- 車種                                          ");
            sb.AppendLine("   L240V.MJ_COLOR,     -- 車色                                          ");
            sb.AppendLine("   L240V.KJ_RIKUSIM,   -- 登録ＮＯ陸支名称                              ");
            sb.AppendLine("   L240V.KB_NOSYASYU,  -- 登録ＮＯ車種区分                              ");
            sb.AppendLine("   L240V.CD_NOGYOTAI,  -- 登録ＮＯ業態コード                            ");
            sb.AppendLine("   L240V.NO_NOSEIRI,   -- 車番                                          ");
            sb.AppendLine("   L240V.MJ_RYUUI,     -- 留意事項                                      ");
            sb.AppendLine("   L240V.MJ_UMOKUTEKI, -- 受付時来店目的名称                            ");
            sb.AppendLine("   L240V.MJ_SNTAGYME,  -- 受付時その他ご用命                            ");
            sb.AppendLine("   CASE WHEN L315T.KB_LINK = :LINK_OMOTENASHI                           ");
            sb.AppendLine("     THEN '無洗' ELSE '整備' END MJ_SENSYA,                             ");
            sb.AppendLine("   L240V.DD_HKYOTEI,   -- 引渡予定日                                    ");
            sb.AppendLine("   L240V.TM_HKYOTEI,   -- 引渡予定時間                                  ");

            sb.AppendLine("   CASE WHEN L315T.KB_LINK = :LINK_SMB -- 01:SMB                        ");
            sb.AppendLine("     THEN MJ_NYUSYUKKO   -- 入出庫区分名称                              ");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_WAIT  -- 1:待ち       ");
            sb.AppendLine("     THEN '待ち'                                                        ");
            sb.AppendLine("     ELSE CASE WHEN L240V.KB_UMATIGAISYUTU = :UMATIGAISYUTU_OUT   -- 2:外出       ");
            sb.AppendLine("     THEN '外出' ELSE '' END END END MJ_MATIGAISYUTSU,  -- 待ち外出区分名称       ");

            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :CLEANING -- 21:洗車(車内清掃)        ");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SEISO,  -- 室内清掃のみフラグ              ");
            sb.AppendLine("   CASE WHEN L240V.CD_UMOKUTEKI = :SERVICE OR        -- 10:サービス     ");
            sb.AppendLine("             L240V.CD_UMOKUTEKI = :SERVICE_INTERRUPT -- 40:サービス飛込 ");
            sb.AppendLine("     THEN '1' ELSE '' END FG_SERVICE,                -- サービス判断フラグ ");

            sb.AppendLine("   L240V.DT_KENTI,     -- 検知日時                                      ");
            sb.AppendLine("   L240V.DT_UKETSIKE,  -- 受付日時                                      ");
            sb.AppendLine("   L313T.NO_WORKACT,   -- 作業実績Ｎｏ                                  ");
            sb.AppendLine("   L313T.DT_MAINTST,   -- 整備開始実績日時                              ");
            sb.AppendLine("   L313T.DT_MAINTED,   -- 整備終了実績日時                              ");
            sb.AppendLine("-- L313T.DT_WASHST,    -- 洗車開始実績日時                              ");
            sb.AppendLine("   L313T.DT_WASHED,    -- 洗車終了実績日時                              ");
            sb.AppendLine("   L313T.DT_WIPEST,    -- 拭き上げ開始実績日時                          ");
            sb.AppendLine("-- L313T.DT_WIPEED,    -- 拭き上げ終了実績日時                          ");
            sb.AppendLine("   CASE WHEN L315T.DT_SETEXPR IS NULL                                   ");
            sb.AppendLine("     THEN '' ELSE '1' END FG_EXPRESS,               -- 特急フラグ       ");
            sb.AppendLine("   L315T.DT_SETEXPR,    -- 特急設定時間                                 ");


            sb.AppendLine("   CASE WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_IN   THEN 1 -- 洗車中     ");
            sb.AppendLine("        WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_COMP AND       -- 洗車完～");
            sb.AppendLine("             L313T.CD_WIPESTAT <> :CD_WIPESTAT_COMP   THEN 2 -- 拭上中  ");
            sb.AppendLine("        WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT AND                  ");
            sb.AppendLine("             L315T.DT_SETEXPR IS NOT NULL THEN 3          -- 特急       ");
            sb.AppendLine("        WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT THEN 4 -- 洗車待ち   ");
            sb.AppendLine("        ELSE 5                                            -- 完了       ");
            sb.AppendLine("        END ODR_STATUS                                    -- ソート条件");
            sb.AppendLine(" FROM                                                                   ");
            sb.AppendLine("   TVWL315T L315T                                                       ");
            sb.AppendLine(" LEFT JOIN  TVWL240V L240V -- 来店通知View                              ");
            sb.AppendLine("        ON L315T.CD_RTT        = L240V.CD_RTT                           ");
            sb.AppendLine(" LEFT JOIN TVWL313T L313T  -- 車両作業実績                              ");
            sb.AppendLine("        ON L315T.CD_KAISYA     = L313T.CD_KAISYA                        ");
            sb.AppendLine("       AND L315T.CD_TENPO      = L313T.CD_TENPO                         ");
            sb.AppendLine("       AND L315T.DD_WASHPLAN   = L313T.DD_WASHPLAN                      ");
            sb.AppendLine("       AND L315T.NO_WASH       = L313T.NO_WASH                          ");
            sb.AppendLine(" LEFT JOIN  TVWL105M L105M  -- 入出庫区分名称マスタ                     ");
            sb.AppendLine("        ON L240V.CD_KAISYA     = L105M.CD_KAISYA                        ");
            sb.AppendLine("       AND L240V.CD_TENPO      = L105M.CD_TENPO                         ");
            sb.AppendLine("       AND L240V.CD_NYUSYUKKO  = L105M.CD_NYUSYUKKO                     ");
            sb.AppendLine(" WHERE                                                                  ");
            sb.AppendLine("       L315T.CD_KAISYA         = :CD_KAISYA                             ");
            sb.AppendLine("   AND L315T.CD_TENPO          = :CD_TENPO                              ");
            sb.AppendLine("   AND L315T.DD_WASHPLAN       = :DD_WASHPLAN                           ");
            sb.AppendLine("   AND L315T.KB_DELETE         = :KB_DELETE   -- 0:使用                 ");
            sb.AppendLine("   AND (     L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT   -- 01:待ち         ");
            sb.AppendLine("        OR   L313T.CD_WASHSTAT = :CD_WASHSTAT_WORK   -- 10:作業中       ");
            sb.AppendLine("        OR   L313T.CD_WASHSTAT = :CD_WASHSTAT_COMP ) -- 30:完了         ");
            sb.AppendLine("   AND L315T.CD_RTT IS NOT NULL                                                                           ");
            sb.AppendLine("   AND L240V.CD_UKEST IN (:CD_UKEST , :CD_TAITEN  )  -- 30:受付完了 or 60:退店                            ");

            if (!string.IsNullOrEmpty(user))
            {
                sb.AppendLine("   AND L240V.KJ_OKYAKUM    LIKE :KJ_OKYAKUM                         ");
            }

            if (!string.IsNullOrEmpty(addNumber))
            {
                sb.AppendLine("   AND L240V.NO_NOSEIRI    LIKE :NO_NOSEIRI                         ");
            }

            sb.AppendLine(")UNION(");

            sb.AppendLine("-- 洗車計画日に該当する洗車の車両リスト取得(IC9L30907)");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L315T.DD_WASHPLAN,  -- 洗車計画日");
            sb.AppendLine("  L315T.NO_WASH,      -- 洗車No");
            sb.AppendLine("  L315T.CD_VCL,       -- 車両ID");
            sb.AppendLine("  L315T.CD_YOYAKU,    -- 予約ID");
            sb.AppendLine("  L315T.CD_RTT,       -- 来店通知ID");
            sb.AppendLine("  L315T.KB_RESERV,    -- 予約区分");
            sb.AppendLine("  L315T.KB_LINK,      -- 連携区分");
            sb.AppendLine("  L315T.DT_WORKCOMP,  -- 作業完了予定時間");
            sb.AppendLine("  NVL(L313T.CD_WASHSTAT||L313T.CD_WIPESTAT, '0101') CD_STATUS,  -- ステータスコード");
            sb.AppendLine("  L101T.KN_OKYAKUSE,  -- お客様姓");
            sb.AppendLine("  L101T.KN_OKYAKUME,  -- お客様名");
            sb.AppendLine("  L010T.KN_OKYAKUSE KN_SIYOSEI, -- 使用者姓");
            sb.AppendLine("  L010T.KN_OKYAKUME KN_SIYOMEI, -- 使用者名");
            sb.AppendLine("  L010T.KJ_OKYAKUM,   -- お客さま名漢字");
            sb.AppendLine("  L101T.DD_SGYOED,    -- 作業完了時間");
            sb.AppendLine("  L101T.TM_SGYOED,    -- 作業完了時間");
            sb.AppendLine("  L313T.DT_WASHST,    -- 作業開始実績時間");
            sb.AppendLine("  L313T.DT_WIPEED,    -- 拭き上げ終了実績日時");
            sb.AppendLine("  L101T.MJ_SYAMEI MJ_SYASYU, -- 車種");
            sb.AppendLine("  L101T.KJ_COLOR MJ_COLOR,   -- 車色");
            sb.AppendLine("  L101T.KJ_RIKUSIM,   -- 登録ＮＯ陸支名称");
            sb.AppendLine("  L101T.KB_NOSYASYU,  -- 登録ＮＯ車種区分");
            sb.AppendLine("  L101T.CD_NOGYOTAID,  -- 登録ＮＯ業態コード");
            sb.AppendLine("  L101T.NO_NOSEIRI,   -- 車番");
            sb.AppendLine("  (");
            sb.AppendLine("    SELECT LISTAGG(REPLACE(L012T.MJ_RYUUI,',','&#44;'),',') WITHIN GROUP(ORDER BY L012T.CD_RYUI) MJ_RYUUI");
            sb.AppendLine("    FROM TVWL012T L012T");
            sb.AppendLine("    WHERE    L012T.CD_KAISYA = L101T.CD_KAISYA");
            sb.AppendLine("    AND      L012T.CD_TENPO  = L101T.CD_TENPO");
            sb.AppendLine("    AND      L012T.CD_CSTMR  = L101T.CD_CSTMR");
            sb.AppendLine("    AND      L012T.CD_VCL        = L101T.CD_VCL");
            sb.AppendLine("  ) MJ_RYUUI,         -- 留意事項");
            sb.AppendLine("  L101T.MJ_MOKUP MJ_UMOKUTEKI, -- 予約時来店目的名称");
            sb.AppendLine("  NVL(L101T.MJ_SNTAGYME, L242V.MJ_VALUE) MJ_SNTAGYME,  -- 予約時その他ご用命");
            sb.AppendLine("  CASE WHEN L315T.KB_LINK = :LINK_OMOTENASHI");
            sb.AppendLine("    THEN '無洗' ELSE '整備' END MJ_SENSYA,");
            sb.AppendLine("  L101T.DD_HKYOTEI,     -- 引渡予定日");
            sb.AppendLine("  L101T.TM_HKYOTEI,     -- 引渡予定時間");
            sb.AppendLine("  L105M.MJ_NYUSYUKKO MJ_MATIGAISYUTSU,  -- 待ち外出区分名称");
            sb.AppendLine("  ''  FG_SEISO,         -- 室内清掃のみフラグ");
            sb.AppendLine("  '1' FG_SERVICE,       -- サービス判断フラグ");
            sb.AppendLine("  NULL DT_KENTI,        -- 検知日時");
            sb.AppendLine("  NULL DT_UKETSIKE,     -- 受付日時");
            sb.AppendLine("  L313T.NO_WORKACT,     -- 作業実績Ｎｏ");
            sb.AppendLine("  L313T.DT_MAINTST,     -- 整備開始実績日時");
            sb.AppendLine("  L313T.DT_MAINTED,     -- 整備終了実績日時");
            sb.AppendLine("  L313T.DT_WASHED,      -- 洗車終了実績日時");
            sb.AppendLine("  L313T.DT_WIPEST,      -- 拭き上げ開始実績日時");
            sb.AppendLine("  CASE WHEN L315T.DT_SETEXPR IS NULL");
            sb.AppendLine("    THEN '' ELSE '1' END FG_EXPRESS, -- 特急フラグ");
            sb.AppendLine("  L315T.DT_SETEXPR,     -- 特急設定時間");
            sb.AppendLine("  CASE WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_IN       THEN 1 -- 洗車中");
            sb.AppendLine("       WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_COMP AND        -- 洗車完～");
            sb.AppendLine("            L313T.CD_WIPESTAT <> :CD_WIPESTAT_COMP    THEN 2 -- 拭上中");
            sb.AppendLine("       WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT AND");
            sb.AppendLine("            L315T.DT_SETEXPR IS NOT NULL              THEN 3 -- 特急");
            sb.AppendLine("       WHEN L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT OR");
            sb.AppendLine("            L313T.CD_WASHSTAT IS NULL                 THEN 4 -- 洗車待ち");
            sb.AppendLine("       ELSE 5                                                -- 完了");
            sb.AppendLine("       END ODR_STATUS                                        -- ソート条件");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL315T L315T");
            sb.AppendLine("LEFT JOIN TVWL101T L101T  -- 来店予定リストDB");
            sb.AppendLine("       ON L315T.CD_YOYAKU      = L101T.CD_YOYAKU");
            sb.AppendLine("LEFT JOIN TVWL013T L013T  -- 顧客関連性");
            sb.AppendLine("       ON L101T.CD_CSTMR       = L013T.CD_CSTMR");
            sb.AppendLine("      AND L101T.CD_VCL         = L013T.CD_VCL");
            sb.AppendLine("      AND L013T.KB_ZOKUGARA    = '0' -- 0:ご本人");
            sb.AppendLine("LEFT JOIN TVWL010T L010T  -- おもてなし_顧客基本");
            sb.AppendLine("       ON L013T.CD_KANRENCSTMR = L010T.CD_CSTMR");
            sb.AppendLine("LEFT JOIN TVWL313T L313T  -- 車両作業実績");
            sb.AppendLine("       ON L315T.CD_KAISYA      = L313T.CD_KAISYA");
            sb.AppendLine("      AND L315T.CD_TENPO       = L313T.CD_TENPO");
            sb.AppendLine("      AND L315T.DD_WASHPLAN    = L313T.DD_WASHPLAN");
            sb.AppendLine("      AND L315T.NO_WASH        = L313T.NO_WASH");
            sb.AppendLine("LEFT JOIN TVWL242V L242V  -- ご用命View");
            sb.AppendLine("       ON L101T.CD_KAISYA      = L242V.CD_KAISYA");
            sb.AppendLine("      AND L101T.CD_TENPO       = L242V.CD_TENPO");
            sb.AppendLine("      AND L101T.CD_CSTMR       = L242V.CD_CSTMR");
            sb.AppendLine("      AND L101T.CD_VCL         = L242V.CD_VCL");
            sb.AppendLine("      AND L101T.DT_YOYAKU      = L242V.DT_YOYAKU ");
            sb.AppendLine("      AND L101T.TM_YOTEI       = L242V.TM_YOTEI ");
            sb.AppendLine("LEFT JOIN TVWL105M L105M  -- 入出庫区分名称マスタ");
            sb.AppendLine("       ON L101T.CD_KAISYA      = L105M.CD_KAISYA");
            sb.AppendLine("      AND L101T.CD_TENPO       = L105M.CD_TENPO");
            sb.AppendLine("      AND L101T.CD_NYUSYUKKO   = L105M.CD_NYUSYUKKO");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L315T.CD_KAISYA    = :CD_KAISYA");
            sb.AppendLine("  AND L315T.CD_TENPO     = :CD_TENPO");
            sb.AppendLine("  AND L315T.DD_WASHPLAN  = :DD_WASHPLAN");
            sb.AppendLine("  AND L315T.KB_DELETE    = :KB_DELETE   -- 0:使用");
            sb.AppendLine("  AND (     L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT   -- 01:待ち");
            sb.AppendLine("       OR   L313T.CD_WASHSTAT = :CD_WASHSTAT_WORK   -- 10:作業中");
            sb.AppendLine("       OR   L313T.CD_WASHSTAT = :CD_WASHSTAT_COMP   -- 30:完了");
            sb.AppendLine("       OR   (L313T.CD_WASHSTAT IS NULL");
            sb.AppendLine("         AND L315T.KB_LINK = :LINK_SMB))");
            sb.AppendLine("  AND L315T.CD_YOYAKU    IS NOT NULL");
            sb.AppendLine("  AND L315T.CD_RTT       IS NULL");
            sb.AppendLine("  AND L101T.CD_SMBYOYAKU IS NOT NULL");

            if (!string.IsNullOrEmpty(user))
            {
                sb.AppendLine("   AND L010T.KJ_OKYAKUM    LIKE :KJ_OKYAKUM                         ");
            }

            if (!string.IsNullOrEmpty(addNumber))
            {
                sb.AppendLine("   AND L101T.NO_NOSEIRI    LIKE :NO_NOSEIRI                         ");
            }

            sb.AppendLine(")");

            sb.AppendLine(" ORDER BY ODR_STATUS, NO_WASH ASC                                  ");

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
                cmd.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                cmd.Add(":CD_TAITEN", L3Constant.DB_L2.CD_UKEST.CD_TAITEN);
                cmd.Add(":CLEANING", L3Constant.DB_L2.CD_MOKUTEKI.CLEANING);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":SERVICE_INTERRUPT", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT);
                cmd.Add(":LINK_OMOTENASHI", L3Constant.DB.KB_LINK.OMOTENASHI);
                cmd.Add(":LINK_SMB", L3Constant.DB.KB_LINK.SMB);
                cmd.Add(":UMATIGAISYUTU_WAIT", L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT);
                cmd.Add(":UMATIGAISYUTU_OUT", L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT);
                cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WASHSTAT_IN", L3Constant.DB.CD_WASHSTAT.WORKING);
                cmd.Add(":CD_WASHSTAT_COMP", L3Constant.DB.CD_WASHSTAT.COMPLETE);
                cmd.Add(":CD_WIPESTAT_COMP", L3Constant.DB.CD_WIPESTAT.COMPLETE);
                if (!string.IsNullOrEmpty(user))
                {
                    cmd.Add(":KJ_OKYAKUM", user);
                }

                if (!string.IsNullOrEmpty(addNumber))
                {
                    cmd.Add(":NO_NOSEIRI", addNumber);
                }

                Fill(dt, cmd);
                var dtoList = new List<WashInfoDTO>();

                // 洗車リストを作成する
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    // 洗車リスト並び替え情報
                    var work = new WashInfoDTO();
                    work.DdWashplan = dt.Rows[i]["DD_WASHPLAN"].ToString();
                    work.NoWash = int.Parse(dt.Rows[i]["NO_WASH"].ToString());
                    work.CdVcl = decimal.Parse(dt.Rows[i]["CD_VCL"].ToString());
                    if (dt.Rows[i]["CD_YOYAKU"] != DBNull.Value)
                    {
                        work.CdYoyaku = (decimal?)dt.Rows[i]["CD_YOYAKU"];
                    }
                    if (dt.Rows[i]["CD_RTT"] != DBNull.Value)
                    {
                        work.CdRtt = (decimal?)dt.Rows[i]["CD_RTT"];
                    }
                    work.KbReserv = dt.Rows[i]["KB_RESERV"].ToString();
                    work.DtWorkComp = (DateTime)dt.Rows[i]["DT_WORKCOMP"];
                    if (dt.Rows[i]["DT_WASHST"] != DBNull.Value)
                    {
                        work.DT_WASH_START = (DateTime)dt.Rows[i]["DT_WASHST"];
                    }
                    work.odrStatus = dt.Rows[i]["ODR_STATUS"].ToString();
                    if (dt.Rows[i]["DT_WASHED"] != DBNull.Value)
                    {
                        work.washEndTime = (DateTime)dt.Rows[i]["DT_WASHED"];
                    }
                    if (dt.Rows[i]["DT_WIPEST"] != DBNull.Value)
                    {
                        work.wipeStartTime = (DateTime)dt.Rows[i]["DT_WIPEST"];
                    }
                    if (dt.Rows[i]["DT_WIPEED"] != DBNull.Value)
                    {
                        work.wipeEndTime = (DateTime)dt.Rows[i]["DT_WIPEED"];
                    }
                    if (dt.Rows[i]["DT_SETEXPR"] != DBNull.Value)
                    {
                        work.setExpressTime = (DateTime)dt.Rows[i]["DT_SETEXPR"];
                    }

                    var wCstmr = new WashCustomerInfo();
                    if (dt.Rows[i]["CD_RTT"] != DBNull.Value) {
                        wCstmr.CdRtt = (decimal)dt.Rows[i]["CD_RTT"];
                    }
                    else {
                        wCstmr.CdRtt = null;
                    }
                    switch (dt.Rows[i]["CD_STATUS"].ToString())
                    {
                        case L3Constant.DB.CD_WASHSTAT.WAIT + L3Constant.DB.CD_WIPESTAT.WAIT:
                            wCstmr.CdWashStat = "着工待ち";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.WORKING + L3Constant.DB.CD_WIPESTAT.WAIT:
                            wCstmr.CdWashStat = "洗車中";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WASH_IN;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.COMPLETE + L3Constant.DB.CD_WIPESTAT.WAIT:
                            wCstmr.CdWashStat = "洗車完了";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WASH_COMP;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.COMPLETE + L3Constant.DB.CD_WIPESTAT.WORKING:
                            wCstmr.CdWashStat = "拭き上げ中";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WIPE_IN;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.COMPLETE + L3Constant.DB.CD_WIPESTAT.COMPLETE:
                            wCstmr.CdWashStat = "完了";
                            wCstmr.CdStatus = L3Constant.API_CONST.CD_WASHLIST.WIPE_COMP;
                            break;
                        default:
                            wCstmr.CdWashStat = "";
                            wCstmr.CdStatus = "";
                            break;
                    }
                    wCstmr.KnOkyakume = dt.Rows[i]["KN_OKYAKUME"].ToString();
                    wCstmr.KnOkyakuse = dt.Rows[i]["KN_OKYAKUSE"].ToString();
                    wCstmr.KnSiyosei = dt.Rows[i]["KN_SIYOSEI"].ToString();
                    wCstmr.KnSiyomei = dt.Rows[i]["KN_SIYOMEI"].ToString();
                    wCstmr.knSiyosya = dt.Rows[i]["KJ_OKYAKUM"].ToString();       // お客様名
                    wCstmr.MjSyasyu = dt.Rows[i]["MJ_SYASYU"].ToString();
                    wCstmr.kjRikusim = dt.Rows[i]["KJ_RIKUSIM"].ToString();    // 登録ＮＯ陸支名称
                    wCstmr.kbNosyasyu = dt.Rows[i]["KB_NOSYASYU"].ToString();   // 登録ＮＯ車種区分
                    wCstmr.cdNogyotai = dt.Rows[i]["CD_NOGYOTAI"].ToString();   // 登録ＮＯ業態コード

                    wCstmr.mjSensya = dt.Rows[i]["MJ_SENSYA"].ToString();  // 洗車名称
                    wCstmr.mjMatigaisyutsu = dt.Rows[i]["MJ_MATIGAISYUTSU"].ToString(); // 待ち外出区分名称

                    wCstmr.ddHikiYotei = dt.Rows[i]["DD_HKYOTEI"].ToString();   // 引き渡し日
                    wCstmr.tmHikiYotei = dt.Rows[i]["TM_HKYOTEI"].ToString();   // 引き渡し時間

                    wCstmr.MjColor = dt.Rows[i]["MJ_COLOR"].ToString();
                    wCstmr.NoNoseiri = dt.Rows[i]["NO_NOSEIRI"].ToString();
                    wCstmr.FgRyuui = dt.Rows[i]["MJ_RYUUI"].ToString();
                    wCstmr.MjSntagyme = dt.Rows[i]["MJ_SNTAGYME"].ToString();

                    wCstmr.FgSeiso = dt.Rows[i]["FG_SEISO"].ToString();
                    wCstmr.FgService = dt.Rows[i]["FG_SERVICE"].ToString();
                    wCstmr.FgExpress = dt.Rows[i]["FG_EXPRESS"].ToString();
                    if (dt.Rows[i]["DT_KENTI"] != DBNull.Value)
                    {
                        wCstmr.kentiTime = (DateTime)dt.Rows[i]["DT_KENTI"];
                    }
                    if (dt.Rows[i]["DT_UKETSIKE"] != DBNull.Value)
                    {
                        wCstmr.uketsukeTime = (DateTime)dt.Rows[i]["DT_UKETSIKE"];
                    }
                    if (dt.Rows[i]["DT_WASHST"] != DBNull.Value)
                    {
                        wCstmr.workActStartTime = (DateTime)dt.Rows[i]["DT_WASHST"];
                    }
                    if (dt.Rows[i]["DT_WIPEED"] != DBNull.Value)
                    {
                        wCstmr.workActEndTime = (DateTime)dt.Rows[i]["DT_WIPEED"];
                    }
                    wCstmr.mjMokuteki = dt.Rows[i]["MJ_UMOKUTEKI"].ToString();
                    wCstmr.noWorkact = dt.Rows[i]["NO_WORKACT"].ToString();
                    if (dt.Rows[i]["DT_MAINTST"] != DBNull.Value)
                    {
                        wCstmr.maintStartTime = (DateTime)dt.Rows[i]["DT_MAINTST"];
                    }
                    if (dt.Rows[i]["DT_MAINTED"] != DBNull.Value)
                    {
                        wCstmr.maintEndTime = (DateTime)dt.Rows[i]["DT_MAINTED"];
                    }
                    if (dt.Rows[i]["DT_WASHST"] != DBNull.Value)
                    {
                        wCstmr.washStartTime = (DateTime)dt.Rows[i]["DT_WASHST"];
                    }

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
                sb.AppendLine("    AND CD_VCL     = :CD_VCL    ");
                sb.AppendLine("    AND KB_DELETE  = :KB_DELETE ");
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
                cmd.Add(":CD_VCL", cdVcl);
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
        /// <param name="washPlan"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        public int? GetWashNo(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 洗車予約取得(AC9L30414) --");
                sb.AppendLine(" SELECT NO_WASH                  ");
                sb.AppendLine("   FROM TVWL315T                 ");
                sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA ");
                sb.AppendLine("    AND CD_TENPO    = :CD_TENPO  ");
                sb.AppendLine("    AND CD_VCL      = :CD_VCL    ");
                if (cdYoyaku.HasValue)
                    sb.AppendLine("    AND CD_YOYAKU   = :CD_YOYAKU ");
                if (rttId.HasValue)
                    sb.AppendLine("    AND CD_RTT      = :CD_RTT    ");
                sb.AppendLine("    AND KB_DELETE   = :notDel    ");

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
                        return int.Parse(dt.Rows[0][0].ToString());
                    }
                }

                return null;
            }
        }

        /// <summary>
        /// 洗車予約情報取得
        /// </summary>
        public TVWL315T_DTO GetWashReserv(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 洗車予約取得(AC9L30414) --");
                sb.AppendLine(" SELECT DD_WASHPLAN ");
                sb.AppendLine("      , NO_WASH     ");
                sb.AppendLine("      , CD_VCL      ");
                sb.AppendLine("      , CD_YOYAKU   ");
                sb.AppendLine("      , CD_RTT      ");
                sb.AppendLine("      , KB_RESERV   ");
                sb.AppendLine("      , KB_LINK     ");
                sb.AppendLine("      , KB_SCSUPPORT");
                sb.AppendLine("      , DT_WORKCOMP ");
                sb.AppendLine("      , KB_DELETE   ");
                sb.AppendLine("      , DD_SGYOED   ");
                sb.AppendLine("      , TM_SGYOED   ");
                sb.AppendLine("   FROM TVWL315T                 ");
                sb.AppendLine("  WHERE CD_KAISYA   = :CD_KAISYA ");
                sb.AppendLine("    AND CD_TENPO    = :CD_TENPO  ");
                sb.AppendLine("    AND CD_VCL      = :CD_VCL    ");
                if (rttId.HasValue)
                {
                    sb.AppendLine("    AND CD_RTT      = :CD_RTT    ");
                    cmd.Add(":CD_RTT", rttId);
                }
                sb.AppendLine("    AND KB_DELETE   = :notDel    ");

                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_VCL", cdVcl);
                cmd.Add(":notDel", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.CommandText = sb.ToString();
                Fill(dt, cmd);

                if (dt.Rows.Count > 0)
                {
                    var dto = new TVWL315T_DTO();
                    CommonUtil.SetDTOValueFromDataTable(dto, dt);
                    return dto;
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
