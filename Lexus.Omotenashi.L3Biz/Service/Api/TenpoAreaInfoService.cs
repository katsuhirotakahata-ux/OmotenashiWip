using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private ITenpoAreaInfoService _tenpoAreaInfo = null;
        public ITenpoAreaInfoService tenpoAreaInfo
        {
            get { return _tenpoAreaInfo ?? (_tenpoAreaInfo = new TenpoAreaInfoService((L3ServiceContext)this)); }
        }
    }
    #endregion

    #region 引数クラス

    #endregion

    #region 戻り値クラス

    /// <summary>
    /// 店内エリア空き情報取得結果クラス
    /// </summary>
    public class AvailablesSeats
    {
        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 店内エリア空き情報配列
        /// </summary>
        public SeatsInfo[] SeatsInfo { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public AvailablesSeats()
        {
            SeatsInfo = null;
        }
    }

    /// <summary>
    /// 店内エリア空き情報クラス
    /// </summary>
    public class SeatsInfo
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD")]
        public string Cd { get; set; }

        /// <summary>
        /// エリア名称
        /// </summary>
        [Column("NAME")]
        public string Name { get; set; }

        /// <summary>
        /// 現在の使用数
        /// </summary>
        [Column("COUNT")]
        public int Count { get; set; }

        /// <summary>
        /// 最大収容組数表示区分
        /// </summary>
        [Column("DISP_MAX_COUNT")]
        public string DispMaxCount { get; set; }

        /// <summary>
        /// 最大収容可能組数
        /// </summary>
        [Column("MAX_COUNT")]
        public int MaxCount { get; set; }

        /// <summary>
        /// エリア空き区分（0：空き無、1：空き１組、2：空き２組以上）
        /// </summary>
        public int VacantCategory { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SeatsInfo()
        {
        }
    }

    #endregion
    
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    /// <summary>
    /// ラウンジ等の空き情報を取得するAPI
    /// </summary>
    public class TenpoAreaInfoService : BaseService<L3ServiceContext, L3DbAccessContext>, ITenpoAreaInfoService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30311";

        /// <summary>
        /// エリア空き区分
        /// </summary>
        public static class VacantCategory
        {
            /// <summary>
            /// 空きなし
            /// </summary>
            public const int NO_VACANCY = 0;

            /// <summary>
            /// 空きが１
            /// </summary>
            public const int ONE_VACANCY = 1;

            /// <summary>
            /// 空きが２以上
            /// </summary>
            public const int OVER_TWO_VACANCY = 2;
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public TenpoAreaInfoService(L3ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する
        /// </summary>
        /// <param name="cmKey">共通キークラス</param>
        /// <returns>店内エリア空き情報取得結果クラス</returns>
        public AvailablesSeats Get(CommonKey cmKey)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (!IsParameter(cmKey))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, cmKey));
                return new AvailablesSeats() { Result = ReturnCode.ERR_ARG };
            }

            AvailablesSeats ret = null;
            try
            {
                // 項目の取得
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAvailablesSeats"));
                DataTable dt = this.DbContext.tenpoAreaInfo.GetAvailablesSeats(cmKey.KaisyaCd, cmKey.TenpoCd);
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetAvailablesSeats"));

                var seatsInfoList = new List<SeatsInfo>(0);
                if (dt.Rows.Count >= 1)
                {
                    // DataTableから詰め替える
                    CommonUtil.SetDTOListValueFromDataTable(seatsInfoList, dt);

                    // エリア空き区分の設定
                    seatsInfoList.ForEach(o =>
                    {
                        var diff = o.MaxCount - o.Count;

                        if (diff >= 2)
                            o.VacantCategory = VacantCategory.OVER_TWO_VACANCY;
                        else if (diff == 1)
                            o.VacantCategory = VacantCategory.ONE_VACANCY;
                        else
                            o.VacantCategory = VacantCategory.NO_VACANCY;
                    });
                }

                ret = new AvailablesSeats()
                {
                    SeatsInfo = seatsInfoList.ToArray(),
                    Result = ReturnCode.SUCCESS
                };
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
                return new AvailablesSeats() { Result = ReturnCode.ERR_SEQUENCE };
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="cmKey">共通キークラス</param>
        /// <returns>チェックエラー：false/チェックOK：true</returns>
        private bool IsParameter(CommonKey cmKey)
        {
            // NULLチェック
            if (cmKey == null || 
                Util.IsNullOrEmpty(cmKey.KaisyaCd) ||
                Util.IsNullOrEmpty(cmKey.TenpoCd))
                return false;

            return true;
        }
        #endregion
    }
}
