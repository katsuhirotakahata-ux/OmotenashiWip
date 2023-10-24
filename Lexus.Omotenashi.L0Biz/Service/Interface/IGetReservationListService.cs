using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGetReservationListService
    {
        List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo);
        List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, int mode);
        List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd);
        List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd, int mode);
        List<ReservationModel> GetReservationListForInsideManagement(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd);

        //来店通知作成時用
        List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, int mode, bool kohoFlg = false);
        List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd, int mode);

        //来店通知(候補)作成時用
        List<ReservationModel> GetOptionReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string seiriNo, int mode);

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
        List<ReservationModel> GetReservationListDaisya(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo);
    }
}