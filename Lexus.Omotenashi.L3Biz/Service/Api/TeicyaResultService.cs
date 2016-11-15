using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;


namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private ITeicyaResultService _registServingDrinkResult = null;
        public ITeicyaResultService registServingDrinkResult
        {
            get { return _registServingDrinkResult ?? (_registServingDrinkResult = new TeicyaResultService((L3ServiceContext)this)); }
        }
    }
    #endregion

    #region 引数クラス

    /// <summary>
    /// お客様情報配列
    /// </summary>
    public class CustomerInfoArray
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        public int CstmrCd { get; set; }

        /// <summary>
        /// 呈茶不要区分（1：不要、0：呈茶）
        /// </summary>
        public string HuyoKbn { get; set; }

        /// <summary>
        /// ドリンクID
        /// </summary>
        public string DrinkId { get; set; }
    }

    /// <summary>
    /// 呈茶実績データクラス
    /// </summary>
    public class ServingResultInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int RttCd { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public int RchipNo { get; set; }

        /// <summary>
        /// お客様情報配列
        /// </summary>
        public CustomerInfoArray[] CustomerInfoArray { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        public string TableNo { get; set; }
    }
    #endregion

}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    class TeicyaResultService : BaseService<L3ServiceContext, L3DbAccessContext>, ITeicyaResultService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30316";
        #endregion

        #region コンストラクタ
        public TeicyaResultService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 呈茶実績登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">呈茶実績データクラス</param>
        /// <returns>終了コード</returns>
        public int Set(CommonKey ck, ServingResultInfo arg)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (ck == null ||
                Util.IsNullOrEmpty(ck.KaisyaCd) ||
                Util.IsNullOrEmpty(ck.TenpoCd) ||
                arg == null ||
                Util.IsNullOrEmpty(arg.TAreaCd) ||
                arg.CustomerInfoArray == null ||
                IsCustomerInfo(arg.CustomerInfoArray))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, arg));
                return ReturnCode.ERR_ARG;
            }
            
            // 設定値マスタの情報を取得
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID);
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "GetSettingMaster-L03"));
            var settingMaster = L0Service.SettingMaster.GetSettingMaster(ck.KaisyaCd, ck.TenpoCd, PgConst.L03);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, "GetSettingMaster-L03"));

            // 設定値マスタの情報を変数へ格納
            var nextTeicyaTime = ""; // 設定値マスタ: 次回呈茶予定までの間隔
            var isTeicyaTime = "";   // 設定値マスタ: 時間経過による呈茶必要
            for (int i = 0; i < settingMaster.Count; i++)
            {
                if (settingMaster[i].SettingCode == L3Constant.CD_SETTING.NEXT_TEICYA_TIME)
                {
                    nextTeicyaTime = settingMaster[i].SettingValue;
                }
                if (settingMaster[i].SettingCode == L3Constant.CD_SETTING.IS_TEICYA_TIME)
                {
                    isTeicyaTime = settingMaster[i].SettingValue;
                }
            }

            // 来店者_店内情報を更新する
            int count = UpdateVisitorTenpoInfo(ck, arg, nextTeicyaTime, isTeicyaTime);
            // 更新チェック
            if (count == 0)
            {
                Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, ck.TenpoCd, ReturnCode.ERR_DB_UPDATE_L310T));
                return ReturnCode.ERR_DB_UPDATE_L310T;
            }

            // お客様情報配列の配列長だけ実行
            for (int i = 0; i < arg.CustomerInfoArray.Length; i++)
            {
                // 来店者/同伴者ステータスを更新する
                count = UpdateVisitorStatus(ck, arg, arg.CustomerInfoArray[i]);
                // 更新チェック
                if (count == 0)
                {
                    Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, ck.TenpoCd, ReturnCode.ERR_DB_UPDATE_L301T));
                    return ReturnCode.ERR_DB_UPDATE_L301T;
                }
                // 呈茶実績履歴を追加する
                InsertTeicyaActualHistory(ck, arg, arg.CustomerInfoArray[i]);
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// お客様情報配列の入力チェック
        /// </summary>
        /// <param name="customerInfo">お客様情報配列</param>
        /// <returns>入力チェック結果</returns>
        private Boolean IsCustomerInfo(CustomerInfoArray[] customerInfo)
        {
            for (int i = 0; i < customerInfo.Length; i++)
            {
                if (Util.IsNullOrEmpty(customerInfo[i].DrinkId) ||
                    Util.IsNullOrEmpty(customerInfo[i].HuyoKbn))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 来店者_店内情報を更新する
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">呈茶実績データクラス</param>
        /// <param name="nextTeicyaTime">次回呈茶予定までの間隔</param>
        /// <param name="isTeicyaTime">時間経過による呈茶必要</param>
        private int UpdateVisitorTenpoInfo(CommonKey ck, ServingResultInfo arg, string nextTeicyaTime, string isTeicyaTime)
        {
            var updateData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);
            // 更新内容
            updateData.NoTable = arg.TableNo;
            updateData.KbTeicyaSiji = L3Constant.DB.KB_TSIJI.NONE;
            // 更新条件
            updateData.CdKaisya = ck.KaisyaCd;
            updateData.CdTenpo = ck.TenpoCd;
            updateData.CdRtt = arg.RttCd;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorTenpoInfo"));
            int count = DbContext.teicyaResult.UpdateVisitorTenpoInfo(updateData, nextTeicyaTime, isTeicyaTime);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorTenpoInfo"));
            return count;
        }

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="sr">呈茶実績データクラス</param>
        /// <param name="ci">お客様情報配列</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        private int UpdateVisitorStatus(CommonKey ck, ServingResultInfo sr, CustomerInfoArray ci)
        {
            var updateData = new VisitorStatusT_DTO(FUNC_ID, UserId);
            // 更新内容
            updateData.KbThuyou = ci.HuyoKbn;
            updateData.CdDrink = ci.DrinkId;
            // 更新条件
            updateData.CdKaisya = ck.KaisyaCd;
            updateData.CdTenpo = ck.TenpoCd;
            updateData.CdRtt = sr.RttCd;
            updateData.CdCustomer = ci.CstmrCd;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorStatus"));
            int count = DbContext.teicyaResult.UpdateVisitorStatus(updateData);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorStatus"));
            return count;
        }

        /// <summary>
        /// 呈茶実績履歴テーブルを追加する
        /// </summary>
        private void InsertTeicyaActualHistory(CommonKey ck, ServingResultInfo sr, CustomerInfoArray ci)
        {
            var insertData = new TeicyaActualHistoryT_DTO(FUNC_ID, UserId);
            insertData.CdKaisya = ck.KaisyaCd;
            insertData.CdTenpo = ck.TenpoCd;
            insertData.CdRtt = sr.RttCd;
            insertData.CdCustomer = ci.CstmrCd;
            insertData.CdDrink = ci.DrinkId;
            insertData.CdTArea = sr.TAreaCd;
            insertData.NoTable = sr.TableNo;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertTeicyaActualHistory"));
            DbContext.teicyaResult.InsertTeicyaActualHistory(insertData);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertTeicyaActualHistory"));
        }
        #endregion
    }
}
