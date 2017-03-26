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
            param.TraceProgress("SC9L30332:GetTAreaInfo");
            List<TAREA_DTO> tAreaDto = this.DbContext.SC9L30332.GetTAreaInfo(param.cdKaisya, param.cdTenpo);
            for (int i = 0; i < tAreaDto.Count; i++)
                model.setTAreaInfo(tAreaDto[i]);

            // タブ情報取得
            param.TraceProgress("SC9L30332:GetTabMaster");
            model.Tab = this.ServiceContext.L3Visitor.GetTabMaster(FUNC_ID, param);

            return model;
        }
        #endregion


        #region 人の移動処理
        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public int MoveVisitor(CommonParameter cp, VisitorAreaInfo va, string prevTAreaCd)
        {
            cp.TraceProgress("MoveVisitorSet");

            CommonKey ck = new CommonKey();
            ck.KaisyaCd = cp.cdKaisya;
            ck.TenpoCd = cp.cdTenpo;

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

            if (ret == ReturnCode.SUCCESS)
            {
                ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOut(FUNC_ID, cp, ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn);
                return ReturnCode.SUCCESS;
            }

            return ret;
        }


        #endregion


        #region SC情報
        /// <summary>
        /// スタッフスケジュール取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<STAFF> GetStaffData(CommonParameter cp)
        {
            string ScStaff = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.SC_STAFF_KB);

            cp.TraceProgress("GetStaffData");
            var staffs = DbContext.SC9L30302.GetStaffData(cp.cdKaisya, cp.cdTenpo, ScStaff);

            foreach (var s in staffs)
            {
                var endDate = s.DtScheEnd ?? DateTime.MinValue;
                var endStr = endDate == DateTime.MinValue ? string.Empty : endDate.ToString("HH:mm");

                yield return new STAFF()
                {
                    id = s.CdSyain ?? string.Empty,
                    name = s.KjSyainMei ?? string.Empty,
                    category = (s.KbSchedule ?? L3Constant.DB.KB_SCHEDULE.OFFICE_IN).Trim(),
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
                var result = ServiceContext.L3PushNotify.SendNotifyVisitorSetSc(FUNC_ID, cp, rttCd);

                // SC在店設定変更通知
                ServiceContext.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, cp);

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
