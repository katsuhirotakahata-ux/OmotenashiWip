using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// ai21時間外判定共通
    /// </summary>
    public class Ai21OutsideHoursJudgementService : BaseService<L0ServiceContext, L0DbAccessContext>, IAi21OutsideHoursJudgementService
    {
        #region 非公開変数

        /// <summary>
        /// ai21時間外判定共通インスタンス
        /// </summary>
        /// <remarks>本クラスのインスタンスを生成できるのは1つのみ(シングルトンパターン)</remarks>
        private static Ai21OutsideHoursJudgementService Instance = null;

        /// <summary>
        /// インスタンス生成用ロックオブジェクト
        /// </summary>
        private static Object InstanceLockObject = new Object();

        /// <summary>
        /// キャッシュ更新用ロックオブジェクト
        /// </summary>
        private static Object CacheLockObject = new Object();

        #endregion

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        private Ai21OutsideHoursJudgementService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion
        
        #region 公開関数

        /// <summary>
        /// 本クラスのインスタンスを返す
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        /// <returns>ai21時間外判定共通クラスのインスタンス</returns>
        public static Ai21OutsideHoursJudgementService GetInstance(L0ServiceContext serviceContext) {

            // 多重生成されないように排他ロックをかける
            lock (InstanceLockObject)
            {
                if (Instance == null)
                {
                    Instance = new Ai21OutsideHoursJudgementService(serviceContext);
                }
            }

            return Instance;
        }

        /// <summary>
        /// キャッシュに持っているai21運用情報を更新する
        /// </summary>
        /// <param name="connectionStatus">ai21接続結果</param>
        /// <param name="updateDatetime">結果更新時間(yyyyMMddHHmmss)</param>
        public void UpdateAi21OperationInfo(string connectionStatus, string updateDatetime)
        {
            // 入力チェック
            if (connectionStatus == null) {
                throw new ArgumentException("必須エラー：引数:connectionStatus");
            }

            if (updateDatetime == null)
            {
                throw new ArgumentException("必須エラー：引数:updateDatetime");
            }
            
            // 多重更新がされないように排他ロック
            lock (CacheLockObject)
            {
                // TODO 実装する
            }
        }

        /// <summary>
        /// キャッシュに持つai21運用情報を元にai21の接続可否を判定し結果を返す。
        /// キャッシュにない場合、テーブルから取得してキャッシュに登録したうえで結果を返す
        /// </summary>
        /// <returns>ai21接続可否 ture:ai21利用可能 false:ai21利用不可</returns>
        public bool IsAi21Usable() 
        {
            // TODO 実装する
            return true;
        }

        #endregion
    }
}
