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
        /// 代表予約IDを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <returns>代表予約ID</returns>
        DataTable GetRepresentYoyakuId(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtYoyaku, string tmYotei);

        /// <summary>
        /// 予約IDから代表予約IDを取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>代表予約ID</returns>
        DataTable GetRepresentYoyakuIdFromCdYoyaku(decimal cdYoyaku);

        /// <summary>
        /// 予約に紐づく洗車Noを取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        decimal? GetNoWash(decimal yoyakuCd);

        /// <summary>
        /// 予約候補取得
        /// </summary>
        /// <param name="kaisyaCode"></param>
        /// <param name="tenpoCode"></param>
        /// <param name="yoyakuDt"></param>
        /// <param name="noSeiriNo"></param>
        /// <returns></returns>
        List<OptionReservationModel> GetOptionReservationList(string kaisyaCode, string tenpoCode, string yoyakuDt, string noSeiriNo);

        /// <summary>
        /// 来店通知テーブルに既に紐づき済みの予約があるか判定
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        DataTable CheckYoyaku(decimal yoyakuCd);

        /// <summary>
        /// 来店目的Viewに既に紐づき済みの来店通知があるか判定
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        DataTable CheckRaiten(decimal rttCd);

        ///<summary>
        /// 選択した予約候補と来店情報を紐づける
        /// </summary>
        /// <param name="CdYoyaku">予約ID</param>
        /// <param name="MjRtmokuteki">来店通知来店目的名称</param>
        /// <param name="CdTodoid">ToDoリストID</param>
        /// <param name="CdUmokuteki">受付時来店目的コード</param>
        /// <param name="MjUmokuteki">受付時来店目的名称</param>
        /// <param name="DdUmodori">受付時戻り予定日</param>
        /// <param name="TmUmodori">受付時戻り予定時間</param>
        /// <param name="MjMem">メモ</param>
        /// <param name="DdSgyoed">作業終了年月日</param>
        /// <param name="TmSgyoed">作業終了時刻</param>
        /// <returns></returns>
        int UpdateOptionReservationInfo(TVWL225TDTO updatelist);
    }
}
