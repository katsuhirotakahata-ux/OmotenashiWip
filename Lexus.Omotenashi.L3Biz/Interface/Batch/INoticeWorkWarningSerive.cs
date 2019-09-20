using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface INoticeWorkWarningSerive
    {

        /// <summary>
        /// 在店お客様情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>終了コード</returns>
        List<MC9L30340Model> GetInstoreCustomer(CommonParameter commonParam);

        #region 警告通知
        /// <summary>
        /// 再呈茶警告通知
        /// </summary>
        void NoticeTeitya(CommonParameter commonParam, MC9L30340Model warningInfoModel);

        /// <summary>
        /// 初回呈茶警告通知
        /// </summary>
        void NoticeFirstTeitya(CommonParameter commonParam, MC9L30340Model warningInfoModel);

        /// <summary>
        /// 作業完了通知
        /// </summary>
        void NoticeWorkComp(CommonParameter commonParam, MC9L30340Model warningInfoModel);

        /// <summary>
        /// 作業遅延通知
        /// </summary>
        void NoticeWorkTien(CommonParameter commonParam, MC9L30340Model warningInfoModel);

        /// <summary>
        /// 作業完了前通知
        /// </summary>
        void NoticeWorkCompbfr(CommonParameter commonParam, MC9L30340Model compbfrInfoModel);

        #endregion
    }
}
