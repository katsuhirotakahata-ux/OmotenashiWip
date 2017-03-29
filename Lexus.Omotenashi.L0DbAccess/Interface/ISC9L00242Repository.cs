using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L00242_顧客車両情報検索のデータアクセスInterface
    /// </summary>
    public interface ISC9L00242Repository
    {
        /// <summary>
        /// 顔通知IDに紐付くデータを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>車両情報</returns>
        DataTable GetKaoTutiIdData(string kaisyaCd, string tenpoCd, decimal[] kaoTutiIdList);

        /// <summary>
        /// グループIDに紐付くデータを取得
        /// </summary>
        /// <param name="GroupId">グループID</param>
        /// <returns>車両情報</returns>
        DataTable GetSameGroupIdData(string[] GroupId);

        /// <summary>
        /// 顔グループを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>顔情報</returns>
        DataTable GetFaceInfoListByGroupId(string kaisyaCd, string tenpoCd, string GroupId);
    }
}
