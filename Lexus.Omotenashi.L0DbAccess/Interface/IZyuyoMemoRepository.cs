using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 来店目的情報操作データアクセスのインターフェース
    /// </summary>
    public interface IZyuyoMemoRepository
    {
        /// <summary>
        /// 顧客車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        CustomerCarDTO GetCustomerInfo(string cdKaisya, decimal cdCstmr);
        /// <summary>
        /// 顧客車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        List<CustomerCarDTO> GetCustomerInfo(string cdKaisya, List<decimal?> cdCstmr);
        
        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        List<ZyuyoMemoDTO> GetZyuyoMemoList(string cdKaisya, string cdDcstmr);

        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>重要メモ情報</returns>
        List<ZyuyoMemoDTO> GetZyuyoMemoListByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri);
        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="customerCars">顧客車両情報</param>
        /// <returns>最新の重要メモ情報</returns>
        List<ZyuyoMemoDTO> GetZyuyoMemoNewByNo(string cdKaisya, List<CustomerCarDTO> customerCars);
        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        List<ZyuyoMemoDTO> GetZyuyoMemoNew(string cdKaisya, List<string> cdDcstmr);

        /// <summary>
        /// ltc判断
        /// </summary>
        /// <param name="cdDcstmr">顧客ID</param>
        /// <returns>一致したデータの数</returns>
        int CheckLTC(string cdKaisya, string cdDcstmr, string[] ltcValues);

        /// <summary>
        /// ltc判断
        /// </summary>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>一致したデータの数</returns>
        int CheckLTC(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri, string[] ltcValues);

        int SearchZyuyo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri, string searchText);

        int SearchZyuyo(string cdKaisya, string cdDcstmr, string searchText);

        /// <summary>
        /// 設定値マスタから次期J連携区分を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdGmblock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <returns>設定マスター情報</returns>
        SettingMasterDTO GetSettingMaster(string kaisyaCd, string tenpoCd, string cdGmblock, string cdSetting);

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>重要メモ情報</returns>
        ZyuyoMemoDTO GetZyuyoMemoNew(string cdKaisya, string cdDcstmr);

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>重要メモ情報</returns>
        ZyuyoMemoDTO GetZyuyoMemoNewByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri);
    }
}
