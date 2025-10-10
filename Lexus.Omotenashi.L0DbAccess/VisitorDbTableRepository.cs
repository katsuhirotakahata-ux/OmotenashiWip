using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Lexus.Omotenashi.L0DbAccess.Interface;
using static Lexus.Omotenashi.Common.Constant.L2Constant.TVWL225TConst;

namespace Lexus.Omotenashi.L0DbAccess
{
    #region 共通
    public class VisitorDbTableRepository : BaseRepository, IVisitorDbTableRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VisitorDbTableRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELECT
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion


    #region 来店予定リストDB(TVWL101T)
    public class TVWL101TRepository : BaseRepository, ITVWL101TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL101TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// 予約IDを利用してSMB予約IDを取得
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns></returns>
        public string GetSmbYoyakuId(decimal cdYoyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_SMBYOYAKU");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND CD_YOYAKU = :CD_YOYAKU");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            return dt.Rows[0].Field<object>(0).ToString();
        }

        /// <summary>
        /// SMB予約IDを利用して予約IDを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSmbyoyaku">SMB予約ID</param>
        /// <returns>予約ID、来店通知ID</returns>
        public decimal[] GetYoyakuIdCdRtt(string cdKaisya, string cdTenpo, string cdSmbyoyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_YOYAKU,");
            sb.AppendLine("       CD_RTT");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND CD_SMBYOYAKU = :CD_SMBYOYAKU");
            sb.AppendLine("   AND CD_RTT IS NOT NULL");
            sb.AppendLine(" ORDER BY KB_DELETE ASC");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_SMBYOYAKU", cdSmbyoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            decimal? cdYoyaku;
            if (dt.Rows[0].Field<object>(0) != null)
                cdYoyaku = System.Convert.ToDecimal(dt.Rows[0].Field<object>(0).ToString());
            else
                cdYoyaku = 0;

            decimal? cdRtt;
            if (dt.Rows[0].Field<object>(1) != null)
                cdRtt = System.Convert.ToDecimal(dt.Rows[0].Field<object>(1).ToString());
            else
                cdRtt = 0;

            return new decimal[] { (decimal)cdYoyaku, (decimal)cdRtt };
        }

        public int CheckNyukoStatus(string cdKaisya, string cdTenpo, string cdSmbyoyaku)
        {
            DateTime date = DateTime.Now;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT COUNT(*) ");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND CD_SMBYOYAKU = :CD_SMBYOYAKU");
            sb.AppendLine("   AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine("   AND KB_DELETE = '1'");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_SMBYOYAKU", cdSmbyoyaku);
            command.Add(":DT_YOYAKU", date.ToString("yyyyMMdd"));
            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count == 0)
            {
                return 0;

            }
            return Convert.ToInt32(this.ExecuteScalar(command));
        }

            #endregion

            #region INSERT
            #endregion

            #region UPDATE
            #endregion

            #region DELETE
            #endregion
        }
    #endregion

    #region 来店者/同伴者ステータス(TVWL301T)
    public class TVWL301TRepository : BaseRepository, ITVWL301TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL301TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELET
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region 呈茶実績履歴(TVWL303T)
    public class TVWL303TRepository : BaseRepository, ITVWL303TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELET
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region 車両ステータス(TVWL306T)
    public class TVWL306TRepository : BaseRepository, ITVWL306TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL306TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region SELET
        /// <summary>
        /// 車両ステータスを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="noActual"></param>
        /// <returns></returns>
        public TVWL306T_DTO Select(string cdKaisya, decimal cdVcl)
        {
            TVWL306T_DTO dto = new TVWL306T_DTO();
            dto.cdKaisya = cdKaisya;
            dto.cdVcl = cdVcl;
            return this.Select(dto);
        }

        /// <summary>
        /// 洗車計画から車両ステータスを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="noActual"></param>
        /// <returns></returns>
        public TVWL306T_DTO SelectWashPlan(string cdKaisya, string cdTenpo, string washPlan, decimal washNo)
        {
            TVWL306T_DTO dto = new TVWL306T_DTO();
            dto.cdKaisya = cdKaisya;
            dto.cdTenpo = cdTenpo;
            dto.ddWashPlan = washPlan;
            dto.noWash = washNo;
            return this.Select(dto);
        }

        /// <summary>
        /// 洗車実績取得を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private TVWL306T_DTO Select(TVWL306T_DTO aDto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT  CD_KAISYA       ");
                sb.AppendLine("       , CD_VCL          ");
                sb.AppendLine("       , CD_TENPO        ");
                sb.AppendLine("       , CD_RTT          ");
                sb.AppendLine("       , CD_PAREA        ");
                sb.AppendLine("       , KB_KAISOST      ");
                sb.AppendLine("       , CD_PANOUSYA     ");
                sb.AppendLine("       , DT_DELIVERY     ");
                sb.AppendLine("       , DT_KSIJI        ");
                sb.AppendLine("       , CD_ORGPAREA     ");
                sb.AppendLine("       , CD_DSTPAREA     ");
                sb.AppendLine("       , CD_KASYAIN      ");
                sb.AppendLine("       , KB_SMBLINK      ");
                sb.AppendLine("       , NO_WORKACT      ");
                sb.AppendLine("       , DD_WASHPLAN     ");
                sb.AppendLine("       , NO_WASH         ");
                sb.AppendLine("       , DT_SAKUSEI      ");
                sb.AppendLine("       , DT_KOSIN        ");
                sb.AppendLine("       , CD_SKSISYA      ");
                sb.AppendLine("       , CD_KSNSYA       ");
                sb.AppendLine("       , CD_SKSIKINO     ");
                sb.AppendLine("       , CD_KSNKINO      ");
                sb.AppendLine("       , KB_VEKEY        ");
                sb.AppendLine("   FROM TVWL306T        ");
                sb.AppendLine("   WHERE CD_HANBAITEN  = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA  = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_VCL     = :CD_VCL     ");
                if (aDto.cdTenpo != null)
                {
                    sb.AppendLine("     AND CD_TENPO = :CD_TENPO  ");
                    cmd.Add(":CD_TENPO", aDto.cdTenpo);
                }
                if (aDto.ddWashPlan != null && aDto.noWash != null)
                {
                    sb.AppendLine("     AND DD_WASHPLAN = :DD_WASHPLAN ");
                    sb.AppendLine("     AND NO_WASH     = :NO_WASH     ");
                    cmd.Add(":DD_WASHPLAN", aDto.ddWashPlan);
                    cmd.Add(":NO_WASH", aDto.noWash);
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", aDto.cdKaisya);
                cmd.Add(":CD_VCL", aDto.cdVcl);
                Fill(dt, cmd);

                TVWL306T_DTO rDto = new TVWL306T_DTO();
                rDto.rCnt = dt.Rows.Count;
                CommonUtil.SetDTOValueFromDataTable(rDto, dt);

                return rDto;
            }
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 車両ステータスのレコード追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Insert(TVWL306T_DTO dto)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 車両作業実績の追加  ");
            sb.AppendLine(" INSERT INTO TVWL306T(  ");
            sb.AppendLine("   CD_HANBAITEN  ,      ");
            sb.AppendLine("   CD_KAISYA     ,      ");
            sb.AppendLine("   CD_VCL        ,      ");
            sb.AppendLine("   CD_TENPO      ,      ");
            sb.AppendLine("   CD_RTT        ,      ");
            sb.AppendLine("   CD_PAREA      ,      ");
            sb.AppendLine("   KB_KAISOST    ,      ");
            sb.AppendLine("   CD_PANOUSYA   ,      ");
            sb.AppendLine("   DT_DELIVERY   ,      ");
            sb.AppendLine("   DT_KSIJI      ,      ");
            sb.AppendLine("   CD_ORGPAREA   ,      ");
            sb.AppendLine("   CD_DSTPAREA   ,      ");
            sb.AppendLine("   CD_KASYAIN    ,      ");
            sb.AppendLine("   KB_SMBLINK    ,      ");
            sb.AppendLine("   NO_WORKACT    ,      ");
            sb.AppendLine("   DD_WASHPLAN   ,      ");
            sb.AppendLine("   NO_WASH       ,      ");
            sb.AppendLine("   KB_VEKEY      ,      ");
            sb.AppendLine("   DT_SAKUSEI    ,      ");
            sb.AppendLine("   DT_KOSIN      ,      ");
            sb.AppendLine("   CD_SKSISYA    ,      ");
            sb.AppendLine("   CD_KSNSYA     ,      ");
            sb.AppendLine("   CD_SKSIKINO   ,      ");
            sb.AppendLine("   CD_KSNKINO           ");
            sb.AppendLine(" ) VALUES(              ");
            sb.AppendLine("   :CD_HANBAITEN ,      ");
            sb.AppendLine("   :CD_KAISYA    ,      ");
            sb.AppendLine("   :CD_VCL       ,      ");
            sb.AppendLine("   :CD_TENPO     ,      ");
            sb.AppendLine("   :CD_RTT       ,      ");
            sb.AppendLine("   :CD_PAREA     ,      ");
            sb.AppendLine("   :KB_KAISOST   ,      ");
            sb.AppendLine("   :CD_PANOUSYA  ,      ");
            sb.AppendLine("   :DT_DELIVERY  ,      ");
            sb.AppendLine("   :DT_KSIJI     ,      ");
            sb.AppendLine("   :CD_ORGPAREA  ,      ");
            sb.AppendLine("   :CD_DSTPAREA  ,      ");
            sb.AppendLine("   :CD_KASYAIN   ,      ");
            sb.AppendLine("   :KB_SMBLINK   ,      ");
            sb.AppendLine("   :NO_WORKACT   ,      ");
            sb.AppendLine("   :DD_WASHPLAN  ,      ");
            sb.AppendLine("   :NO_WASH      ,      ");
            sb.AppendLine("   :KB_VEKEY     ,      ");
            sb.AppendLine("    SYSTIMESTAMP ,      ");
            sb.AppendLine("    SYSTIMESTAMP ,      ");
            sb.AppendLine("   :CD_SKSISYA   ,      ");
            sb.AppendLine("   :CD_KSNSYA    ,      ");
            sb.AppendLine("   :CD_SKSIKINO  ,      ");
            sb.AppendLine("   :CD_KSNKINO          ");
            sb.AppendLine(" )                      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                /* 販売店コード */
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

                /* 主キー */
                cmd.Add(":CD_KAISYA", dto.cdKaisya);
                cmd.Add(":CD_VCL", dto.cdVcl);

                /* 共通パラメータ */
                cmd.Add(":CD_TENPO", dto.cdTenpo);
                cmd.Add(":CD_RTT", dto.rttId == null ? DBNull.Value : (object)dto.rttId);
                cmd.Add(":NO_WORKACT", dto.noActual);
                cmd.Add(":CD_PAREA", dto.cdPArea == null ? DBNull.Value : (object)dto.cdPArea);
                cmd.Add(":KB_VEKEY", dto.kbVehicleKey == null ? L3Constant.DB.KB_VEKEY.NONE : (object)dto.kbVehicleKey);
                cmd.Add(":KB_SMBLINK", dto.cdPArea == null ? L3Constant.DB.KB_SMBLINK.NONE : (object)dto.cdPArea);

                /* 洗車パラメータ */
                cmd.Add(":DD_WASHPLAN", dto.ddWashPlan == null ? DBNull.Value : (object)dto.ddWashPlan);
                cmd.Add(":NO_WASH", dto.noWash == null ? DBNull.Value : (object)dto.noWash);

                /* 回送指示 */
                cmd.Add(":KB_KAISOST", dto.kbKaisoStatus == null ? L3Constant.DB.KB_KAISOST.NONE : (object)dto.kbKaisoStatus);
                cmd.Add(":DT_KSIJI", dto.dtKaisoSiji == null ? DBNull.Value : (object)dto.dtKaisoSiji);
                cmd.Add(":CD_ORGPAREA", dto.cdOrgKaisoPArea == null ? DBNull.Value : (object)dto.cdOrgKaisoPArea);
                cmd.Add(":CD_DSTPAREA", dto.cdDstKaisoPArea == null ? DBNull.Value : (object)dto.cdDstKaisoPArea);
                cmd.Add(":CD_KASYAIN", dto.cdKaisoSyain == null ? DBNull.Value : (object)dto.cdKaisoSyain);

                /* 納車 */
                cmd.Add(":CD_PANOUSYA", dto.cdNousyaPArea == null ? DBNull.Value : (object)dto.cdNousyaPArea);
                cmd.Add(":DT_DELIVERY", dto.ddDelivery == null ? DBNull.Value : (object)dto.ddDelivery);

                /* DB登録パラメータ */
                cmd.Add(":CD_SKSISYA", dto.CdSksisya == null ? UserId : (object)dto.CdSksisya);
                cmd.Add(":CD_SKSIKINO", dto.CdSksikino == null ? ProgramId : (object)dto.CdSksikino);
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya == null ? UserId : (object)dto.CdKsnsya);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino == null ? ProgramId : (object)dto.CdKsnkino);

                return ExecuteNonQuery(cmd);
            }

        }
        #endregion

        #region UPDATE
        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="WashPlan"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        public int UpDateRtt(string cdKaisya, decimal cdVcl, decimal? rttId)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 来店通知IDを変更する(TVWL306T) ");
            sb.AppendLine("UPDATE                            ");
            sb.AppendLine("  TVWL306T                        ");
            sb.AppendLine("SET                               ");
            sb.AppendLine("  CD_RTT       = :CD_RTT,         ");
            sb.AppendLine("  DT_KOSIN     = SYSTIMESTAMP,    ");
            sb.AppendLine("  CD_KSNSYA    = :CD_KSNSYA,      ");
            sb.AppendLine("  CD_KSNKINO   = :CD_KSNKINO      ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("  AND CD_VCL    = :CD_VCL         ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_VCL", cdVcl);

                cmd.Add(":CD_RTT", rttId == null ? DBNull.Value : (object)rttId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return this.ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 洗車計画を変更する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="WashPlan"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        public int UpDateWashPlan(string cdKaisya, decimal cdVcl, string WashPlan, decimal? noWash, bool link)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 洗車計画を変更する(TVWL306T)   ");
            sb.AppendLine("UPDATE                            ");
            sb.AppendLine("  TVWL306T                        ");
            sb.AppendLine("SET                               ");
            sb.AppendLine("  DD_WASHPLAN  = :DD_WASHPLAN,    ");
            sb.AppendLine("  NO_WASH      = :NO_WASH,        ");
            sb.AppendLine("  DT_KOSIN     = SYSTIMESTAMP,    ");
            sb.AppendLine("  CD_KSNSYA    = :CD_KSNSYA,      ");
            sb.AppendLine("  CD_KSNKINO   = :CD_KSNKINO      ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN  ");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("  AND CD_VCL    = :CD_VCL         ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_VCL", cdVcl);

                cmd.Add(":DD_WASHPLAN", link ? (object)WashPlan : DBNull.Value);
                cmd.Add(":NO_WASH", link ? (object)noWash : DBNull.Value);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return this.ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 作業実績番号を更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdVcl"></param>
        /// <param name="noActual"></param>
        /// <returns></returns>
        public int UpDateNoActual(string cdKaisya, decimal cdVcl, decimal noActual)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 洗車計画を変更する(TVWL306T)   ");
            sb.AppendLine("UPDATE                            ");
            sb.AppendLine("  TVWL306T                        ");
            sb.AppendLine("SET                               ");
            sb.AppendLine("  NO_WORKACT   = :NO_WORKACT,     ");
            sb.AppendLine("  DT_KOSIN     = SYSTIMESTAMP,    ");
            sb.AppendLine("  CD_KSNSYA    = :CD_KSNSYA,      ");
            sb.AppendLine("  CD_KSNKINO   = :CD_KSNKINO      ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("  AND CD_VCL    = :CD_VCL         ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_VCL", cdVcl);

                cmd.Add(":NO_WORKACT", noActual);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return this.ExecuteNonQuery(cmd);
            }
        }
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region 作業報告(TVWL307T)
    public class TVWL307TRepository : BaseRepository, ITVWL307TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL307TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELET
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region 店内情報(TVWL310T)
    public class TVWL310TRepository : BaseRepository, ITVWL310TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL310TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELECT
        /// <summary>
        /// 来店通知単位のデータを取得する
        /// </summary>
        /// <param name="aDto"></param>
        /// <returns></returns>
        public TVWL310TDTO Select(string cdKaisya, string cdTenpo, decimal rttCd, decimal chipNo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA    ");
                sb.AppendLine("      , CD_TENPO     ");
                sb.AppendLine("      , CD_RTT       ");
                sb.AppendLine("      , NO_RCHIP     ");
                sb.AppendLine("      , CD_CSTMR     ");
                sb.AppendLine("      , KB_RCHIP     ");
                sb.AppendLine("      , CD_TAREA     ");
                sb.AppendLine("      , CD_TABLENO   ");
                sb.AppendLine("      , KB_TSIJI     ");
                sb.AppendLine("      , FL_TSIJI     ");
                sb.AppendLine("      , CD_TSIJISC   ");
                sb.AppendLine("      , DT_NTEICYA   ");
                sb.AppendLine("      , KB_DELETE    ");
                sb.AppendLine("      , DD_TAITEN    ");
                sb.AppendLine("      , DT_SAKUSEI   ");
                sb.AppendLine("      , DT_KOSIN     ");
                sb.AppendLine("      , CD_SKSISYA   ");
                sb.AppendLine("      , CD_KSNSYA    ");
                sb.AppendLine("      , CD_SKSIKINO  ");
                sb.AppendLine("      , CD_KSNKINO   ");
                sb.AppendLine("   FROM TVWL310T     ");
                sb.AppendLine("   WHERE CD_HANBAITEN   = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA   = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_TENPO    = :CD_TENPO   ");
                sb.AppendLine("     AND CD_RTT      = :CD_RTT     ");
                sb.AppendLine("     AND NO_RCHIP    = :NO_RCHIP   ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                    cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":NO_RCHIP", chipNo);

                Fill(dt, cmd);

                TVWL310TDTO rDto = new TVWL310TDTO();
                rDto.rCnt = dt.Rows.Count;
                CommonUtil.SetDTOValueFromDataTable(rDto, dt);

                return rDto;
            }
        }
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region 作業実績(TVWL313T)
    public class TVWL313TRepository : BaseRepository, ITVWL313TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL313TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region SELET
        /// <summary>
        /// 作業実績Noから取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="noActual"></param>
        /// <returns></returns>
        public TVWL313TDTO Select(string cdKaisya, string cdTenpo, int noActual)
        {
            TVWL313TDTO dto = new TVWL313TDTO();
            dto.cdKaisya = cdKaisya;
            dto.cdTenpo = cdTenpo;
            dto.noActual = noActual;
            return this.Select(dto);
        }

        /// <summary>
        /// 来店通知IDから取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public TVWL313TDTO SelectRtt(string cdKaisya, decimal cdVcl, decimal rtt)
        {
            TVWL313TDTO dto = new TVWL313TDTO();
            dto.cdKaisya = cdKaisya;
            dto.cdVcl = cdVcl;
            dto.rttId = rtt;
            return this.Select(dto);
        }

        /// <summary>
        /// 来店通知IDから取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public TVWL313TDTO SelectYoyaku(string cdKaisya, decimal cdVcl, decimal cdYoyaku)
        {
            TVWL313TDTO dto = new TVWL313TDTO();
            dto.cdKaisya = cdKaisya;
            dto.cdVcl = cdVcl;
            dto.cdYoyaku = cdYoyaku;
            return this.Select(dto);
        }

        /// <summary>
        /// 洗車実績取得を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private TVWL313TDTO Select(TVWL313TDTO aDto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA     ");
                sb.AppendLine("       ,CD_VCL        ");
                sb.AppendLine("       ,NO_WORKACT    ");
                sb.AppendLine("       ,CD_TENPO      ");
                sb.AppendLine("       ,CD_YOYAKU     ");
                sb.AppendLine("       ,CD_RTT        ");
                sb.AppendLine("       ,CD_RTTOLD     ");
                sb.AppendLine("       ,CD_STTSWORK   ");
                sb.AppendLine("       ,DT_MAINTST    ");
                sb.AppendLine("       ,DT_MAINTED    ");
                sb.AppendLine("       ,CD_MAINTSTAT  ");
                sb.AppendLine("       ,DD_WASHPLAN   ");
                sb.AppendLine("       ,NO_WASH       ");
                sb.AppendLine("       ,DT_WASHST     ");
                sb.AppendLine("       ,DT_WASHED     ");
                sb.AppendLine("       ,CD_WASHSTAT   ");
                sb.AppendLine("       ,CD_WASHSYAIN  ");
                sb.AppendLine("       ,DT_WIPEST     ");
                sb.AppendLine("       ,DT_WIPEED     ");
                sb.AppendLine("       ,CD_WIPESTAT   ");
                sb.AppendLine("       ,CD_WIPESYAIN  ");
                sb.AppendLine("       ,DT_SAKUSEI    ");
                sb.AppendLine("       ,DT_KOSIN      ");
                sb.AppendLine("       ,CD_SKSISYA    ");
                sb.AppendLine("       ,CD_KSNSYA     ");
                sb.AppendLine("       ,CD_SKSIKINO   ");
                sb.AppendLine("       ,CD_KSNKINO     ");
                sb.AppendLine("   FROM TVWL313T       ");
                sb.AppendLine("   WHERE CD_HANBAITEN  = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA  = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_VCL     = :CD_VCL     ");
                if (aDto.noActual != null)
                {
                    sb.AppendLine(" AND NO_WORKACT = :NO_WORKACT ");
                    cmd.Add(":NO_WORKACT", aDto.noActual);
                }
                if (aDto.rttId != null)
                {
                    sb.AppendLine(" AND CD_RTT     = :CD_RTT ");
                    cmd.Add(":CD_RTT", aDto.rttId);
                }
                if (aDto.cdYoyaku != null)
                {
                    sb.AppendLine(" AND CD_YOYAKU    = :CD_YOYAKU ");
                    cmd.Add(":CD_YOYAKU", aDto.cdYoyaku);
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", aDto.cdKaisya);
                cmd.Add(":CD_VCL", aDto.cdVcl);
                Fill(dt, cmd);

                TVWL313TDTO rDto = new TVWL313TDTO();
                rDto.rCnt = dt.Rows.Count;
                CommonUtil.SetDTOValueFromDataTable(rDto, dt);

                return rDto;
            }
        }

        /// <summary>
        /// 車両作業実績を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="noActual"></param>
        /// <returns></returns>
        public TVWL313TDTO SelectPrimary(string kaisyaCd, decimal vehicleId, decimal noActual)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" SELECT CD_KAISYA     ");
            sb.AppendLine("       ,CD_VCL        ");
            sb.AppendLine("       ,NO_WORKACT    ");
            sb.AppendLine("       ,CD_TENPO      ");
            sb.AppendLine("       ,CD_YOYAKU     ");
            sb.AppendLine("       ,CD_RTT        ");
            sb.AppendLine("       ,CD_RTTOLD     ");
            sb.AppendLine("       ,CD_STTSWORK   ");
            sb.AppendLine("       ,DT_MAINTST    ");
            sb.AppendLine("       ,DT_MAINTED    ");
            sb.AppendLine("       ,CD_MAINTSTAT  ");
            sb.AppendLine("       ,DD_WASHPLAN   ");
            sb.AppendLine("       ,NO_WASH       ");
            sb.AppendLine("       ,DT_WASHST     ");
            sb.AppendLine("       ,DT_WASHED     ");
            sb.AppendLine("       ,CD_WASHSTAT   ");
            sb.AppendLine("       ,CD_WASHSYAIN  ");
            sb.AppendLine("       ,DT_WIPEST     ");
            sb.AppendLine("       ,DT_WIPEED     ");
            sb.AppendLine("       ,CD_WIPESTAT   ");
            sb.AppendLine("       ,CD_WIPESYAIN  ");
            sb.AppendLine("       ,DT_SAKUSEI    ");
            sb.AppendLine("       ,DT_KOSIN      ");
            sb.AppendLine("       ,CD_SKSISYA    ");
            sb.AppendLine("       ,CD_KSNSYA     ");
            sb.AppendLine("       ,CD_SKSIKINO   ");
            sb.AppendLine("       ,CD_KSNKINO     ");
            sb.AppendLine("   FROM TVWL313T       ");
            sb.AppendLine("   WHERE CD_HANBAITEN  = :CD_HANBAITEN  ");
            sb.AppendLine("     AND CD_KAISYA  = :CD_KAISYA  ");
            sb.AppendLine("     AND CD_VCL     = :CD_VCL     ");
            sb.AppendLine("     AND NO_WORKACT = :NO_WORKACT ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vehicleId);
            cmd.Add(":NO_WORKACT", noActual);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            TVWL313TDTO dto = new TVWL313TDTO();
            dto.rCnt = dt.Rows.Count;
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 作業実績Noを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        public int GetMaxActual(string kaisyaCd, decimal cdVcl)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 作業実績Noの最大値を取得  ");
            sb.AppendLine(" SELECT                       ");
            sb.AppendLine("   NVL(MAX(NO_WORKACT),0) AS ACT_MAX ");
            sb.AppendLine(" FROM                         ");
            sb.AppendLine("   TVWL313T                   ");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL    ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", cdVcl);

                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count > 0)
                    return int.Parse(dt.Rows[0][0].ToString()) + 1;
                else
                    return 1;
            }

        }
        #endregion

        #region INSERT
        /// <summary>
        /// 車両作業実績のレコード追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Insert(TVWL313TDTO dto)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 車両作業実績の追加  ");
            sb.AppendLine(" INSERT INTO TVWL313T(  ");
            sb.AppendLine("   CD_HANBAITEN,        ");
            sb.AppendLine("   CD_KAISYA,           ");
            sb.AppendLine("   CD_VCL,              ");
            sb.AppendLine("   NO_WORKACT,          ");
            sb.AppendLine("   CD_TENPO,            ");
            sb.AppendLine("   CD_YOYAKU,           ");
            sb.AppendLine("   CD_RTT,              ");
            sb.AppendLine("   CD_RTTOLD,           ");
            sb.AppendLine("   CD_STTSWORK,         ");
            sb.AppendLine("   DT_MAINTST,          ");
            sb.AppendLine("   DT_MAINTED,          ");
            sb.AppendLine("   CD_MAINTSTAT,        ");
            sb.AppendLine("   DD_WASHPLAN,         ");
            sb.AppendLine("   NO_WASH,             ");
            sb.AppendLine("   DT_WASHST,           ");
            sb.AppendLine("   DT_WASHED,           ");
            sb.AppendLine("   CD_WASHSTAT,         ");
            sb.AppendLine("   CD_WASHSYAIN,        ");
            sb.AppendLine("   DT_WIPEST,           ");
            sb.AppendLine("   DT_WIPEED,           ");
            sb.AppendLine("   CD_WIPESTAT,         ");
            sb.AppendLine("   CD_WIPESYAIN,        ");
            sb.AppendLine("   DT_SAKUSEI,          ");
            sb.AppendLine("   DT_KOSIN,            ");
            sb.AppendLine("   CD_SKSISYA,          ");
            sb.AppendLine("   CD_KSNSYA,           ");
            sb.AppendLine("   CD_SKSIKINO,         ");
            sb.AppendLine("   CD_KSNKINO           ");
            sb.AppendLine(" ) VALUES(              ");
            sb.AppendLine("   :CD_HANBAITEN,       ");
            sb.AppendLine("   :CD_KAISYA,          ");
            sb.AppendLine("   :CD_VCL,             ");
            sb.AppendLine("   :NO_WORKACT,         ");
            sb.AppendLine("   :CD_TENPO,           ");
            sb.AppendLine("   :CD_YOYAKU,          ");
            sb.AppendLine("   :CD_RTT,             ");
            sb.AppendLine("   :CD_RTTOLD,          ");
            sb.AppendLine("   :CD_STTSWORK,        ");
            sb.AppendLine("   :DT_MAINTST,         ");
            sb.AppendLine("   :DT_MAINTED,         ");
            sb.AppendLine("   :CD_MAINTSTAT,       ");
            sb.AppendLine("   :DD_WASHPLAN,        ");
            sb.AppendLine("   :NO_WASH,            ");
            sb.AppendLine("   :DT_WASHST,          ");
            sb.AppendLine("   :DT_WASHED,          ");
            sb.AppendLine("   :CD_WASHSTAT,        ");
            sb.AppendLine("   :CD_WASHSYAIN,       ");
            sb.AppendLine("   :DT_WIPEST,          ");
            sb.AppendLine("   :DT_WIPEED,          ");
            sb.AppendLine("   :CD_WIPESTAT,        ");
            sb.AppendLine("   :CD_WIPESYAIN,       ");
            sb.AppendLine("   SYSTIMESTAMP,        ");
            sb.AppendLine("   SYSTIMESTAMP,        ");
            sb.AppendLine("   :CD_SKSISYA,         ");
            sb.AppendLine("   :CD_KSNSYA,          ");
            sb.AppendLine("   :CD_SKSIKINO,        ");
            sb.AppendLine("   :CD_KSNKINO          ");
            sb.AppendLine(" )                      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                /* 販売店コード */
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

                /* 主キー */
                cmd.Add(":CD_KAISYA", dto.cdKaisya);
                cmd.Add(":CD_VCL", dto.cdVcl);
                cmd.Add(":NO_WORKACT", dto.noActual);

                /* 共通パラメータ */
                cmd.Add(":CD_TENPO", dto.cdTenpo);
                cmd.Add(":CD_YOYAKU", dto.cdYoyaku == null ? DBNull.Value : (object)dto.cdYoyaku);
                cmd.Add(":CD_RTT", dto.rttId == null ? DBNull.Value : (object)dto.rttId);
                cmd.Add(":CD_RTTOLD", dto.oldRttId == null ? DBNull.Value : (object)dto.oldRttId);
                cmd.Add(":CD_STTSWORK", dto.cdWorkStatus == null ? "01" : (object)dto.cdWorkStatus);

                /* DB登録パラメータ */
                cmd.Add(":CD_SKSISYA", dto.CdSksisya == null ? UserId : (object)dto.CdSksisya);
                cmd.Add(":CD_SKSIKINO", dto.CdSksikino == null ? ProgramId : (object)dto.CdSksikino);
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya == null ? UserId : (object)dto.CdKsnsya);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino == null ? ProgramId : (object)dto.CdKsnkino);

                /* 整備パラメータ */
                cmd.Add(":DT_MAINTST", dto.dtMainteStart == null ? DBNull.Value : (object)dto.dtMainteStart);
                cmd.Add(":DT_MAINTED", dto.dtMainteEnd == null ? DBNull.Value : (object)dto.dtMainteEnd);
                cmd.Add(":CD_MAINTSTAT", dto.cdMainteStatus == null ? L3Constant.DB.CD_MAINTSTAT.WAIT : (object)dto.cdMainteStatus);

                /* 洗車パラメータ */
                cmd.Add(":DD_WASHPLAN", dto.ddWashPlan == null ? DBNull.Value : (object)dto.ddWashPlan);
                cmd.Add(":NO_WASH", dto.noWash == null ? DBNull.Value : (object)dto.noWash);
                cmd.Add(":DT_WASHST", dto.dtWashStart == null ? DBNull.Value : (object)dto.dtWashStart);
                cmd.Add(":DT_WASHED", dto.dtWashEnd == null ? DBNull.Value : (object)dto.dtWashEnd);
                cmd.Add(":CD_WASHSTAT", dto.cdWashStatus == null ? L3Constant.DB.CD_WASHSTAT.WAIT : (object)dto.cdWashStatus);
                cmd.Add(":CD_WASHSYAIN", dto.cdWashSyain == null ? DBNull.Value : (object)dto.cdWashSyain);

                /* 拭上パラメータ */
                cmd.Add(":DT_WIPEST", dto.dtWipeStart == null ? DBNull.Value : (object)dto.dtWipeStart);
                cmd.Add(":DT_WIPEED", dto.dtWipeEnd == null ? DBNull.Value : (object)dto.dtWipeEnd);
                cmd.Add(":CD_WIPESTAT", dto.cdWipeStatus == null ? L3Constant.DB.CD_WIPESTAT.WAIT : (object)dto.cdWipeStatus);
                cmd.Add(":CD_WIPESYAIN", dto.cdWipeSyain == null ? DBNull.Value : (object)dto.cdWipeSyain);

                return ExecuteNonQuery(cmd);
            }

        }
        #endregion

        #region UPDATE
        /// <summary>
        /// 車両実績の来店通知IDを取り換える
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="befRttId"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        public int UpDateRttChange(string kaisyaCd, decimal vclCd, decimal workActNo, decimal? befRttId, decimal? aftrRttId)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE                           ");
            sb.AppendLine("   TVWL313T                       ");
            sb.AppendLine(" SET                              ");
            sb.AppendLine("    CD_RTT       = :AFTER_CD_RTT  ");
            sb.AppendLine("  , CD_RTTOLD    = :BEFORE_CD_RTT ");
            sb.AppendLine("  , DT_KOSIN     = :now           ");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA     ");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL        ");
            sb.AppendLine(" AND NO_WORKACT  = :NO_WORKACT    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":NO_WORKACT", workActNo);

                cmd.Add(":BEFORE_CD_RTT", befRttId == null ? DBNull.Value : (object)befRttId);
                cmd.Add(":AFTER_CD_RTT", aftrRttId == null ? DBNull.Value : (object)aftrRttId);

                cmd.Add(":now", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両実績の予約IDを変更(削除)する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public int UpdateYoyakuDelete(string kaisyaCd, decimal vclCd, decimal cdYoyaku)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE                           ");
            sb.AppendLine("   TVWL313T                       ");
            sb.AppendLine(" SET                              ");
            sb.AppendLine("    CD_YOYAKU    = NULL           ");
            sb.AppendLine("  , CD_RTT       = NULL           ");
            sb.AppendLine("  , DD_WASHPLAN  = NULL           ");
            sb.AppendLine("  , NO_WASH      = NULL           ");
            sb.AppendLine("  , DT_KOSIN     = :now           ");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA     ");
            sb.AppendLine(" AND CD_VCL      = :CD_VCL        ");
            sb.AppendLine(" AND CD_YOYAKU   = :CD_YOYAKU     ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":CD_YOYAKU", cdYoyaku);
                cmd.Add(":now", DateTime.Now);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region 洗車リスト(TVWL315T)
    public class TVWL315TRepository : BaseRepository, ITVWL315TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL315TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELECT
        public TVWL315TDTO Select(string cdKaisya, string cdTenpo, string washplan, int washNo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA    ");
                sb.AppendLine("      , CD_TENPO     ");
                sb.AppendLine("      , DD_WASHPLAN  ");
                sb.AppendLine("      , CD_KAISYA    ");
                sb.AppendLine("      , CD_TENPO     ");
                sb.AppendLine("      , DD_WASHPLAN  ");
                sb.AppendLine("      , NO_WASH      ");
                sb.AppendLine("      , CD_VCL       ");
                sb.AppendLine("      , CD_YOYAKU    ");
                sb.AppendLine("      , CD_RTT       ");
                sb.AppendLine("      , KB_RESERV    ");
                sb.AppendLine("      , KB_LINK      ");
                sb.AppendLine("      , KB_SCSUPPORT ");
                sb.AppendLine("      , DT_WORKCOMP  ");
                sb.AppendLine("      , KB_DELETE    ");
                sb.AppendLine("      , DD_SGYOED    ");
                sb.AppendLine("      , TM_SGYOED    ");
                sb.AppendLine("      , DT_SETEXPR   ");
                sb.AppendLine("      , DD_HKYOTEI   ");
                sb.AppendLine("      , TM_HKYOTEI   ");
                sb.AppendLine("      , CD_JISEKIST  ");
                sb.AppendLine("      , DT_DISABLED  ");
                sb.AppendLine("      , FL_RESTORE   ");
                sb.AppendLine("      , DT_SAKUSEI   ");
                sb.AppendLine("      , DT_KOSIN     ");
                sb.AppendLine("      , CD_SKSISYA   ");
                sb.AppendLine("      , CD_KSNSYA    ");
                sb.AppendLine("      , CD_SKSIKINO  ");
                sb.AppendLine("      , CD_KSNKINO   ");
                sb.AppendLine("   FROM TVWL315T     ");
                sb.AppendLine("   WHERE CD_HANBAITEN   = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA   = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_TENPO    = :CD_TENPO   ");
                sb.AppendLine("     AND TRIM(DD_WASHPLAN) = :DD_WASHPLAN ");
                sb.AppendLine("     AND NO_WASH = :NO_WASH ");
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":DD_WASHPLAN", washplan);
                cmd.Add(":NO_WASH", washNo);

                cmd.CommandText = sb.ToString();
                Fill(dt, cmd);

                var rDto = new TVWL315TDTO();
                CommonUtil.SetDTOValueFromDataTable(rDto, dt);

                return rDto;
            }
        }
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        /// <summary>
        /// 来店通知IDを変更
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="befRttId"></param>
        /// <param name="aftrRttId"></param>
        /// <returns></returns>
        public int UpDateRtt(string kaisyaCd, string cdTenpo, string washPlan, decimal noWash, decimal rttId)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE                           ");
            sb.AppendLine("   TVWL315T                       ");
            sb.AppendLine(" SET                              ");
            sb.AppendLine("    CD_RTT       = :CD_RTT        ");
            sb.AppendLine("  , DT_KOSIN     = SYSTIMESTAMP   ");
            sb.AppendLine("  , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("  , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("WHERE                             ");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND CD_KAISYA   = :CD_KAISYA     ");
            sb.AppendLine(" AND CD_TENPO    = :CD_TENPO      ");
            sb.AppendLine(" AND DD_WASHPLAN = :DD_WASHPLAN   ");
            sb.AppendLine(" AND NO_WASH     = :NO_WASH       ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", cdTenpo);

                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":DD_WASHPLAN", washPlan);
                cmd.Add(":NO_WASH", noWash);

                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// NULL許可要素のバインド変数をDbCommandに追加するための無名関数を作成し返す
        /// </summary>
        /// <param name="cmd">バインド変数を追加する対象のDbCommand</param>
        /// <returns></returns>
        private Action<string, object> CreateAddNullable(DbCommand cmd)
        {
            return new Action<string, object>((param, value) =>
            {
                if (value != null)
                {
                    cmd.Add(param, value);
                }
                else
                {
                    cmd.Add(param, DBNull.Value);
        }
            });
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">更新内容</param>
        /// <returns>更新件数</returns>
        public int Update(TVWL315TDTO dto)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" UPDATE TVWL315T                      ");
            sb.AppendLine("    SET CD_VCL       = :CD_VCL        ");
            sb.AppendLine("      , CD_YOYAKU    = :CD_YOYAKU     ");
            sb.AppendLine("      , CD_RTT       = :CD_RTT        ");
            sb.AppendLine("      , KB_RESERV    = :KB_RESERV     ");
            sb.AppendLine("      , KB_LINK      = :KB_LINK       ");
            sb.AppendLine("      , KB_SCSUPPORT = :KB_SCSUPPORT  ");
            sb.AppendLine("      , DT_WORKCOMP  = :DT_WORKCOMP   ");
            sb.AppendLine("      , KB_DELETE    = :KB_DELETE     ");
            sb.AppendLine("      , DD_SGYOED    = :DD_SGYOED     ");
            sb.AppendLine("      , TM_SGYOED    = :TM_SGYOED     ");
            sb.AppendLine("      , DT_SETEXPR   = :DT_SETEXPR    ");
            sb.AppendLine("      , DD_HKYOTEI   = :DD_HKYOTEI    ");
            sb.AppendLine("      , TM_HKYOTEI   = :TM_HKYOTEI    ");
            sb.AppendLine("      , CD_JISEKIST  = :CD_JISEKIST   ");
            sb.AppendLine("      , DT_DISABLED  = :DT_DISABLED   ");
            sb.AppendLine("      , FL_RESTORE   = :FL_RESTORE    ");

            sb.AppendLine("      , DT_KOSIN     = SYSTIMESTAMP   ");
            sb.AppendLine("      , CD_KSNSYA    = :USER_ID       ");
            sb.AppendLine("      , CD_KSNKINO   = :PROGRAM_ID    ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN  ");
            sb.AppendLine("    AND CD_KAISYA    = :CD_KAISYA     ");
            sb.AppendLine("    AND CD_TENPO     = :CD_TENPO      ");
            sb.AppendLine("    AND DD_WASHPLAN  = :DD_WASHPLAN   ");
            sb.AppendLine("    AND NO_WASH      = :NO_WASH       ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":DD_WASHPLAN", dto.DdWashplan);
                cmd.Add(":NO_WASH", dto.NoWash);

                var addNullable = CreateAddNullable(cmd);

                cmd.Add(":CD_VCL", dto.CdVcl);
                addNullable(":CD_YOYAKU", dto.CdYoyaku);
                addNullable(":CD_RTT", dto.CdRtt);
                cmd.Add(":KB_RESERV", dto.KbReserv);
                cmd.Add(":KB_LINK", dto.KbLink);
                cmd.Add(":KB_SCSUPPORT", dto.KbScSupport);
                cmd.Add(":DT_WORKCOMP", dto.DtWorkComp);
                cmd.Add(":KB_DELETE", dto.KbDelete);
                addNullable(":DD_SGYOED", dto.DdSgyoEd);
                addNullable(":TM_SGYOED", dto.TmSgyoEd);
                addNullable(":DT_SETEXPR", dto.DtSetExpr);
                addNullable(":DD_HKYOTEI", dto.DdHkYotei);
                addNullable(":TM_HKYOTEI", dto.TmHkYotei);
                addNullable(":CD_JISEKIST", dto.CdJissekiSt);
                addNullable(":DT_DISABLED", dto.DtDisabled);
                cmd.Add(":FL_RESTORE", dto.FlRestore);
                                                                                
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region スタッフスケジュール(TVWL317T)
    public class TVWL317TRepository : BaseRepository, ITVWL317TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL317TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELET
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region SC応対リスト(TVWL318T)
    public class TVWL318TRepository : BaseRepository, ITVWL318TRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL318TRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELET
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region マスタ


    #region ドリンクマスタ(TVWL303M)
    public class TVWL303MRepository : BaseRepository, ITVWL303MRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303MRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELET
        /// <summary>
        /// ドリンクマスタを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="tenpoCd"></param>
        /// <returns>List<TVWL314MDTO></returns>
        public List<TVWL303MDTO> SelectAll(string cdKaisya, string cdTenpo)
        {
            TVWL303MDTO dto = new TVWL303MDTO()
            {
                CdKaisya = cdKaisya,
                CdTenpo = cdTenpo,
            };
            return this.SelectAll(dto);
        }

        /// <summary>
        /// ドリンクマスタを取得する
        /// </summary>
        /// <param name="aDto"></param>
        /// <returns>List<TVWL314MDTO></returns>
        private List<TVWL303MDTO> SelectAll(TVWL303MDTO aDto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA     ");
                sb.AppendLine("      , CD_TENPO      ");
                sb.AppendLine("      , CD_DRINK      ");
                sb.AppendLine("      , MJ_DNAME      ");
                sb.AppendLine("      , MJ_DNAMEA     ");
                sb.AppendLine("      , NU_DISPORDR   ");
                sb.AppendLine("      , KB_DISP       ");
                sb.AppendLine("      , KB_DELETE     ");
                sb.AppendLine("      , DT_SAKUSEI    ");
                sb.AppendLine("      , DT_KOSIN      ");
                sb.AppendLine("      , CD_SKSISYA    ");
                sb.AppendLine("      , CD_KSNSYA     ");
                sb.AppendLine("      , CD_SKSIKINO   ");
                sb.AppendLine("      , CD_KSNKINO    ");
                sb.AppendLine("   FROM TVWL303M      ");
                sb.AppendLine("   WHERE CD_HANBAITEN = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA   = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_TENPO    = :CD_TENPO   ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", aDto.CdKaisya);
                cmd.Add(":CD_TENPO", aDto.CdTenpo);
                Fill(dt, cmd);

                List<TVWL303MDTO> rDto = new List<TVWL303MDTO>();
                CommonUtil.SetDTOListValueFromDataTable(rDto, dt);

                return rDto;
            }
        }
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion
    }
    #endregion

    #region 洗車時間枠マスタ(TVWL314M)
    public class TVWL314MRepository : BaseRepository, ITVWL314MRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL314MRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        private const int TMWASHHOUR_DEFAULT = 999;
        #endregion

        #region SELET
        /// <summary>
        /// 洗車計画日単位のデータを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="ddWashPlan"></param>
        /// <param name="tmWashHour"></param>
        /// <returns>List<TVWL314MDTO></returns>
        public List<TVWL314MDTO> Select(string cdKaisya, string cdTenpo, string ddWashPlan, int tmWashHour = TMWASHHOUR_DEFAULT)
        {
            TVWL314MDTO dto = new TVWL314MDTO()
            {
                CdKaisya = cdKaisya,
                CdTenpo = cdTenpo,
                DdWashplan = ddWashPlan,
                TmWashHour = tmWashHour
            };
            return this.Select(dto);
        }

        /// <summary>
        /// 洗車時間枠マスタを取得する
        /// </summary>
        /// <param name="aDto"></param>
        /// <returns>List<TVWL314MDTO></returns>
        private List<TVWL314MDTO> Select(TVWL314MDTO aDto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA    ");
                sb.AppendLine("      , CD_TENPO     ");
                sb.AppendLine("      , DD_WASHPLAN  ");
                sb.AppendLine("      , TM_WASHHOUR  ");
                sb.AppendLine("      , NO_HOURSPEC  ");
                sb.AppendLine("      , NO_WPEOPLE   ");
                sb.AppendLine("      , DT_SAKUSEI   ");
                sb.AppendLine("      , DT_KOSIN     ");
                sb.AppendLine("      , CD_SKSISYA   ");
                sb.AppendLine("      , CD_KSNSYA    ");
                sb.AppendLine("      , CD_SKSIKINO  ");
                sb.AppendLine("      , CD_KSNKINO   ");
                sb.AppendLine("   FROM TVWL314M      ");
                sb.AppendLine("   WHERE CD_HANBAITEN   = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA   = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_TENPO    = :CD_TENPO   ");
                sb.AppendLine("     AND TRIM(DD_WASHPLAN) = :DD_WASHPLAN ");
                if (aDto.TmWashHour != TMWASHHOUR_DEFAULT)
                {
                    sb.AppendLine("     AND TM_WASHHOUR = :TM_WASHHOUR");
                }
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", aDto.CdKaisya);
                cmd.Add(":CD_TENPO", aDto.CdTenpo);
                cmd.Add(":DD_WASHPLAN", aDto.DdWashplan);
                if (aDto.TmWashHour != TMWASHHOUR_DEFAULT)
                {
                    cmd.Add(":TM_WASHHOUR", aDto.TmWashHour);
                }
                Fill(dt, cmd);

                List<TVWL314MDTO> rDto = new List<TVWL314MDTO>();
                CommonUtil.SetDTOListValueFromDataTable(rDto, dt);

                return rDto;
            }
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 洗車時間枠マスタの追加
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int Insert(TVWL314MDTO dto)
        {
            var sb = new StringBuilder();

            sb.AppendLine("-- 洗車時間枠マスタ登録(AC9L00250)              ");
            sb.AppendLine(" INSERT ");
            sb.AppendLine("   INTO TVWL314M (   ");
            sb.AppendLine("        CD_HANBAITEN ");
            sb.AppendLine("      , CD_KAISYA    ");
            sb.AppendLine("      , CD_TENPO     ");
            sb.AppendLine("      , DD_WASHPLAN  ");
            sb.AppendLine("      , TM_WASHHOUR  ");
            sb.AppendLine("      , NO_HOURSPEC  ");
            sb.AppendLine("      , NO_WPEOPLE   ");
            sb.AppendLine("      , DT_SAKUSEI   ");
            sb.AppendLine("      , DT_KOSIN     ");
            sb.AppendLine("      , CD_SKSISYA   ");
            sb.AppendLine("      , CD_KSNSYA    ");
            sb.AppendLine("      , CD_SKSIKINO  ");
            sb.AppendLine("      , CD_KSNKINO   ");
            sb.AppendLine(" ) ");
            sb.AppendLine(" VALUES ( ");
            sb.AppendLine("        :CD_HANBAITEN ");
            sb.AppendLine("      , :CD_KAISYA    ");
            sb.AppendLine("      , :CD_TENPO     ");
            sb.AppendLine("      , :DD_WASHPLAN  ");
            sb.AppendLine("      , :TM_WASHHOUR  ");
            sb.AppendLine("      , :NO_HOURSPEC  ");
            sb.AppendLine("      , :NO_WPEOPLE   ");
            sb.AppendLine("      , SYSTIMESTAMP  ");
            sb.AppendLine("      , SYSTIMESTAMP  ");
            sb.AppendLine("      , :CD_SKSISYA   ");
            sb.AppendLine("      , :CD_KSNSYA    ");
            sb.AppendLine("      , :CD_SKSIKINO  ");
            sb.AppendLine("      , :CD_KSNKINO   ");
            sb.AppendLine(" )                      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                /* 販売店コード */
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

                /* 主キー */
                cmd.Add(":CD_KAISYA", dto.CdKaisya);
                cmd.Add(":CD_TENPO", dto.CdTenpo);
                cmd.Add(":DD_WASHPLAN", dto.DdWashplan);
                cmd.Add(":TM_WASHHOUR", dto.TmWashHour);

                /* DB登録パラメータ */
                cmd.Add(":NO_HOURSPEC", dto.NoHourSpec);
                cmd.Add(":NO_WPEOPLE", dto.NoWPeople);
                cmd.Add(":CD_SKSISYA", dto.CdSksisya == null ? UserId : (object)dto.CdSksisya);
                cmd.Add(":CD_SKSIKINO", dto.CdSksikino == null ? ProgramId : (object)dto.CdSksikino);
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya == null ? UserId : (object)dto.CdKsnsya);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino == null ? ProgramId : (object)dto.CdKsnkino);

                return ExecuteNonQuery(cmd);
            }

        }

        /// <summary>
        /// 洗車時間枠マスタの追加
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int InsertAll(List<TVWL314MDTO> dto)
        {
            var sb = new StringBuilder();

            sb.AppendLine("-- 洗車時間枠マスタ登録(AC9L00250)              ");
            sb.AppendLine(" INSERT ");
            sb.AppendLine("   INTO TVWL314M (   ");
            sb.AppendLine("        CD_HANBAITEN ");
            sb.AppendLine("      , CD_KAISYA    ");
            sb.AppendLine("      , CD_TENPO     ");
            sb.AppendLine("      , DD_WASHPLAN  ");
            sb.AppendLine("      , TM_WASHHOUR  ");
            sb.AppendLine("      , NO_HOURSPEC  ");
            sb.AppendLine("      , NO_WPEOPLE   ");
            sb.AppendLine("      , DT_SAKUSEI   ");
            sb.AppendLine("      , DT_KOSIN     ");
            sb.AppendLine("      , CD_SKSISYA   ");
            sb.AppendLine("      , CD_KSNSYA    ");
            sb.AppendLine("      , CD_SKSIKINO  ");
            sb.AppendLine("      , CD_KSNKINO   ");
            sb.AppendLine(" ) ");
            sb.AppendLine(" VALUES ( ");
            sb.AppendLine("        :CD_HANBAITEN ");
            sb.AppendLine("      , :CD_KAISYA    ");
            sb.AppendLine("      , :CD_TENPO     ");
            sb.AppendLine("      , :DD_WASHPLAN  ");
            sb.AppendLine("      , :TM_WASHHOUR  ");
            sb.AppendLine("      , :NO_HOURSPEC  ");
            sb.AppendLine("      , :NO_WPEOPLE   ");
            sb.AppendLine("      , SYSTIMESTAMP  ");
            sb.AppendLine("      , SYSTIMESTAMP  ");
            sb.AppendLine("      , :CD_SKSISYA   ");
            sb.AppendLine("      , :CD_KSNSYA    ");
            sb.AppendLine("      , :CD_SKSIKINO  ");
            sb.AppendLine("      , :CD_KSNKINO   ");
            sb.AppendLine(" )                      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                foreach (var data in dto)
                {
                    /* 販売店コード */
                    cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

                    /* 主キー */
                    cmd.Add(":CD_KAISYA", data.CdKaisya);
                    cmd.Add(":CD_TENPO", data.CdTenpo);
                    cmd.Add(":DD_WASHPLAN", data.DdWashplan);
                    cmd.Add(":TM_WASHHOUR", data.TmWashHour);

                    /* DB登録パラメータ */
                    cmd.Add(":NO_HOURSPEC", data.NoHourSpec);
                    cmd.Add(":NO_WPEOPLE", data.NoWPeople);
                    cmd.Add(":CD_SKSISYA", data.CdSksisya == null ? UserId : (object)data.CdSksisya);
                    cmd.Add(":CD_SKSIKINO", data.CdSksikino == null ? ProgramId : (object)data.CdSksikino);
                    cmd.Add(":CD_KSNSYA", data.CdKsnsya == null ? UserId : (object)data.CdKsnsya);
                    cmd.Add(":CD_KSNKINO", data.CdKsnkino == null ? ProgramId : (object)data.CdKsnkino);

                    int ret = ExecuteNonQuery(cmd);
                }

                return dto.Count;
            }

        }
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        /// <summary>
        /// 洗車時間枠マスタの削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Delete(string cdKaisya, string cdTenpo, string ddWashPlan)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車作業時間マスタの削除            ");
            sb.AppendLine(" DELETE FROM TVWL314M                   ");
            sb.AppendLine("       WHERE CD_HANBAITEN   = :CD_HANBAITEN   ");
            sb.AppendLine("         AND CD_KAISYA   = :CD_KAISYA   ");
            sb.AppendLine("         AND CD_TENPO    = :CD_TENPO    ");
            sb.AppendLine("         AND TRIM(DD_WASHPLAN) = :DD_WASHPLAN ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);

                return ExecuteNonQuery(cmd);
            }
        }
        #endregion
    }
    #endregion

    #region 顧客タブマスタ(TVWL315M)
    /// <summary>
    /// 
    /// </summary>
    public class TVWL315MRepository : BaseRepository, ITVWL315MRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL315MRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 全取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<TVWL315MDTO> Select(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA                ");
                sb.AppendLine("      , CD_TENPO                 ");
                sb.AppendLine("      , CD_VTAB                  ");
                sb.AppendLine("      , MJ_VTAB                  ");
                sb.AppendLine("      , NO_DISPORDR              ");
                sb.AppendLine("      , MJ_VTABURL               ");
                sb.AppendLine("      , MJ_VMTITLE               ");
                sb.AppendLine("      , DT_SAKUSEI               ");
                sb.AppendLine("      , DT_KOSIN                 ");
                sb.AppendLine("      , CD_SKSISYA               ");
                sb.AppendLine("      , CD_KSNSYA                ");
                sb.AppendLine("      , CD_SKSIKINO              ");
                sb.AppendLine("      , CD_KSNKINO               ");
                sb.AppendLine("      , KB_BADGE                 ");
                sb.AppendLine("      , KB_VTAB                  ");
                sb.AppendLine("   FROM TVWL315M                 ");
                sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN   ");
                sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA   ");
                sb.AppendLine("    AND CD_TENPO  = :CD_TENPO    ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                Fill(dt, cmd);

                List<TVWL315MDTO> list = new List<TVWL315MDTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);

                return list;
            }
        }
    }
    #endregion

    #region 洗車作業人数マスタ(TVWL320M)
    public class TVWL320MRepository : BaseRepository, ITVWL320MRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL320MRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELECT
        /// <summary>
        /// 人数単位のデータを取得する
        /// </summary>
        /// <param name="aDto"></param>
        /// <returns></returns>
        public List<TVWL320MDTO> SelectAll(string cdKaisya, string cdTenpo)
        {
            TVWL320MDTO dto = new TVWL320MDTO()
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo
            };
            return this.SelectAll(dto);
        }

        /// <summary>
        /// 人数単位のデータを取得する
        /// </summary>
        /// <param name="aDto"></param>
        /// <returns></returns>
        public TVWL320MDTO Select(string cdKaisya, string cdTenpo, decimal noPeople)
        {
            TVWL320MDTO dto = new TVWL320MDTO()
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo,
                noWashPeople = noPeople
            };
            return this.Select(dto);
        }

        /// <summary>
        /// 洗車作業人数マスタを1件取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private List<TVWL320MDTO> SelectAll(TVWL320MDTO aDto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA     ");
                sb.AppendLine("      , CD_TENPO      ");
                sb.AppendLine("      , NO_WPEOPLE    ");
                sb.AppendLine("      , NO_HOURSPEC   ");
                sb.AppendLine("      , DT_SAKUSEI    ");
                sb.AppendLine("      , FL_WDEFAULT   ");
                sb.AppendLine("      , DT_KOSIN      ");
                sb.AppendLine("      , CD_SKSISYA    ");
                sb.AppendLine("      , CD_KSNSYA     ");
                sb.AppendLine("      , CD_SKSIKINO   ");
                sb.AppendLine("      , CD_KSNKINO    ");
                sb.AppendLine("   FROM TVWL320M      ");
                sb.AppendLine("   WHERE CD_HANBAITEN  = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA  = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_TENPO   = :CD_TENPO   ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", aDto.cdKaisya);
                cmd.Add(":CD_TENPO", aDto.cdTenpo);
                Fill(dt, cmd);

                List<TVWL320MDTO> rDtoList = new List<TVWL320MDTO>();
                CommonUtil.SetDTOListValueFromDataTable(rDtoList, dt);

                return rDtoList;
            }
        }


        /// <summary>
        /// 洗車作業人数マスタを1件取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private TVWL320MDTO Select(TVWL320MDTO aDto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA     ");
                sb.AppendLine("      , CD_TENPO      ");
                sb.AppendLine("      , NO_WPEOPLE    ");
                sb.AppendLine("      , NO_HOURSPEC   ");
                sb.AppendLine("      , DT_SAKUSEI    ");
                sb.AppendLine("      , DT_KOSIN      ");
                sb.AppendLine("      , CD_SKSISYA    ");
                sb.AppendLine("      , CD_KSNSYA     ");
                sb.AppendLine("      , CD_SKSIKINO   ");
                sb.AppendLine("      , CD_KSNKINO    ");
                sb.AppendLine("   FROM TVWL320M      ");
                sb.AppendLine("   WHERE CD_HANBAITEN  = :CD_HANBAITEN  ");
                sb.AppendLine("     AND CD_KAISYA  = :CD_KAISYA  ");
                sb.AppendLine("     AND CD_TENPO   = :CD_TENPO   ");
                sb.AppendLine("     AND NO_WPEOPLE = :NO_WPEOPLE ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", aDto.cdKaisya);
                cmd.Add(":CD_TENPO", aDto.cdTenpo);
                cmd.Add(":NO_WPEOPLE", aDto.noWashPeople);
                Fill(dt, cmd);

                TVWL320MDTO rDto = new TVWL320MDTO();
                rDto.rCnt = dt.Rows.Count;
                CommonUtil.SetDTOValueFromDataTable(rDto, dt);

                return rDto;
            }
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 洗車作業人数マスタの追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Insert(TVWL320MDTO dto)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車作業人数マスタの追加 ");
            sb.AppendLine(" INSERT INTO TVWL320M(  ");
            sb.AppendLine("   CD_HANBAITEN,        ");
            sb.AppendLine("   CD_KAISYA,           ");
            sb.AppendLine("   CD_TENPO,            ");
            sb.AppendLine("   NO_WPEOPLE,          ");
            sb.AppendLine("   NO_HOURSPEC,         ");
            sb.AppendLine("   FL_WDEFAULT,         ");
            sb.AppendLine("   DT_SAKUSEI,          ");
            sb.AppendLine("   DT_KOSIN,            ");
            sb.AppendLine("   CD_SKSISYA,          ");
            sb.AppendLine("   CD_KSNSYA,           ");
            sb.AppendLine("   CD_SKSIKINO,         ");
            sb.AppendLine("   CD_KSNKINO           ");
            sb.AppendLine(" ) VALUES(              ");
            sb.AppendLine("   :CD_HANBAITEN,       ");
            sb.AppendLine("   :CD_KAISYA,          ");
            sb.AppendLine("   :CD_TENPO,           ");
            sb.AppendLine("   :NO_WPEOPLE,         ");
            sb.AppendLine("   :NO_HOURSPEC,        ");
            sb.AppendLine("   :FL_WDEFAULT,        ");
            sb.AppendLine("   SYSTIMESTAMP,        ");
            sb.AppendLine("   SYSTIMESTAMP,        ");
            sb.AppendLine("   :CD_SKSISYA,         ");
            sb.AppendLine("   :CD_KSNSYA,          ");
            sb.AppendLine("   :CD_SKSIKINO,        ");
            sb.AppendLine("   :CD_KSNKINO          ");
            sb.AppendLine(" )                      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                /* 販売店コード */
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

                /* 主キー */
                cmd.Add(":CD_KAISYA", dto.cdKaisya);
                cmd.Add(":CD_TENPO", dto.cdTenpo);
                cmd.Add(":NO_WPEOPLE", dto.noWashPeople);

                /* DB登録パラメータ */
                cmd.Add(":NO_HOURSPEC", dto.noHourSpec);
                cmd.Add(":FL_WDEFAULT", dto.flWashDefault);
                cmd.Add(":CD_SKSISYA", dto.CdSksisya == null ? UserId : (object)dto.CdSksisya);
                cmd.Add(":CD_SKSIKINO", dto.CdSksikino == null ? ProgramId : (object)dto.CdSksikino);
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya == null ? UserId : (object)dto.CdKsnsya);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino == null ? ProgramId : (object)dto.CdKsnkino);

                return ExecuteNonQuery(cmd);
            }

        }
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        /// <summary>
        /// 洗車作業人数マスタの削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public int DeleteAll(string cdKaisya, string cdTenpo)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車作業時間マスタの削除            ");
            sb.AppendLine(" DELETE FROM TVWL320M                   ");
            sb.AppendLine("       WHERE CD_HANBAITEN   = :CD_HANBAITEN   ");
            sb.AppendLine("         AND CD_KAISYA   = :CD_KAISYA   ");
            sb.AppendLine("         AND CD_TENPO    = :CD_TENPO    ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 洗車作業人数マスタの削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Delete(string cdKaisya, string cdTenpo, decimal noPeople)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車作業時間マスタの削除            ");
            sb.AppendLine(" DELETE FROM TVWL320M                   ");
            sb.AppendLine("       WHERE CD_HANBAITEN   = :CD_HANBAITEN   ");
            sb.AppendLine("         AND CD_KAISYA   = :CD_KAISYA   ");
            sb.AppendLine("         AND CD_TENPO    = :CD_TENPO    ");
            sb.AppendLine("         AND NO_WPEOPLE  = :NO_WPEOPLE  ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":NO_WPEOPLE", noPeople);

                return ExecuteNonQuery(cmd);
            }
        }
        #endregion
    }
    #endregion

    #region 洗車作業時間マスタ(TVWL321M)
    public class TVWL321MRepository : BaseRepository, ITVWL321MRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL321MRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region SELET
        /// <summary>
        /// 洗車枠計画単位で取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="ddWashSpec"></param>
        /// <param name="noWashSpec"></param>
        /// <returns></returns>
        public TVWL321MDTO Select(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting)
        {
            TVWL321MDTO dto = new TVWL321MDTO()
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo,
                ddWashSpec = ddWashSpec,
                noWashSetting = noWashSetting
            };
            return this.Select(dto);
        }

        /// <summary>
        /// 洗車枠計画単位を1件取得する
        /// </summary>
        /// <param name="aDto"></param>
        /// <returns></returns>
        private TVWL321MDTO Select(TVWL321MDTO aDto)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" SELECT CD_KAISYA     ");
                sb.AppendLine("      , CD_TENPO      ");
                sb.AppendLine("      , DD_WASHSPEC   ");
                sb.AppendLine("      , NO_WSETTING   ");
                sb.AppendLine("      , FL_WDEFAULT   ");
                sb.AppendLine("      , TM_WSPECST    ");
                sb.AppendLine("      , TM_WSPECED    ");
                sb.AppendLine("      , NO_WPEOPLE    ");
                sb.AppendLine("      , DT_SAKUSEI    ");
                sb.AppendLine("      , DT_KOSIN      ");
                sb.AppendLine("      , CD_SKSISYA    ");
                sb.AppendLine("      , CD_KSNSYA     ");
                sb.AppendLine("      , CD_SKSIKINO   ");
                sb.AppendLine("      , CD_KSNKINO    ");
                sb.AppendLine("   FROM TVWL321M      ");
                sb.AppendLine("   WHERE CD_KAISYA   = :CD_KAISYA   ");
                sb.AppendLine("     AND CD_TENPO    = :CD_TENPO    ");
                sb.AppendLine("     AND DD_WASHSPEC = :DD_WASHSPEC ");
                sb.AppendLine("     AND NO_WSETTING = :NO_WSETTING ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", aDto.cdKaisya);
                cmd.Add(":CD_TENPO", aDto.cdTenpo);
                cmd.Add(":DD_WASHSPEC", aDto.noWashPeople);
                cmd.Add(":NO_WSETTING", aDto.noWashPeople);
                Fill(dt, cmd);

                TVWL321MDTO rDto = new TVWL321MDTO();
                rDto.rCnt = dt.Rows.Count;
                CommonUtil.SetDTOValueFromDataTable(rDto, dt);

                return rDto;
            }
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 洗車作業時間マスタの追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Insert(TVWL321MDTO dto)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車作業時間マスタの追加 ");
            sb.AppendLine(" INSERT INTO TVWL321M(  ");
            sb.AppendLine("   CD_HANBAITEN,        ");
            sb.AppendLine("   CD_KAISYA,           ");
            sb.AppendLine("   CD_TENPO,            ");
            //sb.AppendLine("   DD_WASHSPEC,         ");
            sb.AppendLine("   NO_WSETTING,         ");
            sb.AppendLine("   FL_WDEFAULT,         ");
            sb.AppendLine("   TM_WSPECST,          ");
            sb.AppendLine("   TM_WSPECED,          ");
            sb.AppendLine("   NO_WPEOPLE,          ");
            sb.AppendLine("   DT_SAKUSEI,          ");
            sb.AppendLine("   DT_KOSIN,            ");
            sb.AppendLine("   CD_SKSISYA,          ");
            sb.AppendLine("   CD_KSNSYA,           ");
            sb.AppendLine("   CD_SKSIKINO,         ");
            sb.AppendLine("   CD_KSNKINO           ");
            sb.AppendLine(" ) VALUES(              ");
            sb.AppendLine("   :CD_HANBAITEN,       ");
            sb.AppendLine("   :CD_KAISYA,          ");
            sb.AppendLine("   :CD_TENPO,           ");
            //sb.AppendLine("   :DD_WASHSPEC,        ");
            sb.AppendLine("   :NO_WSETTING,        ");
            sb.AppendLine("   :FL_WDEFAULT,        ");
            sb.AppendLine("   :TM_WSPECST,         ");
            sb.AppendLine("   :TM_WSPECED,         ");
            sb.AppendLine("   :NO_WPEOPLE,         ");
            sb.AppendLine("   SYSTIMESTAMP,        ");
            sb.AppendLine("   SYSTIMESTAMP,        ");
            sb.AppendLine("   :CD_SKSISYA,         ");
            sb.AppendLine("   :CD_KSNSYA,          ");
            sb.AppendLine("   :CD_SKSIKINO,        ");
            sb.AppendLine("   :CD_KSNKINO          ");
            sb.AppendLine(" )                      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                /* 販売店コード */
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

                /* 主キー */
                cmd.Add(":CD_KAISYA", dto.cdKaisya);
                cmd.Add(":CD_TENPO", dto.cdTenpo);

                //cmd.Add(":DD_WASHSPEC", dto.ddWashSpec);
                cmd.Add(":NO_WSETTING", dto.noWashSetting);
                cmd.Add(":FL_WDEFAULT", (dto.flWashDefault == null ? "0" : dto.flWashDefault));
                cmd.Add(":TM_WSPECST", dto.tmWashSpecStart);
                cmd.Add(":TM_WSPECED", dto.tmWashSpecEnd);
                cmd.Add(":NO_WPEOPLE", dto.noWashPeople);

                /* DB登録パラメータ */
                cmd.Add(":CD_SKSISYA", dto.CdSksisya == null ? UserId : (object)dto.CdSksisya);
                cmd.Add(":CD_SKSIKINO", dto.CdSksikino == null ? ProgramId : (object)dto.CdSksikino);
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya == null ? UserId : (object)dto.CdKsnsya);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino == null ? ProgramId : (object)dto.CdKsnkino);

                return ExecuteNonQuery(cmd);
            }

        }
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        /// <summary>
        /// 洗車作業時間マスタの削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Delete(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車作業時間マスタの削除              ");
            sb.AppendLine(" DELETE FROM TVWL321M                     ");
            sb.AppendLine("       WHERE CD_KAISYA = :CD_KAISYA       ");
            sb.AppendLine("         AND CD_TENPO  = :CD_TENPO        ");
            sb.AppendLine("         AND DD_WASHSPEC  = :DD_WASHSPEC  ");
            sb.AppendLine("         AND NO_WSETTING  = :NO_WSETTING  ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":DD_WASHSPEC", ddWashSpec);
                cmd.Add(":NO_WSETTING", noWashSetting);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 洗車作業時間マスタの削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        public int Delete(string cdKaisya, string cdTenpo)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- 洗車作業時間マスタの削除              ");
            sb.AppendLine(" DELETE FROM TVWL321M                     ");
            sb.AppendLine("       WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("         AND CD_KAISYA = :CD_KAISYA       ");
            sb.AppendLine("         AND CD_TENPO  = :CD_TENPO        ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                return ExecuteNonQuery(cmd);
            }
        }
        #endregion
    }
    #endregion

    #endregion
}
