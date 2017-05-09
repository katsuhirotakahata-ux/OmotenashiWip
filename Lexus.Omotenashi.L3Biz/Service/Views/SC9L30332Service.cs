using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30332Service _SC9L30332 = null;

        public ISC9L30332Service SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = new SC9L30332Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// 統合画面
    /// </summary>
    public class SC9L30332Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30332Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30332Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        public const string FUNC_ID = "SC9L30332";
        #endregion

        #region メソッド

        #region 初期ステータス取得
        /// <summary>
        /// 画面初期化時に必要なパラメータを取得
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public SC9L30332Model GetInitParameter(CommonParameter param)
        {
            SC9L30332Model model = new SC9L30332Model();

            // 会社コード
            if (string.IsNullOrEmpty(param.cdKaisya))
                throw new ArgumentException("Argment Err (SC9L30332:GetInitParameter  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(param.cdTenpo))
                throw new ArgumentException("Argment Err (SC9L30332:GetInitParameter  CdTenpo)");

            // レイアウト設定取得
            param.TraceProgress("SC9L30332:GetLayout");
            List<LAYOUT_DTO> LayoutDto = this.DbContext.SC9L30332.GetLayout(param.cdKaisya, param.cdTenpo, "0");
            for (int i = 0; i < LayoutDto.Count && i < 7 ; i++)
                model.setLayoutInfo(LayoutDto[i]);

            // 外出エリア有フラグを設定
            model.IsOutArea = "0";
            for (int i = 0; i < model.Layout.Count; i++) 
            {
                if (model.Layout[i].kbTFloor == L3Constant.DB.KB_FLOOR.OUTSIDE)
                {
                    model.IsOutArea = "1";
                }
            }

            // フロア設定取得
            param.TraceProgress("SC9L30332:GetTFloorInfo");
            List<TFLOOR_DTO> tFloorDto = this.DbContext.SC9L30332.GetTFloorInfo(param.cdKaisya, param.cdTenpo);
            for (int i = 0; i < tFloorDto.Count; i++)
                model.setTFloorInfo(tFloorDto[i]);

            // 店内エリア情報取得
            List<TAREA_DTO> tAreaDto = this.DbContext.SC9L30332.GetTAreaInfo(param.cdKaisya, param.cdTenpo);
            for (int i = 0; i < tAreaDto.Count; i++)
                model.setTAreaInfo(tAreaDto[i]);

            // 外出エリアデータを取得
            List<TAREA> tOutArea = model.tArea.Where(o => o.kbTArea == L3Constant.DB.KB_TAREA.TENPO_OUT).ToList();
            if (tOutArea.Count > 0)
                model.OutArea = tOutArea[0];

            return model;
        }
        #endregion


        #region 人の移動処理
        /// <summary>
        /// お客様情報取得(全情報取得)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetAllCstmrInfo(CommonParameter cp)
        {
            List<SC9L30337Model> ret = new List<SC9L30337Model>();

            cp.TraceProgress("GetCustmrInfo(All)");
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30332.GetCustmrInfo(cp.cdKaisya, cp.cdTenpo);

            // チップ情報を作成する
            for (int i = 0; i < cstmr.Count; i++)
            {
                //ret.Add(SetCstmrInfo(cstmr[i], cmpn.Where(o => o.CdRtt == cstmr[i].rttId).ToList()));
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }

            return ret;
        }

        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetTFloorCstmrInfo(CommonParameter cp, string cdTFloor)
        {
            List<SC9L30337Model> ret = new List<SC9L30337Model>();

            cp.TraceProgress(string.Format("GetCustmrInfo(cdTFloor:{0})", cdTFloor));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30332.GetCustmrInfo(cp.cdKaisya, cp.cdTenpo, cdTFloor);

            // チップ情報を作成する
            for (int i = 0; i < cstmr.Count; i++)
            {
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }

            return ret;
        }

        /// <summary>
        /// お客様情報取得(来店通知)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetRttCstmrInfo(CommonParameter cp, decimal rttId)
        {
            List<SC9L30337Model> ret = new List<SC9L30337Model>();

            cp.TraceProgress(string.Format("GetCustmrInfo(rtt:{0})", rttId));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30332.GetCustmrInfo(cp.cdKaisya, cp.cdTenpo, rttId);

            // チップ情報を作成する
            for (int i = 0; i < cstmr.Count; i++)
            {
                ret.Add(SetCstmrInfo(cp, cstmr[i]));
            }

            return ret;
        }

        /// <summary>
        /// お客様情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public SC9L30337Model GetChipCstmrInfo(CommonParameter cp, decimal rttId, decimal chipNo) 
        {
            SC9L30337Model ret = new SC9L30337Model();

            // お客様情報を取得
            cp.TraceProgress(string.Format("GetCustmrInfo(rtt:{0}, chip:{1})", rttId, chipNo));
            List<CSTMR_DTO> cstmr = this.DbContext.SC9L30332.GetCustmrInfo(cp.cdKaisya, cp.cdTenpo, rttId, chipNo);

            // チップ情報を作成する
            if (cstmr.Count > 0) 
            {
                ret = SetCstmrInfo(cp, cstmr[0]);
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
        public List<SC9L30337Companion> GetCompanions(CommonParameter cp, decimal rttId, int chipNo)
        {
            List<COMPANION_DTO> cmpn = DbContext.SC9L30332.GetCompanionList(cp.cdKaisya, cp.cdTenpo, rttId);

            // 同伴者リストを作成
            List<SC9L30337Companion> cmpnList = new List<SC9L30337Companion>();

            //同伴者リスト作成
            for (int i = 0; i < cmpn.Count; i++) 
            {
                // 同伴者リスト
                SC9L30337Companion oneCmpn = new SC9L30337Companion();
                oneCmpn.CustomerNo = cmpn[i].cdCstmr;
                oneCmpn.ImagePath = GetImagePath(cmpn[i].MjSkaoImg);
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

            // パラメータ取得
            double dtea = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.TEA_WARNING));
            double ddelay = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.DELAY_WARNING));
            double dcomp = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.COMPLETE_WARNING));

            ret.Id = cstmr.rttId;                                               // 来店通知ID
            ret.ChipType = cstmr.kbChip;                                        // チップ区分
            ret.ChipNo = cstmr.noChip;                                          // チップNo
                                                                                
            ret.CustomerNo = cstmr.cdCCstmr;                                    // チップの顧客ID
                                                                                
            ret.FloorCode = cstmr.cdTFloor;                                     // フロアコード
            ret.AreaCode = cstmr.cdTArea;                                       // エリアコード
            ret.TableNo = cstmr.cdTableNo;                                      // テーブルNo
            ret.ImagePath = GetImagePath(cstmr.mjKaoImage);                     // 顔イメージ
            ret.Name = cstmr.mjOkyaku;                                          // お客様名称
            ret.Vehicle = cstmr.mjSyasyu;                                       // 車種
            ret.Number = cstmr.noSeiri;                                         // 登録番号
            ret.ScCode = cstmr.cdOutaiSc;                                       // SC応対コード
            ret.ScName = cstmr.mjOutaiSc;                                       // SC応対社員名称
            ret.Note = cstmr.mjNote;                                            // 特記事項
            ret.PurposeCode = cstmr.cdUMokuteki;                                // 来店目的コード
            ret.Note = cstmr.mjNote;                                            // 特記事項

            ret.MjPurpose = (cstmr.cdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING) ? "" : cstmr.mjUMokuteki;              // 来店目的名称

            ret.InTime = cstmr.dtUketuke;                                       // 受付時間
            ret.IsWork = (cstmr.flWork == "1" ? true : false);                  // 作業ステータスフラグ
            ret.IsOuted = (cstmr.flReturn == "1" ? true : false);               // 外出フラグ
            ret.IsNew = (cstmr.flNew == "1" ? true : false);                    // 新規フラグ
            
            ret.RetTime = Util.ConvDbDate(cstmr.ddUModori, cstmr.tmUModori);
            ret.OutTime = Util.ConvDbDate(cstmr.ddHkyotei, cstmr.tmHkyotei);

            ret.IsCompleted = (cstmr.kbWorkComp == "2" ? true : false);           // 作業完了フラグ（1：画面から更新→false、2：ウォッチから更新→true）
            ret.IsNameColorChanged = (cstmr.cstmrColor == "1" ? true : false);  // お客様文字色
            ret.NextTeaTime = (cstmr.fuyoTeicya == "0" ? null : cstmr.dtNextTeicya);   // 次回呈茶時間
            ret.IsCheckCompleted = (cstmr.kbWorkComp != "0" ? true : false);    // 作業完了チェックフラグ（1：画面から更新→true、2：ウォッチから更新→true）
            ret.IsCheckDelayed = (cstmr.kbWorkDealy == "1" ? true : false);     // 作業遅延チェックフラグ
            ret.IsCheckTeaTime = (cstmr.kbTSiji == "2" ? true : false);         // 呈茶チェックフラグ

            ret.IsCheckTeaTimeInfo = (cstmr.flTSiji == "1" ? true : false);     // 再呈茶遅延通知フラグ
            ret.IsCheckDelayedInfo = (cstmr.flWDelayPh == "1" ? true : false);  // 作業遅延報告通知フラグ
            ret.IsCheckCompletedInfo = (cstmr.flWCompPh == "1" ? true : false); // 作業完了報告通知フラグ
            ret.ScCodeTea = cstmr.cdTSijiSc;                                    // 呈茶応対社員コード
            ret.ScCodeDelayed = cstmr.cdWDelaySc;                               // 作業遅延報告社員コード
            ret.ScCodeCompleted = cstmr.cdWCompSc;                              // 作業完了報告社員コード
            ret.MaintEndTime = cstmr.dtMaintEd;                                 // 整備終了実績日時
            ret.WipeEndTime = cstmr.dtWipeEd;                                   // 拭き上げ終了実績日時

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

            // 申し送り
            if (!string.IsNullOrEmpty(cstmr.MjMousi))
            {
                ret.Memo = cstmr.MjMousi.Replace(",", "<br>");
            }

            return ret;
        }

        public string GetImagePath(string aImg) 
        {
            string rImg = PgConst.NO_IMAGE;
            if (aImg != null && 
                ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE] != null)
            {
                rImg = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE] + aImg;
            }
            return rImg;
        }

        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public int MoveVisitor(CommonParameter cp, VisitorAreaInfo va, string prevTAreaCd)
        {

            CommonKey ck = new CommonKey();
            ck.KaisyaCd = cp.cdKaisya;
            ck.TenpoCd = cp.cdTenpo;

            cp.TraceProgress("MoveVisitorSet");
            var ret = ServiceContext.VisitorAreaSetPosi.Set(ck, va);

            return ret;
        }

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="ro"></param>
        /// <returns></returns>
        public int RegistOutside(CommonParameter cp, RegistOutside ro)
        {
            cp.TraceProgress("TaitenSet");

            CommonKey ck = new CommonKey();
            ck.KaisyaCd = cp.cdKaisya;
            ck.TenpoCd = cp.cdTenpo;

            cp.TraceProgress("visitorTenpoOut");
            var ret = ServiceContext.visitorTenpoOut.Set(ck, ro);
            
            return ret;
        }


        /// <summary>
        /// チップコピー
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public decimal SetCopyChip(CommonParameter cp, decimal rttId, int chipNo, decimal cstmrId, string tFloor, string areaCd, string tableNo)
        {
            var copy = "0";

            decimal copyChipNo = 0;

            Log.Trace(cp.TraceProgress("SetCopyChip:Copy"));
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var res = l0context.VisitorChipService.SetCopyChip(cp.cdKaisya, cp.cdTenpo, rttId, cstmrId, chipNo, copy, areaCd);
            if (res.Result == 0)
            {
                l0context.TenpoAreaService.SetTenpoAreaInfo(cp.cdKaisya, cp.cdTenpo, rttId, res.CopyChipNo, areaCd, tableNo);
                copyChipNo = res.CopyChipNo;
            }

            return copyChipNo;
        }

        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public int SetMergeChip(CommonParameter cp, decimal rttId, int chipNo, string tFloor, string areaCd)
        {
            Log.Trace(cp.TraceProgress("SetCopyChip:Marge"));
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var result = l0context.VisitorChipService.DelVisitorCopyChip(cp, rttId, chipNo);

            if (result == ReturnCode.SUCCESS)
            {
                // お客様行先管理へのPush通知
                ServiceContext.L3PushNotify.SendNotifyVisitorChipCopy(FUNC_ID, cp, rttId, chipNo, tFloor, areaCd, null, "1");

                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId);
            }

            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns>-1: 予約無し, 0以上: 洗車No</returns>
        public decimal GetFreeWash(CommonParameter cp, decimal rttId)
        {
            var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, rttId);
            if (dto == null)
            {
                return -1;
            }
            else
            {
                return dto.NoWash;
            }
        }

        /// <summary>
        /// 洗車枠キャンセル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        public int CancelWash(CommonParameter cp, decimal rttId)
        {
            var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, rttId);
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            return l0context.VehicleWash.SetReservWashCancel(cp.cdKaisya, cp.cdTenpo, dto.CdVcl, dto.DdWashPlan, decimal.ToInt32(dto.NoWash));
        }
        #endregion


        #region SC情報
        /// <summary>
        /// スタッフスケジュール取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public List<STAFF> GetStaffData(CommonParameter cp, string scCode = null)
        {

            List<STAFF> list = new List<STAFF>();

            // 設定値追加
            string ScStaff = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.SCAREA_DISP_KB);

            // スタッフリスト取得
            cp.TraceProgress("GetStaffData");
            var staffs = DbContext.SC9L30332.GetStaffData(cp.cdKaisya, cp.cdTenpo, ScStaff, scCode);

            foreach (var s in staffs)
            {
                var endDate = s.DtScheEnd ?? DateTime.MinValue;
                var endStr = endDate == DateTime.MinValue ? string.Empty : endDate.ToString("HH:mm");

                STAFF wStaff = new STAFF();

                wStaff.id = s.CdSyain ?? string.Empty;
                wStaff.name = s.KjSyainMei ?? string.Empty;
                wStaff.category = (s.KbSchedule ?? L3Constant.DB.KB_SCHEDULE.OFFICE_IN).Trim();
                wStaff.groupId = s.SyainGroupId;               // 社員のグループＩＤ
                wStaff.backGroundColor = s.kbColor;
                wStaff.categoryName = s.MjAction;
                wStaff.detail = s.MjSchedule ?? string.Empty;
                wStaff.end = endStr;
                list.Add(wStaff);
            }

            return list;
        }

        /// <summary>
        /// 担当SC紐づけAPI呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cs"></param>
        /// <returns></returns>
        public int SetStaffBindInfo(CommonParameter cp, decimal rttCd, string syainCd, bool SetSc)
        {
            string ret = string.Empty;
            
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 応対中の来店をカウントし、0件になった場合に出勤状況を出勤中に更新する
            var countAndUpdateSchedule = new Action<string>(s =>
            {
                // 応対中の客数をカウント
                cp.TraceProgress("CntOutaiVisitor");
                var visitorCnt = DbContext.SC9L30332.CntOutaiVisitor(cp.cdKaisya, cp.cdTenpo, s);
                // 応対客が居なくなった場合はステータスを出勤中に更新
                if (visitorCnt == 0)
                    RegistStaffSchedule(cp, s, L3Constant.DB.KB_SCHEDULE.OFFICE_IN);
            });

            if (SetSc == true)
            {
                // 設定前の応対SC社員コードを保存
                cp.TraceProgress("GetOutaiSyainCode");
                var lastScCode = DbContext.SC9L30332.GetOutaiSyainCode(cp.cdKaisya, cp.cdTenpo, rttCd);

                // 紐づけ
                cp.TraceProgress("UpdateOutaiSC");
                ret = context.NotifyVisitInfomationService.UpdateOutaiSC(rttCd, syainCd);

                // ステータスを応対中に更新
                var staffData = GetStaffData(cp, syainCd);
                if (staffData.Count() > 0)
                {
                    // 既に応対中で無い時のみ更新
                    if (staffData[0].category != L3Constant.DB.KB_SCHEDULE.SERVING)
                    {
                        RegistStaffSchedule(cp, syainCd, L3Constant.DB.KB_SCHEDULE.SERVING);
                    }
                }

                // 応対SCを上書きした場合は直前のスタッフに対応する来店を確認し出勤状況を更新する
                if (lastScCode != null)
                {
                    countAndUpdateSchedule(lastScCode);
                }
            }
            else
            {
                // 紐づけ解除
                ret = context.NotifyVisitInfomationService.UpdateOutaiSC(rttCd, null);

                // 紐づけ解除後にスタッフに紐づく来店を確認し出勤状況を更新する
                countAndUpdateSchedule(syainCd);
            }

            if (ret == "0")
            {
                return ReturnCode.SUCCESS;
            }
            else
            {
                throw new ApplicationException("Application Error (" + FUNC_ID + " Argument Error)");
            }
        }

        /// <summary>
        /// スタッフスケジュール登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdSyain"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        private int RegistStaffSchedule(CommonParameter cp, string cdSyain, string category)
        {
            var now = DateTime.Now;
            var dto = new StaffScheduleT_DTO(FUNC_ID, UserId);
            dto.CdKaisya = cp.cdKaisya;
            dto.CdTenpo = cp.cdTenpo;
            dto.CdSyain = cdSyain.PadRight(6);
            dto.KbSchedule = category;
            dto.MjSchedule = string.Empty;
            dto.DtSchedule = now;
            cp.TraceProgress("GetMaxSeqNoStaffSchedule");
            dto.NoSeq = DbContext.Visitor.GetMaxSeqNoStaffSchedule(FUNC_ID, dto.CdKaisya, dto.CdTenpo, cdSyain.PadRight(6), now.Date, DbContext.TransactionHolder.Transaction) + 1;
            dto.DtScheduleStart = now;
            dto.DtScheduleEnd = null;
            dto.DtSakusei = now;
            dto.DtKosin = now;

            DbContext.Visitor.InsertStaffSchedule(dto.CdKaisya, dto.CdTenpo, dto);
            //DbContext.Insert<StaffScheduleT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);

            return ReturnCode.SUCCESS;
        }
        #endregion

        #endregion
    }
}
