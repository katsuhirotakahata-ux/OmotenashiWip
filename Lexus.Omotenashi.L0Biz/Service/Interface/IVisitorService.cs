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
    public interface IVisitorService
    {
        /// <summary>
        /// 受付後、人・車管理で必要な情報を作成する(Valentine専用)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="vehicleId"></param>
        /// <param name="pAreaCd"></param>
        /// <returns></returns>
        int SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, decimal? vehicleId, string pAreaCd = null);

        /// <summary>
        /// 受付後、人・車管理で必要な情報を作成する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd);

        /// <summary>
        /// 来店者単位でデータを削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int DelVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal[] cstmrCd);

        /// <summary>
        /// メインチップに表示する顧客の顔写真情報を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        int SetMainChipCustomer(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店者登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        int CreateVisitor(string kaisyaCd, string tenpoCd, decimal[] cstmrCd);
    }
}
