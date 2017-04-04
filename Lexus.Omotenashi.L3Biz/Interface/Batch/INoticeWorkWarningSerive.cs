using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface INoticeWorkWarningSerive
    {
        /// <summary>
        /// 作業警告通知メイン関数
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        int Notice(CommonKey commonKey);

        List<string> GetUpdateCdRttList();
    }
}
