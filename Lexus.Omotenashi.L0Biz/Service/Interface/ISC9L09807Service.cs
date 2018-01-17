using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09807_留意事項設定画面サービス
    /// </summary>
    public interface ISC9L09807Service
    {
        /// <summary>
        /// 留意事項情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>留意事項情報リスト</returns>
        List<SC9L09807RyuuiInformation> GetRyuuiInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 留意事項情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        void DeleteRyuuiInfo(string cdKaisya, string cdTenpo, List<SC9L09807RyuuiInformation> targetList);

        /// <summary>
        /// 留意事項情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        void CreateAndUpdateRyuuiInfo(string cdKaisya, string cdTenpo, List<SC9L09807RyuuiInformation> targetList);
    }
}
