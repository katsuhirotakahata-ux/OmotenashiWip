using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30342;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// お客様検索結果リスト
    /// </summary>
    public interface ISC9L30342Repository
    {
        /// <summary>
        /// お客様チップを検索(お客様名)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cstmrName"></param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        List<SC9L30342_DTO> GetSearchCstmrInfoCstmrName(string cdKaisya, string cdTenpo, string cstmrName, bool isKanji);

        /// <summary>
        /// お客様チップを検索(登録番号)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="noSeiri"></param>
        /// <returns></returns>
        List<SC9L30342_DTO> GetSearchCstmrInfoNoSeiri(string cdKaisya, string cdTenpo, string noSeiri);

    }
}
