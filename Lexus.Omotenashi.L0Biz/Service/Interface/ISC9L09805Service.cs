using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09805_ご用命設定画面サービス
    /// </summary>
    public interface ISC9L09805Service
    {
        /// <summary>
        /// ご用命情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命情報リスト</returns>
        List<SC9L09805GoyomeiInformation> GetGoyomeiInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// ご用命情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        void DeleteGoyoumeiInfo(string cdKaisya, string cdTenpo, List<SC9L09805GoyomeiInformation> targetList);
        
        /// <summary>
        /// ご用命情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        void CreateAndUpdateGoyoumeiInfo(string cdKaisya, string cdTenpo, List<SC9L09805GoyomeiInformation> targetList);
    }
}
