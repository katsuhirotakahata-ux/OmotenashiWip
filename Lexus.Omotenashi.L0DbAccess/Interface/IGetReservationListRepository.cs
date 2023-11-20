using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetReservationListRepository
    {
        List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo);
        List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd);

        //来店通知用
        List<ReservationDTO> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, bool kohoFlg = false);
        List<ReservationDTO> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd);
        //来店通知(候補)用
        List<ReservationDTO> GetOptionReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string seiriNo);

        /// <summary>
        /// 引数で取得した項目で来店予定リストDBを検索し、抽出した来店予定リスト及び件数を返す。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">抽出したい年月日（YYYYMMDD）</param>
        /// <param name="rikusiMe">陸支名称</param>
        /// <param name="syasyuKb">登録NO車種区分</param>
        /// <param name="gyotaiCd">登録NO業態コード</param>
        /// <param name="seiriNo">登録NO整理番号</param>
        /// <returns>抽出した来店予定リスト</returns>
        List<ReservationDTO> GetReservationListDaisya(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo);

        /// <summary>
        /// 予約候補件数取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtYoyaku">予約日</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <returns>件数</returns>
        int GetOptionReservationCount(string kaisyaCd, string tenpoCd, string yoyakuDt, string seiriNo, decimal CdCstmr);
    }
}
