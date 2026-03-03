using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09903.Repository.DTO;

namespace Lexus.Omotenashi.BC9P10103
{
    public interface INoticeDeleteRepository
    {
        /// <summary>
        /// 対象の通知コード取得
        /// </summary>
        /// <param name="days">経過日数</param>
        /// <returns></returns>
        List<string> GetCdTuti(string days);

        /// <summary>
        ///  通知情報テーブルデータを削除
        /// </summary>
        /// <param name="days">経過日数</param>
        void DeleteTVWL701T(string days);

        /// <summary>
        ///  アカウント表示情報テーブルデータを削除
        /// </summary>
        void DeleteTVWL704T();

        /// <summary>
        ///  添付ファイル詳細テーブルデータを削除
        /// </summary>
        void DeleteTVWL706T();
    }
}
