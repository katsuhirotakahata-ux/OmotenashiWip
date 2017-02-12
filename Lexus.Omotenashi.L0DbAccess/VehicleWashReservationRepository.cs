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
            var sb = new StringBuilder();

            DbCommand cmd = Connection.CreateCommand();

            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);

            //return ExecuteNonQuery(cmd);
            return 0;
        }
        #endregion

        #endregion
    }
}
