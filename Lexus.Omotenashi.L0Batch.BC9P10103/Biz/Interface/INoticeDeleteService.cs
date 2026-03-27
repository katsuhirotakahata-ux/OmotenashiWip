using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9P10103Biz.Interface
{
    public interface INoticeDeleteService
    {
        /// <summary>
        /// 対象の通知コード取得
        /// </summary>
        /// <param name="days">経過日数</param>
        /// <returns></returns>
        List<string> GetCdTuti(string days);

        /// <summary>
        ///  データを削除
        /// </summary>
        /// <param name="days">経過日数</param>
        void DeleteTable(string days);
    }
}
