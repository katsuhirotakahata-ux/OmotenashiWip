using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30402Repository _SC9L30402 = null;
        public ISC9L30402Repository SC9L30402
        {
            get { return _SC9L30402 ?? (_SC9L30402 = new SC9L30402Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30402Repository : L3BaseRepository, ISC9L30402Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30402Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 駐車場エリアマスタ取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402_DTO.AreaInfo> GetAreaInfo(string kaisyaCd, string tenpoCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 駐車場エリア情報取得
                      SELECT
                        MJ_PANAMEP,
                        CD_PAREA,
                        KB_PAREA,
                        KB_DISPCAPA,
                        NU_CAPACITY,
                        NU_DISABLE,
                        NU_PAREAORD
                      FROM
                        TVWL306M L306M
                      WHERE
                            L306M.CD_KAISYA = :kaisya
                        AND L306M.CD_TENPO  = :tenpo
                      ORDER BY
                        NU_PAREAORD ASC";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpo", tenpoCd));
                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    foreach (var row in dt.AsEnumerable())
                    {
                        var dto = new SC9L30402_DTO.AreaInfo();
                        CommonUtil.SetDTOValueFromDataTable(dto, row);
                        yield return dto;
                    }
                }
            }
        }

        /// <summary>
        /// 駐車車両情報取得
        /// </summary>
        /// <returns></returns>
        public IEnumerable<SC9L30402_DTO.VehicleData> GetAreaData(string kaisyaCd, IEnumerable<string> parea)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 駐車場エリア情報取得
                      SELECT
                        L306T.CD_VCL,
                        L306T.CD_RTT,
                        L306T.CD_PAREA,
                        L306T.CD_STTSWORK,
                        L306T.KB_KAISOST,
                        L306T.DT_KSIJI,
                        L306T.CD_KASYAIN,

                        L301M.KB_TAREA,

                        L310T.DD_TAITEN,

                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.NO_NOSEIRI,
                        L225T.KN_OKYAKUSE,
                        L225T.KN_OKYAKUME,
                        L225T.KN_SIYOSEI,
                        L225T.KN_SIYOMEI,
                        L225T.DD_UMODORI,
                        L225T.TM_UMODORI,
                        L225T.MJ_UMOKUTEKI,
                        L225T.MJ_RTMOKUTEKI,

                        L101T.CD_MOKUTEKI,
                        L101T.CD_NYUSYUKKO
                      FROM
                        TVWL306T L306T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L306T.CD_RTT = L225T.CD_RTT
                      LEFT JOIN
                        TVWL310T L310T
                      ON
                            L310T.CD_RTT    = L306T.CD_RTT
                        AND L310T.KB_DELETE = :notDel
                      LEFT JOIN
                        TVWL301M L301M
                      ON
                        L301M.CD_TAREA = L310T.CD_TAREA
                      LEFT JOIN
                        TVWL101T L101T
                      ON
                            L101T.CD_VCL     = L306T.CD_VCL
                        AND L101T.DD_HKYOTEI = :today
                      WHERE
                            L306T.CD_KAISYA   = :kaisya
                        AND L306T.DT_DELIVERY IS NULL
                        AND L306T.CD_PAREA    IN ( " + string.Join(", ", parea.Select(s => "'" + s + "'")) + " )";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":notDel", L3Constant.DB.KB_DELETE.NO_DELETE));
                cmd.Parameters.Add(new OracleParameter(":today", DateTime.Now.ToString("yyyyMMdd")));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    foreach (var row in dt.AsEnumerable())
                    {
                        var dto = new SC9L30402_DTO.VehicleData();
                        CommonUtil.SetDTOValueFromDataTable(dto, row);
                        yield return dto;
                    }
                }
            }
        }

        /// <summary>
        /// 納車済車両情報取得
        /// </summary>
        /// <returns></returns>
        public IEnumerable<SC9L30402_DTO.VehicleData> GetDeliveredData(string kaisyaCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 駐車場エリア情報取得
                      SELECT
                        L306T.CD_VCL,
                        L306T.CD_RTT,
                        L306T.CD_PAREA,
                        L306T.CD_STTSWORK,
                        L306T.KB_KAISOST,
                        L306T.DT_KSIJI,
                        L306T.CD_KASYAIN,

                        L301M.KB_TAREA,

                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.NO_NOSEIRI,
                        L225T.KN_OKYAKUSE,
                        L225T.KN_OKYAKUME,
                        L225T.KN_SIYOSEI,
                        L225T.KN_SIYOMEI,
                        L225T.DD_UMODORI,
                        L225T.TM_UMODORI,
                        L225T.MJ_UMOKUTEKI,
                        L225T.MJ_RTMOKUTEKI,

                        L101T.CD_MOKUTEKI,
                        L101T.CD_NYUSYUKKO
                      FROM
                        TVWL306T L306T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L306T.CD_RTT = L225T.CD_RTT
                      LEFT JOIN
                        TVWL310T L310T
                      ON
                            L310T.CD_RTT    = L306T.CD_RTT
                        AND L310T.KB_DELETE = :notDel
                        AND L310T.DD_TAITEN IS NULL
                      LEFT JOIN
                        TVWL301M L301M
                      ON
                        L301M.CD_TAREA = L310T.CD_TAREA
                      LEFT JOIN
                        TVWL101T L101T
                      ON
                            L101T.CD_VCL     = L306T.CD_VCL
                        AND L101T.DD_HKYOTEI = :today
                      WHERE
                            L306T.CD_KAISYA   = :kaisya
                        AND L306T.DT_DELIVERY >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L306T.DT_DELIVERY <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":notDel", L3Constant.DB.KB_DELETE.NO_DELETE));
                cmd.Parameters.Add(new OracleParameter(":today", DateTime.Now.ToString("yyyyMMdd")));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    foreach (var row in dt.AsEnumerable())
                    {
                        var dto = new SC9L30402_DTO.VehicleData();
                        CommonUtil.SetDTOValueFromDataTable(dto, row);
                        yield return dto;
                    }
                }
            }
        }

        /// <summary>
        /// 回送車リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402_DTO.KaisoData> GetKaisoList(string kaisyaCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 回送車情報取得
                      SELECT
                        L306T.CD_VCL,
                        L306T.CD_PAREA,
                        L306T.CD_STTSWORK,
                        L306T.KB_KAISOST,
                        L306T.DT_KSIJI,
                        L306T.CD_KASYAIN,

                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.NO_NOSEIRI,
                        L225T.KN_OKYAKUSE,
                        L225T.KN_OKYAKUME,
                        L225T.KN_SIYOSEI,
                        L225T.KN_SIYOMEI,
                        L225T.MJ_UMOKUTEKI,
                        L225T.DD_UMODORI,
                        L225T.TM_UMODORI,
                        L225T.KB_ONAJI
                      FROM
                        TVWL306T L306T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L306T.CD_RTT = L225T.CD_RTT
                      WHERE
                            L306T.CD_KAISYA = :kaisya
                        AND (L306T.KB_KAISOST = :kaisosiji OR L306T.KB_KAISOST = :kaisochu)";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":kaisochu", L3Constant.DB.KB_KAISOST.ANSWER_DOING));
                cmd.Parameters.Add(new OracleParameter(":kaisosiji", L3Constant.DB.KB_KAISOST.SIJI_DOING));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    foreach (var row in dt.AsEnumerable())
                    {
                        var dto = new SC9L30402_DTO.KaisoData();
                        CommonUtil.SetDTOValueFromDataTable(dto, row);
                        yield return dto;
                    }
                }
            }
        }

        /// <summary>
        /// 顧客ID取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public decimal GetCustomerId(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 回送車情報取得
                      SELECT
                        L310T.CD_CSTMR
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.CD_RTT    = :rtt
                        AND L310T.NO_RCHIP  = :chipNo";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rtt", rttId));
                cmd.Parameters.Add(new OracleParameter(":chipNo", chipNo));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (dt.Rows.Count > 0)
                        return (decimal)dt.Rows[0][0];
                    else
                        return 0;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public int GetVisitorPosition(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 在店情報取得
                      SELECT
                        L310T.DD_TAITEN
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.CD_RTT    = :rtt
                        AND L310T.KB_RCHIP  = :chip";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rtt", rttId));
                cmd.Parameters.Add(new OracleParameter(":chip", L3Constant.DB.KB_RCHIP.PARENT));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (dt.Rows.Count > 0)
                        return dt.Rows[0][0] == DBNull.Value ? 1 : 0;
                    else
                        return -1;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public string GetOutsideAreaCode(string kaisyaCd, string tenpoCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 外出エリアの店内エリアコード取得
                      SELECT
                        L301M.CD_TAREA
                      FROM
                        TVWL301M L301M
                      WHERE
                            L301M.CD_KAISYA = :kaisya
                        AND L301M.CD_TENPO  = :tenpo
                        AND L301M.KB_TAREA  = :out";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":out", L3Constant.DB.KB_TAREA.TENPO_OUT));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (dt.Rows.Count > 0)
                        return dt.Rows[0][0].ToString();
                    else
                        return string.Empty;
                }
            }
        }
    }
}
