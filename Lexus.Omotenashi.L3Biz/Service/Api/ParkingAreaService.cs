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
    /// <summary>
    /// 駐車場エリア登録API
    /// </summary>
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

        #region パブリックメソッド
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

            // 車両ステータス更新
            int count = UpdateVehicleStatus(ck, arg, vehicleInfo);
            if (count == 0)
            {
                // 更新エラー
                throw new ApplicationException("DB Update Err (" + FUNC_ID + "-SetParkingArea KaisyaCd: " + ck.KaisyaCd
                                                                                           + ", VclCd: " + arg.VclCd.ToString()
                                                                                           + ", TenpoCd: " + ck.TenpoCd
                                                                                           + ", RttCd: " + vehicleInfo.cdRtt.ToString()
                                                                                           + ", PAreaCd: " + arg.NextParkingArea
                                                                                           + ", SttsworkCd: " + vehicleInfo.cdSttswork + ")");
            }

            // 車両移動履歴テーブルに当該データを挿入
            InsertParkingMoveHistory(ck, arg, vehicleInfo);

            if (vehicleInfo.kbKaisoSiji == L3Constant.DB.KB_KAISOST.SIJI_DOING ||
                vehicleInfo.kbKaisoSiji == L3Constant.DB.KB_KAISOST.ANSWER_DOING)
            {
                // 回送指示履歴テーブルに当該データを挿入
                InsertKaisoMoveHistory(ck, arg, vehicleInfo);
            }

            // PUSH通知
            ServiceContext.L3PushNotify.SendNotifyVehiclePos(FUNC_ID, ck, arg.VclCd);

            return ReturnCode.SUCCESS;
        }

        #endregion

        #region プライベートメソッド

        #region 入力チェック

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
                throw new ArgumentException("Argment Err (" + FUNC_ID + ": IsParameter CommonKey)");
            }

            // 会社コード
            if (string.IsNullOrEmpty(ck.KaisyaCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ": IsParameter KaisyaCd)");
            }

            // 店舗コード
            if (string.IsNullOrEmpty(ck.TenpoCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ": IsParameter TenpoCd)");
            }

            // 駐車場エリアクラス
            if (arg == null)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ": IsParameter ParkingAreaInfo)");
            }

            // 移動先駐車エリアコード
            if (string.IsNullOrEmpty(arg.NextParkingArea))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ": IsParameter NextParkingArea)");
            }

        }

        #endregion

        #region 作業ステータスの設定

        /// <summary>
        /// 条件に応じて作業ステータスを設定する
        /// ※IF定義書の作業ステータス変更マトリックス参照
        /// </summary>
        /// <param name="vehicleInfo"></param>
        /// <returns></returns>
        private string ConfigureWorkStatus(AC9L30401_DTO vehicleInfo)
        {
            string[] specifiedKbPAreaArray = null;  // 作業ステータス更新対象の駐車場区分配列
            string[] targetWorkStatusArray = null;  // 変更後の作業ステータス配列
            string excludedKbParea = null;          // 更新対象から除外する駐車場区分

            if (vehicleInfo.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH) // 来店目的が「洗車」の場合
            {
                /* 作業ステータス変更マトリックスを参照 */
                switch (vehicleInfo.cdSttswork)
                {
                    case L3Constant.DB.CD_STTSWORK.WAIT: // 待ち
                        specifiedKbPAreaArray = new string[] { L3Constant.DB.KB_PAREA.WORK };
                        targetWorkStatusArray = new string[] { L3Constant.DB.CD_STTSWORK.WASH };
                        break;
                    case L3Constant.DB.CD_STTSWORK.WASH: // 洗車中
                        specifiedKbPAreaArray = new string[] { L3Constant.DB.KB_PAREA.WIPING };
                        targetWorkStatusArray = new string[] { L3Constant.DB.CD_STTSWORK.WIPE };
                        excludedKbParea = L3Constant.DB.KB_PAREA.WORK;
                        break;
                    case L3Constant.DB.CD_STTSWORK.WIPE: // 拭上中
                        specifiedKbPAreaArray = new string[] { L3Constant.DB.KB_PAREA.NOSYA };
                        targetWorkStatusArray = new string[] { L3Constant.DB.CD_STTSWORK.WIPE };
                        break;
                    default:
                        return null; // 変更なし
                }
            }
            else if (vehicleInfo.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE) // 来店目的が「サービス」の場合
            {
                /* 作業ステータス変更マトリックスを参照 */
                switch (vehicleInfo.cdSttswork)
                {
                    case L3Constant.DB.CD_STTSWORK.WAIT: // 待ち
                        specifiedKbPAreaArray = new string[] { L3Constant.DB.KB_PAREA.WORK, L3Constant.DB.KB_PAREA.STOLE };
                        targetWorkStatusArray = new string[] { L3Constant.DB.CD_STTSWORK.WASH, L3Constant.DB.CD_STTSWORK.MAINTENANCE };
                        break;
                    case L3Constant.DB.CD_STTSWORK.WASH: // 洗車中
                        specifiedKbPAreaArray = new string[] { L3Constant.DB.KB_PAREA.WIPING, L3Constant.DB.KB_PAREA.STOLE };
                        targetWorkStatusArray = new string[] { L3Constant.DB.CD_STTSWORK.WIPE, L3Constant.DB.CD_STTSWORK.MAINTENANCE };
                        break;
                    case L3Constant.DB.CD_STTSWORK.WIPE: // 拭上中
                        // 更新条件が他と異なるので、別処理に分離
                        return ChangeWipingServiceWorkStatus(vehicleInfo);
                    case L3Constant.DB.CD_STTSWORK.MAINTENANCE: // 整備中
                        specifiedKbPAreaArray = new string[] { L3Constant.DB.KB_PAREA.WORK };
                        targetWorkStatusArray = new string[] { L3Constant.DB.CD_STTSWORK.WASH };
                        break;
                    default:
                        return null; // 変更なし
                }
            }
            else
            {
                return null; // 変更なし
            }
            // 移動後の作業ステータスを判定
            return ChangeWorkStatus(vehicleInfo, specifiedKbPAreaArray, targetWorkStatusArray, excludedKbParea);
        }

        /// <summary>
        /// 車両移動後の作業ステータスの判定
        /// </summary>
        /// <param name="dto">車両情報DTO</param>
        /// <param name="specifiedkbPareaArray">指定した駐車場区分配列</param>
        /// <param name="notTargetWorkStatus">指定外の作業ステータス</param>
        /// <param name="targetWorkstatusArray">指定した作業ステータス配列</param>
        /// <param name="targetWorkstatusArray">更新対象から除外する駐車場区分</param>
        /// <returns>判定後の作業ステータス</returns>
        private string ChangeWorkStatus(AC9L30401_DTO dto, string[] specifiedkbPareaArray, string[] targetWorkstatusArray, string excludedKbParea)
        {
            for (int i = 0; i < specifiedkbPareaArray.Length; i++)
            {
                // 更新対象から除外する駐車場区分と一致した場合、Nullを返す
                if (dto.nextKbParea == excludedKbParea)
                {
                    return null; // 変更なし
                }

                // 移動先の駐車場区分が指定された駐車場区分と一致する場合、対応する作業ステータスを返す
                if (dto.nextKbParea == specifiedkbPareaArray[i])
                {
                    return targetWorkstatusArray[i];
                }
            }
            return null; // 変更なし
        }

        /// <summary>
        /// 来店目的が「サービス」、かつ作業ステータスが「整備中」の場合の作業ステータス変更メソッド
        /// </summary>
        /// <param name="dto">車両情報DTO</param>
        /// <returns>判定後の作業ステータス</returns>
        private string ChangeWipingServiceWorkStatus(AC9L30401_DTO dto)
        {
            // 移動先が退店/納車。拭上場区分の場合
            if (dto.nextKbParea == L3Constant.DB.KB_PAREA.NOSYA ||
                dto.nextKbParea == L3Constant.DB.KB_PAREA.WIPING)
            {
                return null; // 変更なし
            }

            // 「洗車場最終入場日時」が「整備終了日時」よりも後の場合、「完了」を返す
            //  2値がNullを含む場合や上記の条件を満たさない場合、「拭上中」を返す
            if (dto.ddLastwash == null ||
                dto.ddServcend == null ||
                dto.ddLastwash >= dto.ddServcend)
            {
                return L3Constant.DB.CD_STTSWORK.WIPE;
            }
            else
            {
                // 上記に加え、移動先が「洗車場」の場合、「洗車中」を返す
                if (dto.nextKbParea == L3Constant.DB.KB_PAREA.WORK)
                {
                    return L3Constant.DB.CD_STTSWORK.WASH;
                }
                return L3Constant.DB.CD_STTSWORK.COMPLETE;
            }
        }

        #endregion

        #region DB処理

        /// <summary>
        /// 車両ステータス更新
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">駐車エリアクラス</param>
        /// <param name="vehicleInfo">駐車エリア登録DTO</param>
        /// <returns></returns>
        private int UpdateVehicleStatus(CommonKey ck, ParkingAreaInfo arg, AC9L30401_DTO vehicleInfo)
        {
            var updateData = new VehicleStatusT_DTO(FUNC_ID, UserId);
            updateData.CdKaisya = ck.KaisyaCd;
            updateData.CdVcl = arg.VclCd;
            updateData.CdTenpo = ck.TenpoCd;
            updateData.CdPArea = arg.NextParkingArea;
            updateData.CdSttsWork = ConfigureWorkStatus(vehicleInfo); // 作業ステータス
            updateData.KbKaisoSt = L3Constant.DB.KB_KAISOST.NONE;

            return DbContext.parkingArea.UpdatePargkingArea(updateData, vehicleInfo.cdSttswork, vehicleInfo.cdUmokuteki, vehicleInfo.kbSmbrenkei, vehicleInfo.kbParea, vehicleInfo.nextKbParea);
        }


        /// <summary>
        /// 車両移動履歴テーブルに当該データを挿入
        /// </summary>
        private void InsertParkingMoveHistory(CommonKey ck, ParkingAreaInfo info, AC9L30401_DTO dto)
        {
            var insertData = new VehicleMoveHistoryT_DTO(FUNC_ID, UserId);
            insertData.CdKaisya = ck.KaisyaCd;
            insertData.CdTenpo = ck.TenpoCd;
            insertData.CdVcl = info.VclCd;
            insertData.CdRtt = dto.cdRtt;
            insertData.CdPArea = info.NextParkingArea;
            DbContext.parkingArea.InsertParkingMoveHistory(insertData);
        }

        /// <summary>
        /// 回送指示履歴テーブルに当該データを挿入
        /// </summary>
        private void InsertKaisoMoveHistory(CommonKey ck, ParkingAreaInfo info, AC9L30401_DTO dto)
        {
            var insertData = new KaisoHistoryT_DTO(FUNC_ID, UserId);
            insertData.CdKaisya = ck.KaisyaCd;
            insertData.CdTenpo = ck.TenpoCd;
            insertData.CdVehicle = info.VclCd;
            insertData.CdRtt = dto.cdRtt;
            insertData.KbKaisoSiji = L3Constant.DB.KB_KSSIJI.COMPLETE;
            insertData.CdKaisoOrgParking = dto.cdOrgParking == null ? DBNull.Value.ToString() : dto.cdOrgParking;
            insertData.CdKaisoDstParking = dto.cdDstParking == null ? DBNull.Value.ToString() : dto.cdDstParking;
            insertData.CdKaisoSyain = dto.cdKaisoSyain == null ? DBNull.Value.ToString() : dto.cdKaisoSyain;
            DbContext.parkingArea.InsertKaisoMoveHistory(insertData);
        }

        #endregion

        #endregion

        #endregion
    }
}