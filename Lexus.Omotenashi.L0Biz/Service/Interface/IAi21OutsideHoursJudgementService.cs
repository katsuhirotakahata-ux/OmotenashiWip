using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// ai21時間外判定共通インタフェース
    /// </summary>
    public interface IAi21OutsideHoursJudgementService
    {
        /// <summary>
        /// キャッシュに持っているai21運用情報を更新する
        /// </summary>
        /// <param name="connectionStatus">ai21接続結果</param>
        /// <param name="updateDatetime">結果更新時間(yyyyMMddHHmmss)</param>
        void UpdateAi21OperationInfo(string connectionStatus, string updateDatetime);

        /// <summary>
        /// キャッシュに持つai21運用情報を元にai21の接続可否を判定し結果を返す。
        /// キャッシュにない場合、テーブルから取得してキャッシュに登録したうえで結果を返す
        /// </summary>
        /// <returns>ai21接続可否 ture:ai21利用可能 false:ai21利用不可</returns>
        bool IsAi21Usable();
    }
}
