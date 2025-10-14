using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L09816_来店目的(SMB)表示設定データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09816Repository
    {
        #region 取得
        
        /// <summary>
        /// 来店目的情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="isLexus">レクサス店フラグ</param>
        /// <returns>その他目的情報リスト</returns>
        List<VisitPurposeInfoDTO> GetRaitenMokutekiInfoList(string cdKaisya, string cdTenpo, bool isLexus);

        #endregion

        #region 更新

        /// <summary>
        /// 来店目的名称変換マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="noSyohin">SMB商品番号</param>
        /// <param name="mJMokuA">通知用来店目的名称(AppleWatch)</param>
        /// <param name="mjMokuP">通知用来店目的名称(PCモニタ)</param>
        /// <param name="cdTeitensb">定点整備コード</param>
        /// <param name="kbDuo">DUO区分</param>
        /// <returns>処理結果件数</returns>
        int CreateRaitenMokutekiHenkanMaster(string cdKaisya, string cdTenpo, string noSyohin, string mJMokuA, string mjMokuP, string cdTeitensb, string kbDuo);

        #endregion

        #region 削除

        /// <summary>
        /// 来店目的名称変換マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteRaitenMokutekiHenkanMaster(string cdKaisya, string cdTenpo);

        #endregion
    }
}
