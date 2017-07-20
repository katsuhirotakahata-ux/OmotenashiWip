using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;

namespace Lexus.Omotenashi.L3Biz.Service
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

        #region お客様チップ情報取得
        /// <summary>
        /// お客様情報取得(全情報取得)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetAllCstmrInfo(CommonParameter cp)
        {
            return this.ServiceContext.SC9L30337.GetAllCstmrInfo(cp, "1");
        }

        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetTFloorCstmrInfo(CommonParameter cp, string cdTFloor)
        {
            return this.ServiceContext.SC9L30337.GetTFloorCstmrInfo(cp, cdTFloor, "1");
        }

        /// <summary>
        /// お客様情報取得(来店通知)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public List<SC9L30337Model> GetRttCstmrInfo(CommonParameter cp, decimal rttId)
        {
            return this.ServiceContext.SC9L30337.GetRttCstmrInfo(cp, rttId, "1");
        }

        /// <summary>
        /// お客様情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public SC9L30337Model GetChipCstmrInfo(CommonParameter cp, decimal rttId, decimal chipNo)
        {
            return this.ServiceContext.SC9L30337.GetChipCstmrInfo(cp, rttId, chipNo, "1");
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
            return this.ServiceContext.SC9L30337.GetCompanions(cp, rttId);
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
        #endregion

        #endregion
    }
}
