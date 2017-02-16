using System;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class VehicleWashReservationRepository : BaseRepository, IVehicleWashReservationRepository
    {
        #region コンストラクタ
        public VehicleWashReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        #region 洗車予約登録関数(AC9L30904)
        /// <summary>
        /// 洗車予約登録関数(AC9L30904)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="reservedDate">予約日時</param>
        /// <returns>登録結果</returns>
        public int SetCarWashReservation(string kaisyaCd, string tenpoCd, decimal vclCd, DateTime reservedDate)
        {
#if DEBUG
            return 1;
#else
            var sb = new StringBuilder();
            sb.AppendLine("INSERT                             ");
            sb.AppendLine("  TVWL315T L315T                   ");
            sb.AppendLine("SET                                ");
            sb.AppendLine("WHERE                              ");
            sb.AppendLine("      L315T.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("  AND L315T.CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("  AND L315T.CD_VCL    = :CD_VCL    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":DD_WASHPLAN", reservedDate.ToString("yyyyMMdd"));

                return ExecuteNonQuery(cmd);
            }
#endif
        }
        #endregion

        #endregion
    }
}
