using System;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private ISC9L30406Service _SC9L30406 = null;

        public ISC9L30406Service SC9L30406
        {
            get { return _SC9L30406 ?? (_SC9L30406 = new SC9L30406Service(this)); }
        }
    }
    #endregion
}


namespace Lexus.Omotenashi.L3Biz.Service.Views
{

    /// <summary>
    /// 動作選択サービス
    /// </summary>
    public class SC9L30406Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30406Service
    {

        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30406";

        private enum DBMode : int
        {
            DB_INSERT = 0,
            DB_UPDATE = 1
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public SC9L30406Service(L3ServiceContext serviceContext)
            : base(serviceContext)
        {

        }
        #endregion

        #region メソッド

        #region 画面情報取得

        /// <summary>
        /// 画面描画情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="prevPArea">移動元駐車エリアコード</param>
        /// <param name="nextPArea">移動先駐車エリアコード</param>
        /// <returns></returns>
        public SC9L30406Model GetViewInfo(string kaisyaCd, string tenpoCd, decimal vclCd, string prevPArea, string nextPArea)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            IsParameter(kaisyaCd, tenpoCd, prevPArea, nextPArea);

            // 車両情報取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetVehicleInfo"));
            SC9L30406_DTO dto =  DbContext.SC9L30406.GetVehicleInfo(kaisyaCd, vclCd);

            var model = new SC9L30406Model();

            // 移動元駐車場名称取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetPanamep-prevPArea"));
            string prevPAName = DbContext.SC9L30406.GetPanamep(kaisyaCd, tenpoCd, prevPArea);
            model.PrevPAName = prevPAName;

            // 移動先駐車場名称取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetPanamep-nextPArea"));
            string nextPAName = DbContext.SC9L30406.GetPanamep(kaisyaCd, tenpoCd, nextPArea);
            model.NextPAName = nextPAName;

            // 取得データの詰め替え
            DbUtil.SetDTOValueFromDTO<SC9L30406Model, SC9L30406_DTO>(model, dto);

            // 回送ステータス区分：指示無し
            model.KbKaisostNone = L3Constant.DB.KB_KAISOST.NONE;

            // お客様同一フラグ：同じ
            model.KbOnajiNotSame = L2Constant.TVWL225TConst.KB_ONAJI.NotSame;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return model;
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        private void IsParameter(string kaisyaCd, string tenpoCd, string prevPArea, string nextPArea)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30406:IsParameter kaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30406:IsParameter tenpoCd)");
            }
            // 移動元駐車エリアコード
            if (string.IsNullOrEmpty(prevPArea))
            {
                throw new ArgumentException("Argment Err (SC9L30406:IsParameter prevPArea)");
            }
            // 移動先駐車エリアコード
            if (string.IsNullOrEmpty(nextPArea))
            {
                throw new ArgumentException("Argment Err (SC9L30406:IsParameter nextPArea)");
            }
        }

        #endregion

        #region 回送指示登録
        /// <summary>
        /// 回送指示登録APIの呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">回送指示クラス</param>
        /// <returns></returns>
        public int RegisterKaisoSiji(CommonKey ck, KaisoSijiInfo arg)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            var ret = ServiceContext.kaiso.SetKaisoSiji(ck, arg);
            if (ret == ReturnCode.SUCCESS)
            {
                // PUSH通知
                ServiceContext.L3PushNotify.SendNotifyVehiclePos(FUNC_ID, ck, arg.vclId);
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        #endregion

        #region 車両移動登録

        /// <summary>
        /// 駐車場エリア登録APIの呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">駐車場エリアクラス</param>
        /// <returns></returns>
        public int RegisterPArea(CommonKey ck, ParkingAreaInfo arg)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            var ret = ServiceContext.parkingArea.SetParkingArea(ck, arg);
            if (ret == ReturnCode.SUCCESS)
            {
                // PUSH通知
                ServiceContext.L3PushNotify.SendNotifyVehiclePos(FUNC_ID, ck, arg.VclCd);
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }
        #endregion

        #endregion
    }
}
