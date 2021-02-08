using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Caching;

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
        private static IAi21OutsideHoursJudgementService Instance = null;

        /// <summary>
        /// ロックオブジェクト
        /// </summary>
        private static Object LockObject = new Object();

        /// <summary>
        /// ai21運用情報用キャッシュ
        /// </summary>
        private Cache Ai21Cache = null;

        #endregion

        #region 非公開定数

        /// <summary>
        /// キャッシュキー:ai21接続結果
        /// </summary>
        private string CACHE_KEY_CONNECTION_STATUS = "connectionStatus";

        /// <summary>
        /// キャッシュキー:結果更新時間
        /// </summary>
        private string CACHE_KEY_UPDATE_DATETIME = "updateDatetime";

        /// <summary>
        /// 設定値マスタ取得用会社コード
        /// </summary>
        private string AI21_KAISYA_CD = "**";

        /// <summary>
        /// 設定値マスタ取得用会社コード
        /// </summary>
        private string AI21_TENPO_CD = "***";

        /// <summary>
        /// ai21稼働判定-閾値(分) デフォルト値
        /// </summary>
        private int AI21_OPERATING_DECISION_THRESHOLD_DEFAULT = 0;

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
        public static IAi21OutsideHoursJudgementService GetInstance(L0ServiceContext serviceContext) {

            // 排他ロック
            lock (LockObject)
            {
                if (Instance == null)
                {
                    Instance = BizProxy<IAi21OutsideHoursJudgementService>.Create(new Ai21OutsideHoursJudgementService(serviceContext));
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
                throw new ArgumentException("必須エラー：引数:connectionStatusがNullです");
            }

            if (updateDatetime == null)
            {
                throw new ArgumentException("必須エラー：引数:updateDatetimeがNullです");
            }
            
            // 排他ロック
            lock (LockObject)
            {
                // キャッシュがない場合は生成
                if (Ai21Cache == null)
                {
                    Ai21Cache = new Cache();
                }

                // ai21運用情報を登録(または上書き)
                // 補足：キャッシュの有効期限はサーバがシステムメモリを解放する時まで
                Ai21Cache.Insert(CACHE_KEY_CONNECTION_STATUS, connectionStatus);
                Ai21Cache.Insert(CACHE_KEY_UPDATE_DATETIME, updateDatetime);
            }
        }

        /// <summary>
        /// キャッシュに持つai21運用情報を元にai21の接続可否を判定し結果を返す。
        /// キャッシュにない場合、テーブルから取得してキャッシュに登録したうえで結果を返す
        /// </summary>
        /// <returns>ai21接続可否 ture:ai21利用可能 false:ai21利用不可</returns>
        public bool IsAi21Usable() 
        {
            // ai21接続結果
            var connectionStatus = default(string);
            // 結果更新時間(yyyyMMddHHmmss)
            var updateDatetime = default(string);

            // 現在時刻
            var currentDatetime = DateTime.Now;

            // ログ出力用プレフィックス
            var logPrefix =
                this.GetType().FullName + "." + MethodBase.GetCurrentMethod().Name + ": ";

            // キャッシュがある場合
            if (Ai21Cache != null)
            {
                // キャッシュからai21運用情報を取得
                connectionStatus = (string) Ai21Cache.Get(CACHE_KEY_CONNECTION_STATUS);
                updateDatetime = (string) Ai21Cache.Get(CACHE_KEY_UPDATE_DATETIME);

                // キャッシュ内の情報をデバッグログ出力
                Log.Trace(logPrefix + "ai21接続結果=" + connectionStatus + ", 結果更新時間=" + updateDatetime);

                // ai21接続結果が接続可である場合
                if (connectionStatus == L0Constant.TVWL041TConst.FL_ONLN_FAIL.Off)
                {
                    return true;
                }

                // ■■■以降はai21接続結果が接続不可である場合の処理■■■
                // 設定値マスタからai21稼働判定-閾値(分)を取得
                var setting = ServiceContext.SettingMaster.GetSettingMaster(
                    AI21_KAISYA_CD,
                    AI21_TENPO_CD, 
                    L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.Ai21OperatingDecisionThreshold.CdSetting);

                // 閾値
                var threshold = default(int);

                // ai21稼働判定-閾値(分)の設定値が存在しない場合または、
                // 設定値が不正値である場合はデフォルト値を設定
                if (setting == null || !Int32.TryParse(setting.SettingValue, out threshold))
                {
                    threshold = AI21_OPERATING_DECISION_THRESHOLD_DEFAULT;
                }

                // 現在時刻 - 結果更新時間が閾値以上であれば利用可とする
                var elapsedTime = currentDatetime - DateTime.ParseExact(updateDatetime, "yyyyMMddHHmmss", null);
                if (elapsedTime.Minutes >= threshold) 
                {
                    return true;
                }

                // 閾値未満であれば利用不可とする
                return false;
            }

            // ■■■以降はキャッシュがない場合の処理■■■
            // ai21運用情報を取得
            var dto = DbContext.OC9L09910.GetAi21OperationInfo();

            // 結果が取得できなかった場合、デフォルト設定をする
            if (dto == null || dto.ConnectionStatus == null
                || dto.ConnectionStatus == String.Empty)
            {
                connectionStatus = L0Constant.TVWL041TConst.FL_ONLN_FAIL.Off;
                updateDatetime = currentDatetime.ToString("yyyyMMddHHmmss");

                Log.Info(logPrefix + "ai21運用情報を取得できませんでした。ai21接続結果=" + connectionStatus
                    + ", 結果更新時間=" + updateDatetime + "で処理を継続します");
            }
            else
            {
                connectionStatus = dto.ConnectionStatus;
                updateDatetime = dto.UpdateDateTime.ToString("yyyyMMddHHmmss");
            }

            // キャッシュ設定
            UpdateAi21OperationInfo(connectionStatus, updateDatetime);

            // 取得したai21運用情報をデバッグログ出力
            Log.Trace(logPrefix + "ai21接続結果=" + connectionStatus + ", 結果更新時間=" + updateDatetime);

            // ai21接続結果が接続可である場合
            if (connectionStatus == L0Constant.TVWL041TConst.FL_ONLN_FAIL.Off) {
                return true;
            }

            // ai21接続結果が接続不可である場合
            return false;
        }

        #endregion
    }
}
