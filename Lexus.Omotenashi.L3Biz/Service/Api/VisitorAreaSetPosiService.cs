using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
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

        /// <summary>
        /// 呈茶アラート区分
        /// </summary>
        public string TeicyaAlertKb { get; set; }

        /// <summary>
        /// 呈茶同一エリア区分
        /// </summary>
        public string TeicyaAreaKb { get; set; }

        /// <summary>
        /// 移動前呈茶アラート区分
        /// </summary>
        public string PrevTeicyaAlertKb { get; set; }

        /// <summary>
        /// 移動前呈茶同一エリア区分
        /// </summary>
        public string PrevTeicyaAreaKb { get; set; }

        /// <summary>
        /// 呈茶/再呈茶アラート表示フラグ
        /// </summary>
        public string NTeicyaFlg { get; set; }

        /// <summary>
        /// 初回呈茶指示フラグ
        /// </summary>
        public string FTeicyaFlg { get; set; }

        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        public string KbTsiji { get; set; }

        /// <summary>
        /// アラート状態
        /// </summary>
        public string WarningType { get; set; }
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
        //public int Set(CommonKey ck, VisitorAreaInfo arg)
        public int Set(CommonParameter cp, VisitorAreaInfo arg)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (cp == null)
                throw new ArgumentException("Argment Err (AC9L30301 CommonKey)");
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30301 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30301 TenpoCd)");
            if (arg == null)
                throw new ArgumentException("Argment Err (AC9L30301 VisitorAreaInfo)");
            if (Util.IsNullOrEmpty(arg.TAreaCd, true))
                throw new ArgumentException("Argment Err (AC9L30301 TAreaCd)");

            DateTime now = DateTime.Now; // 現在時刻

            // 来店者ステータス情報の更新
            int count = UpdateVisitorStatus(cp.ToCommonKey(), arg, now);
            if (count == 0)
            {
                Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE_L310T));
                throw new ApplicationException("DB  Update Err (SC9L30301 VisitorAreaSetPosi.Set "
                                                    + " KaisyaCd:" + cp.cdKaisya
                                                    + " TenpoCd:" + cp.cdTenpo
                                                    + " RttCd:" + arg.RttCd.ToString()
                                                    + " ChipNo:" + arg.ChipNo.ToString()
                                                    + " TareaCd:" + arg.TAreaCd);
            }
            
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);

            #region Alert表示判定
            
            //通知判定
            int intNoticeJudge = 0;

            //移動元：通知エリア ⇒　移動先：通知エリア
            if (arg.PrevTeicyaAlertKb == "1" && arg.TeicyaAlertKb == "1")
            {
                intNoticeJudge = 1;
            }
            //移動元：非通知エリア ⇒　移動先：通知エリア
            else if (arg.PrevTeicyaAlertKb == "0" && arg.TeicyaAlertKb == "1")
            {
                intNoticeJudge = 4;
            }
            //移動元：非通知エリア ⇒　非移動先：非通知エリア
            else if (arg.PrevTeicyaAlertKb == "0" && arg.TeicyaAlertKb == "0")
            {
                intNoticeJudge = 3;
            }
            //移動元：通知エリア ⇒　移動先：非通知エリア
            else 
            {
                intNoticeJudge = 2;
            }

            //エリア判定　(呈茶エリア区分：同一⇒1 異⇒2)
            int intAreaJudge = arg.TeicyaAreaKb == arg.PrevTeicyaAreaKb ? 1 : 2;

            bool blnProc = false;   //判定処理フラグ
            bool ret = false;

            string judgeKbTsiji = "";
            string judgeFlFteicya = "";
            string judgeFlNteicya = "";
            DateTime? judgeDtNteicya = null;
            DateTime dtNow = DateTime.Now;
            int intFirstTeicyaSpan = int.Parse(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.FIRST_TEA_WARNING));
            int intNextTeicyaSpan = int.Parse(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.NEXT_TEICYA_TIME));

            //通知判定&エリア判定によりアラート表示処理を切り替える
            if (intAreaJudge == 2 && intNoticeJudge == 2 )
            {
                if (arg.WarningType.Equals("3"))
                {
                    //アラート非表示 & 次回呈茶日時のクリア (アラート判定処理1 呈茶アラート表示中状態(呈茶))
                    judgeKbTsiji = "0";
                    judgeFlFteicya = "0";
                    judgeFlNteicya = "0";
                    // 設定値マスタ: 初回呈茶予定までの間隔
                    judgeDtNteicya = null;

                    blnProc = true;
                }
                else if (arg.WarningType.Equals("4"))
                {
                    //アラート非表示 & 次回呈茶日時のクリア (アラート判定処理1 再呈茶アラート表示中状態(再呈茶))
                    judgeKbTsiji = "";
                    judgeFlFteicya = "";
                    judgeFlNteicya = "0";
                    // 設定値マスタ: 次回呈茶予定までの間隔
                    judgeDtNteicya = null;

                    blnProc = true;
                }
                else if (!arg.WarningType.Equals("3") && !arg.WarningType.Equals("4"))
                {
                    //呈茶・再呈茶アラート無し時 (アラート判定処理3 アラート表示無し状態(呈茶))
                    judgeKbTsiji = "0";
                    judgeFlFteicya = "0";
                    judgeFlNteicya = "0";
                    // 設定値マスタ: 初回呈茶予定までの間隔
                    judgeDtNteicya = null;
                    blnProc = true;
                }
            }
            else if (intAreaJudge == 2 && intNoticeJudge == 1 )
                //&& !arg.WarningType.Equals("3") && !arg.WarningType.Equals("4"))
            {
                
                //if (arg.KbTsiji.Equals("0") || arg.KbTsiji.Equals("1"))
                if (arg.FTeicyaFlg.Equals("0"))
                {
                    //呈茶・再呈茶アラート無し時 (アラート判定処理2 アラート表示無し状態(呈茶))
                    judgeKbTsiji = "0";
                    judgeFlFteicya = "0";
                    judgeFlNteicya = "1";
                    // 設定値マスタ: 初回呈茶予定までの間隔
                    judgeDtNteicya = DateTime.Now.AddMinutes(intFirstTeicyaSpan);

                    blnProc = true;
                }
                //else if (arg.KbTsiji.Equals("2"))
                else if (arg.FTeicyaFlg.Equals("1"))
                {
                    //呈茶・再呈茶アラート無し時 (アラート判定処理2 アラート表示無し状態(再呈茶))
                    judgeKbTsiji = "";
                    judgeFlFteicya = "";
                    judgeFlNteicya = "1";
                    // 設定値マスタ: 次回呈茶予定までの間隔
                    judgeDtNteicya = DateTime.Now.AddMinutes(intNextTeicyaSpan);

                    blnProc = true;
                }
            }
            else if (intAreaJudge == 2 && intNoticeJudge == 4)
                    //&& !arg.WarningType.Equals("3") && !arg.WarningType.Equals("4"))
            {
                //カウントダウン開始(呈茶アラート用) (アラート処理4 アラート表示なし状態(呈茶/再呈茶))
                judgeKbTsiji = "0";
                judgeFlFteicya = "0";
                judgeFlNteicya = "1";

                // 設定値マスタ: 初回呈茶予定までの間隔
                judgeDtNteicya = DateTime.Now.AddMinutes(intFirstTeicyaSpan);
                blnProc = true;
            }

            if (blnProc)
            {
                ret = l0context.TeicyaService.SetTeicyaAlert(cp.cdKaisya, cp.cdTenpo, arg.RttCd, judgeDtNteicya, judgeKbTsiji, judgeFlFteicya, judgeFlNteicya);
            }

            #endregion


            #region del 2018-02-15
            ////FromToチェック
            //int intFromTo = 0;
            //if (arg.TAreaKb == L3Constant.DB.KB_TAREA.TENPO_AREA)
            //{
            //    intFromTo = 1;
            //}
            //else
            ////else if (arg.PrevTAreaKb == L3Constant.DB.KB_TAREA.TENPO_AREA
            ////    && (arg.TAreaKb == L3Constant.DB.KB_TAREA.RAITEN || arg.TAreaKb == L3Constant.DB.KB_TAREA.ENTRANCE))
            //{
            //    intFromTo = 2;
            //}

            ////FromToにてアラート表示判断及び


            //if (arg.TSijiFlag || intFromTo > 0)
            //{
            //    // 呈茶指示登録API実行
            //    var si = new ServingInstructInfo();
            //    si.rttCd = arg.RttCd;
            //    si.chipNo = arg.ChipNo;
            //    int ret = 0;
            //    if (arg.TSijiFlag || intFromTo == 1)
            //    {
            //        si.instructKbn = L3Constant.DB.KB_TSIJIOPR.REGIST;
            //        ret = l0context.TeicyaService.SetSiji(ck.KaisyaCd, ck.TenpoCd, new[] { si });
            //    }
            //    else
            //    {
            //        si.instructKbn = L3Constant.DB.KB_TSIJIOPR.CANCEL;
            //        ret = l0context.TeicyaService.SetSijiCancel(ck.KaisyaCd, ck.TenpoCd, new[] { si });
            //    }
            //    if (ret != ReturnCode.SUCCESS)
            //    {
            //        return ret;
            //    }

            //    //// 呈茶通知   //del 2018-02-14 
            //    //var pushResult = ServiceContext.L3PushNotify.SendNotifyTeicya(FUNC_ID, ck, arg.RttCd, arg.ChipNo);
            //    //if (pushResult.Result != PushNotify.OK)
            //    //{
            //    //}
            //}
            #endregion

            // テーブルNo登録API実行
            l0context.TenpoAreaService.SetTenpoAreaInfo(cp.cdKaisya, cp.cdTenpo, arg.RttCd, arg.ChipNo, arg.TAreaCd, null);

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
