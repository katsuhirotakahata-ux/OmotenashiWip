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
        /// 重要メモ情報取得SQLを生成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>重要メモ情報取得SQL</returns>
        string GetZyuyoMemoList(string cdKaisya, string cdDcstmr);

        /// <summary>
        /// 重要メモ情報取得SQLを生成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>重要メモ情報取得SQL</returns>
        string GetZyuyoMemoListByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri);

        /// <summary>
        /// 重要メモ情報を腹持ちテーブル(TBTEC00G)からローカルDB直接取得する。          <br />
        /// ふりわけくんAPIを経由しないため、事前に腹持ち更新済みであることを前提とする。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>重要メモ情報</returns>
        List<ZyuyoMemoDTO> GetZyuyoMemoListLocal(string cdKaisya, string cdDcstmr);

        /// <summary>
        /// 重要メモ情報を登録ＮＯのみ客重要メモテーブル(TBTLC41G)からローカルDB直接取得する。          <br />
        /// ふりわけくんAPIを経由しないため、事前に腹持ち更新済みであることを前提とする。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>重要メモ情報</returns>
        List<ZyuyoMemoDTO> GetZyuyoMemoListByNoLocal(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri);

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

        /// <summary>
        /// ai21レプリカDB更新日時取得用SQLを生成する。          <br />
        /// データ取得先：ai21レプリカDB_「C##GGADMIN.TBLAGMON」
        /// </summary>
        /// <returns>ai21レプリカDB更新日時取得用SQL</returns>
        string CreateSqlForGetMjDtTarget();

        /// <summary>
        /// テーブルデータ抽出SQLを生成する。        <br />
        /// データ取得先：ai21レプリカDBの各テーブル
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="CdNoRikusi">登録ＮＯ陸支コード</param>
        /// <param name="KbNoSyasyu">登録ＮＯ車種区分</param>
        /// <param name="CdNoGyotai">登録ＮＯ業態コード</param>
        /// <param name="NoNoSeiri">登録ＮＯ整理番号</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns>テーブルデータ抽出SQL</returns>
        string CreateSqlForGetTableData(string tableId, string cdKaisya, string cdDcstmr, string CdNoRikusi, string KbNoSyasyu, string CdNoGyotai, string NoNoSeiri, string mjDtTarget);

        /// <summary>
        /// 腹持ちテーブルの更新
        /// </summary>
        /// <param name="mergeSql">SQLテキスト</param>
        void MergeWorkTable(string mergeSql);
    }
}
