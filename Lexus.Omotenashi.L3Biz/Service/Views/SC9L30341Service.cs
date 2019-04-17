using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30341;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3Biz.Service
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public class SC9L30341Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30341Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30341Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30341";
        #endregion

        #region メンバ変数


        #endregion

        #region 共通処理

        #endregion


        #region メソッド
        /// <summary>
        /// 退店情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        //public SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo)
        public SC9L30341Model GetViewInfo(CommonParameter cp, string washManage)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cp.cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cp.cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdTenpo)");
            }

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30341_Visitor_DTO> customerList = this.DbContext.SC9L30341.GetAllTenpoOutCustomer(cp.cdKaisya, cp.cdTenpo);

            SC9L30341Model ResultData = new SC9L30341Model();

            //ResultData.setParameter(cp.cdKaisya, cp.cdTenpo, customerList);
            ResultData.setParameter(customerList, washManage);
            ResultData.WashManage = washManage;
            ResultData.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 外出客リスト取得(検索)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <returns></returns>
        //public SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo, int target, string word)
        public SC9L30341Model GetViewInfo(CommonParameter cp, string washManage, int target, string word)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cp.cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cp.cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdTenpo)");
            }

            //検索条件漢字チェック
            bool? isKanji = null;

            if (!string.IsNullOrEmpty(word))
            {
                isKanji = IsKanji(word);
            }

            if (isKanji == false)
            {
                //検索条件がかな・カナだったとき、ｶﾅに変換する
                word = ConvertKana(word);
            }

            //検索条件
            word = (!string.IsNullOrEmpty(word)) ? "%" + word + "%" : word;

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30341_Visitor_DTO> customerList = this.DbContext.SC9L30341.GetAllTenpoOutCustomer(cp.cdKaisya, cp.cdTenpo, target, word, isKanji);

            SC9L30341Model ResultData = new SC9L30341Model();
            //ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.setParameter(customerList, washManage);
            ResultData.WashManage = washManage;
            ResultData.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 外出客リスト取得(お客様指定)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <returns></returns>
        //public SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo, int target, string word, decimal rttId, decimal chipNo)
        public SC9L30341Model GetViewInfo(CommonParameter cp, string washManage, int target, string word, decimal rttId, decimal chipNo)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cp.cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cp.cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdTenpo)");
            }

            //検索条件漢字チェック
            bool? isKanji = null;

            if (!string.IsNullOrEmpty(word))
            {
                isKanji = IsKanji(word);
            }

            if (isKanji == false)
            {
                //検索条件がかな・カナだったとき、ｶﾅに変換する
                word = ConvertKana(word);
            }

            //検索条件
            word = (!string.IsNullOrEmpty(word)) ? "%" + word + "%" : word;

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30341_Visitor_DTO> customerList = this.DbContext.SC9L30341.GetAllTenpoOutCustomer(cp.cdKaisya, cp.cdTenpo, target, word, rttId, chipNo, isKanji);

            SC9L30341Model ResultData = new SC9L30341Model();
            //ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.setParameter(customerList, washManage);
            ResultData.WashManage = washManage;
            ResultData.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 洗車No取得処理
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns>洗車Noリスト</returns>
        public List<decimal> GetFreeWash(CommonParameter cp, List<TaitenCustomer> tList)
        {
            // L0サービス取得
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);

            //洗車管理有無区分の取得
            var washManageSetting = l0context.SettingMaster.GetSettingMaster(cp.cdKaisya, cp.cdTenpo, L3Constant.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
            var washManage = washManageSetting.SettingValue;

            //セルフ洗車モードの場合
            if (L0Constant.TVWL003MConst.L0.WashManageKbn.SELF.Equals(washManage))
            {
                // 来店目的「洗車」を除く、洗車を実施する来店目的のリスト
                var carWashPurposeExceptSelfCarWash = L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Except(
                    new string[] { L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash, L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit }
                    );

                // 来店通知IDに紐づく来店目的をチェックする
                var isServiceCarWash = tList.Exists(item =>
                {
                    // 来店通知ID
                    var rttId = item.CdRtt;

                    // 来店通知情報の取得
                    var notifyVisit = l0context.ReceptionService.GetRaitenTuti(rttId);

                    // 来店通知が前日の場合
                    if (notifyVisit.DtKenti.CompareTo(DateTime.Now.Date) < 0)
                    {
                        // 前日の来店目的は取得できないので、「洗車を伴う目的」があるとみなして既存処理を走らせる
                        return true;
                    }

                    // 来店目的取得
                    var purposeList = l0context.PurposeService.GetPurposeList(notifyVisit.CdYoyaku, (decimal)rttId);

                    // 来店目的にセルフ洗車以外の「洗車を伴う目的」がある場合
                    return purposeList.Exists(purpose => carWashPurposeExceptSelfCarWash.Contains(purpose.CdMokuteki));
                });

                // 来店目的に「洗車」以外の洗車が1件も含まれない場合
                if (!isServiceCarWash)
                {
                    return new List<decimal>();
                }
            }

            var rttList = new List<decimal>(tList.Select(item => item.CdRtt));
            var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, rttList);

            List<decimal> ret = new List<decimal>();
            if (dto != null)
            {
                foreach (var item in dto)
                {
                    ret.Add(item.CdRtt);
                }

            }

            return ret;

        }

        /// <summary>
        /// 洗車枠キャンセル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        public int CancelWash(CommonParameter cp, List<TaitenCustomer> tList)
        {
            int result = 0;
            foreach (TaitenCustomer item in tList)
            {
                var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, item.CdRtt);
                // おもてなし-1142対応
                if (dto == null)
                {
                    // 退店確認ダイアログ表示中に、別の処理で対象レコードが変更され対象レコードが取得出来なくても、更新成功とみなし OK を返却する
                    return (int)VehicleWashService.ReservErr.OK;
                }

                var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
                result = l0context.VehicleWash.SetReservWashCancel(cp.cdKaisya, cp.cdTenpo, dto.CdVcl, dto.DdWashPlan, decimal.ToInt32(dto.NoWash));

                if (result != ReturnCode.SUCCESS)
                {
                    Log.Error(string.Format("洗車枠の解放に失敗  CdVcl:{0} DdWashPlan:{1} NoWash:{2}", dto.CdVcl, dto.DdWashPlan, dto.NoWash));
                    throw new Exception("洗車枠の解放に失敗しました");
                }
            }

            return result;
        }

        /// <summary>
        /// 外出戻り客　エリア移動
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="va">外出戻り客情報</param>
        /// <returns>処理結果</returns>
        public int ReturnVisitor(CommonParameter cp, VisitorAreaInfo va)
        {
            //CommonKey ck = cp.ToCommonKey();

            cp.TraceProgress("MoveVisitorSet");
            var ret = ServiceContext.VisitorAreaSetPosi.Set(cp, va);

            return ret;
        }

        /// <summary>
        /// 戻り先フロア取得
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="tAreaCd">戻り先</param>
        /// <returns>処理結果</returns>
        public OutTAreaCode GetReturnTFloorCd(CommonParameter cp, string tAreaCd)
        {
            OutTAreaCode outTenpoData = new OutTAreaCode();

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetReturnTAreaCd"));
            SC9L30341_TENPO_OUT_DTO outTenpoDTO = this.DbContext.SC9L30341.GetReturnTFloorCd(cp.cdKaisya, cp.cdTenpo, tAreaCd);

            outTenpoData.CdTArea = tAreaCd;
            outTenpoData.CdTFloor = outTenpoDTO.CdTFloor;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return outTenpoData;
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetPushNofityNo()
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            Dictionary<string, string> ret = new Dictionary<string, string>();

            //　退店通知
            ret.Add(PushNotify.ID.VISITOR_TENPO_OUT_VISITOR.ToInt32().ToString(), "VISITOR_TENPO_OUT_TAITEN");

            // 来店受付
            ret.Add(PushNotify.ID.VISITOR_RECEPTION.ToInt32().ToString(), PushNotify.ID.WASH_STATUS_UPDATE.ToString());

            // 人エリア移動
            ret.Add(PushNotify.ID.VISITOR_TENPO_POSITION.ToInt32().ToString(), PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToString());

            // 作業状況通知
            ret.Add(PushNotify.ID.WORK_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WORK_STATUS_UPDATE.ToString());

            // 洗車待ち
            ret.Add(PushNotify.ID.VISTOR_CARWASH_WAIT.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 洗車中
            ret.Add(PushNotify.ID.VISTOR_CARWASH_START.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 洗車完了
            ret.Add(PushNotify.ID.VISTOR_CARWASH_COMPLETE.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 拭上待ち
            ret.Add(PushNotify.ID.VISTOR_WIPEUP_WAIT.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 拭上中
            ret.Add(PushNotify.ID.VISTOR_WIPEUP_START.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 拭上完了
            ret.Add(PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 来店目的変更
            ret.Add(PushNotify.ID.CHANGE_PURPOSE.ToInt32().ToString(), PushNotify.ID.CHANGE_PURPOSE.ToString());

            // 受付詳細情報変更
            ret.Add(PushNotify.ID.VISITOR_MODIFY_PERSON.ToInt32().ToString(), PushNotify.ID.VISITOR_MODIFY_PERSON.ToString());

            // 外出エリア変更通知
            ret.Add(PushNotify.ID.TENPO_OUT_UPDATE.ToInt32().ToString(), PushNotify.ID.TENPO_OUT_UPDATE.ToString());

            // メモ変更通知
            ret.Add(PushNotify.ID.MEMO_UPDATE.ToInt32().ToString(), PushNotify.ID.MEMO_UPDATE.ToString());

            // 戻時間変更通知
            ret.Add(PushNotify.ID.RETURN_TIME_UPDATE.ToInt32().ToString(), PushNotify.ID.RETURN_TIME_UPDATE.ToString());

            // 来店通知の削除操作
            ret.Add(PushNotify.ID.VISITOR_INCOMING.ToInt32().ToString(), PushNotify.ID.VISITOR_INCOMING.ToString());

            // 非通知設定の解除操作
            ret.Add(PushNotify.ID.VISITOR_NOT_NOTIFY.ToInt32().ToString(), PushNotify.ID.VISITOR_NOT_NOTIFY.ToString());

            // 顔写真紐づけ通知
            ret.Add(PushNotify.ID.FACE_PHOTO_BIND.ToInt32().ToString(), PushNotify.ID.FACE_PHOTO_BIND.ToString());

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 外出エリアのエリアコード、フロアコード取得
        /// </summary>
        /// <returns></returns>
        public OutTAreaCode GetOutTenpo(CommonParameter cp)
        {
            OutTAreaCode outTenpoData = new OutTAreaCode();

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetOutTenpo"));
            SC9L30341_TENPO_OUT_DTO outTenpoDTO = this.DbContext.SC9L30341.GetOutTenpo(cp.cdKaisya, cp.cdTenpo);

            outTenpoData.CdTArea = outTenpoDTO.CdTArea;
            outTenpoData.CdTFloor = outTenpoDTO.CdTFloor;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));


            return outTenpoData;
        }

        /// <summary>
        /// 駐車エリアマスタ取得
        /// </summary>
        /// <returns></returns>
        public List<PAreaMasterCode> GetPAreaMaster(CommonParameter cp)
        {
            List<PAreaMasterCode> DispLocData = new List<PAreaMasterCode>();

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetOutTenpo"));

            //List<SC9L30341_PAREA_DTO> outTenpoDTO = null;
            List<SC9L30341_PAREA_DTO> AreaMasterDTO = this.DbContext.SC9L30341.GetPAreaMaster(cp.cdKaisya, cp.cdTenpo);

            if (AreaMasterDTO != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (SC9L30341_PAREA_DTO info in AreaMasterDTO)
                {
                    DispLocData.Add(new PAreaMasterCode()
                    {
                        CdPArea = info.CdPArea,
                        MjPArea = info.MjPArea,
                    });
                }
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return DispLocData;
        }

        /// <summary>
        /// 漢字判定正規表現
        /// </summary>
        private Regex _isKanjiRegex = new Regex(
            @"[\p{IsCJKUnifiedIdeographs}" +
            @"\p{IsCJKCompatibilityIdeographs}" +
            @"\p{IsCJKUnifiedIdeographsExtensionA}]|" +
            @"[\uD840-\uD869][\uDC00-\uDFFF]|\uD869[\uDC00-\uDEDF]");

        /// <summary>
        /// 検索条件漢字判別
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private bool IsKanji(string keyword)
        {
            //漢字が含まれていないか調べる
            if (string.IsNullOrEmpty(keyword))
            {
                return false;
            }
            else if (_isKanjiRegex.IsMatch(keyword))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 検索条件かな・カナ→ｶﾅ変換
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private string ConvertKana(string keyword)
        {
            return Microsoft.VisualBasic.Strings.StrConv(keyword, Microsoft.VisualBasic.VbStrConv.Katakana | Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
        }
        #endregion

        #region カギ、駐車エリアコード更新

        /// <summary>
        /// 車両ステータスデータ存在確認
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        public decimal SelectVehicleData(CommonParameter cp, decimal vclCd)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-SelectVehicleData"));

            decimal ret = this.DbContext.SC9L30341.SelectVehicleData(cp.cdKaisya, cp.cdTenpo, vclCd);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }

        /// <summary>
        /// カギ、駐車エリアコード更新
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int UpdateVehicleData(CommonParameter cp, decimal rttId, int updateClm, string param)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-UpdateVehicleData"));

            var ret = this.DbContext.SC9L30341.UpdateVehicleData(cp.cdKaisya, cp.cdTenpo, rttId, updateClm, param);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }


        /// <summary>
        /// 車両ステータス登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="SetClm">設定対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">設定値</param>
        /// <returns></returns>
        public int InsertVehicleData(CommonParameter cp, decimal vclCd, decimal rttId, int SetClm, string param)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-InsertVehicleData"));

            var ret = this.DbContext.SC9L30341.InsertVehicleData(cp.cdKaisya, cp.cdTenpo, vclCd, rttId, SetClm, param);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }


        /// <summary>
        /// 車両ステータス初期化
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int ResetVehicleData(CommonParameter cp, decimal vclCd, decimal rttId, int updateClm, string param)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-ResetVehicleData"));

            var ret = this.DbContext.SC9L30341.ReSetVehicleData(cp.cdKaisya, cp.cdTenpo, vclCd, rttId, updateClm, param);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }
        #endregion
    }
}
