using System.Collections.Generic;
using System.Data.Common;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 呈茶マスタ設定リポジトリ
    /// </summary>
    public interface ISC9L09818Repository
    {

        /// <summary>
        /// 来店目的マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="scopeAll">取得範囲</param>
        List<SC9L09818_DTO> GetMokutekiMaster(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店目的マスタ更新
        /// <summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <param name="dispOrder">表示順</param>
        /// <param name="knMokuteki">来店目的名称カナ（読み上げ文言）</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        void UpdateMokutekiMaster(string cdKaisya, string cdTenpo, string cdMokuteki, int dispOrder, string knMokuteki, DbTransaction tx);

        /// <summary>
        /// 来店目的マスタ削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        void DeleteMokutekiMaster(string cdKaisya, string cdTenpo, DbTransaction tx);

        /// <summary>
        /// 来店目的情報を挿入する
        /// </summary>
        /// <param name="mokutekiList">来店目的リスト</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        void InsertMokutekiMaster(List<SC9L09818DTO_TVWL221M> mokutekiList, DbTransaction tx);
    }
}
