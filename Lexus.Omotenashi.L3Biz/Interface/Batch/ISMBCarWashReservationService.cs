using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Api
{
    public interface ISMBCarWashReservationService
    {
        /// <summary>
        /// 洗車予約削除対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<MC9L30901Model> GetCancelCarWashReserv(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 洗車予約削除処理
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        void CancelCarWashReserv(MC9L30901Model info);

        /// <summary>
        /// 実績ステータス更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<MC9L30901ModelJiseki> GetUpdateCdJisekiStatus(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 実績ステータス更新処理
        /// </summary>
        /// <param name="info">作業実績ステータス情報</param>
        /// <returns></returns>
        void UpdateCdJisekiStatus(MC9L30901ModelJiseki info, string washmanagekbn);

        /// <summary>
        /// 洗車予約作成対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<MC9L30901Model> GetMakeCarWashReserv(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 洗車予約作成処理
        /// </summary>
        /// <param name="info">作業実績ステータス情報</param>
        /// <returns></returns>
        void MakeCarWashReserv(CommonKey ck, MC9L30901Model info);

        /// <summary>
        /// 洗車予約作成処理
        /// </summary>
        /// <param name="info">作業実績ステータス情報</param>
        /// <returns></returns>
        List<string> GetUpdateCdRttList();

        /// <summary>
        /// 更新有り予約ID件数 取得関数
        /// </summary>
        /// <returns></returns>
        int GetUpdateYoyakuIdCnt();

        /// <summary>
        /// クラス内共通データの作成
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        void SetCommonKeyData(string CdKaisya, string CdTenpo);

        string GetWashManageKbn();
    }
}
