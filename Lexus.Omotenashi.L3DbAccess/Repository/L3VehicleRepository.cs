using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IL3VehicleRepository _L3VehicleRepository = null;
        public IL3VehicleRepository L3VehicleRepository
        {
            get { return _L3VehicleRepository ?? (_L3VehicleRepository = new L3VehicleRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    public class L3VehicleRepository : L3BaseRepository, IL3VehicleRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public L3VehicleRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 車両検索
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="noSeiri"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402_DTO.VehicleData> SearchVehicle(string kaisyaCd, string tenpoCd, string noSeiri)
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

                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.NO_NOSEIRI,
                        L225T.KJ_OKYAKUM,
                        L225T.KN_OKYAKUSE,
                        L225T.KN_OKYAKUME,
                        L225T.KN_SIYOSEI,
                        L225T.KN_SIYOMEI,
                        L225T.DD_UMODORI,
                        L225T.TM_UMODORI,
                        L225T.MJ_UMOKUTEKI,
                        L225T.KJ_RIKUSIM,
                        L225T.KB_NOSYASYU,
                        L225T.CD_NOGYOTAI,
                        L225T.MJ_RTMOKUTEKI
                      FROM
                        TVWL306T L306T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L306T.CD_RTT = L225T.CD_RTT
                      WHERE
                            L306T.CD_KAISYA = :kaisya
                        AND ((    L306T.DT_DELIVERY >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                              AND L306T.DT_DELIVERY <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD'))
                             OR L306T.DT_DELIVERY IS NULL)
                        AND L225T.NO_NOSEIRI LIKE :seiriNo";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":seiriNo", "%" + noSeiri + "%"));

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
    }
}
