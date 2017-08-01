using System;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IL3PushNotifyService _L3PushNotify = null;
        public IL3PushNotifyService L3PushNotify
        {
            get { return _L3PushNotify ?? (_L3PushNotify = new L3PushNotifyService(this)); }
        }
    }
}

// プッシュ通知定数
namespace Lexus.Omotenashi.L3Biz.Common
{
    /// <summary>
    /// 通知定数
    /// </summary>
    public class PushNotify
    {
        #region 通知送信ステータス
        /// <summary>
        /// 送信完了
        /// </summary>
        public const string OK = "";

        /// <summary>
        /// 送信失敗
        /// </summary>
        public const string ERR = "-1";

        /// <summary>
        /// パラメータエラー
        /// </summary>
        public const string PARA_ERR = "-2";
        #endregion

        #region 通知ID
        public enum ID
        {
            #region 来店通知
            /// <summary>
            /// 通知ID:4200  来店通知
            /// </summary>
            VISITOR_INCOMING = 4200,
            /// <summary>
            /// 通知ID:4220  非通知
            /// </summary>
            VISITOR_NOT_NOTIFY = 4220,
            /// <summary>
            /// 通知ID:4210  使用者変更
            /// </summary>
            VISITOR_MODIFY_USER = 4210,
            /// <summary>
            /// 通知ID:4240  受付詳細情報変更通知
            /// </summary>
            VISITOR_MODIFY_PERSON = 4240,
            /// <summary>
            /// 通知ID:2030  来店受付通知：来店表示 ⇒ お客様行先管理
            /// </summary>
            VISITOR_RECEPTION = 2030,

            #endregion

            #region 担当者紐づけ通知
            /// <summary>
            /// 通知ID:4010  担当者紐づけ通知:お客様行先管理 ⇒ お客様行先管理
            /// </summary>
            VISITOR_SET_SC_VISITOR = 4010,
            #endregion

            #region SC在店設定変更通知
            /// <summary>
            /// 通知ID:4180  SC在店設定変更通知:お客様行先管理 ⇒ お客様行先管理
            /// </summary>
            SC_SCHEDULE_SET_VISITOR = 4180,
            #endregion

            #region 呈茶通知
            /// <summary>
            /// 通知ID:4020  呈茶通知(1:呈茶指示、2:呈茶指示取消、3:呈茶実績登録):お客様行先管理 ⇒ お客様行先管理
            /// </summary>
            TEICYA_VISITOR = 4020,
            #endregion

            #region 退店登録/取消通知
            /// <summary>
            /// 通知ID:4110  退店登録/取消:駐車エリア管理 ⇒ 駐車エリア管理
            /// </summary>
            VISITOR_TENPO_OUT_PARKING = 4110,
            /// <summary>
            /// 通知ID:4120  退店登録/取消:お客様行先管理 ⇒ お客様行先管理
            /// </summary>
            VISITOR_TENPO_OUT_VISITOR = 4120,
            /// <summary>
            /// 通知ID:4190  退店登録/取消:お客様行先管理 ⇒ 退店リスト
            /// </summary>
            VISITOR_TENPO_OUT_TAITEN = 4190,
            /// <summary>
            /// 通知ID:2240  退店登録:お客様行先管理 ⇒ 来店リスト
            /// </summary>
            VISITOR_TENPO_OUT_RAITEN = 2240,
            /// <summary>
            /// 通知ID:2250  退店取消:お客様行先管理 ⇒ 来店リスト
            /// </summary>
            VISITOR_TENPO_OUT_CANCEL_RAITEN = 2250,
            /// <summary>
            /// 通知ID:3200  退店登録:お客様行先管理 ⇒ お見送り受付
            /// </summary>
            VISITOR_TENPO_OUT_SEND_OFF = 3200,
            /// <summary>
            /// 通知ID:3210  退店取消:お客様行先管理 ⇒ お見送り受付
            /// </summary>
            VISITOR_TENPO_OUT_CANCEL_SEND_OFF = 3210,
            #endregion

            #region お客様位置行先管理
            /// <summary>
            /// 通知ID:4030  エリア移動操作:お客様行先管理 ⇒ お客様行先管理
            /// </summary>
            VISITOR_TENPO_POSITION = 4030,
            /// <summary>
            /// 通知ID:4040  作業状況更新通知
            /// </summary>
            WORK_STATUS_UPDATE = 4040,
            /// <summary>
            /// 通知ID:4130  満席登録/取消:お客様行先管理 ⇒ お客様行先管理
            /// </summary>
            TENPO_AREA_FULL_VISITOR = 4130,
            /// <summary>
            /// 通知ID:4150  チップコピー通知:お客様行先管理 ⇒ お客様行先管理
            /// </summary>
            VISITOR_CHIP_COPY_VISITOR = 4150,
            /// <summary>
            /// 通知ID: 4160  テーブルNo変更通知
            /// </summary>
            VISITOR_TENPO_TABLE = 4160,
            /// <summary>
            /// 通知ID: 4270  作業報告完了通知
            /// </summary>
            WORK_COMPLETED_REPORT = 4270,
            /// <summary>
            /// 通知ID:4360  メモ変更通知
            /// </summary>
            MEMO_UPDATE = 4360,
            /// <summary>
            /// 通知ID:4370  戻時間変更通知
            /// </summary>
            RETURN_TIME_UPDATE = 4370,

            #endregion

            #region 来店情報管理
            /// <summary>
            /// 通知ID:4140  顔写真紐づけ通知
            /// </summary>
            FACE_PHOTO_BIND = 4140,
            /// <summary>
            /// 通知ID:4080  引渡時間変更通知
            /// </summary>
            DELIVERY_TIME_CHANGE = 4080,
            /// <summary>
            /// 通知ID:4060  作業完了直前通知
            /// </summary>
            BEFORE_COMPLETE_TASK = 4060,
            /// <summary>
            /// 通知ID:4070  TODO通知
            /// </summary>
            VISITOR_TODO = 4070,
            #endregion

            #region お客様詳細画面
            /// <summary>
            /// 通知ID:4250  顧客詳細変更通知
            /// </summary>
            VISTOR_INFO_CHANGE_VISITOR_DETAL = 4250,
            /// <summary>
            /// 通知ID:2150  来店表示通知
            /// </summary>
            RAITEN_VISITOR_DETAL = 2150,

            /// <summary>
            /// 通知ID:2040   目的編集通知
            /// </summary>
            CHANGE_PURPOSE = 2040,
            #endregion

            #region 洗車ステータス対応
            /// <summary>
            /// 通知ID:3110　洗車待ち時間更新通知
            /// </summary>
            WASH_WAIT_TIME_UPDATE = 3110,

            /// <summary>
            /// 通知ID:3111　洗車ステータス更新
            /// </summary>
            WASH_STATUS_UPDATE = 3111,

            /// <summary>
            /// 通知ID:3300  洗車予約登録完了
            /// </summary>
            WASH_RESERV_COMPLETE = 3300,
            #endregion

            #region 洗車拭上通知
            /// <summary>
            /// 通知ID:3350  洗車待ち
            /// </summary>
            VISTOR_CARWASH_WAIT = 3350,
            /// <summary>
            /// 通知ID:3340  洗車中
            /// </summary>
            VISTOR_CARWASH_START = 3340,
            /// <summary>
            /// 通知ID:3360  洗車完了
            /// </summary>
            VISTOR_CARWASH_COMPLETE = 3360,
            /// <summary>
            /// 通知ID:3450  拭上待ち
            /// </summary>
            VISTOR_WIPEUP_WAIT = 3450,
            /// <summary>
            /// 通知ID:3440  拭上中
            /// </summary>
            VISTOR_WIPEUP_START = 3440,
            /// <summary>
            /// 通知ID:3460  拭上完了
            /// </summary>
            VISTOR_WIPEUP_COMPLETE = 3460,
            #endregion

            #region 作業警告通知
            /// <summary>
            /// 通知ID:4310  作業警告通知
            /// </summary>
            WORK_WARNING = 4310,
            #endregion

            #region 作業応対登録
            /// <summary>
            /// 通知ID:4320  応対
            /// </summary>
            WORK_OTAI_ANS = 4320,
            /// <summary>
            /// 通知ID:4330  応対完了
            /// </summary>
            WORK_OTAI_COMP = 4330,
            /// <summary>
            /// 通知ID:4340  応対キャンセル
            /// </summary>
            WORK_OTAI_CANCEL = 4340,
            /// <summary>
            #endregion

            #region 外出客リスト
            /// <summary>
            /// 通知ID:4350  外出客リスト変更通知
            /// </summary>
            TENPO_OUT_UPDATE = 4350,
            #endregion

        }
        #endregion

        #region 通知キー
        /// <summary>
        /// 会社コード
        /// </summary>
        public const string KAISYA_CD = "kaisyaCd";

        /// <summary>
        /// 店舗コード
        /// </summary>
        public const string TENPO_CD = "tenpoCd";

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public const string RTT_CD = "rttCd";

        /// <summary>
        /// チップID
        /// </summary>
        public const string CHIP_NO = "ChipNo";

        /// <summary>
        /// チップID
        /// </summary>
        public const string CHIP_KB = "chipKb";

        /// <summary>
        /// 顔通知ID
        /// </summary>
        public const string KAOTUTI_CD = "kaotutiCd";

        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        public const string INSTRUCT_KBN = "instructKbn";

        /// <summary>
        /// 店内フロアCD
        /// </summary>
        public const string TFLOOR_CD = "tFloorCd";

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        public const string TAREA_CD = "tAreaCd";

        /// <summary>
        /// 移動前店内エリアコード
        /// </summary>
        public const string MOVE_PREV_TENPO_FLOOR = "movePrevTenpoFloor";

        /// <summary>                      
        /// 移動後店内エリアコード         
        /// </summary>                     
        public const string MOVE_NEXT_TENPO_FLOOR = "moveNextTenpoFloor";

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        public const string ACPT_COUNTER = "acptArea";

        /// <summary>
        /// 移動前店内エリアコード
        /// </summary>
        public const string MOVE_PREV_TENPO_AREA = "movePrevTenpoArea";

        /// <summary>
        /// 移動後店内エリアコード
        /// </summary>
        public const string MOVE_NEXT_TENPO_AREA = "moveNextTenpoArea";

        /// <summary>
        /// 駐車エリアCD
        /// </summary>
        public const string PAREA_CD = "pAreaCd";

        /// <summary>
        /// 社員CD
        /// </summary>
        public const string SYAIN_CD = "syainCd";

        /// <summary>
        /// SC担当者紐づけ操作区分
        /// </summary>
        public const string SC_OPERATION_KBN = "scOperationKbn";

        /// <summary>
        /// 操作区分
        /// </summary>
        public const string OPERATION_KBN = "operationKbn";

        /// <summary>
        /// 引き渡し予定時間
        /// </summary>
        public const string HAND_OVER_PLAN = "handOverPlan";

        /// <summary>
        /// 作業ステータスID
        /// </summary>
        public const string WORK_STATUS = "workStatus";

        /// <summary>
        /// 作業遅延区分
        /// </summary>
        public const string WORK_DELAY_STATUS = "workDelayStatus";

        /// <summary>
        /// 来店者在店区分
        /// </summary>
        public const string VISITOR_ZAITEN_KB = "visitorZaitenKb";

        /// <summary>
        /// 車両在店区分
        /// </summary>
        public const string VEHICLE_ZAITEN_KB = "vehicleZaitenKb";

        /// <summary>
        /// 移動前駐車エリアCD
        /// </summary>
        public const string MOVE_PREV_PARKING_AREA = "movePrevParkingArea";

        /// <summary>
        /// 移動先駐車エリアCD
        /// </summary>
        public const string MOVE_NEXT_PARKING_AREA = "moveNextParkingArea";

        /// <summary>
        /// 回送指示区分
        /// </summary>
        public const string KAISO_SIJI = "kaisoSiji";

        /// <summary>
        /// 回送元駐車エリアCD
        /// </summary>
        public const string KAISO_PREV_PARKING_AREA = "kaisoPrevParkingArea";

        /// <summary>
        /// 回送先駐車エリアCD
        /// </summary>
        public const string KAISO_NEXT_PARKING_AREA = "kaisoNextParkingArea";

        /// <summary>
        /// 退店時店内エリアCD
        /// </summary>
        public const string TENPO_OUT_AREA = "tenpoOutArea";

        /// <summary>
        /// 納車時駐車エリアCD
        /// </summary>
        public const string DELIVERY_PARKING_AREA = "deliveryParkingArea";

        /// <summary>
        /// ゲートカメラコードID
        /// </summary>
        public const string GATE_CAMERA_CD = "cameraCd";

        /// <summary>
        /// 応対SC紐づけ区分
        /// </summary>
        public const string KB_SETSC = "mjScSet";

        /// <summary>
        /// 応対SC名
        /// </summary>
        public const string MJ_SCNAME = "mjScName";

        /// <summary>
        /// SC社員コード
        /// </summary>
        public const string CD_SCNAME = "cdSc";

        /// <summary>
        /// テーブル番号
        /// </summary>
        public const string TABLE_NO = "tableNo";

        /// <summary>
        /// 警告表示報告区分
        /// </summary>
        /// <remarks>
        /// 0: 作業完了
        /// 1: 作業遅延
        /// 2: 再呈茶
        /// </remarks>
        public const string REPORT_KB = "reportKb";

        /// <summary>
        /// チップコピー区分
        /// </summary>
        public const string COPY_MODE = "copyKb";

        #endregion
    }
    public static class PushNotifyEx
    {
        public static int ToInt32(this PushNotify.ID notify)
        {
            return (int)notify;
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{

    /// <summary>
    /// プッシュ通知結果
    /// </summary>
    public class PushResult
    {

        /// <summary>
        /// 送信結果
        /// </summary>
        public string Result = "";

        /// <summary>
        /// エラー通知ID
        /// </summary>
        public PushNotify.ID[] ErrId = { };

        /// <summary>
        /// エラー通知IDを登録
        /// </summary>
        public void SetErrId(PushNotify.ID pushId)
        {
            this.Result = PushNotify.ERR;
            this.ErrId[this.ErrId.Length] = pushId;
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="result"></param>
        public PushResult(string result = PushNotify.OK)
        {
            Result = result;
        }
    }

    public class L3PushNotifyService : BaseService<L3ServiceContext, L3DbAccessContext>, IL3PushNotifyService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public L3PushNotifyService(L3ServiceContext context)
            : base(context)
        {
        }

        #region prototype
        /// <summary>
        /// 応対SC紐づけ通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public PushResult SendNotifyVisitorSetSc(string funcId, CommonKey ck, decimal rttId)
        {
            Dictionary<string, string> param = GetCommonParameter(ck);
            param[PushNotify.RTT_CD] = rttId.ToString();
            return SendNotify(PushNotify.ID.VISITOR_SET_SC_VISITOR, funcId, ck, param);
        }

        /// <summary>
        /// SC在店設定変更通知
        /// </summary>
        public PushResult SendNotifyScScheduleSet(string funcId, CommonKey cmnKey)
        {
            // SC在店設定変更通知
            return SendNotifyCommon(PushNotify.ID.SC_SCHEDULE_SET_VISITOR, funcId, cmnKey);
        }

        /// <summary>
        /// チップコピー通知
        /// </summary>
        public PushResult SendNotifyVisitorChipCopy(string funcId, CommonKey cmnKey, decimal rtt, string cdTenpoArea)
        {
            // お客様行先管理へ通知送信
            Dictionary<string, string> param = GetCommonParameter(cmnKey);
            param[PushNotify.RTT_CD] = rtt.ToString();
            param[PushNotify.TAREA_CD] = cdTenpoArea.ToString();
            return SendNotify(PushNotify.ID.VISITOR_CHIP_COPY_VISITOR, funcId, cmnKey, param);
        }

        /// <summary>
        /// チップコピー通知
        /// </summary>
        public PushResult SendNotifyVisitorChipCopy(string funcId, CommonParameter cmnParam, decimal rtt, int chipNo, string tFloor, string cdTenpoArea, string tableNo, string mode)
        {
            // お客様行先管理へ通知送信
            Dictionary<string, string> param = GetCommonParameter(cmnParam);
            param[PushNotify.RTT_CD] = rtt.ToString();
            param[PushNotify.CHIP_NO] = chipNo.ToString();
            param[PushNotify.TFLOOR_CD] = tFloor;
            param[PushNotify.TAREA_CD] = cdTenpoArea;
            param[PushNotify.TABLE_NO] = tableNo;
            param[PushNotify.COPY_MODE] = mode;

            return SendNotify(PushNotify.ID.VISITOR_CHIP_COPY_VISITOR, funcId, cmnParam, param);
        }

        /// <summary>
        /// 呈茶通知
        /// </summary>
        public PushResult SendNotifyTeicya(string funcId, CommonKey cmnKey, decimal rtt, decimal chipNo)
        {
            // お客様行先管理へ通知送信
            Dictionary<string, string> param = GetCommonParameter(cmnKey);
            param[PushNotify.RTT_CD] = rtt.ToString();
            param[PushNotify.CHIP_NO] = chipNo.ToString();
            return SendNotify(PushNotify.ID.TEICYA_VISITOR, funcId, cmnKey, param);
        }

        /// <summary>
        /// 満席通知送信
        /// </summary>
        public PushResult SendNotifyTenpoAreaFull(string funcId, CommonKey cmnKey, string cdTArea)
        {
            // パラメータチェック
            if (cdTArea == null)
            {
                Log.Error(LogUtil.CreateCommonMsg(funcId, UserId, "Parameter Err : cdTArea:" + cdTArea));
                return new PushResult(PushNotify.PARA_ERR);
            }

            // お客様行先管理へ通知送信
            Dictionary<string, string> param = GetCommonParameter(cmnKey);
            param[PushNotify.TAREA_CD] = cdTArea;
            return SendNotify(PushNotify.ID.TENPO_AREA_FULL_VISITOR, funcId, cmnKey, param);
        }

        /// <summary>
        /// 退店登録時のプッシュ通知送信
        /// </summary>
        public PushResult SendNotifyVisitorTenpoOut(string funcId, CommonKey cmnKey, decimal rtt, decimal noChip, decimal cstmrId, string kbTaiten)
        {
            PushNotify.ID pushId;
            PushResult wPush;
            PushResult ret = new PushResult();

            // 退店以外は処理しない
            if (kbTaiten != "1")
                return ret;

            var param = GetCommonParameter(cmnKey);
            param[PushNotify.RTT_CD] = rtt.ToString();
            param[PushNotify.CHIP_NO] = noChip.ToString();

            // お客様行先管理へ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_VISITOR;
            wPush = SendNotify(pushId, funcId, cmnKey, param);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 退店リストへ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_TAITEN;
            wPush = SendNotify(pushId, funcId, cmnKey, param);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            #region お見送り通知
            wPush = SendNotifyOmiokuri(funcId, cmnKey, rtt, noChip, cstmrId);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);
            #endregion お見送り通知

            return ret;
        }

        /// <summary>
        /// お見送り通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        public PushResult SendNotifyOmiokuri(string funcId, CommonKey cmnKey, decimal rtt, decimal noChip, decimal cstmrId)
        {
            PushResult ret = new PushResult();

            // 全ての人が退店したら、通知を送信する必要がある
            // メインチップもしくは、最後のコピーチップ
            var dto = DbContext.L3PushNotify.GetSendOffCustomerInfo(cmnKey.KaisyaCd, cmnKey.TenpoCd, rtt, noChip, cstmrId);
            var pushId = PushNotify.ID.VISITOR_TENPO_OUT_SEND_OFF;
            var p = GetCommonParameter(cmnKey);
            p["CUSTOMERID"] = cstmrId.ToString();   // 顧客ID
            p["KANAMEI"] = dto.oyakuMeiKana;        // 顧客表示名称(ｶﾅ)
            p["KANJIMEI"] = dto.oyakuMeiKanji;      // 顧客表示名称(漢字)
            p["FGSAMA"] = dto.newFlag;              // 様不要フラグ
            p["TOKKI"] = dto.Tokki;                 // 特記事項
            p["JIKOKU"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");    // 退店時間
            p["MOKUTEKI"] = dto.Purpose;            // 来店目的
            p["SYASYU"] = dto.CarName;              // 車名
            p["IRO"] = dto.Color;                   // 車色
            p["SYABAN"] = dto.Number;               // 整理番号
            // 画像URL
            if (!string.IsNullOrEmpty(dto.ImageUrl))
                p["IMAGEURL"] = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW] + dto.ImageUrl;
            // 留意事項
            if (!string.IsNullOrEmpty(dto.Note))
                p["RYUI"] = dto.Note;

            // メモ(申し送り事項)
            if (!string.IsNullOrEmpty(dto.Mousiokuri))
                p["MEMO"] = dto.Mousiokuri;
            var wPush = SendNotify(pushId, funcId, cmnKey, p);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            return ret;
        }

        /// <summary>
        /// 退店取消時のプッシュ通知送信
        /// </summary>
        public PushResult SendNotifyVisitorTenpoOutCancel(string funcId, CommonKey cmnKey, decimal rtt, decimal cstmrId, string kbTaiten)
        {
            PushNotify.ID pushId;
            PushResult wPush;
            PushResult ret = new PushResult();

            // お客様行先管理へ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_VISITOR;
            wPush = SendNotifyCommon(pushId, funcId, cmnKey, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 退店リストへ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_TAITEN;
            wPush = SendNotifyCommon(pushId, funcId, cmnKey, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // お見送り受付(AppleWatch)へ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_CANCEL_SEND_OFF;
            var param = GetCommonParameter(cmnKey);
            param["CUSTOMERID"] = cstmrId.ToString();   // 顧客ID
            wPush = SendNotify(pushId, funcId, cmnKey, param);
            //wPush = SendNotifyCommon(pushId, funcId, cmnKey, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);


            var kb = DbContext.L3PushNotify.GetChipType(cmnKey.KaisyaCd, cmnKey.TenpoCd, rtt, cstmrId);
            if (kb == L3Constant.DB.KB_RCHIP.PARENT)
            {
                // 来店受付管理画面へ通知送信
                pushId = PushNotify.ID.VISITOR_TENPO_OUT_CANCEL_RAITEN;
                wPush = SendNotifyL2Common(pushId, funcId, cmnKey, rtt);
                if (wPush.Result == PushNotify.ERR)
                    ret.SetErrId(pushId);
            }

            return ret;
        }

        /// <summary>
        /// 店内お客様位置通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <param name="cdTareaPrev">移動元店内エリアコード</param>
        /// <param name="cdTareaNext">移動先店内エリアコード</param>
        /// <returns></returns>
        public PushResult SendNotifyVisitorPos(string funcId, CommonKey ck, decimal rttId, decimal chipNo, string cdTareaPrev, string cdTareaNext)
        {
            if (Util.IsNullOrEmpty(cdTareaPrev) || Util.IsNullOrEmpty(cdTareaNext))
                return new PushResult(PushNotify.PARA_ERR);

            var pushId = PushNotify.ID.VISITOR_TENPO_POSITION;
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = ck.KaisyaCd;
            param[PushNotify.TENPO_CD] = ck.TenpoCd;
            param[PushNotify.RTT_CD] = rttId.ToString();
            param[PushNotify.CHIP_NO] = chipNo.ToString();
            param[PushNotify.MOVE_PREV_TENPO_AREA] = cdTareaPrev;
            param[PushNotify.MOVE_NEXT_TENPO_AREA] = cdTareaNext;

            return SendNotify(pushId, funcId, ck, param);
        }

        /// <summary>
        /// 店内お客様位置通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <param name="cdTareaPrev">移動元店内エリアコード</param>
        /// <param name="cdTareaNext">移動先店内エリアコード</param>
        /// <returns></returns>
        public PushResult SendNotifyVisitorPos(string funcId, CommonKey ck, decimal rttId, decimal chipNo, string cdTfloorPrev, string cdTareaPrev, string cdTfloorNext, string cdTareaNext, string cdTableNoNext)
        {
            if (Util.IsNullOrEmpty(cdTareaPrev) || Util.IsNullOrEmpty(cdTareaNext))
                return new PushResult(PushNotify.PARA_ERR);

            var pushId = PushNotify.ID.VISITOR_TENPO_POSITION;
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = ck.KaisyaCd;
            param[PushNotify.TENPO_CD] = ck.TenpoCd;
            param[PushNotify.RTT_CD] = rttId.ToString();
            param[PushNotify.CHIP_NO] = chipNo.ToString();
            param[PushNotify.MOVE_PREV_TENPO_FLOOR] = cdTfloorPrev;
            param[PushNotify.MOVE_NEXT_TENPO_FLOOR] = cdTfloorNext;
            param[PushNotify.MOVE_PREV_TENPO_AREA] = cdTareaPrev;
            param[PushNotify.MOVE_NEXT_TENPO_AREA] = cdTareaNext;
            param[PushNotify.TABLE_NO] = cdTableNoNext;

            return SendNotify(pushId, funcId, ck, param);
        }

        /// <summary>
        /// TODO通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public PushResult SendNotifyTodo(string funcId, CommonKey ck, decimal rttId)
        {
            var pushId = PushNotify.ID.VISITOR_TODO;
            var param = new Dictionary<string, string>();
            param[PushNotify.RTT_CD] = rttId.ToString();
            return SendNotify(pushId, funcId, ck, param);
        }

        #region お客様詳細画面(SCL30303)
        /// <summary>
        /// お客様詳細画面の更新ボタン押下時
        /// </summary>
        public PushResult SendNotifyVisitorDetailUpDate(string funcId, CommonKey cmnKey, decimal rtt, string befTArea, string aftTArea)
        {
            PushResult ret = new PushResult();

            // null変換
            befTArea = (befTArea == null ? "" : befTArea);
            aftTArea = (aftTArea == null ? "" : aftTArea);

            // 人管理画面へ通知送信
            PushNotify.ID pushId = PushNotify.ID.VISTOR_INFO_CHANGE_VISITOR_DETAL;
            PushResult wPush = SendNotifyCommon(pushId, funcId, cmnKey, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 来店受付管理画面へ通知送信
            pushId = PushNotify.ID.RAITEN_VISITOR_DETAL;
            wPush = SendNotifyL2Common(pushId, funcId, cmnKey, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 人管理画面(エリア移動)へ通知送信
            if (befTArea != aftTArea)
            {

                pushId = PushNotify.ID.VISITOR_TENPO_POSITION;

                // 送信パラメータ追加
                Dictionary<string, string> para = GetCommonParameter(cmnKey);
                para[PushNotify.MOVE_PREV_TENPO_AREA] = befTArea;
                para[PushNotify.MOVE_NEXT_TENPO_AREA] = aftTArea;

                // プッシュ通知送信
                wPush = SendNotify(pushId, funcId, cmnKey, para);
                if (wPush.Result == PushNotify.ERR)
                    ret.SetErrId(pushId);
            }

            return ret;
        }
        #endregion


        /// <summary>
        /// 洗車拭上通知
        /// </summary>
        /// <param name="funcId">機能ID</param>
        /// <param name="ck">共通キー</param>
        /// <param name="statusCd">ステイタス</param>
        /// <param name="rttId">来店通知</param>
        /// <returns></returns>
        public PushResult SendNotifyCarWashWipeUp(string funcId, CommonKey ck, string statusCd, decimal rttId)
        {
            PushNotify.ID pushId;
            PushResult wPush;
            PushResult ret = new PushResult();

            switch (statusCd)
            {
                case "20":
                    pushId = PushNotify.ID.VISTOR_CARWASH_WAIT;
                    break;
                case "21":
                    pushId = PushNotify.ID.VISTOR_CARWASH_START;
                    break;
                case "22":
                    pushId = PushNotify.ID.VISTOR_CARWASH_COMPLETE;
                    break;
                case "30":
                    pushId = PushNotify.ID.VISTOR_WIPEUP_WAIT;
                    break;
                case "31":
                    pushId = PushNotify.ID.VISTOR_WIPEUP_START;
                    break;
                case "32":
                    pushId = PushNotify.ID.VISTOR_WIPEUP_COMPLETE;
                    break;
                default:
                    pushId = 0;
                    break;
            }
            wPush = SendNotifyCommon(pushId, funcId, ck, rttId);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            return ret;
        }

        /// <summary>
        /// 作業状況通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public PushResult SendNotifyVehicleWorkStatus(string funcId, CommonKey ck, List<string> rttIdList)
        {
            Dictionary<string, string> param = GetCommonParameter(ck);

            for (int i = 0; i < rttIdList.Count; i++)
            {
                param[PushNotify.RTT_CD + (i + 1).ToString()] = rttIdList[i].ToString();
            }
            return SendNotify(PushNotify.ID.WORK_STATUS_UPDATE, funcId, ck, param);
        }

        /// <summary>
        /// ＳＭＢ洗車予約通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public PushResult SendNotifySMBCarWashReservation(string funcId, CommonKey ck)
        {
            // 洗車予約登録完了通知送信
            return SendNotify(PushNotify.ID.WASH_RESERV_COMPLETE, funcId, ck, GetCommonParameter(ck));
        }

        /// <summary>
        /// 作業警告通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="commonParam"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public PushResult SendNotifyWorkWarning(string funcId, CommonParameter commonParam, decimal rttId)
        {
            PushResult ret = new PushResult();

#if false
            // 全ての人が退店したら、通知を送信する必要がある
            // メインチップもしくは、最後のコピーチップ
            var dto = DbContext.L3PushNotify.GetSendOffCustomerInfo(commonParam.cdKaisya, commonParam.cdTenpo, rttId, noChip, cstmrId);
            var pushId = PushNotify.ID.VISITOR_TENPO_OUT_SEND_OFF;
            var p = GetCommonParameter(cmnKey);
            p["CUSTOMERID"] = cstmrId.ToString();   // 顧客ID
            p["KANAMEI"] = dto.siyoMeiKana;         // 顧客表示名称(ｶﾅ)
            p["KANJIMEI"] = dto.siyoMeiKanji;       // 顧客表示名称(漢字)
            p["FGSAMA"] = dto.newFlag;              // 様不要フラグ
            p["TOKKI"] = dto.Tokki;                 // 特記事項
            p["JIKOKU"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");    // 退店時間
            p["MOKUTEKI"] = dto.Purpose;            // 来店目的
            p["SYASYU"] = dto.CarName;              // 車名
            p["IRO"] = dto.Color;                   // 車色
            p["SYABAN"] = dto.Number;               // 整理番号
            // 画像URL
            if (!string.IsNullOrEmpty(dto.ImageUrl))
                p["IMAGEURL"] = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW] + dto.ImageUrl;
            // 留意事項
            if (!string.IsNullOrEmpty(dto.Note))
                p["RYUI"] = dto.Note;
            // 申し送り事項
            if (!string.IsNullOrEmpty(dto.Mousiokuri))
                p["MEMO"] = dto.Mousiokuri;
            var wPush = SendNotify(pushId, funcId, cmnKey, p);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);
#endif
            return ret;
        }

        /// <summary>
        /// 共通通知処理
        /// </summary>
        private PushResult SendNotifyCommon(PushNotify.ID pushId, string funcId, CommonKey cmnKey, decimal? rtt = null)
        {
            // 送信パラメータ追加
            Dictionary<string, string> param = GetCommonParameter(cmnKey);
            if (rtt != null)
                param[PushNotify.RTT_CD] = rtt.ToString();

            // プッシュ通知送信
            return SendNotify(pushId, funcId, cmnKey, param);
        }

        /// <summary>
        /// L2 - 受付通知共通処理
        /// </summary>
        private PushResult SendNotifyL2Common(PushNotify.ID pushId, string funcId, CommonKey cmnKey, decimal rtt)
        {
            // 送信パラメータ追加
            Dictionary<string, string> param = new Dictionary<string, string>();
            param[PushNotify.GATE_CAMERA_CD] = this.DbContext.L3PushNotify.GetGateCameraCode(rtt);

            // プッシュ通知送信
            return SendNotify(pushId, funcId, cmnKey, param);
        }

        /// <summary>
        /// L2 - 受付通知共通処理
        /// </summary>
        private PushResult SendNotifyL2Common(PushNotify.ID pushId, string funcId, CommonParameter cmnParam, decimal rtt)
        {
            // 送信パラメータ追加
            Dictionary<string, string> param = new Dictionary<string, string>();
            param[PushNotify.GATE_CAMERA_CD] = this.DbContext.L3PushNotify.GetGateCameraCode(rtt);

            // プッシュ通知送信
            return SendNotify(pushId, funcId, cmnParam, param);
        }

        /// <summary>
        /// 共通パラメータ設定取得
        /// </summary>
        private Dictionary<string, string> GetCommonParameter(CommonKey cmnKey)
        {
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = cmnKey.KaisyaCd;
            param[PushNotify.TENPO_CD] = cmnKey.TenpoCd;
            return param;
        }

        /// <summary>
        /// プッシュ通知送信処理
        /// </summary>
        private PushResult SendNotify(PushNotify.ID pushId, string funcId, CommonKey cmnKey, Dictionary<string, string> param)
        {
            // 通知結果情報
            PushResult ret = new PushResult();

            try
            {
                // 通知送信
                var context = new L0ServiceContext(funcId);
                context.GeneralPurposeNotification.Notify(cmnKey.KaisyaCd, cmnKey.TenpoCd, ((int)pushId).ToString(), param);

                string strparam = "";
                foreach (var key in param.Keys)
                    strparam += string.Format("[{0}:{1}]", key, param[key]);
                Log.Info(LogUtil.CreateCommonMsg(funcId, UserId, " Push Notify Send Complete (ID:" + ((int)pushId).ToString() + " param:" + strparam + ")"));
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.getPushFailErrMsg(funcId, UserId, pushId, ex));
                ret.SetErrId(pushId);
            }
            catch (InvalidOperationException ex)
            {
                Log.Error(LogUtil.getPushFailErrMsg(funcId, UserId, pushId, ex));
                ret.SetErrId(pushId);
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.getPushFailErrMsg(funcId, UserId, pushId, ex));
                ret.SetErrId(pushId);
            }
            return ret;
        }
        #endregion

        #region Product

        #region "共通通知"
        /// <summary>
        /// 店内お客様位置通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="orgTFloor"></param>
        /// <param name="orgTArea"></param>
        /// <param name="dstTFloor"></param>
        /// <param name="dstTArea"></param>
        /// <param name="noTable"></param>
        /// <returns></returns>
        public PushResult SendNotifyVisitorPos(string funcId, CommonParameter cp, decimal rttId, decimal chipNo,
                                               string orgTFloor, string orgTArea, string dstTFloor, string dstTArea, string noTable)
        {
            if (Util.IsNullOrEmpty(orgTFloor) || Util.IsNullOrEmpty(orgTArea) || Util.IsNullOrEmpty(dstTFloor) || Util.IsNullOrEmpty(dstTArea))
                return new PushResult(PushNotify.PARA_ERR);

            var pushId = PushNotify.ID.VISITOR_TENPO_POSITION;
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = cp.cdKaisya;
            param[PushNotify.TENPO_CD] = cp.cdTenpo;
            param[PushNotify.RTT_CD] = rttId.ToString();
            param[PushNotify.CHIP_NO] = chipNo.ToString();
            param[PushNotify.MOVE_PREV_TENPO_FLOOR] = orgTFloor;
            param[PushNotify.MOVE_PREV_TENPO_AREA] = orgTArea;
            param[PushNotify.MOVE_NEXT_TENPO_FLOOR] = dstTFloor;
            param[PushNotify.MOVE_NEXT_TENPO_AREA] = dstTArea;
            param[PushNotify.TABLE_NO] = noTable;

            return SendNotify(pushId, funcId, cp, param);
        }

        /// <summary>
        /// 退店登録時のプッシュ通知
        /// </summary>
        public void SendNotifyTaiten(string funcid, CommonParameter cp, decimal rtt, decimal noChip, decimal cstmrId, string kbTaiten, string kbRChip)
        {
            // 退店通知
            ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOut(funcid, cp, rtt, noChip, cstmrId, kbTaiten);

            // SC在店設定変更通知
            if (kbRChip == L3Constant.DB.KB_RCHIP.PARENT)
            {
                ServiceContext.L3PushNotify.SendNotifyScScheduleSet(funcid, cp);
            }

            // 顧客情報更新通知
            var l0context = new L0ServiceContext(funcid, ServiceContext);
            l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(cp.cdKaisya, cp.cdTenpo, rtt);

        }

        /// <summary>
        /// 退店登録時のプッシュ通知送信
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="cstmrId"></param>
        /// <param name="kbTaiten"></param>
        /// <returns></returns>
        public PushResult SendNotifyVisitorTenpoOut(string funcId, CommonParameter cp, decimal rtt, decimal noChip, decimal cstmrId, string kbTaiten)
        {
            PushNotify.ID pushId;
            PushResult wPush;
            PushResult ret = new PushResult();

            // 退店以外は処理しない
            if (kbTaiten != "1")
                return ret;

            // チップの情報を取得する
            CHIP_INFO_DTO chipInfo = this.DbContext.L3PushNotify.GetChipInfo(cp.cdKaisya, cp.cdTenpo, rtt, noChip);

            // 駐車エリア管理へ通知送信
            //pushId = PushNotify.ID.VISITOR_TENPO_OUT_PARKING;
            //wPush = SendNotifyCommon(pushId, funcId, cp, rtt);
            //if (wPush.Result == PushNotify.ERR)
            //    ret.SetErrId(pushId);

            // お客様行先管理へ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_VISITOR;
            var visitor = GetCommonParameter(cp);
            visitor[PushNotify.RTT_CD] = rtt.ToString();
            visitor[PushNotify.CHIP_NO] = noChip.ToString();
            visitor[PushNotify.CHIP_KB] = chipInfo.KbChip.ToString();
            visitor[PushNotify.OPERATION_KBN] = "0";
            wPush = SendNotify(pushId, funcId, cp, visitor);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 退店リストへ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_TAITEN;
            wPush = SendNotifyCommon(pushId, funcId, cp, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 全ての人が退店したら、通知を送信する必要がある
            // メインチップもしくは、最後のコピーチップ
            var dto = DbContext.L3PushNotify.GetSendOffCustomerInfo(cp.cdKaisya, cp.cdTenpo, rtt, noChip, cstmrId);
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_SEND_OFF;
            var param = GetCommonParameter(cp);
            param["CUSTOMERID"] = cstmrId.ToString();   // 顧客ID
            param["KANAMEI"] = dto.oyakuMeiKana;        // 顧客表示名称(ｶﾅ)
            param["KANJIMEI"] = dto.oyakuMeiKanji;      // 顧客表示名称(漢字)
            param["FGSAMA"] = dto.newFlag;              // 様不要フラグ
            param["TOKKI"] = dto.Tokki;                 // 特記事項
            param["JIKOKU"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");    // 退店時間
            param["MOKUTEKI"] = dto.Purpose;            // 来店目的
            param["SYASYU"] = dto.CarName;              // 車名
            param["IRO"] = dto.Color;                   // 車色
            param["SYABAN"] = dto.Number;               // 整理番号
            // 画像URL
            if (!string.IsNullOrEmpty(dto.ImageUrl))
                param["IMAGEURL"] = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW] + dto.ImageUrl;
            // 留意事項
            if (!string.IsNullOrEmpty(dto.Note))
                param["RYUI"] = dto.Note;
            // メモ(申し送り事項)
            if (!string.IsNullOrEmpty(dto.Mousiokuri))
                param["MEMO"] = dto.Mousiokuri;
            // 担当
            param["TANTO"] = dto.Tanto;
            //担当SCコード
            param["TANTOCODE"] = dto.CdStaff;
            //自店舗客フラグ
            param["FGOWN"] = (dto.CdStaffTenpo == cp.cdTenpo ? "1" : "0");
            // 来店時刻
            param["RAITENJIKOKU"] = dto.Raiten.ToString("yyyyMMddHHmm");
            // 作業完了時間
            param["KANRYO"] = dto.DdSagyo + dto.TmSagyo;

            wPush = SendNotify(pushId, funcId, cp, param);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 来店受付管理画面へ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_RAITEN;
            wPush = SendNotifyL2Common(pushId, funcId, cp, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            return ret;
        }

        /// <summary>
        /// 作業報告完了通知送信
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="reportKbn"> 0:作業完了、1:作業遅延、2:再呈茶指示、3:作業完了(Watch) </param>
        /// <returns></returns>
        public PushResult SendNotifyWorkCompletedReport(string funcId, CommonParameter cp, decimal rtt, decimal noChip, string reportKbn)
        {
            if (Util.IsNullOrEmpty(reportKbn))
                return new PushResult(PushNotify.PARA_ERR);

            var pushId = PushNotify.ID.WORK_COMPLETED_REPORT;
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = cp.cdKaisya;
            param[PushNotify.TENPO_CD] = cp.cdTenpo;
            param[PushNotify.RTT_CD] = rtt.ToString();
            param[PushNotify.CHIP_NO] = noChip.ToString();
            param[PushNotify.REPORT_KB] = reportKbn;

            return SendNotify(pushId, funcId, cp, param);
        }

        /// <summary>
        /// 作業報告完了通知送信(AppleWatch用)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="reportKbn"> 1：作業完了、2：作業遅延、3：再呈茶 </param>
        /// <returns></returns>
        public PushResult SendNotifyWorkCompletedReportWatch(string funcId, CommonParameter cp, decimal rtt, decimal noChip, string reportKbn)
        {
            if (Util.IsNullOrEmpty(reportKbn))
                return new PushResult(PushNotify.PARA_ERR);

            var pushId = PushNotify.ID.WORK_OTAI_COMP;
            var param = new Dictionary<string, string>();

            // 来店通知ID
            param["TUTI"] = rtt.ToString();

            // 応対区分
            param["OTAIKBN"] = reportKbn;   // 作業完了

            // チップNO
            param["CHIPNO"] = noChip.ToString();

            return SendNotify(pushId, funcId, cp, param);;
        }


        /// <summary>
        /// メモ変更通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public PushResult SendNotifyMemoModified(string funcId, CommonParameter cp, decimal rtt)
        {
            var pushId = PushNotify.ID.MEMO_UPDATE;
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = cp.cdKaisya;
            param[PushNotify.TENPO_CD] = cp.cdTenpo;
            param[PushNotify.RTT_CD] = rtt.ToString();

            return SendNotify(pushId, funcId, cp, param);
        }

        /// <summary>
        /// カギ、駐車エリアコード更新通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public PushResult SendNotifyKeyOrLocationUpdate(string funcId, CommonParameter cp, decimal rtt)
        {
            var pushId = PushNotify.ID.TENPO_OUT_UPDATE;
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = cp.cdKaisya;
            param[PushNotify.TENPO_CD] = cp.cdTenpo;
            param[PushNotify.RTT_CD] = rtt.ToString();

            return SendNotify(pushId, funcId, cp, param);
        }

        /// <summary>
        /// 戻時間更新通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public PushResult SendNotifyRetuenTimeUpdate(string funcId, CommonParameter cp, decimal rtt)
        {
            var pushId = PushNotify.ID.RETURN_TIME_UPDATE;
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = cp.cdKaisya;
            param[PushNotify.TENPO_CD] = cp.cdTenpo;
            param[PushNotify.RTT_CD] = rtt.ToString();

            return SendNotify(pushId, funcId, cp, param);
        }
        #endregion

        #region 統合管理
        /// <summary>
        /// 応対SC紐づけ通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public PushResult SendNotifyVisitorSetSc(string funcId, CommonParameter cp, decimal rttId, bool SetSc)
        {
            Dictionary<string, string> param = GetCommonParameter(cp);
            param[PushNotify.RTT_CD] = rttId.ToString();
            if (SetSc == true)
            {
                param[PushNotify.KB_SETSC] = "0";  // 登録
                PUSH_STAFF_DTO dto =  DbContext.L3PushNotify.GetSCName(rttId);
                param[PushNotify.MJ_SCNAME] = dto.kbSyainmei;
                param[PushNotify.CD_SCNAME] = dto.cdSyain;
            }
            else
            {
                param[PushNotify.KB_SETSC] = "1";  // 解除    
                param[PushNotify.MJ_SCNAME] = "";
                param[PushNotify.CD_SCNAME] = "";
            }
            return SendNotify(PushNotify.ID.VISITOR_SET_SC_VISITOR, funcId, cp, param);
        }

        /// <summary>
        /// SC在店設定変更通知
        /// </summary>
        public PushResult SendNotifyScScheduleSet(string funcId, CommonParameter cp)
        {
            // SC在店設定変更通知
            return SendNotifyCommon(PushNotify.ID.SC_SCHEDULE_SET_VISITOR, funcId, cp);
        }
        #endregion

        #region フロア管理
        #endregion

        #region 退店管理
        /// <summary>
        /// 退店取消時のプッシュ通知送信
        /// </summary>
        public PushResult SendNotifyVisitorTenpoOutCancel(string funcId, CommonParameter cmnParam, decimal rtt, decimal noChip, string kbTaiten)
        {
            PushNotify.ID pushId;
            PushResult wPush;
            PushResult ret = new PushResult();

            // チップの情報を取得する
            CHIP_INFO_DTO chipInfo = this.DbContext.L3PushNotify.GetChipInfo(cmnParam.cdKaisya, cmnParam.cdTenpo, rtt, noChip);

            // お客様行先管理へ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_VISITOR;
            var visitor = GetCommonParameter(cmnParam);
            visitor[PushNotify.RTT_CD] = rtt.ToString();
            visitor[PushNotify.CHIP_NO] = noChip.ToString();
            visitor[PushNotify.CHIP_KB] = chipInfo.KbChip.ToString();
            visitor[PushNotify.OPERATION_KBN] = "1";
            wPush = SendNotify(pushId, funcId, cmnParam, visitor);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // 退店リストへ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_TAITEN;
            wPush = SendNotifyCommon(pushId, funcId, cmnParam, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            // お見送り受付(AppleWatch)へ通知送信
            pushId = PushNotify.ID.VISITOR_TENPO_OUT_CANCEL_SEND_OFF;
            var param = GetCommonParameter(cmnParam);
            param["CUSTOMERID"] = chipInfo.CdCustomer.ToString();   // 顧客ID
            wPush = SendNotify(pushId, funcId, cmnParam, param);
            //wPush = SendNotifyCommon(pushId, funcId, cmnKey, rtt);
            if (wPush.Result == PushNotify.ERR)
                ret.SetErrId(pushId);

            //var kb = DbContext.L3PushNotify.GetChipType(cmnParam.cdKaisya, cmnParam.cdTenpo, rtt, cstmrId);
            //if (kb == L3Constant.DB.KB_RCHIP.PARENT)
            //{
            //    // 来店受付管理画面へ通知送信
            //    pushId = PushNotify.ID.VISITOR_TENPO_OUT_CANCEL_RAITEN;
            //    wPush = SendNotifyL2Common(pushId, funcId, cmnParam, rtt);
            //    if (wPush.Result == PushNotify.ERR)
            //        ret.SetErrId(pushId);
            //}

            return ret;
        }


        #endregion

        #region 共通処理
        /// <summary>
        /// 共通パラメータ設定取得
        /// </summary>
        private Dictionary<string, string> GetCommonParameter(CommonParameter cp)
        {
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = cp.cdKaisya;
            param[PushNotify.TENPO_CD] = cp.cdTenpo;
            return param;
        }

        /// <summary>
        /// 共通通知処理
        /// </summary>
        private PushResult SendNotifyCommon(PushNotify.ID pushId, string funcId, CommonParameter cmnKey, decimal? rtt = null)
        {
            // 送信パラメータ追加
            Dictionary<string, string> param = GetCommonParameter(cmnKey);
            if (rtt != null)
                param[PushNotify.RTT_CD] = rtt.ToString();

            // プッシュ通知送信
            return SendNotify(pushId, funcId, cmnKey, param);
        }

        /// <summary>
        /// プッシュ通知送信処理
        /// </summary>
        private PushResult SendNotify(PushNotify.ID pushId, string funcId, CommonParameter cp, Dictionary<string, string> param)
        {
            // 通知結果情報
            PushResult ret = new PushResult();

            try
            {
                // 通知送信
                var context = new L0ServiceContext(funcId);
                context.GeneralPurposeNotification.Notify(cp.cdKaisya, cp.cdTenpo, ((int)pushId).ToString(), param);

                string strparam = "";
                foreach (var key in param.Keys)
                    strparam += string.Format("[{0}:{1}]", key, param[key]);
                Log.Info(LogUtil.CreateCommonMsg(funcId, UserId, " Push Notify Send Complete (ID:" + ((int)pushId).ToString() + " param:" + strparam + ")"));
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.getPushFailErrMsg(funcId, UserId, pushId, ex));
                ret.SetErrId(pushId);
            }
            catch (InvalidOperationException ex)
            {
                Log.Error(LogUtil.getPushFailErrMsg(funcId, UserId, pushId, ex));
                ret.SetErrId(pushId);
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.getPushFailErrMsg(funcId, UserId, pushId, ex));
                ret.SetErrId(pushId);
            }
            return ret;
        }
        #endregion

        #endregion
    }
}
