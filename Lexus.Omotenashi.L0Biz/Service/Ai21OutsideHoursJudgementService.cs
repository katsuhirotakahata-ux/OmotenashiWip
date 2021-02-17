using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Runtime.Caching;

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
        private MemoryCache Ai21Cache = null;

        #endregion

        #region 非公開定数

        /// <summary>
        /// キャッシュキー:ai21接続結果
        /// </summary>
        private readonly string CACHE_KEY_CONNECTION_STATUS = "connectionStatus";

        /// <summary>
        /// キャッシュキー:結果更新時間
        /// </summary>
        private readonly string CACHE_KEY_UPDATE_DATETIME = "updateDatetime";

        /// <summary>
        /// 設定値マスタ取得用会社コード
        /// </summary>
        private readonly string AI21_KAISYA_CD = "**";

        /// <summary>
        /// 設定値マスタ取得用会社コード
        /// </summary>
        private readonly string AI21_TENPO_CD = "***";

        /// <summary>
        /// ai21稼働判定-閾値(分) デフォルト値
        /// </summary>
        private readonly int AI21_OPERATING_DECISION_THRESHOLD_DEFAULT = 0;

        /// <summary>
        /// 日付フォーマット
        /// </summary>
        private readonly string DATE_FORMAT = "yyyy/MM/dd HH:mm:ss";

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
        public static IAi21OutsideHoursJudgementService GetInstance(L0ServiceContext serviceContext)
        {
            Log.Info("調査用：GetInstance() Start.");
            Log.Info("調査用：GetInstance() LockObject=" + LockObject);
            // 排他ロック
            lock (LockObject)
            {
                Log.Info("調査用：GetInstance() LockObject locked.");
                if (Instance == null)
                {
                    Log.Info("調査用：GetInstance() Instance create.");
                    Instance = BizProxy<IAi21OutsideHoursJudgementService>.Create(new Ai21OutsideHoursJudgementService(serviceContext));
                    Log.Info("調査用：GetInstance() Instance create end.");
                }
                Log.Info("調査用：GetInstance() LockObject locked end.");
            }
            Log.Info("調査用：GetInstance() End.");
            return Instance;
        }

        /// <summary>
        /// キャッシュに持っているai21運用情報を更新する
        /// </summary>
        /// <param name="connectionStatus">ai21接続結果</param>
        /// <param name="updateDatetime">結果更新時間(yyyy/MM/dd HH:mm;ss)</param>
        public void UpdateAi21OperationInfo(string connectionStatus, string updateDatetime)
        {
            Log.Info("調査用：UpdateAi21OperationInfo() Start.");
            Log.Info("調査用：UpdateAi21OperationInfo() connectionStatus=" + connectionStatus);

            // 入力チェック
            if (string.IsNullOrEmpty(connectionStatus))
            {
                throw new ArgumentException("必須エラー：引数:connectionStatusが空です");
            }
            else if (!(L0Constant.TVWL041TConst.FL_ONLN_FAIL.Off == connectionStatus
                        || L0Constant.TVWL041TConst.FL_ONLN_FAIL.On == connectionStatus))
            {
                throw new ArgumentException(string.Format("エラー：引数:connectionStatusの値が不正です {0}", connectionStatus));
            }

            Log.Info("調査用：UpdateAi21OperationInfo() updateDatetime=" + updateDatetime);

            DateTime checkDateTime;
            if (string.IsNullOrEmpty(updateDatetime))
            {
                throw new ArgumentException("必須エラー：引数:updateDatetimeが空です");
            }
            else if (!DateTime.TryParseExact(updateDatetime, DATE_FORMAT, null, System.Globalization.DateTimeStyles.None, out checkDateTime))
            {
                throw new ArgumentException(string.Format("フォーマットエラー：引数:updateDatetimeのフォーマットが誤っています {0}", updateDatetime));
            }

            Log.Info("調査用：UpdateAi21OperationInfo() LockObject=" + LockObject);
            // 排他ロック
            lock (LockObject)
            {
                Log.Info("調査用：UpdateAi21OperationInfo() LockObject locked.");
                Log.Info("調査用：UpdateAi21OperationInfo() Ai21Cache=" + Ai21Cache);

                // キャッシュがない場合は生成
                if (Ai21Cache == null)
                {
                    Log.Info("調査用：UpdateAi21OperationInfo() Ai21Cache create.");
                    Ai21Cache = MemoryCache.Default;
                    Log.Info("調査用：UpdateAi21OperationInfo() Ai21Cache create end.");
                }

                Log.Info("調査用：UpdateAi21OperationInfo() Ai21Cache insert.");
                Log.Info("調査用：UpdateAi21OperationInfo() CACHE_KEY_CONNECTION_STATUS=" + CACHE_KEY_CONNECTION_STATUS);
                Log.Info("調査用：UpdateAi21OperationInfo() CACHE_KEY_UPDATE_DATETIME=" + CACHE_KEY_UPDATE_DATETIME);

                // ai21運用情報を登録(または上書き)
                // 補足：キャッシュの有効期限はサーバがシステムメモリを解放する時まで
                Ai21Cache[CACHE_KEY_CONNECTION_STATUS] = connectionStatus;
                Ai21Cache[CACHE_KEY_UPDATE_DATETIME] = updateDatetime;

                Log.Info("調査用：UpdateAi21OperationInfo() Ai21Cache insert end.");
                Log.Info("調査用：UpdateAi21OperationInfo() LockObject locked end.");
            }

            Log.Info("調査用：UpdateAi21OperationInfo() End.");
        }

        /// <summary>
        /// キャッシュに持つai21運用情報を元にai21の接続可否を判定し結果を返す。
        /// キャッシュにない場合、テーブルから取得してキャッシュに登録したうえで結果を返す
        /// </summary>
        /// <returns>ai21接続可否 ture:ai21利用可能 false:ai21利用不可</returns>
        public bool IsAi21Usable()
        {
            Log.Info("調査用：IsAi21Usable() Start.");
            // ai21接続結果
            var connectionStatus = default(string);
            // 結果更新時間(yyyy/MM/dd HH:mm;ss)
            var updateDatetime = default(string);

            // 現在時刻
            var currentDatetime = DateTime.Now;

            Log.Info("調査用：IsAi21Usable() currentDatetime=" + currentDatetime);
            Log.Info("調査用：IsAi21Usable() Ai21Cache=" + Ai21Cache);

            // キャッシュがない場合
            if (Ai21Cache == null)
            {
                Log.Info("調査用：IsAi21Usable() dto get.");
                // ai21運用情報を取得
                var dto = DbContext.OC9L09910.GetAi21OperationInfo();
                Log.Info("調査用：IsAi21Usable() dto get end.");

                // 結果が取得できなかった場合、デフォルト設定をする
                if (dto == null || string.IsNullOrEmpty(dto.ConnectionStatus))
                {
                    connectionStatus = L0Constant.TVWL041TConst.FL_ONLN_FAIL.Off;
                    updateDatetime = currentDatetime.ToString(DATE_FORMAT);

                    Log.Info("ai21運用情報を取得できませんでした。ai21接続結果=" + connectionStatus
                        + ", 結果更新時間=" + updateDatetime + "で処理を継続します");
                }
                else
                {
                    connectionStatus = dto.ConnectionStatus;
                    updateDatetime = dto.UpdateDateTime.ToString(DATE_FORMAT);
                }

                Log.Info("調査用：IsAi21Usable() UpdateAi21OperationInfo start.");
                // キャッシュ設定
                UpdateAi21OperationInfo(connectionStatus, updateDatetime);
                Log.Info("調査用：IsAi21Usable() UpdateAi21OperationInfo end.");
            }

            // キャッシュからai21運用情報を取得
            connectionStatus = (string) Ai21Cache[CACHE_KEY_CONNECTION_STATUS];
            updateDatetime = (string) Ai21Cache[CACHE_KEY_UPDATE_DATETIME];

            // キャッシュ内の情報をデバッグログ出力
            Log.Trace("ai21接続結果=" + connectionStatus + ", 結果更新時間=" + updateDatetime);

            // ai21接続結果が接続可である場合
            if (connectionStatus == L0Constant.TVWL041TConst.FL_ONLN_FAIL.Off)
            {
                Log.Info("調査用：IsAi21Usable() End.");
                return true;
            }

            Log.Info("調査用：IsAi21Usable() setting get.");

            // ■■■以降はai21接続結果が接続不可である場合の処理■■■
            // 設定値マスタからai21稼働判定-閾値(分)を取得
            var setting = ServiceContext.SettingMaster.GetSettingMaster(
                AI21_KAISYA_CD,
                AI21_TENPO_CD,
                L0Constant.TVWL003MConst.L0.CdGmBlock,
                L0Constant.TVWL003MConst.L0.Ai21OperatingDecisionThreshold.CdSetting);

            Log.Info("調査用：IsAi21Usable() setting get end.");

            // 閾値
            var threshold = default(int);

            // ai21稼働判定-閾値(分)の設定値が存在しない場合または、
            // 設定値が不正値である場合はデフォルト値を設定
            if (setting == null || !Int32.TryParse(setting.SettingValue, out threshold))
            {
                threshold = AI21_OPERATING_DECISION_THRESHOLD_DEFAULT;
                Log.Info("調査用：IsAi21Usable() threshold default use.");
            }

            Log.Info("調査用：IsAi21Usable() threshold=" + threshold);

            // 現在時刻 - 結果更新時間が閾値以上であれば利用可とする
            var elapsedTime = currentDatetime - DateTime.ParseExact(updateDatetime, DATE_FORMAT, null);

            Log.Info("調査用：IsAi21Usable() elapsedTime=" + elapsedTime);

            if (elapsedTime.Minutes >= threshold)
            {
                Log.Info("調査用：IsAi21Usable() elapsedTime.Minutes >= threshold End.");
                return true;
            }

            Log.Info("調査用：IsAi21Usable() End.");
            // 閾値未満であれば利用不可とする
            return false;

        }

        #endregion
    }
}
