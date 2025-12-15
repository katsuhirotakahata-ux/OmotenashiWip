using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;

namespace Lexus.Omotenashi.L3DbAccess.Repository.Common
{
    public class VisitorRepository : L3BaseRepository, IVisitorRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VisitorRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region シーケンス情報取得
        /// <summary>
        /// スタッフスケジュールテーブルの指示SEQ_NOの最大値を取得
        /// </summary>
        /// <param name="funcId"></param> 
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="seqNo"></param>
        /// <param name="txn"></param>
        /// <returns>指示SEQ_NOの最大値</returns>
        public int GetMaxSeqNoStaffSchedule(string funcId,
                                            string kaisyaCd,
                                            string tenpoCd,
                                            string syainCd,
                                            DateTime date,
                                            DbTransaction txn)
        {
            var cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- スタッフスケジュールテーブルの指示SEQ_NOの最大値を取得(" + funcId + @")
                SELECT
                    NVL(MAX(NO_SEQ), 0)
                FROM
                    TVWL311T L311T
                WHERE
                        L311T.CD_KAISYA   = :CD_KAISYA
                    AND L311T.CD_TENPO    = :CD_TENPO
                    AND L311T.CD_SYAIN    = :CD_SYAIN
                    AND TRUNC(L311T.DT_SCHEDULE, 'DD') = TRUNC(:DT_SCHEDULE, 'DD')";

            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":CD_SYAIN", syainCd));
            cmd.Parameters.Add(new OracleParameter(":DT_SCHEDULE", date));
            if (txn != null)
                cmd.Transaction = txn;

            decimal ret = (decimal)ExecuteScalar(cmd);
            return Decimal.ToInt32(ret);
        }
        #endregion

        /// <summary>
        /// スタッフ行動マスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<StaffActionM_DTO> GetStaffActions(string funcId, string cdKaisya, string cdTenpo)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"--
                      SELECT
                        L313M.KB_ACTION,
                        L313M.MJ_ACTION,
                        L313M.KB_COLOR,
                        L313M.KB_DETAIL1,
                        L313M.KB_DETAIL2,
                        L313M.NO_ORDER
                      FROM
                        TVWL313M L313M
                      WHERE
                            L313M.CD_HANBAITEN = :hanbaiten
                        AND L313M.CD_KAISYA = :kaisya
                        AND L313M.CD_TENPO  = :tenpo
                        AND L313M.KB_USED   = :used
                      ORDER BY
                        L313M.NO_ORDER";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":used", L3Constant.DB.KB_USED.USED);
                Fill(dt, cmd);

                var result = new List<StaffActionM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        public int InsertStaffSchedule(string kaisyaCd, string tenpoCd, StaffScheduleT_DTO dto)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--
                      INSERT INTO TVWL311T (
                        CD_KAISYA,
                        CD_TENPO,
                        CD_SYAIN,
                        DT_SCHEDULE,
                        NO_SEQ,
                        KB_SCHEDULE,
                        MJ_SCHEDULE,
                        DT_SCHESTAT,
                        DT_SCHEEND,
                        DT_SAKUSEI,
                        DT_KOSIN,
                        CD_SKSISYA,
                        CD_KSNSYA,
                        CD_SKSIKINO,
                        CD_KSNKINO)
                      VALUES (
                        :kaisya,
                        :tenpo,
                        :syain,
                        :sche,
                        :seqNo,
                        :scheKb,
                        :scheStr,
                        :scheStart,
                        :scheEnd,
                        :now,
                        :now,
                        :userId,
                        :userId,
                        :app,
                        :app)";
                var now = DateTime.Now;
                cmd.Add(":kaisya", kaisyaCd);
                cmd.Add(":tenpo", tenpoCd);
                cmd.Add(":syain", dto.CdSyain);
                cmd.Add(":seqNo", dto.NoSeq);
                cmd.Add(":sche", dto.DtSchedule);
                cmd.Add(":scheKb", dto.KbSchedule);
                if (string.IsNullOrEmpty(dto.MjSchedule))
                {
                    cmd.Add(":scheStr", DBNull.Value);
                }
                else
                {
                    cmd.Add(":scheStr", dto.MjSchedule);
                }
                cmd.Add(":scheStart", dto.DtScheduleStart);
                if (dto.DtScheduleEnd.HasValue)
                {
                    cmd.Add(":scheEnd", dto.DtScheduleEnd);
                }
                else
                {
                    cmd.Add(":scheEnd", DBNull.Value);
                }

                cmd.Add(":now", now);
                cmd.Add(":userId", UserId);
                cmd.Add(":app", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// タブマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<TabM_DTO> GetTabMaster(string funcId, string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"--
                      SELECT L315M.CD_VTAB
                           , L315M.MJ_VTAB
                           , L315M.NO_DISPORDR
                           , L315M.MJ_VTABURL
                           , L315M.KB_BADGE
                       FROM TVWL315M L315M
                      WHERE L315M.CD_HANBAITEN = :hanbaiten
                        AND L315M.CD_KAISYA = :kaisya
                        AND L315M.CD_TENPO  = :tenpo
                   ORDER BY L315M.NO_DISPORDR";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                Fill(dt, cmd);

                var result = new List<TabM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// レイアウトマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        public IEnumerable<VisitorDispAreaM_DTO> GetLayoutMaster(string funcId, string cdKaisya, string cdTenpo, string cdFloor, string cdLayout)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"--
                      SELECT
                        L312M.CD_TFLOOR,
                        L312M.CD_VLAYOUT,
                        L312M.NO_DISPAREA,
                        L312M.CD_TAREA
                      FROM
                        TVWL312M L312M
                      WHERE
                            L312M.CD_HANBAITEN  = :hanbaiten
                        AND L312M.CD_KAISYA  = :kaisya
                        AND L312M.CD_TENPO   = :tenpo
                        AND L312M.CD_TFLOOR  = :floor
                        AND L312M.CD_VLAYOUT = :layout";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":layout", cdLayout);
                Fill(dt, cmd);

                var result = new List<VisitorDispAreaM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 店内フロア移動ボタンマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public IEnumerable<ButtonM_DTO> GetButtonMaster(string funcId, string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"--
                      SELECT
                        L318M.CD_TFLOOR,
                        L318M.CD_MVBTN,
                        L318M.MJ_MVBTN,
                        L318M.KB_MVBTN,
                        L318M.CD_MVTFAREA,
                        L318M.NO_DISPORDR,
                        L318M.MJ_IMGBTN,

                        L301M.CD_TFLOOR AS CD_MOVE_TO_FLOOR
                      FROM
                        TVWL318M L318M
                      LEFT JOIN TVWL301M L301M
                        ON  L318M.CD_HANBAITEN = L301M.CD_HANBAITEN
                        AND L318M.CD_KAISYA   = L301M.CD_KAISYA
                        AND L318M.CD_TENPO    = L301M.CD_TENPO
                        AND L318M.CD_MVTFAREA = L301M.CD_TAREA
                      WHERE
                            L318M.CD_HANBAITEN = :hanbaiten
                        AND L318M.CD_KAISYA = :kaisya
                        AND L318M.CD_TENPO  = :tenpo
                        AND L318M.CD_TFLOOR = :floor
                      ORDER BY
                        L318M.NO_DISPORDR";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = new List<ButtonM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 店内エリアマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public IEnumerable<TenpoAreaM_DTO> GetAreaMaster(string funcId, string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                        L301M.CD_TAREA,
                        L301M.MJ_TANAME,
                        L301M.MJ_TANAMEA,
                        L301M.KB_TAREA,
                        L301M.CD_TFLOOR,
                        L301M.KB_DISPCAPA,
                        L301M.KB_MANSEKI,
                        L301M.NU_DISPORDR,
                        L301M.NU_BEACOMA,
                        L301M.KB_TEICYAALERT,
                        L301M.KB_TEICYAAREA
                      FROM
                        TVWL301M L301M
                      WHERE
                            L301M.CD_HANBAITEN = :hanbaiten
                        AND L301M.CD_KAISYA = :kaisya
                        AND L301M.CD_TENPO  = :tenpo
                        AND L301M.CD_TFLOOR = :floor";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = new List<TenpoAreaM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<TenpoAreaTableM_DTO> GetAreaTableMaster(string funcId, string cdKaisya, string cdTenpo)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                        L302M.CD_TAREA,
                        L302M.CD_TABLENO,
                        L302M.MJ_TABLENO,
                        L302M.NO_PEOPLE,
                        L302M.NO_LDISPORDR,
                        L302M.NU_BEACOMI
                      FROM
                        TVWL302M L302M
                      WHERE
                            L302M.CD_HANBAITEN = :hanbaiten
                        AND L302M.CD_KAISYA = :kaisya
                        AND L302M.CD_TENPO  = :tenpo
                      ORDER BY NO_LDISPORDR";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                Fill(dt, cmd);

                var result = new List<TenpoAreaTableM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 無料洗車予約有無確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public WashReserv_DTO GetFreeWash(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            var list = GetFreeWash(kaisyaCd, tenpoCd, new decimal[] { rttId }.ToList());
            if (list != null && list.Count > 0)
            {
                var dto = list.First();
                var ret = new WashReserv_DTO();
                ret.NoWash = dto.NoWash;
                ret.DdWashPlan = dto.DdWashPlan;
                ret.CdVcl = dto.CdVcl;
                return ret;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 無料洗車予約有無確認(複数来店通知ID一括確認)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<WashReservRtt_DTO> GetFreeWash(string kaisyaCd, string tenpoCd, List<decimal> rttIds)
        {
            var rttId = string.Join(",", rttIds);

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("/* 洗車予約有無確認 */");
                sb.AppendLine("SELECT");
                sb.AppendLine("      L225T.CD_RTT");
                sb.AppendLine("    , L315T.CD_VCL");
                sb.AppendLine("    , L315T.DD_WASHPLAN");
                sb.AppendLine("    , L315T.NO_WASH");
                sb.AppendLine("FROM");
                // TVWL240Vを解体して必要な項目／条件のみに絞込み
                //sb.AppendLine("    TVWL240V L240V");
                // 来店通知
                sb.AppendLine("    TVWL225T L225T");
                sb.AppendLine("LEFT JOIN");
                sb.AppendLine("    TVWL315T L315T");
                sb.AppendLine("  ON L315T.CD_HANBAITEN = L225T.CD_HANBAITEN");
                sb.AppendLine(" AND L315T.CD_KAISYA   = L225T.CD_KAISYA");
                sb.AppendLine(" AND L315T.CD_TENPO    = L225T.CD_TENPO");
                sb.AppendLine(" AND L315T.CD_RTT      = L225T.CD_RTT");
                sb.AppendLine("LEFT JOIN");
                sb.AppendLine("    TVWL313T L313T");
                sb.AppendLine("  ON L313T.CD_HANBAITEN = L225T.CD_HANBAITEN");
                sb.AppendLine(" AND L313T.CD_KAISYA   = L225T.CD_KAISYA");
                sb.AppendLine(" AND L313T.CD_VCL      = L225T.CD_VCL");
                sb.AppendLine(" AND L313T.CD_TENPO    = L225T.CD_TENPO");
                sb.AppendLine(" AND L313T.CD_RTT      = L225T.CD_RTT");
                sb.AppendLine("WHERE");
                sb.AppendLine("     L225T.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND L225T.CD_RTT    IN (" + rttId + @")");
                sb.AppendLine(" AND L225T.CD_KAISYA   = :CD_KAISYA");
                sb.AppendLine(" AND L225T.CD_TENPO    = :CD_TENPO");
                sb.AppendLine(" AND L225T.DT_KENTI   >= TRUNC(SYSDATE - 90)");
                sb.AppendLine(" AND L315T.KB_LINK     = :KB_LINK_OMOTENASHI");
                sb.AppendLine(" AND L315T.KB_DELETE   = :KB_DELETE_NO");
                sb.AppendLine(" AND L313T.CD_WASHSTAT = :CD_WASHSTAT");

                cmd.CommandText = sb.ToString();

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_LINK_OMOTENASHI", L3Constant.DB.KB_LINK.OMOTENASHI);
                cmd.Add(":KB_DELETE_NO", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_WASHSTAT", L3Constant.DB.CD_WASHSTAT.WAIT);

                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                {
                    var dto = new List<WashReservRtt_DTO>();
                    CommonUtil.SetDTOListValueFromDataTable(dto, dt);
                    return dto;
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// 外出のエリアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public IEnumerable<TenpoAreaM_DTO> GetOutTAreaCode(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @" -- 外出エリアコード(AC9L30312)                  
                            SELECT L301M.CD_TAREA,                       
                                    L301M.CD_TFLOOR                       
                            FROM TVWL301M L301M                        
                        WHERE                                          
                                L301M.CD_HANBAITEN = :CD_HANBAITEN 
                            AND L301M.CD_KAISYA = :CD_KAISYA             
                            AND L301M.CD_TENPO  = :CD_TENPO              
                            AND L301M.KB_TAREA  = :KB_TAREA      
                        ";
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":KB_TAREA", L3Constant.DB.KB_TAREA.TENPO_OUT);
                Fill(dt, cmd);

                var result = new List<TenpoAreaM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);


                if (0 == dt.Rows.Count)
                    return null;

                if (dt.Rows[0][0] == DBNull.Value)
                    return null;

                return result;
            }
        }

        /// <summary>
        /// フロア内人数取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdFloor"></param>
        public IEnumerable<VisitorTenpoInfoT_DTO> GetFloorVisitors(string cdKaisya, string cdTenpo, string floorCd, bool onlyMain, bool onlyToday)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリア人数取得
                         SELECT L310T.CD_RTT
                              , L310T.CD_TAREA
                              , L310T.CD_CSTMR
                           FROM TVWL240V L240V
                     INNER JOIN TVWL310T L310T
                             ON L240V.CD_HANBAITEN = L310T.CD_HANBAITEN
                            AND L240V.CD_KAISYA = L310T.CD_KAISYA
                            AND L240V.CD_TENPO  = L310T.CD_TENPO
                            AND L240V.CD_RTT    = L310T.CD_RTT
                      LEFT JOIN TVWL301T L301T
                             ON L310T.CD_HANBAITEN = L301T.CD_HANBAITEN
                            AND L310T.CD_KAISYA = L301T.CD_KAISYA
                            AND L310T.CD_TENPO  = L301T.CD_TENPO
                            AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                      LEFT JOIN TVWL301M L301M
                             ON L310T.CD_HANBAITEN = L301M.CD_HANBAITEN
                            AND L310T.CD_KAISYA = L301M.CD_KAISYA
                            AND L310T.CD_TENPO  = L301M.CD_TENPO
                            AND L310T.CD_TAREA  = L301M.CD_TAREA
                          WHERE L240V.CD_HANBAITEN = :hanbaiten
                            AND L240V.CD_KAISYA = :kaisya
                            AND L240V.CD_TENPO  = :tenpo
                            AND L310T.KB_DELETE = :noDel
                            AND L310T.DD_TAITEN is NULL
                            AND L301M.CD_TFLOOR = :floor
                     ";

                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", floorCd);
                cmd.Add(":noDel", L3Constant.DB.KB_DELETE.NO_DELETE);
                if (onlyMain)
                {
                    cmd.CommandText += "AND L310T.KB_RCHIP    = :chipKb";
                    cmd.Add(":chipKb", L3Constant.DB.KB_RCHIP.PARENT);
                }
                if (onlyToday)
                {
                    cmd.CommandText += "AND L301T.DD_RAITEN = :today";
                    cmd.Add(":today", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                }

                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                {
                    var dto = new List<VisitorTenpoInfoT_DTO>();
                    CommonUtil.SetDTOListValueFromDataTable(dto, dt);
                    return dto;
                }
                else
                {
                    return Enumerable.Repeat(new VisitorTenpoInfoT_DTO(), 0);
                }
            }
        }

        /// <summary>
        /// 外出人数取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdFloor"></param>
        public IEnumerable<VisitorTenpoInfoT_DTO> GetOutVisitors(string cdKaisya, string cdTenpo, string floorCd, bool onlyMain, bool onlyToday)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリア人数取得
                         SELECT L310T.CD_RTT
                              , L310T.CD_TAREA
                              , L310T.CD_CSTMR
                           FROM TVWL225T L225T
                     INNER JOIN TVWL310T L310T
                             ON L225T.CD_HANBAITEN = L310T.CD_HANBAITEN
                            AND L225T.CD_KAISYA = L310T.CD_KAISYA
                            AND L225T.CD_TENPO  = L310T.CD_TENPO
                            AND L225T.CD_RTT    = L310T.CD_RTT
                      LEFT JOIN TVWL301M L301M
                             ON L310T.CD_HANBAITEN = L301M.CD_HANBAITEN
                            AND L310T.CD_KAISYA = L301M.CD_KAISYA
                            AND L310T.CD_TENPO  = L301M.CD_TENPO
                            AND L310T.CD_TAREA  = L301M.CD_TAREA
                          WHERE L225T.CD_HANBAITEN = :hanbaiten
                            AND L225T.CD_KAISYA = :kaisya
                            AND L225T.CD_TENPO  = :tenpo
                            AND L225T.DT_KENTI  >= TRUNC(SYSDATE-90)
                            AND L310T.KB_DELETE = :noDel
                            AND L310T.DD_TAITEN is NULL
                            AND L301M.CD_TFLOOR = :floor
                     ";

                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", floorCd);
                cmd.Add(":noDel", L3Constant.DB.KB_DELETE.NO_DELETE);
                if (onlyMain)
                {
                    cmd.CommandText += "AND L310T.KB_RCHIP    = :chipKb";
                    cmd.Add(":chipKb", L3Constant.DB.KB_RCHIP.PARENT);
                }
                if (onlyToday)
                {
                    cmd.CommandText += "AND L301T.DD_RAITEN = :today";
                    cmd.Add(":today", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                }

                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                {
                    var dto = new List<VisitorTenpoInfoT_DTO>();
                    CommonUtil.SetDTOListValueFromDataTable(dto, dt);
                    return dto;
                }
                else
                {
                    return Enumerable.Repeat(new VisitorTenpoInfoT_DTO(), 0);
                }
            }
        }

        /// <summary>
        /// レイアウト設定IDを取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public string GetLayoutId(string cdKaisya, string cdTenpo, string syainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        NVL(L224V.CD_VLAYOUT, '0')
                      FROM
                        TVWL224V L224V
                      WHERE
                            L224V.CD_HANBAITEN = :hanbaitenCd
                        AND L224V.CD_KAISYA = :kaisyaCd
                        AND L224V.CD_TENPO  = :tenpoCd
                        AND L224V.CD_SYAIN  = :syainCd";

                cmd.Add(":hanbaitenCd", this.HanbaitenCd);
                cmd.Add(":kaisyaCd", cdKaisya);
                cmd.Add(":tenpoCd", cdTenpo);
                cmd.Add(":syainCd", syainCd.PadRight(6, ' '));

                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0].ToString();
                }
                else
                {
                    return "0";
                }
            }
        }
    }
}
