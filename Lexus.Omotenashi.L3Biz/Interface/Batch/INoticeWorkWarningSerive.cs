using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface INoticeWorkWarningSerive
    {
        /// <summary>
        /// 作業警告通知メイン関数
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        int Notice(CommonParameter commonParam);

        List<MC9L30340Model> GetTeityaList();

        List<MC9L30340Model> GetWorkTienList();

        List<MC9L30340Model> GetWorkCompList();
    }
}
