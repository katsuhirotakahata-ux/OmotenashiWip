using System.Data.Common;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// ステータス初期登録
    /// </summary>
    public interface IVehicleInitStatusService
    {
        /// <summary>
        /// 受付後、人・車管理で必要な情報を作成する
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        int Regist(CommonKey commonKey, ReceptionInfo arg, DbTransaction txn);
    }
}
