using System.Collections.Generic;
using System.Data.Common;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// インカム通知リポジトリ
    /// </summary>
    public interface ISC9L09819Repository
    {
        /// <summary>
        /// インカム通知設定を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns></returns>
        List<SC9L09819DTO> GetIncomeMaster(string cdKaisya, string cdTenpo, string ltcFlg);

        /// <summary>
        /// インカム通知設定更新
        /// <summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdIncome">インカム通知コード</param>
        /// <param name="mjSiyo">使用フラグ</param>
        /// <param name="chime">チャイム</param>
        /// <param name="chimeLtc">LTCチャイム</param>
        /// <param name="noticeText">読上げテキスト</param>
        /// <param name="cdKsnkino">データ更新アプリID</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns></returns>
        void UpdateIncomeMaster(string cdKaisya, string cdTenpo, string cdIncome,
                                string mjSiyo, string chime, string chimeLtc,
                                string noticeText, string cdKsnkino, string ltcFlg);
    }
}

