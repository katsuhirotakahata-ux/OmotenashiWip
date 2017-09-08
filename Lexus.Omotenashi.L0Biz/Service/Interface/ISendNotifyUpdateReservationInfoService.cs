using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 予約更新Push共通処理サービスのインターフェース
    /// </summary>
    public interface ISendNotifyUpdateReservationInfoService
    {
        /// <summary>
        /// 予約・関連情報更新時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        string Update(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店時更新時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        string Visit(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 退店時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        string Leave(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 退店キャンセル時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        string LeaveCancel(string cdKaisya, string cdTenpo);
    }
}
