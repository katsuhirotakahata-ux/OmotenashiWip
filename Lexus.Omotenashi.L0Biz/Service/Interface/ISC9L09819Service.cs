using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// インカム通知設定サービス
    /// </summary>
    public interface ISC9L09819Service
    {
        /// <summary>
        /// インカム通知設定を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns></returns>
        List<SC9L09819IncomeMasterList> GetIncomeMasterList(string cdKaisya, string cdTenpo, string ltcFlg);

        /// <summary>
        /// インカム通知設定更新
        /// <summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <param name="funcId">機能ID</param>
        /// <param name="incomeMasterList">更新するインカム通知設定リスト</param>
        /// <returns></returns>
        void SetIncomeMaster(string cdKaisya, string cdTenpo, string ltcFlg, string funcId, List<SC9L09819IncomeMasterList> incomeMasterList);
    }
}
