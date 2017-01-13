using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// SC9L20124_非通知設定管理画面のデータアクセスInterface
    /// </summary>
    public interface ISC9L20125Repository
    {
        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        DataTable GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 非通知対象車両リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">車両登録No</param>
        /// <returns>非通知対象車両リスト</returns>
        DataTable GetNonNotifyVclList(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber);

        /// <summary>
        /// 非通知対象車両情報を削除
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        int DeleteNonNotifyInfo(decimal htsyaryoCd);

        /// <summary>
        /// 非通知車両情報から来店通知情報を取得
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        DataTable GetRaitenTuti(decimal htsyaryoCd);

        /// <summary>
        /// 来店通知情報を更新する
        /// </summary>
        /// <param name="raintenTutiId">来店通知ID</param>
        /// <returns>処理結果</returns>
        int UpdateRaitenTuti(decimal raintenTutiId, string uketukeStatus);
    }
}
