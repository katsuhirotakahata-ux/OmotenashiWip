using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1DbAccess.DTO;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    public interface ISC9L10101Service
    {
        SC9L10101Model GetReservationData(string kaisyaCd, string tenpoCd, string yoyskuDt, string displayMode, string searchFlag, string searchText);
        GraphModel GetGraphData(string kaisyaCd, string tenpoCd, string yoyskuDt);
        string GetCsv(string kaisyaCd, string tenpoCd, string yoyskuDt, string displayMode, string searchFlag, string searchText);
        void DeleteVclAndCstmr(string kaisyaCd, decimal vclCd, decimal cstmrCd);
        int DeleteReservation(string kaisyaCd, string tenpoCd, string yoyakuCd);
        string GetLatestUpdateDate(string kaisyaCd, string tenpoCd, string yoyakuDt);

        /// <summary>
        /// 予約の復元処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        int DeleteCancelReservation(string kaisyaCd, string tenpoCd, string yoyakuCd);
    }
}
