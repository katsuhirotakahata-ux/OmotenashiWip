using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IReservationRepository
    {
        /// <summary>
        /// おもてなし_車両基本を取得します。
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        TVWL011TDTO GetVehicleInfo(decimal cdVcl, decimal cdCstmr);

        /// <summary>
        /// おもてなし_顧客基本を取得します。
        /// </summary>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        TVWL010TDTO GetCustomerInfo(decimal cdCstmr);

        /// <summary>
        /// 予約情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        TVWL101TDTO GetReservationInfo(decimal cdYoyaku);

        /// <summary>
        /// 予約情報を元に該当の予約の顧客車両に紐づく来店通知を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        DataTable GetRaitenTuti(decimal yoyakuCd);

        /// <summary>
        /// 予約情報を元に該当の予約に紐づく来店通知を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        DataTable GetRaitenTutiToReserv(decimal yoyakuCd);

        /// <summary>
        /// 予約に紐づく洗車Noを取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        decimal? GetNoWash(decimal yoyakuCd);
    }
}
