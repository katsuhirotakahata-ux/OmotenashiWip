using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 来店目的マスタ設定サービス
    /// </summary>
    public interface ISC9L09818Service
    {
        /// <summary>
        /// 来店目的を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        L09818_MokutekiDate GetMokutekiMasterDisp(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店目的を登録・更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="mokutekiList">更新する来店目的情報のリスト</param>
        /// <returns></returns>
        void SetMokuteki(string cdKaisya, string cdTenpo, List<SC9L09818ModelMokuteki> mokutekiList);
    }
}
