using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IFacilityReservationService
    {
        /// <summary>
        /// 施設リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <returns>施設リスト</returns>
        List<FacilityModel> GetFacilityList(string cdKaisya, string cdTenpo, string cdMokuteki, string dtYoyaku);

        /// <summary>
        /// 指定された予約IDの施設予約リストを取得します。
        /// </summary>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>施設予約リスト</returns>
        List<FacilityReservationModel> GetFacilityReservationList(string cdMokuteki, decimal cdYoyaku, string cdKaisya, string cdTenpo, decimal cdRtt = 0);

        /// <summary>
        /// 指定された予約ID以外の施設予約リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>施設予約リスト</returns>
        List<FacilityReservationModel> GetFacilityOtherReservationList(string cdKaisya, string cdTenpo, string cdMokuteki, decimal cdYoyaku, string dtYoyaku, decimal cdRtt = 0);

        /// <summary>
        /// 指定した施設の予約が重複しているか確認します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="reserve">施設予約情報</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>重複していなければ "OK" 。それ以外の場合はエラーメッセージ</returns>
        string CheckFacilityReservation(string cdKaisya, string cdTenpo, string cdMokuteki, FacilityReservationModel reserve, decimal cdRtt = 0);

        /// <summary>
        /// 施設予約情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDd">予約日</param>
        /// <param name="yoyakuCdList">予約IDリスト</param>
        /// <returns></returns>
        List<ReservationInfoModel> GetReservationInfo(string kaisyaCd, string tenpoCd, DateTime? yoyakuDd, decimal[] yoyakuCdList);
    }
}
