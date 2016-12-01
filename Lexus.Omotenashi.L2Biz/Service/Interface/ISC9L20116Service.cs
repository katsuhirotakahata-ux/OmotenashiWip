using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20116_来店情報 受付詳細画面サービスのInterface
    /// </summary>
    public interface ISC9L20116Service
    {

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知情報</returns>
        TVWL225TDTO GetNotifyVisitInfo(decimal notifyVisitId);

        /// <summary>
        /// 来店通知チップのステータスチェック
        /// </summary>
        /// <returns>true/false</returns>
        bool CheckNotifyVisitInfo(decimal notifyVisitId);

        /// <summary>
        /// 来店目的情報を更新する
        /// </summary>
        /// <returns>true/false</returns>
        void UpdateNotifyVisitInfo(decimal notifyVisitId, DateTime DtUketsike, string CdUkest, string CdUkesya);
    }
}
