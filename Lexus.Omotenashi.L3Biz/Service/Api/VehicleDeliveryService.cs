using System;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Api;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IVehicleDeliveryService _vehicleDelivery = null;
        public IVehicleDeliveryService vehicleDelivery
        {
            get { return _vehicleDelivery ?? (_vehicleDelivery = new VehicleDeliveryService(this)); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// 納車登録クラス
    /// </summary>
    public class RegistDeliveredCar
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal VclCd { get; set; }

        /// <summary>
        /// 車両在店区分（0：納車済、1：在店）
        /// </summary>
        public string ZaitenKbn { get; set; }

    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class VehicleDeliveryService : BaseService<L3ServiceContext, L3DbAccessContext>, IVehicleDeliveryService
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30705";
        #endregion

        #region 変数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleDeliveryService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 納車登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="rd">納車登録クラス</param>
        /// <returns>処理結果</returns>
        public int Set(CommonKey ck, RegistDeliveredCar rd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            IsParameter(ck, rd);

            // 車両ステータスの更新と更新チェック
            if (UpdateVehicleStatus(ck, rd) == 0)
            {
                // DB更新エラー
                throw new ApplicationException("DB  Update Err (" + FUNC_ID + " vehicleDelivery.UpdateVehicleStatus"
                                                                  + " KaisyaCd:" + ck.KaisyaCd
                                                                  + " VclCd:" + rd.VclCd.ToString()
                                                                  + " ZaitenKbn:" + rd.ZaitenKbn + ")");
            }

            // 来店通知IDと駐車エリアコードの取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "-GetVehicleInfo"));
            var vehicleInfo = DbContext.vehicleDelivery.GetVehicleInfo(ck.KaisyaCd, rd.VclCd);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, "-GetVehicleInfo"));

            // 車両移動履歴への追加
            InsertVehicleMoveHistory(ck, rd, vehicleInfo.CdRtt, vehicleInfo.CdPArea);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="rd">納車登録クラス</param>
        private void IsParameter(CommonKey ck, RegistDeliveredCar rd)
        {
            // CommonKey
            if (ck == null)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set CommonKey)");
            }
            // 会社コード
            if (Util.IsNullOrEmpty(ck.KaisyaCd, true))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set KaisyaCd)");
            }
            // 店舗コード
            if (Util.IsNullOrEmpty(ck.TenpoCd, true))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set TenpoCd)");
            }

            // RegistDeliveredCar
            if (rd == null)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set RegistDeliveredCar)");
            }
            // 車両在店区分
            if (Util.IsNullOrEmpty(rd.ZaitenKbn, true))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set ZaitenKbn)");
            }
        }

        /// <summary>
        /// 車両ステータス更新
        /// </summary>
        private int UpdateVehicleStatus(CommonKey ck, RegistDeliveredCar rd)
        {
            var updateData = new VehicleStatusT_DTO(FUNC_ID, UserId);
            updateData.CdKaisya = ck.KaisyaCd;
            updateData.CdVcl = rd.VclCd;

            int count = 0;
            // 車両在店区分が 0(納車済)の場合
            if (rd.ZaitenKbn.Equals(L3Constant.DB.KB_VCZAITEN.DELIVERY))
            {
                // 納車登録
                count = DbContext.vehicleDelivery.SetNosya(updateData);
            }
            // 車両在店区分が 1(在店)の場合
            else if (rd.ZaitenKbn.Equals(L3Constant.DB.KB_VCZAITEN.TENPO_IN))
            {
                // 納車取消
                count = DbContext.vehicleDelivery.SetCancelNosya(updateData);
            }
            return count;
        }

        /// <summary>
        /// 車両移動履歴へのレコード追加
        /// </summary>
        private void InsertVehicleMoveHistory(CommonKey ck, RegistDeliveredCar rd, decimal rttCd, string pAreaCd)
        {
            var insertData = new VehicleMoveHistoryT_DTO(FUNC_ID, UserId);
            insertData.CdKaisya = ck.KaisyaCd;
            insertData.CdTenpo = ck.TenpoCd;
            insertData.CdVcl = rd.VclCd;
            insertData.CdRtt = rttCd;
            insertData.CdPArea = pAreaCd;

            // レコード追加
            DbContext.vehicleDelivery.InsertVehicleMoveHistory(insertData);
        }
        #endregion
    }
}
