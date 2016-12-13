using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20136_顔認証紐付結果IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L20136Repository
    {
        /// <summary>
        /// 顔認証紐付結果取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>顔認証紐付情報</returns>
        DataTable GetFaceLinkingInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 顔認証紐付情報を更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        int UpdateFaceLinkingInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 非通知情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知情報</returns>
        DataTable GetNonNotifFaceInfo(string kaisyaCd, string tenpoCd, bool kbn);
    }
}
