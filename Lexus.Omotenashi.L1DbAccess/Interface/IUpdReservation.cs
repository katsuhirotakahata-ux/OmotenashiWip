using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IUpdReservationRepository
    {
        void UpdReservation(ReservationDTO dto);
        void UpdateReservationFlags(ReservationDTO dto);
        void UpdateReservationTBAZ006M(ReservationCheckTantoDTO dto);
        void UpdateReservationMeka(ReservationCheckMekaDTO dto);
        void DeleteReservation(string kaisya, string tenpo, string smbyoyaku);
        /// <summary>
        /// ご用命を削除します。
        /// </summary>
        /// <param name="kaisya">会社コード</param>
        /// <param name="tenpo">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        void DeleteGoyomei(string kaisya, string tenpo, string yoyakuId);
        void SetWalkInService(ReservationDTO dto);
        void UpdateReservationStatus(ReservationDTO dto);

        /// <summary>
        /// 来店予定リストDBから、指定された来店通知の、指定された来店目的を削除します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdMokuteki">来店目的コード</param>
        void DeleteReservationByVisitPurpose(string cdRtt, string cdMokuteki);

        /// <summary>
        /// 来店通知DBの予約IDを更新します。
        /// </summary>
        /// <param name="cdRtt">更新対象の来店通知を示す来店通知ID</param>
        /// <param name="cdYoyaku">更新後の予約ID</param>
        /// <remarks>
        /// サービス飛込みによって、来店通知 と 来店予定 のひも付けが変わった場合等
        /// 来店通知に対して、予約IDをひもづける際に利用します。
        /// </remarks>
        void UpdateVisitReservation(string cdRtt, string cdYoyaku);

        /// <summary>
        /// ステータスコードを取得する
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        string GetStatus(ReservationDTO dto);
    }
}
