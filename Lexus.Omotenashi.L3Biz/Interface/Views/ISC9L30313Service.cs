using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// 呈茶マスタ設定サービス
    /// </summary>
    public interface ISC9L30313Service
    {
        /// <summary>
        /// 飲み物マスタを表示分を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ドリンクマスタリスト</returns>
        L30313_DrinkData GetTeicyaMasterDisp(CommonKey cmnkey);

        /// <summary>
        /// 飲み物マスタを全てを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ドリンクマスタリスト</returns>
        L30313_DrinkData GetTeicyaMasterAll(CommonKey cmnkey);

        /// <summary>
        /// 飲み物マスタを登録する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ドリンクマスタリスト</returns>
        int RegistDrinkMaster(CommonKey cmnkey, string JsonDrinkList);

        /// <summary>
        /// 入力文字列チェック
        /// </summary>
        /// <param name="drinkNamePC">飲み物名称（PC用）</param>
        /// <param name="drinkNameWatch">飲み物名称（Watch用）</param>
        int CheckinputDrinkName(string drinkNamePC, string drinkNameWatch);
    }
}
