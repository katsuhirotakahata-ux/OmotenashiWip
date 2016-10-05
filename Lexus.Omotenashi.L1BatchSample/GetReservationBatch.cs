using Lexus.Omotenashi.L1Biz.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L1BatchSample
{
    class GetReservationBatch
    {
        static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder();

            //来店予定取得API（他システムDB抽出）呼び出し
            L1ServiceContext cont = new L1ServiceContext("");
            cont.GetReservationBat.GetReservationBat();

            //来店予定取得API呼び出し（デバッグ用）
            //L0ServiceContext cont = new L0ServiceContext("");
            //cont.Reservation.GetReservationList("01", "77 ", "20160817", "", "", "", "");
            //cont.Reservation.GetReservationList("01", "77", "20160815", "名古屋", "385", "ﾙ", "1123");
            
            //ReservationDTO dto = new ReservationDTO();
            //CommonUtil.SetDTOValueFromDataTable(dto, dt);
            
            
        }
    }
}
