using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IFacilityReservationRepository
    {
        /// <summary>
        /// 施設リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbSisetu">施設区分</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <returns>施設リスト</returns>
        List<FacilityDTO> GetFacilityList(string cdKaisya, string cdTenpo, string kbSisetu, string dtYoyaku);

        /// <summary>
        /// 指定された予約IDの施設予約リストを取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>施設予約リスト</returns>
        List<FacilityReservationDTO> GetFacilityReservationList(decimal cdYoyaku, string cdKaisya, string cdTenpo);

        /// <summary>
        /// 指定された予約ID以外の施設予約リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbSisetu">施設区分</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <returns>施設予約リスト</returns>
        List<FacilityReservationDTO> GetFacilityOtherReservationList(string cdKaisya, string cdTenpo, string kbSisetu, decimal cdYoyaku, string dtYoyaku);

        /// <summary>
        /// 施設予約を新規作成します。
        /// </summary>
        /// <param name="dto">施設予約情報</param>
        void InsertFacilityReservation(FacilityReservationDTO dto);

        /// <summary>
        /// 施設予約の削除処理
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        void DeleteFacilityReservation(decimal cdYoyaku);

        /// <summary>
        /// 指定された来店目的の予約IDを取得します。
        /// </summary>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <param name="cdYoyaku">関連する予約IDの一つ</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>予約ID</returns>
        decimal GetMokutekiYoyakuId(string cdMokuteki, decimal cdYoyaku, decimal cdRtt);

        /// <summary>
        /// 施設予約情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDd">予約日</param>
        /// <param name="yoyakuCdList">予約IDリスト</param>
        /// <returns>施設予約リスト</returns>
        DataTable GetReservationInfo(string cdKaisya, string cdTenpo, DateTime? yoyakuDd, decimal[] yoyakuCdList);
    }
}
