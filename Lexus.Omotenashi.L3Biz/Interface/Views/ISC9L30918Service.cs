using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISC9L30918Service
    {
        ///// <summary>
        ///// RFIDが更新可能かチェック(※DB内の重複チェック)
        ///// </summary>
        ///// <param name="cdKaisya">会社コード</param>
        ///// <param name="cdTenpo">店舗コード</param>
        ///// <param name="mjTagInfo">RFIDタグ情報</param>
        ///// <returns>true:更新可能(重複なし) false:更新不可(重複あり)</returns>
        //bool IsUpdateRFID(string cdKaisya, string cdTenpo, string mjTagInfo);

        ///// <summary>
        ///// RFID登録情報更新
        ///// </summary>
        ///// <param name="cdKaisya">会社コード</param>
        ///// <param name="cdTenpo">店舗コード</param>
        ///// <param name="cdRtt">来店通知ID</param>
        ///// <param name="mjTagInfo">RFIDタグ情報</param>
        ///// <returns></returns>
        //int UpdateRFID(string cdKaisya, string cdTenpo, decimal cdRtt, string mjTagInfo);
    }
}
