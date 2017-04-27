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
        List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, int mode);
        List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd, int mode);
    }
}