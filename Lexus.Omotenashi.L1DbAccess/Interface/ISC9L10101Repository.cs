using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L1DbAccess.DTO;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface ISC9L10101Repository
    {
        /// <summary>
        /// 来店予定リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyskuDt">予約年月日</param>
        /// <returns>来店予定リスト</returns>
        DataTable GetReservationList(string kaisyaCd, string tenpoCd, string yoyskuDt);
        DataTable GetStatusFilter(string kaisyaCd, string tenpoCd);
        DataTable GetMokutekiFilter(string kaisyaCd, string tenpoCd);
        DataTable GetKatudoFilter(string kaisyaCd, string tenpoCd);
        DataTable GetTantoFilter(string kaisyaCd, string tenpoCd);
        DataTable GetServiceFilter(string kaisyaCd, string tenpoCd);
        int DeleteTVWL011T(string kaisyaCd, decimal vclCd, decimal cstmrCd, string sksisyaCd, string sksikinoCd);
        void DeleteTVWL010T(string kaisyaCd, decimal cstmrCd, string sksisyaCd, string sksikinoCd);
    }
}
