using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 重要メモ操作サービスのインターフェース
    /// </summary>
    public interface IZyuyoMemoService
    {

        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <param name="skipHaramochiUpdate">
        /// true指定時は本メソッド内での腹持ち更新(ふりわけくんAPI)を行わず、
        /// 重要メモ情報もふりわけくんAPI照会ではなくローカルの腹持ちテーブルから直接取得する。          <br />
        /// 呼び出し元で既に腹持ち更新済みであることが前提（例：IC9L20101 ナンバー受信IF）。既定値はfalseで、従来動作から変更なし。
        /// </param>
        /// <returns>顧客車両情報</returns>
        List<ZyuyoMemoModel> GetZyuyoMemoList(string cdKaisya, decimal cdCstmr, bool skipHaramochiUpdate = false);


        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>LTC判断</returns>
        int CheckLTC(string cdKaisya, decimal cdCstmr, string[] ltcValues);

        /// <summary>
        /// 基幹顧客IDで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>LTC判断</returns>
        int CheckLTCById(string cdKaisya, string cdDcstmr, string[] ltcValues);

        /// <summary>
        /// 登録コードで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <returns>LTC判断</returns>
        int CheckLTCByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri, string[] ltcValues);

        /// <summary>
        /// 最新の重要メモには文字列が含まれるかを判断
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>ltc</returns>
        int SearchZyuyo(string cdKaisya, decimal cdCstmr, string searchText);

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>memo</returns>
         List<ZyuyoMemoModel> GetZyuyoMemoNew(string cdKaisya, List<TVWL010TDTO> cstmrList);
        /// <summary>
        /// 重要メモのレコードIDを取得し、重要メモ編集画面（次期J画面）のURLを返却する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        string GetZyuyoMemoRecordJikiJUrl(string cdKaisya, decimal cdCstmr);

        /// <summary>
        /// 次期J連携区分を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        string GetJikiJRenkeiKbn(string cdKaisya, string tenpoCd, decimal cdCstmr);
       
        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>memo</returns>
        string GetZyuyoMemoNew(string cdKaisya, decimal cdCstmr);
    }
};
