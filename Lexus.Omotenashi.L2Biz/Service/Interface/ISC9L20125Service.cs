using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20125_非通知設定管理画面サービスのInterface
    /// </summary>
    public interface ISC9L20125Service
    {
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        SC9L20125Model GetInitData(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 検索時の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        SC9L20125Model GetSearchData(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber);

        /// <summary>
        /// 非通知車両情報を削除
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        int DeleteNonNotifyVcl(decimal htsyaryoCd);

        /// <summary>
        /// 非通知車両情報から来店通知情報を取得
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        SC9L20125VisitInfoModel GetRaitenTuti(decimal htsyaryoCd);

        /// <summary>
        /// 来店通知情報を更新する
        /// </summary>
        /// <param name="raintenTutiId">来店通知ID</param>
        /// <returns>処理結果</returns>
        int UpdateRaitenTuti(decimal raintenTutiId, string uketukeStatus);

        /// <summary>
        /// Push通知処理を実施します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenInfo">来店通知情報</param>
        void ExecutPush(string kaisyaCd, string tenpoCd, SC9L20125VisitInfoModel raitenInfo);
    }
}
