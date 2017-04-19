using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 来店目的確認・登録サービスのインターフェース
    /// </summary>
    public interface IPurposeService
    {
        /// <summary>
        /// 来店目的マスタリストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<MokutekiMasterModel> GetMokutekiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 指定された来店目的コードの来店目的情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <returns>来店目的コードが一致する来店目的情報</returns>
        MokutekiMasterModel GetMokutekiMaster(string cdKaisya, string cdTenpo, string cdMokuteki);

        /// <summary>
        /// その他目的入力補助マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<OtherMokutekiMasterModel> GetOtherMokutekiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 時間表示間隔を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        int GetTimeInterval(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店目的情報リストを取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        List<PurposeModel> GetPurposeList(decimal? cdYoyaku, decimal? cdRtt);

        /// <summary>
        /// 来店目的情報を更新します。
        /// </summary>
        /// <param name="purposeList"></param>
        /// <returns>新規予約を作成した場合は予約ID。それ以外の場合は 0</returns>
        decimal UpdatePurposeList(List<PurposeModel> purposeList);

        /// <summary>
        /// 洗車予約情報更新処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        void UpdateCarWashInfo(string cdKaisya, string cdTenpo, decimal cdRtt);

        /// <summary>
        /// 洗車予約情報キャンセル処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        void CancelCarWashInfo(string cdKaisya, string cdTenpo, decimal cdRtt);
    }
}
