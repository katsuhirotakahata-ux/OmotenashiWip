using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IGetRaitenMokutekiConversionRepository
    {
        /// <summary>
        /// 来店目的名称(AppleWatch表示用とPCモニタ表示用)を抽出します。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="NO_SYOHIN">SMB商品番号</param>
        /// <param name="CD_Teitensb">定点整備コード</param>
        /// <param name="KB_Duo">DUO区分</param>
        /// <param name="isLexus">レクサス店フラグ</param>
        /// <returns>通知用来店目的名称</returns>
        RaitenMokutekiConversionDTO GetRaitenMokutekiConversion(string CD_Kaisya, string CD_Tenpo, string NO_SYOHIN, string CD_Teitensb, string KB_Duo, bool isLexus);
    }
}