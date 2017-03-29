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

    }
}
