using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// ご用命入力補助マスタリポジトリインターフェース
    /// </summary>
    public interface IGoyomeiMasterRepository
    {
        /// <summary>
        /// ご用命入力補助マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命入力補助マスタリスト</returns>
        List<GoyomeiMasterDTO> GetGoyomeiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ご用命入力補助マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyoumei">ご用命コード</param>
        /// <returns>ご用命入力補助マスタ情報</returns>
        GoyomeiMasterDTO GetGoyomeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei);

        /// <summary>
        /// ご用命集約_予約時を削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        int DeleteTVWL042T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl);

        /// <summary>
        /// ご用命集約_受付完了前を削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        int DeleteTVWL043T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl);

        /// <summary>
        /// ご用命集約_受付完了後を削除
        /// </summary>
        /// <param name="cdRtuke">来店受付ID</param>
        /// <returns></returns>
        int DeleteTVWL044T(decimal cdRtuke);

        /// <summary>
        /// ご用命情報を、顧客IDかつ車両IDの単位で取得します
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns>ご用命情報</returns>
        DataTable GetGoyomeiInfo(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl);

        /// <summary>
        /// ご用命情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        DataTable GetGoyomeiInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ご用命集約情報を作成(予約時)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        int InsertTVWL042T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl);

        /// <summary>
        /// ご用命集約情報を作成(受付完了前)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        int InsertTVWL043T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl);

        /// <summary>
        /// ご用命集約情報を作成(受付完了後)
        /// </summary>
        /// <param name="cdRtuke">来店受付ID</param>
        /// <returns></returns>
        int InsertTVWL044T(decimal cdRtuke);

        /// <summary>
        /// 来店予定リストDBから車両ID、顧客IDの取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">予約ID</param>
        /// <returns></returns>
        DataTable GetGokyakuInfo(string cdKaisya, string cdTenpo, decimal cdYoyaku);

        /// <summary>
        /// 来店通知DBから車両ID、顧客IDの取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">予約ID</param>
        /// <returns></returns>
        DataTable GetGokyakuInfo(decimal cdRtt);
    }
}
