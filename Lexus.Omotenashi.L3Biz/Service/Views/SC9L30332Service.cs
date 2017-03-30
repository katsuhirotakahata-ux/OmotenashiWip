using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;
using Lexus.Omotenashi.Common.Util;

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
            for (int i = 0; i < LayoutDto.Count; i++)
                model.setLayoutInfo(LayoutDto[i]);

            // フロア設定取得
            param.TraceProgress("SC9L30332:GetTFloorInfo");
            List<TFLOOR_DTO> tFloorDto = this.DbContext.SC9L30332.GetTFloorInfo(param.cdKaisya, param.cdTenpo);
            for (int i = 0; i < tFloorDto.Count; i++)
                model.setTFloorInfo(tFloorDto[i]);

            // エリア設定取得
            //param.TraceProgress("SC9L30332:GetTAreaInfo");
            //List<TAREA_DTO> tAreaDto = this.DbContext.SC9L30332.GetTAreaInfo(param.cdKaisya, param.cdTenpo);
            //for (int i = 0; i < tAreaDto.Count; i++)
            //    model.setTAreaInfo(tAreaDto[i]);

            // タブ情報取得
            param.TraceProgress("SC9L30332:GetTabMaster");
            model.Tab = this.ServiceContext.L3Visitor.GetTabMaster(FUNC_ID, param);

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

            // 同伴者の情報を取得
            //cp.TraceProgress("GetCompanionInfo(All)");
            //List<COMPANION_DTO> cmpn = this.DbContext.SC9L30332.GetCompanionInfo(cp.cdKaisya, cp.cdTenpo);

            // チップ情報を作成する
            for (int i = 0; i < cstmr.Count; i++)
            {
                //ret.Add(SetCstmrInfo(cstmr[i], cmpn.Where(o => o.CdRtt == cstmr[i].rttId).ToList()));
                ret.Add(SetCstmrInfo(cstmr[i]));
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

            // 同伴者の情報を取得
            //cp.TraceProgress(string.Format("GetCompanionInfo(cdTFloor:{0})", cdTFloor));
            //List<COMPANION_DTO> cmpn = this.DbContext.SC9L30332.GetCompanionInfo(cp.cdKaisya, cp.cdTenpo);

            // チップ情報を作成する
            for (int i = 0; i < cstmr.Count; i++)
            {
                //ret.Add(SetCstmrInfo(cstmr[i], cmpn.Where(o => o.rttId == cstmr[i].rttId).ToList()));
                ret.Add(SetCstmrInfo(cstmr[i]));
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

            // 同伴者の情報を取得
            //cp.TraceProgress(string.Format("GetCompanionInfo(rtt:{0})", rttId));
            //List<COMPANION_DTO> cmpn = this.DbContext.SC9L30332.GetCompanionInfo(cp.cdKaisya, cp.cdTenpo);

            // チップ情報を作成する
            for (int i = 0; i < cstmr.Count; i++)
            {
                //ret.Add(SetCstmrInfo(cstmr[i], cmpn.Where(o => o.rttId == cstmr[i].rttId).ToList()));
                ret.Add(SetCstmrInfo(cstmr[i]));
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

            // 同伴者の情報を取得
            //cp.TraceProgress(string.Format("GetCompanionInfo(rtt:{0}, chip:{1})", rttId, chipNo));
            //List<COMPANION_DTO> cmpn = this.DbContext.SC9L30332.GetCompanionInfo(cp.cdKaisya, cp.cdTenpo, rttId);

            // チップ情報を作成する
            if (cstmr.Count > 0) 
            {
                //ret = SetCstmrInfo(cstmr[0], cmpn);
                ret = SetCstmrInfo(cstmr[0]);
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
                oneCmpn.ImagePath = (string.IsNullOrEmpty(cmpn[i].MjSkaoImg) ? PgConst.NO_IMAGE : cmpn[i].MjSkaoImg);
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
        private SC9L30337Model SetCstmrInfo(CSTMR_DTO cstmr) 
        {
            SC9L30337Model ret = new SC9L30337Model();

            ret.Id = cstmr.rttId;                                               // 来店通知ID
            ret.ChipType = cstmr.kbChip;                                        // チップ区分
            ret.ChipNo = cstmr.noChip;                                          // チップNo
                                                                                
            ret.CustomerNo = cstmr.cdCCstmr;                                    // チップの顧客ID
                                                                                
            ret.FloorCode = cstmr.cdTFloor;                                     // フロアコード
            ret.AreaCode = cstmr.cdTArea;                                       // エリアコード
            ret.TableNo = cstmr.cdTableNo;                                      // テーブルNo
            ret.ImagePath = cstmr.mjKaoImage;                                   // 顔イメージ
            ret.Name = cstmr.mjOkyaku;                                          // お客様名称
            ret.Vehicle = cstmr.mjSyasyu;                                       // 車種
            ret.Number = cstmr.noSeiri;                                         // 登録番号
            ret.ScCode = cstmr.cdOutaiSc;                                       // SC応対コード
            ret.ScName = cstmr.mjOutaiSc;                                       // SC応対社員名称
            ret.Note = cstmr.mjNote;                                            // 特記事項
            ret.Purpose = cstmr.mjUMokuteki;                                    // 来店目的
            ret.InTime = cstmr.dtUketuke;                                       // 受付時間
            ret.IsOuted = (cstmr.flReturn == "1" ? true : false);               // 外出フラグ
            if (cstmr.flReturn == "1")                                          // 引渡時間/戻り時間
            {
                ret.OutTime = Util.ConvDbDate(cstmr.ddUModori, cstmr.tmUModori);
            }
            else 
            {
                ret.OutTime = Util.ConvDbDate(cstmr.ddHkyotei, cstmr.tmHkyotei);
            }
            ret.IsCompleted = (cstmr.workComp == "1" ? true : false);           // 作業完了フラグ
            ret.IsNameColorChanged = (cstmr.cstmrColor == "1" ? true : false);  // お客様文字色
            ret.NextTeaTime = cstmr.dtNextTeicya;                               // 次回呈茶時間
            ret.IsCheckCompleted = (cstmr.kbWorkComp == "1" ? true : false);    // 作業完了チェックフラグ
            ret.IsCheckDelayed = (cstmr.kbWorkDealy == "1" ? true : false);     // 作業遅延チェックフラグ
            ret.IsCheckTeaTime = (cstmr.kbTSiji == "2" ? true : false);         // 呈茶チェックフラグ

            // 同伴者リストを作成
            List<SC9L30337Companion> cmpnList = new List<SC9L30337Companion>();

            // 同伴者リスト作成
            //for (int i = 0; i < cmpn.Count; i++) 
            //{
            //    // 同伴者リスト
            //    SC9L30337Companion oneCmpn = new SC9L30337Companion();
            //    oneCmpn.CustomerNo = cmpn[i].cstmrId;
            //    oneCmpn.ImagePath = (string.IsNullOrEmpty(cmpn[i].kaoImagePath) ? PgConst.NO_IMAGE : cmpn[i].kaoImagePath);
            //    cmpnList.Add(oneCmpn);
            //}

            if (cstmr.companion > 1)
            {
                SC9L30337Companion oneCmpn = new SC9L30337Companion();
                oneCmpn.CustomerNo = cstmr.cdCCstmr;
                oneCmpn.ImagePath = PgConst.NO_IMAGE;
                cmpnList.Add(oneCmpn);
                cmpnList.Add(oneCmpn);

            }
            ret.Companions = cmpnList.AsEnumerable<SC9L30337Companion>();

            return ret;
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
        public int SetCopyChip(CommonParameter cp, decimal rttId, int chipNo, decimal cstmrId, string tFloor, string areaCd, string tableNo)
        {
            var copy = "0";

            Log.Trace(cp.TraceProgress("SetCopyChip:Copy"));
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var result = l0context.VisitorChipService.SetCopyChip(cp.cdKaisya, cp.cdTenpo, rttId, cstmrId, chipNo, copy, areaCd);
            l0context.TenpoAreaService.SetTenpoAreaInfo(cp.cdKaisya, cp.cdTenpo, rttId, result.CopyChipNo, areaCd, tableNo);

            if (result.Result == ReturnCode.SUCCESS)
            {
                // お客様行先管理へのPush通知
                ServiceContext.L3PushNotify.SendNotifyVisitorChipCopy(FUNC_ID, cp, rttId, decimal.ToInt32(result.CopyChipNo), tFloor, areaCd, tableNo, "0");

                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId);
            }

            return ReturnCode.SUCCESS;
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
            var result = l0context.VisitorChipService.SetCopyChip(cp.cdKaisya, cp.cdTenpo, rttId, -1, chipNo,  "1", areaCd);

            if (result.Result == ReturnCode.SUCCESS)
            {
                // お客様行先管理へのPush通知
                ServiceContext.L3PushNotify.SendNotifyVisitorChipCopy(FUNC_ID, cp, rttId, chipNo, tFloor, areaCd, null, "1");

                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId);
            }

            return ReturnCode.SUCCESS;
        }
        #endregion


        #region SC情報
        /// <summary>
        /// スタッフスケジュール取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public List<STAFF> GetStaffDataList(CommonParameter cp)
        {

            List<STAFF> list = new List<STAFF>();

            // 設定値追加
            string ScStaff = cp.GetDbSettingVal(L3Constant.L00, L3Constant.CD_SETTING.SC_STAFF_KB);

            // スタッフリスト取得
            cp.TraceProgress("GetStaffData");
            var staffs = DbContext.SC9L30332.GetStaffData(cp.cdKaisya, cp.cdTenpo, ScStaff);

            foreach (var s in staffs)
            {
                var endDate = s.DtScheEnd ?? DateTime.MinValue;
                var endStr = endDate == DateTime.MinValue ? string.Empty : endDate.ToString("HH:mm");

                STAFF wStaff = new STAFF();

                wStaff.id = s.CdSyain ?? string.Empty;
                wStaff.name = s.KjSyainMei ?? string.Empty;
                wStaff.category = (s.KbSchedule ?? L3Constant.DB.KB_SCHEDULE.OFFICE_IN).Trim();
                wStaff.backGroundColor = s.kbColor;
                wStaff.categoryName = s.MjAction;
                wStaff.detail = s.MjSchedule ?? string.Empty;
                wStaff.end = endStr;
                list.Add(wStaff);
            }

            
            return list;

            //var staffs = DbContext.SC9L30332.GetStaffData(cp.cdKaisya, cp.cdTenpo, ScStaff);

        }

        /// <summary>
        /// スタッフスケジュール取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<STAFF> GetStaffData(CommonParameter cp)
        {
            string ScStaff = cp.GetDbSettingVal(L3Constant.L00, L3Constant.CD_SETTING.SC_STAFF_KB);

            cp.TraceProgress("GetStaffData");
            var staffs = DbContext.SC9L30332.GetStaffData(cp.cdKaisya, cp.cdTenpo, ScStaff);

            foreach (var s in staffs)
            {
                var endDate = s.DtScheEnd ?? DateTime.MinValue;
                var endStr = endDate == DateTime.MinValue ? string.Empty : endDate.ToString("HH:mm");

                yield return new STAFF()
                {
                    id = s.CdSyain ?? string.Empty,
                    name = s.KjSyainMei ?? string.Empty,
                    category = (s.KbSchedule ?? L3Constant.DB.KB_SCHEDULE.OFFICE_IN).Trim(),
                    backGroundColor = s.kbColor,
                    categoryName = s.MjAction,
                    detail = s.MjSchedule ?? string.Empty,
                    end = endStr
                };
            }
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
                var staffData = GetStaffData(cp);
                if (staffData.Where(s => s.id == syainCd).Count() > 0)
                {
                    // 既に応対中で無い時のみ更新
                    if (staffData.Single(s => s.id == syainCd).category != L3Constant.DB.KB_SCHEDULE.SERVING)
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
