using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 来店目的データアクセスのインターフェース
    /// </summary>
    public interface IPurposeRepository
    {
        /// <summary>
        /// 詳細画面で表示する来店目的コードリストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<MokutekiDTO> GetMokutekiCdList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店予約から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        ReservationDTO GetPurposeFromReservation(decimal cdYoyaku);

        /// <summary>
        /// 来店通知から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        TVWL225TDTO GetPurposeFromRaiten(decimal cdRtt);

        /// <summary>
        /// サービスの情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        ReservationDTO GetService(decimal cdYoyaku);

        /// <summary>
        /// 来店予定を新規作成します。
        /// </summary>
        /// <param name="dto"></param>
        void InsertReservation(ReservationDTO dto);

        /// <summary>
        /// 来店予定の来店目的情報を更新します。
        /// </summary>
        /// <param name="dto"></param>
        void UpdateReservationPurpose(ReservationDTO dto);

        /// <summary>
        /// 来店通知の来店目的情報を更新します。
        /// </summary>
        /// <param name="dto"></param>
        void UpdateRaitenPurpose(TVWL225TDTO dto);
    }
}
