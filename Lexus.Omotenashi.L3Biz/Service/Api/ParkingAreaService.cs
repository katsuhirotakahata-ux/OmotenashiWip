using System;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Api;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IParkingAreaService _parkingArea = null;
        public IParkingAreaService parkingArea
        {
            get { return _parkingArea ?? (_parkingArea = new ParkingAreaService(this)); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// 駐車場エリアクラス
    /// </summary>
    public class ParkingAreaInfo
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal VclCd { get; set; }

        /// <summary>
        /// 移動先駐車エリアコード
        /// </summary>
        public string NextParkingArea { get; set; }

    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class ParkingAreaService : BaseService<L3ServiceContext, L3DbAccessContext>, IParkingAreaService
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30401";
        #endregion

        #region 変数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ParkingAreaService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 駐車場エリア登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">駐車場エリアクラス</param>
        /// <returns>処理結果</returns>
        public int SetParkingArea(CommonKey ck, ParkingAreaInfo arg)
        {
            // 入力チェック
            IsParameter(ck, arg);

            // 車両IDに紐づく更新情報を取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "-GetVehicleInfo"));
            AC9L30401_DTO vehicleInfo = DbContext.parkingArea.GetVehicleInfo(ck.KaisyaCd, arg.VclCd, arg.NextParkingArea);

            return ReturnCode.SUCCESS;
        }

        #region プライベートメソッド
        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">駐車場エリアクラス</param>
        private void IsParameter(CommonKey ck, ParkingAreaInfo arg)
        {
            // CommonKey
            if (ck == null)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":IsParameter CommonKey)");
            }
            // 会社コード
            if (string.IsNullOrEmpty(ck.KaisyaCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":IsParameter KaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(ck.TenpoCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":IsParameter TenpoCd)");
            }
            // 駐車場エリアクラス
            if (arg == null)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":IsParameter ParkingAreaInfo)");
            }
            //
            if (string.IsNullOrEmpty(arg.NextParkingArea))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":IsParameter NextParkingArea)");
            }

        }
        #endregion

        #endregion
    }
}