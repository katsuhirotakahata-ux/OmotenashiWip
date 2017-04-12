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
    /// IC9L30505_作業応対登録IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30505Repository
    {
        /// <summary>
        /// 作業完了応対登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        int UpdateWorkCompOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string otaiCd, string syainCd);

        /// <summary>
        /// 作業完了遅延登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        int UpdateWorkDelayOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string otaiCd, string syainCd);

        /// <summary>
        /// 作業完了遅延登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="noChip">お客様チップNO</param>
        /// <param name="cdOtai">応対区分</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        int UpdateTeityaOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string noChip, string otaiCd, string syainCd);
    
    }
}
