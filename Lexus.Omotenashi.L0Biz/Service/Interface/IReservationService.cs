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
    }
}
