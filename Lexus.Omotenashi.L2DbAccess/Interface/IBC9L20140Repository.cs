using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    public interface IBC9L20140Repository
    {
        /// <summary>
        /// 削除対象データの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        DataTable GetDelFaceImgs(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 顔認証非通知設定を削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        int DeleteFaceRecognitionNonNotify(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店_客リストを削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        int DeleteVisitList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 顔通知履歴のデータを削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        int DeleteFaceNotifyHistory(string kaisyaCd, string tenpoCd);
    }
}
