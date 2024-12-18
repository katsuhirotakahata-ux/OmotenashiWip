using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0Biz.Service;
using System.Reflection;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    /// <summary>
    /// お客様チップ情報
    /// </summary>
    public class SC9L30337Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30337Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30337Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        public const string FUNC_ID = "SC9L30337";
        #endregion

        #region メソッド
        /// <summary>
        /// お客様情報取得(全情報取得)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetAllCstmrInfo(CommonParameter cp, string order = null)
        {

            // 顧客情報取得
            cp.TraceProgress(string.Format("GetCustmrInfo(All, programId:{0})", DbContext.ProgramId));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30337.GetCustmrInfoAll(cp.cdKaisya, cp.cdTenpo, order);
            string ZyuyoFlg = GetSetteingMasterValue(cp.cdKaisya, cp.cdTenpo, "L00", "0050", "0");
            // チップ情報を作成する
            List<SC9L30337Model> ret = new List<SC9L30337Model>();

            for (int i = 0; i < cstmr.Count; i++)
            {   
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }
            SetLtcFlgAndZyuyoMemo(ret, ZyuyoFlg,cp.cdKaisya);
            return ret;
        }

        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetTFloorCstmrInfo(CommonParameter cp, string cdTFloor, string order = null)
        {
            // 顧客情報取得
            cp.TraceProgress(string.Format("GetCustmrInfo(cdTFloor:{0}, programId:{1})", cdTFloor, DbContext.ProgramId));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30337.GetCustmrInfoTFloor(cp.cdKaisya, cp.cdTenpo, cdTFloor, order);
            string ZyuyoFlg = GetSetteingMasterValue(cp.cdKaisya, cp.cdTenpo, "L00", "0050", "0");
            // チップ情報を作成する
            List<SC9L30337Model> ret = new List<SC9L30337Model>();
            for (int i = 0; i < cstmr.Count; i++)
            {
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }
            SetLtcFlgAndZyuyoMemo(ret, ZyuyoFlg, cp.cdKaisya);
            return ret;
        }

        /// <summary>
        /// お客様情報取得(エリア毎)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetTAreaCstmrInfo(CommonParameter cp, string cdTArea, string order = null)
        {
            // 顧客情報取得
            cp.TraceProgress(string.Format("GetCustmrInfo(cdTArea:{0}, programId:{1})", cdTArea, DbContext.ProgramId));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30337.GetCustmrInfoTArea(cp.cdKaisya, cp.cdTenpo, cdTArea, order);
            string ZyuyoFlg = GetSetteingMasterValue(cp.cdKaisya, cp.cdTenpo, "L00", "0050", "0");
            // チップ情報を作成する
            List<SC9L30337Model> ret = new List<SC9L30337Model>();
            for (int i = 0; i < cstmr.Count; i++)
            {
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }
            SetLtcFlgAndZyuyoMemo(ret, ZyuyoFlg, cp.cdKaisya);
            return ret;
        }

        /// <summary>
        /// お客様情報取得(エリアテーブル毎)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetTAreaTableCstmrInfo(CommonParameter cp, string cdTArea, string NoTable, string order = null)
        {
            // 顧客情報取得
            cp.TraceProgress(string.Format("GetCustmrInfo(cdTArea:{0}, programId:{1})", cdTArea, DbContext.ProgramId));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30337.GetCustmrInfoTAreaTable(cp.cdKaisya, cp.cdTenpo, cdTArea, NoTable, order);
            string ZyuyoFlg = GetSetteingMasterValue(cp.cdKaisya, cp.cdTenpo, "L00", "0050", "0");
            // チップ情報を作成する
            List<SC9L30337Model> ret = new List<SC9L30337Model>();
            for (int i = 0; i < cstmr.Count; i++)
            {
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }
            SetLtcFlgAndZyuyoMemo(ret, ZyuyoFlg, cp.cdKaisya);
            return ret;
        }

        /// <summary>
        /// お客様情報取得(来店通知)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetRttCstmrInfo(CommonParameter cp, decimal rttId, string order = null)
        {
            // 顧客情報取得
            cp.TraceProgress(string.Format("GetCustmrInfo(rtt:{0}, programId:{1})", rttId, DbContext.ProgramId));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30337.GetCustmrInfoRtt(cp.cdKaisya, cp.cdTenpo, rttId, order);
            string ZyuyoFlg = GetSetteingMasterValue(cp.cdKaisya, cp.cdTenpo, "L00", "0050", "0");
            // チップ情報を作成する
            List<SC9L30337Model> ret = new List<SC9L30337Model>();
            for (int i = 0; i < cstmr.Count; i++)
            {
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }
            SetLtcFlgAndZyuyoMemo(ret, ZyuyoFlg, cp.cdKaisya);
            return ret;
        }

        /// <summary>
        /// お客様情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public SC9L30337Model GetChipCstmrInfo(CommonParameter cp, decimal rttId, decimal chipNo, string order = null)
        {
            // 顧客情報取得
            cp.TraceProgress(string.Format("GetCustmrInfo(rtt:{0}, chip:{1}, programId:{2})", rttId, chipNo, DbContext.ProgramId));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30337.GetCustmrInfoRttChip(cp.cdKaisya, cp.cdTenpo, rttId, chipNo, order);
            string ZyuyoFlg = GetSetteingMasterValue(cp.cdKaisya, cp.cdTenpo, "L00", "0050", "0");
            // チップ情報を作成する
            SC9L30337Model ret = new SC9L30337Model();
            if (cstmr.Count > 0) 
            {
                ret = SetCstmrInfo(cp, cstmr[0]);
                List<SC9L30337Model> list = new List<SC9L30337Model>();
                list.Add(ret);
                SetLtcFlgAndZyuyoMemo(list, ZyuyoFlg, cp.cdKaisya);
            }
            return ret;
        }

        /// <summary>
        /// 同伴者の写真を取得する
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public List<SC9L30337Companion> GetCompanions(CommonParameter cp, decimal rttId)
        {
            // 同伴者リスト取得
            cp.TraceProgress(string.Format("GetCustmrInfo(rtt:{0}, programId:{1})", rttId, DbContext.ProgramId));
            List<COMPANION_DTO> cmpn = DbContext.SC9L30337.GetCompanionList(cp.cdKaisya, cp.cdTenpo, rttId);

            // 同伴者リストを作成
            List<SC9L30337Companion> cmpnList = new List<SC9L30337Companion>();
            for (int i = 0; i < cmpn.Count; i++) 
            {
                // 同伴者リスト
                SC9L30337Companion oneCmpn = new SC9L30337Companion();
                oneCmpn.CustomerNo = cmpn[i].cdCstmr;
                oneCmpn.ImagePath = Util.GetImagePath(cmpn[i].MjSkaoImg);
                cmpnList.Add(oneCmpn);
            }

            return cmpnList;
        }

        /// <summary>
        /// チップのモデルに追加
        /// </summary>
        /// <param name="cstmr"></param>
        /// <param name="companion"></param>
        /// <returns></returns>
        private SC9L30337Model SetCstmrInfo(CommonParameter cp, CSTMR_DTO cstmr) 
        {
            SC9L30337Model ret = new SC9L30337Model();
            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            L0ServiceContext l0SvcCon = new L0ServiceContext(this.ProgramId, this.ServiceContext);
            // パラメータ取得
            double dtea = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.TEA_WARNING));
            double ddelay = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.DELAY_WARNING));
            double dcomp = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.COMPLETE_WARNING));


            string washManage = cp.GetDbSettingVal(L3Constant.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);//洗車管理有無区分の取得
            string noticeComp = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.WORK_COMP_NOICE);      //作業完了通知区分の取得
            string noticeDelay = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.WORK_DELAY_NOTICE);   //作業遅延通知区分の取得

            ret.Id = cstmr.rttId;                                                 // 来店通知ID
            ret.ChipType = cstmr.kbChip;                                          // チップ区分
            ret.ChipNo = cstmr.noChip;                                            // チップNo
                                                                                
            ret.CustomerNo = cstmr.cdCCstmr;                                      // チップの顧客ID
            ret.MCustomerNo = cstmr.cdMCstmr;                                     // 名義人の顧客ID
            ret.VehicleId = cstmr.cdVcl;                                          // 車両ID
                                                                                
            ret.FloorCode = cstmr.cdTFloor;                                       // フロアコード
            ret.AreaCode = cstmr.cdTArea;                                         // エリアコード
            ret.AreaKb = cstmr.kbTArea;                                           // エリア区分
            ret.TableNo = cstmr.cdTableNo;                                        // テーブルNo
            ret.ImagePath = Util.GetImagePath(cstmr.mjKaoImage);                  // 顔イメージ
            ret.Name = cstmr.mjOkyaku;                                            // お客様名称
            ret.Vehicle = cstmr.mjSyasyu;                                         // 車種
            ret.Number = cstmr.noSeiri;                                           // 登録番号
            ret.ScCode = cstmr.cdOutaiSc;                                         // SC応対コード
            ret.ScName = cstmr.mjOutaiSc;                                         // SC応対社員名称
            ret.Note = cstmr.mjNote;                                              // 特記事項
            ret.PurposeCode = cstmr.cdUMokuteki;                                  // 来店目的コード
            ret.Note = cstmr.mjNote;                                              // 特記事項

            ret.MjPurpose = (cstmr.cdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING) ? "" : cstmr.mjUMokuteki;              // 来店目的名称

            ret.VisitingTime = cstmr.dtKenti;                                     // 入店時間

            ret.KentiTime = cstmr.dtKenti;                                        // 検知日時
            ret.InTime = cstmr.dtUketuke;                                         // 受付時間
            ret.IsWork = (cstmr.flWork == "1" ? true : false);                    // 作業ステータスフラグ
            ret.IsOuted = (cstmr.flReturn == "1" ? true : false);                 // 外出フラグ
            ret.IsNew = (cstmr.flNew == "1" ? true : false);                      // 新規フラグ

            ret.kbMatiGaisyutu = cstmr.kbMatiGaisyutu;

            // 戻り時間
            ret.RetTime = Util.ConvDbDate(cstmr.ddUModori, cstmr.tmUModori);
            ret.DdRetTime = cstmr.ddUModori;
            ret.tmRetTime = cstmr.tmUModori;

            // 作業完了時間
            ret.SagyoEd = Util.ConvDbDate(cstmr.DdSagyoEd, cstmr.TmSagyoEd);
            ret.DdSagyoEd = cstmr.DdSagyoEd;
            ret.TmSagyoEd = cstmr.TmSagyoEd;

            // 引渡時間
            ret.OutTime = Util.ConvDbDate(cstmr.ddHkyotei, cstmr.tmHkyotei);
            ret.dtWorkComp = cstmr.dtWorkComp;
            ret.WashCancel = cstmr.dtWashCancel != null ? true : false;

            ret.WorkComp = ConvUtil.IsWorkComplete(cstmr.cdUMokuteki,             // 各ステータスを判断して完了か確認
                                                   cstmr.cdMainteStatus, cstmr.cdWashStatus, cstmr.cdWipeStatus,
                                                   (cstmr.dtWashCancel == null ? true : false), washManage ); 

            ret.IsCompleted = (cstmr.kbWorkComp != "0" ? true : false);           // 作業完了フラグ（1：画面から更新→false、2：ウォッチから更新→true）
            ret.IsNameColorChanged = (cstmr.cstmrColor == "1" ? true : false);    // お客様文字色
            ret.NextTeaTime = (cstmr.fuyoTeicya == "0" ? null : cstmr.dtNextTeicya);   // 次回呈茶時間
            ret.IsCheckCompleted = (cstmr.kbWorkComp != "0" ? true : false);      // 作業完了チェックフラグ（1：画面から更新→true、2：ウォッチから更新→true）
            ret.IsCheckDelayed = (cstmr.kbWorkDealy == "1" ? true : false);       // 作業遅延チェックフラグ
            //ret.IsCheckTeaTime = (cstmr.kbTSiji == "2" ? true : false);           // 呈茶チェックフラグ
            ret.IsCheckTeaTime = cstmr.kbTSiji;                                   // 呈茶チェックフラグ
            ret.TeicyaAlertKb = cstmr.kbTeicyaAlert;                              // 呈茶アラート表示区分
            ret.TeicyaAreaKb = cstmr.kbTeicyaArea;                                // 呈茶同一エリア区分
            ret.FTeicyaFlg = cstmr.flFTeicya;                                     // 初回呈茶指示フラグ
            ret.NTeicyaFlg = cstmr.flNTeicya;                                     // 呈茶/再呈茶アラート表示フラグ
            ret.IsCheckTeaTimeInfo = (cstmr.flTSiji == "1" ? true : false);       // 再呈茶遅延通知フラグ
            ret.IsCheckDelayedInfo = (cstmr.flWDelayPh == "1" ? true : false);    // 作業遅延報告通知フラグ
            ret.IsCheckCompletedInfo = (cstmr.flWCompPh == "1" ? true : false);   // 作業完了報告通知フラグ
            //ret.ScCodeTea = cstmr.cdTSijiSc;                                    // 呈茶応対社員コード
            //ret.ScCodeDelayed = cstmr.cdWDelaySc;                               // 作業遅延報告社員コード
            //ret.ScCodeCompleted = cstmr.cdWCompSc;                              // 作業完了報告社員コード
            ret.MaintEndTime = cstmr.dtMaintEd;                                   // 整備終了実績日時
            ret.WipeEndTime = cstmr.dtWipeEd;                                     // 拭き上げ終了実績日時
            ret.WashManagementKb = washManage;                                    // 洗車管理有無区分(0:洗車なし 1:洗車あり)
            ret.NoticeCompletedKb = noticeComp;                                   // 作業完了通知区分(0:通知なし 1:通知あり)
            ret.NoticeDelayKb = noticeDelay;                                      // 作業完了通知区分(0:通知なし 1:通知あり)
            ret.MjTagInfo = cstmr.MjTagInfo;                                      // RFIDタグ情報
            ret.DtRfidLink = cstmr.DtRfidLink;                                    // セルフ洗車紐づけ日時

            ret.ElapseTimeTea = (ret.NextTeaTime.HasValue ? ret.NextTeaTime.Value.AddMinutes(dtea) : ret.ElapseTimeTea);
            ret.ElapseTimeDelay = (ret.OutTime.HasValue ? ret.OutTime.Value.AddMinutes(ddelay) : ret.OutTime);
            if (ret.PurposeCode == Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                ret.ElapseTimeComplete = (ret.MaintEndTime.HasValue ? ret.MaintEndTime.Value.AddMinutes(dcomp) : ret.MaintEndTime);
            }
            else if (ret.PurposeCode == Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI.WASH || ret.PurposeCode == Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI.CLEANING)
            {
                ret.ElapseTimeComplete = (ret.WipeEndTime.HasValue ? ret.WipeEndTime.Value.AddMinutes(dcomp) : ret.WipeEndTime);
            }

            // 来店目的警告表示フラグ
            ret.IsWarningPurpose = (cstmr.cdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING || 
                                    cstmr.cdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH_UNFIX) 
                                 ? true 
                                 : false;

            // 同伴者リストを作成
            List<SC9L30337Companion> cmpnList = new List<SC9L30337Companion>();
            if (cstmr.companion > 1)
            {
                SC9L30337Companion oneCmpn = new SC9L30337Companion();
                oneCmpn.CustomerNo = cstmr.cdCCstmr;
                oneCmpn.ImagePath = PgConst.NO_IMAGE;
                cmpnList.Add(oneCmpn);
                cmpnList.Add(oneCmpn);

            }
            ret.Companions = cmpnList.AsEnumerable<SC9L30337Companion>();

            //通知禁止
            ret.IsNotice = cstmr.IsNotice;

            // 申し送り
            ret.HasMemo = cstmr.CdTodoId == 1;
            if (!string.IsNullOrEmpty(cstmr.MjMousi))
            {
                ret.Memo = cstmr.MjMousi;
                if (ret.IsNotice == L3Constant.DB_L2.FG_TUTIKINSI.NG)
                {
                    if (!string.IsNullOrEmpty(ret.Memo))
                    {
                        ret.Memo = cstmr.MjMousi.Replace("通知禁止", "");
                        ret.Memo = System.Text.RegularExpressions.Regex.Replace(ret.Memo, @",+", ",");
                        if (ret.Memo.Length > 1)
                        {
                            ret.Memo = ret.Memo.Substring(0, ret.Memo.Length - 1) + ret.Memo.Substring(ret.Memo.Length - 1).Replace(",", "");
                        }
                        else
                            ret.Memo = ret.Memo.Replace(",", "");
                    }
                }
            }


            // 呈茶お好み
            if (!string.IsNullOrEmpty(cstmr.MjRtMemo))
            {
                ret.Hasfavorite = true;
            }
            else
            {
                ret.Hasfavorite = false;
            }

            return ret;
        }
        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string kaisyaCd, string tenpoCd, string cdGmBlock, string cdSetting, string defaultValue)
        {
            var l0SvcCon = new L0ServiceContext(this.ProgramId);
            var settingData = l0SvcCon.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                    return defaultValue;
            }
            return settingData.SettingValue.Trim();
        }

        /// <summary>
        /// チップのモデルにLTCフラグと最新の重要メモを追加
        /// </summary>
        /// <param name="ret">チープモデル</param>
        /// <param name="ZyuyoFlg">重要メモ表示区分</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <returns></returns>
        private void SetLtcFlgAndZyuyoMemo(List<SC9L30337Model> ret,string ZyuyoFlg,string cdKaisya)
        {
            List<string> cdCstmrList = new List<string>();
            
            if (ret != null && ret.Any())
            {
                cdCstmrList = ret
                                          .Where(chip => chip.CustomerNo != 0)
                                          .Select(chip => chip.CustomerNo.ToString())
                                          .Distinct()
                                          .ToList();
            }
            List<TVWL010TDTO> cstmrList = new List<TVWL010TDTO>();
            var cstmrDict = new Dictionary<decimal?, string>();
            var zyuyoMemoDict = new Dictionary<decimal, string>();
            if (cdCstmrList != null && cdCstmrList.Any())
            {
                var l0SvcCon = new L0ServiceContext(this.ProgramId);
                L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
                cstmrList = l0DbCon.CustomerDetails.GetLtcFlag(cdCstmrList, cdKaisya);
                if (cstmrList != null && cstmrList.Any())
                {
                    cstmrDict = cstmrList.ToDictionary(dto => dto.CdCstmr, dto => dto.KbLtc);
                }
                if (ZyuyoFlg.Equals("1") && cstmrList != null && cstmrList.Any())
                {
                    List<ZyuyoMemoModel> zyuyoMemoModels = l0SvcCon.ZyuyoMemoService.GetZyuyoMemoNew(cdKaisya, cstmrList);
                    if (zyuyoMemoModels != null && zyuyoMemoModels.Any())
                    {
                        zyuyoMemoDict = zyuyoMemoModels.ToDictionary(zyuyoMemoModel => zyuyoMemoModel.CdCstmr, zyuyoMemoModel => zyuyoMemoModel.MjZyuyoMem);
                    }
                }
            }
            for (int i = 0; i < ret.Count; i++)
            {
                ret[i].ZyuyoFlg = ZyuyoFlg;
                if (cstmrDict != null && cstmrDict.Count > 0)
                {
                    if (cstmrDict.TryGetValue(ret[i].CustomerNo, out var matchingKbLtc))
                    {
                        //ltcフラグ確認
                        ret[i].KbLtc = matchingKbLtc;
                    }
                    if (ZyuyoFlg.Equals("1") && zyuyoMemoDict != null && zyuyoMemoDict.Count > 0)
                    {
                        //重要メモ取得
                        if (zyuyoMemoDict.TryGetValue(ret[i].CustomerNo, out var memo))
                        {
                            ret[i].ZyuyoMemo = memo;
                        }
                    }
                }
            }
        }

        #endregion
    }
}
