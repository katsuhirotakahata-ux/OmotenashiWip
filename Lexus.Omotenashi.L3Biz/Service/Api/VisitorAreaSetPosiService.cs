using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{

    #region 引数クラス
    public class VisitorAreaInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RttCd { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public int ChipNo { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// 呈茶指示実行フラグ
        /// </summary>
        public bool TSijiFlag { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        public string TAreaKb { get; set; }

        /// <summary>
        /// 移動前店内エリアCD
        /// </summary>
        public string PrevTAreaCd { get; set; }

        /// <summary>
        /// 移動前店内エリア区分
        /// </summary>
        public string PrevTAreaKb { get; set; }
    }
    #endregion

    class VisitorAreaSetPosiService : BaseService<L3ServiceContext, L3DbAccessContext>, IVisitorAreaSetPosiService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30301";
        #endregion

        #region コンストラクタ
        public VisitorAreaSetPosiService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 店内お客様位置登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        public int Set(CommonKey ck, VisitorAreaInfo arg)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (ck == null)
                throw new ArgumentException("Argment Err (AC9L30301 CommonKey)");
            if (Util.IsNullOrEmpty(ck.KaisyaCd, true))
                throw new ArgumentException("Argment Err (AC9L30301 KaisyaCd)");
            if (Util.IsNullOrEmpty(ck.TenpoCd, true))
                throw new ArgumentException("Argment Err (AC9L30301 TenpoCd)");
            if (arg == null)
                throw new ArgumentException("Argment Err (AC9L30301 VisitorAreaInfo)");
            if (Util.IsNullOrEmpty(arg.TAreaCd, true))
                throw new ArgumentException("Argment Err (AC9L30301 TAreaCd)");

            DateTime now = DateTime.Now; // 現在時刻

            // 来店者ステータス情報の更新
            int count = UpdateVisitorStatus(ck, arg, now);
            if (count == 0)
            {
                Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE_L310T));
                throw new ApplicationException("DB  Update Err (SC9L30301 VisitorAreaSetPosi.Set "
                                                    + " KaisyaCd:" + ck.KaisyaCd
                                                    + " TenpoCd:" + ck.TenpoCd
                                                    + " RttCd:" + arg.RttCd.ToString()
                                                    + " ChipNo:" + arg.ChipNo.ToString()
                                                    + " TareaCd:" + arg.TAreaCd);
            }
            
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            

            //FromToチェック
            int intFromTo = 0;
            if (arg.TAreaKb == L3Constant.DB.KB_TAREA.TENPO_AREA)
            {
                intFromTo = 1;
            }
            else
            //else if (arg.PrevTAreaKb == L3Constant.DB.KB_TAREA.TENPO_AREA
            //    && (arg.TAreaKb == L3Constant.DB.KB_TAREA.RAITEN || arg.TAreaKb == L3Constant.DB.KB_TAREA.ENTRANCE))
            {
                intFromTo = 2;
            }

            if (arg.TSijiFlag || intFromTo > 0)
            {
                // 呈茶指示登録API実行
                var si = new ServingInstructInfo();
                si.rttCd = arg.RttCd;
                si.chipNo = arg.ChipNo;
                int ret = 0;
                if (arg.TSijiFlag || intFromTo == 1)
                {
                    si.instructKbn = L3Constant.DB.KB_TSIJIOPR.REGIST;
                    ret = l0context.TeicyaService.SetSiji(ck.KaisyaCd, ck.TenpoCd, new[] { si });
                }
                else
                {
                    si.instructKbn = L3Constant.DB.KB_TSIJIOPR.CANCEL;
                    ret = l0context.TeicyaService.SetSijiCancel(ck.KaisyaCd, ck.TenpoCd, new[] { si });
                }
                if (ret != ReturnCode.SUCCESS)
                {
                    return ret;
                }

                // 呈茶通知
                var pushResult = ServiceContext.L3PushNotify.SendNotifyTeicya(FUNC_ID, ck, arg.RttCd, arg.ChipNo);
                if (pushResult.Result != PushNotify.OK)
                {
                }
            }
            
            // テーブルNo登録API実行
            l0context.TenpoAreaService.SetTenpoAreaInfo(ck.KaisyaCd, ck.TenpoCd, arg.RttCd, arg.ChipNo, arg.TAreaCd, null);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 来店者ステータス情報の更新
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        private int UpdateVisitorStatus(CommonKey ck, VisitorAreaInfo arg, DateTime now)
        {
            var updateData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);
            // 更新内容
            updateData.CdTenpoArea = arg.TAreaCd;
            updateData.DtKosin = now;
            // 更新条件
            updateData.CdKaisya = ck.KaisyaCd;
            updateData.CdTenpo = ck.TenpoCd;
            updateData.CdRtt = arg.RttCd;
            updateData.NoRaitenChip = arg.ChipNo;

            int count = DbContext.visitorAreaSetPosi.UpdateVisitorStatus(updateData);
            
            return count;
        }

        #endregion
    }
}
