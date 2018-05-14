using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IRFtagInfoService
    {
        /// <summary>
        /// RFIDが更新可能かチェック(※DB内の重複チェック)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="mjTagInfo">RFIDタグ情報</param>
        /// <returns>true:更新可能(重複なし) false:更新不可(重複あり)</returns>
        bool IsUpdateRFID(string cdKaisya, string cdTenpo, string mjTagInfo);

        /// <summary>
        /// RFID登録情報更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="mjTagInfo">RFIDタグ情報</param>
        /// <returns></returns>
        bool UpdateRFID(string cdKaisya, string cdTenpo, decimal cdRtt, string mjTagInfo, string func_id);

        /// <summary>
        /// RFID登録情報削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        bool DeleteRFID(string cdKaisya, string cdTenpo, decimal cdRtt, string func_id);

        /// <summary>
        /// RFID削除処理(通知・トランザクションを発生させない)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>True:成功 False:失敗</returns>
        bool DeleteRFIDNotSendNotify(string cdKaisya, string cdTenpo, decimal cdRtt);
    }
}
