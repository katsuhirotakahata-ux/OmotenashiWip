using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09815_その他目的入力補助画面サービス
    /// </summary>
    public interface ISC9L09815Service
    {
        /// <summary>
        /// その他目的情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>その他目的情報リスト</returns>
        List<SC9L09815SonotaMokuteki> GetSonotaMokutekiList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// その他目的情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        void DeleteSonotaMokutekiInfo(string cdKaisya, string cdTenpo);
        
        /// <summary>
        /// その他目的情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">その他目的のリスト</param>
        void CreateSonotaMokutekiInfo(string cdKaisya, string cdTenpo, List<SC9L09815SonotaMokuteki> targetList);
    }
}
