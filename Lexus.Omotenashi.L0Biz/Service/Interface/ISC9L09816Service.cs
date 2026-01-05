using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09816_来店目的(SMB)表示設定画面サービス
    /// </summary>
    public interface ISC9L09816Service
    {
        /// <summary>
        /// 来店目的(SMB)情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">店舗コード</param>
        /// <returns>来店目的(SMB)情報リスト</returns>
        List<SC9L09816SmbRaitenMokuteki> GetRaitenMokutekiList(string cdKaisya, string cdTenpo, string cdHanbaiten);

        /// <summary>
        /// 来店目的(SMB)情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">来店目的(SMB)情報/param>
        void resistrationRaitenMokutekiInfo(string cdKaisya, string cdTenpo, List<SC9L09816SmbRaitenMokuteki> targetList);
    }
}
