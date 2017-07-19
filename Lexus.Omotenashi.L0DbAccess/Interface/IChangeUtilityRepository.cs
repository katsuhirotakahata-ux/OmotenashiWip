using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// IChangeUtility データアクセスのインターフェース
    /// </summary>
    public interface IChangeUtilityRepository
    {
        /// <summary>
        /// カラー表示名を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="colorCd">カラーコード</param>
        /// <returns>ご用命入力補助マスタ</returns>
        DataTable GetColorName(string kaisyaCd, string colorCd);
    }
}
