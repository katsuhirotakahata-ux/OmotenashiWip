using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20124_非通知追加確認サービスのInterface
    /// </summary>
    public interface ISC9L20124Service
    {
        /// <summary>
        /// 画面表示用ViewModelを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>ViewModel</returns>
        SC9L20124Model GetViewModel(string kaisyaCd, string tenpoCd, decimal notifyVisitId);

        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="regNoRikusi">登録No陸支名称</param>
        /// <param name="regNoSyasyu">登録No車種コード</param>
        /// <param name="regNoGyotai">登録No業態コード</param>
        /// <param name="regNoSeiri">登録No整理番号</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="nonNotifyMemo">非通知メモ</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <param name="syainNm">社員名</param>
        /// <param name="appId">機能ID</param>
        /// <returns>処理結果</returns>
        int CreateNonNotificationInfo(string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri, string nonNotifyType
                                    , string nonNotifyMemo, decimal rttCd, string kaisyaCd, string tenpoCd, string syainCd, string syainNm
                                    , string appId);

        /// <summary>
        /// Push通知処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        void SendPush(string kaisyaCd, string tenpoCd);
    }
}
