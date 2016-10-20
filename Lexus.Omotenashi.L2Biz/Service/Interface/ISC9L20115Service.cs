using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)サービスのInterface
    /// </summary>
    public interface ISC9L20115Service
    {
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kinouCd">機能ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        SC9L20115Model GetInitData(string kaisyaCd, string tenpoCd, string kinouCd, string syainCd);

        /// <summary>
        /// 来店通知チップ表示エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="cameraCd">取得対象ゲートカメラコード</param>
        /// <returns>エリア情報</returns>
        SC9L20115AreaData GetAreaData(string kaisyaCd, string tenpoCd, string areaType, string[] cameraCd = null);

        /// <summary>
        /// アンドン情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        SC9L20115AndonAreaData GetAndonData(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 顔認識エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="timeType">取得時間</param>
        /// <returns></returns>
        SC9L20115FaceAreaData GetFaceAreaData(string kaisyaCd, string tenpoCd, string timeType);
    }
}
