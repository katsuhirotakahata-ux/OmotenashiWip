using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// SC9L20124_非通知追加確認データアクセスクラスのInterface
    /// </summary>
    public interface ISC9L20124Repository
    {
        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfo(decimal notifyVisitId);

        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        DataTable GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusim">登録ＮＯ陸支名称</param>
        /// <param name="syasyu">登録ＮＯ車種区分</param>
        /// <param name="gyotai">登録ＮＯ業態コード</param>
        /// <param name="seiri">登録ＮＯ整理番号</param>
        /// <param name="htSyubetuCd">非通知種別コード</param>
        /// <param name="htMemo">非通知メモ</param>
        /// <param name="httrDt">非通知登録日時</param>
        /// <param name="htTrmei">非通知登録社員名</param>
        /// <param name="nowDt">現在日時</param>
        /// <param name="userid">ユーザーID</param>
        /// <param name="appId">アプリID</param>
        /// <returns>処理結果</returns>
        int CreateNonNotificationInfo(decimal htsyaryoCd, string kaisyaCd, string tenpoCd, string regNoRikusim, string regNoSyasyu, string regNoGyotai, string regNoSeiri, string htSyubetuCd, string htMemo, DateTime httrDt, string htTrmei, DateTime nowDt, string userid, string appId);

        /// <summary>
        /// 非通知車両IDを取得
        /// </summary>
        /// <returns>非通知車両ID</returns>
        decimal GetHtsyaryoCd();
    }
}
