using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30910_洗車拭上作業予約IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30910Repository
    {
        /// <summary>
        /// 洗車拭上作業予約
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="washWishedDt">洗車予約希望日時</param>
        /// <param name="washReservationKb">洗車予約区分</param>
        /// <returns></returns>
        int UpdateYoyakuCarWashWipeUp(string kaisyaCd, string tenpoCd, string vehicleCd, string notifyVisitCd, string washWishedDt, string washReservationKb);
    }
}
