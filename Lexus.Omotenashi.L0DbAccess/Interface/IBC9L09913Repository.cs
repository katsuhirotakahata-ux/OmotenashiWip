namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// LTCフラグ更新リポジトリインターフェース
    /// </summary>
    public interface IBC9L09913Repository
    {
        /// <summary>
        /// LTCフラグを0で更新する
        /// </summary>
        /// <returns>LTCフラグ</returns>
        int UpdateNoLtcCustomer();


        /// <summary>
        /// LTCフラグを1で更新する
        /// </summary>
        /// <returns>LTCフラグ</returns>
        int UpdateLtcCustomer();

        /// <summary>
        /// LTCフラグを取得
        /// </summary>
        /// <returns>LTCフラグ</returns>
        string GetLtcFlg();

    }
}
