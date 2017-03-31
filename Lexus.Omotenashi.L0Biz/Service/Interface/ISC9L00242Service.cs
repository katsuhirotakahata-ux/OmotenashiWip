using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L00242_顧客車両情報検索サービスのInterface
    /// </summary>
    public interface ISC9L00242Service
    {

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="kaoTutiIdList">顔通知IDリスト</param>
        /// <returns></returns>
        List<FaceChipData> GetKaotutiIdData(string cdKaisya, string cdTenpo, decimal cdRtt, decimal[] kaoTutiIdList);
        
        /// <summary>
        /// 顔グループ、最新5件顔画像を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>顔グループ</returns>
        List<FaceChipData> GetGroupFaceInfoList(string cdKaisya, string cdTenpo, string GroupId);

        /// <summary>
        /// 顔グループ存在チェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>顔グループTrue:存在、False:存在しない</returns>
        bool HasGroupFace(string cdKaisya, string cdTenpo, string GroupId);

        /// <summary>
        /// 店内行先エリアコードを取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param
        /// <returns>店内行先エリアコード</returns>
        string GetTareaCd(decimal cdRtt);

        /// <summary>
        /// 店内行先エリアコードと行先フロアコードを更新
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdRtt">店内行先エリアコード</param>
        /// <param name="cdRtt">行先フロアコード</param>
        /// <returns></returns>
        void UpdateTAreaCdAndTFloorCd(decimal cdRtt, string tAreaCd, string tFloorCd);
    }
}
