using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IReservationService
    {
        /// <summary>
        /// 予約を元に来店通知を作成します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        void CreateNotifyVisit(decimal yoyakuCd);

        /// <summary>
        /// 予約情報を元に既に来店済みか判断
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="checkType">判断タイプ(1:来店 2:削除)</param>
        bool IsVisit(decimal yoyakuCd, string checkType);

        /// <summary>
        /// 予約時顧客情報を取得する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>来店予定情報</returns>
        ReservationCustomerDTO GetReservationCustomerInfo(decimal yoyakuCd);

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
        decimal GetRepresentYoyakuId(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtYoyaku, string tmYotei);

        /// <summary>
        /// 予約IDから代表予約IDを取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>代表予約ID</returns>
        decimal GetRepresentYoyakuIdFromCdYoyaku(decimal cdYoyaku);

        /// <summary>
        /// 予約候補取得
        /// </summary>
        /// <param name="kaisyaCode"></param>
        /// <param name="tenpoCode"></param>
        /// <param name="noSeiriNo"></param>
        /// <returns></returns>
        List<OptionReservationDTO> GetOptionReservationList(string kaisyaCode, string tenpoCode, string noSeiriNo);

        /// <summary>
        /// 選択した予約候補が別の来店通知と紐づいていないか判定　
        /// </summary>
        /// <param name="yoyakuCd">予約コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        bool ConnctedCheck(decimal yoyakuCd, decimal rttCd);

        ///<summary>
        /// 選択した予約候補と来店情報を紐づける
        /// </summary>
        /// <param name="updatelist">更新用来店通知エンティティ</param>
        /// <returns></returns>
        string UpdateOptionReservation(TVWL225TDTO updatelist);


        /// <summary>
        /// おもてなし_車両基本を更新します
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="cdNorikusi"></param>
        /// <param name="kbNosyasyu"></param>
        /// <param name="cdNogyotai"></param>
        /// <param name="cdNogyotaiId"></param>
        void UpdateVehicleInfo(decimal cdVcl, decimal cdCstmr, string cdNorikusi, string kbNosyasyu, string cdNogyotai, string cdNogyotaiId);

        /// <summary>
        /// 来店予定リストDBから仮コードを削除
        /// </summary>
        /// <param name="cdYoyaku"></param>
        void UpdateReservationKbTemp(decimal cdYoyaku);

        /// <summary>
        /// おもてなし_車両情報と顧客情報から仮コードを削除
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        void UpdateUserInfo(decimal cdVcl, decimal cdCstmr);
    }
}
