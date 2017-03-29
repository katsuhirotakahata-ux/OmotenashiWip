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

        /// <summary>
        /// 店内行先エリアコードを取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param
        /// <returns>店内行先エリアコード</returns>
        DataTable GetTareaCd(decimal cdRtt);

        /// <summary>
        /// 店内行先エリアコードと行先フロアコードを更新
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdRtt">店内行先エリアコード</param>
        /// <param name="cdRtt">行先フロアコード</param>
        /// <returns></returns>
        int UpdateTAreaCdAndTFloorCd(decimal cdRtt, string tAreaCd, string tFloorCd);
        
    }
}
