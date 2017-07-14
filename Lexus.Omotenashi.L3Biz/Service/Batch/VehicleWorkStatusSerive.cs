using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IVehicleWorkStatusSerive _vehicleWorkStatus = null;
        public IVehicleWorkStatusSerive VehicleWorkStatus
        {
            get { return _vehicleWorkStatus ?? (_vehicleWorkStatus = BizProxy<IVehicleWorkStatusSerive>.Create(new VehicleWorkStatusSerive(this))); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// Hogeクラス
    /// </summary>
    public class Hoge
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RttCd { get; set; }

        /// <summary>
        /// 退店区分
        /// （0：取消、1：登録）
        /// </summary>
        public string ExistKbn { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }   

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CstmrCd { get; set; }
    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class VehicleWorkStatusSerive : BaseService<L3ServiceContext, L3DbAccessContext>, IVehicleWorkStatusSerive
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30501";

        // おもてなしで保持している最新更新日
        private DateTime? m_DtLastUpdate;

        // SMBの最新更新日
        private DateTime? m_DtLastUpdateSMB;

        // 予約テーブル 取得対象日時
        private string m_FromDate;

        // 来店通知IDリスト（更新有）
        private List<string> m_UpdateCdRttList;

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWorkStatusSerive(L3ServiceContext context)
            : base(context)
        {
            m_UpdateCdRttList = new List<string>();
            m_FromDate = "";
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 最新更新日時取得処理
        /// </summary>
        private void GetLastUpdateDate(CommonKey ck) 
        {
            // おもてなしシステムで保持している最新更新日時を取得する
            RenkeiDTO renkeiDTO = DbContext.VehicleWorkStatus.GetLastestUpdate(ck.KaisyaCd, ck.TenpoCd, 1);
            if (renkeiDTO != null && renkeiDTO.DtLastUpdate != null) 
            {
                // 最新更新日時を設定する
                m_DtLastUpdate = (DateTime)renkeiDTO.DtLastUpdate;
            }

            // ログを出力する
            Log.Trace(string.Format("GetLastUpdateDate End. m_DtLastUpdateSMB{0}", m_DtLastUpdate));
        }

        /// <summary>
        /// 作業完了予定日時更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<ChangedWorkEndModel> GetChangedWorkEnd(string kaisyaCd, string tenpoCd) 
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);
            List<ChangedWorkEndModel> updateChangedWorkEndModel = null;

            // 作業完了予定日時の変更対象を取得する
            List<ChangedWorkEndDateDTO> changedWorkEndDateDTO = DbContext.VehicleWorkStatus.GetChangedWorkEnd(kaisyaCd, tenpoCd, m_DtLastUpdate, m_FromDate);
            if (changedWorkEndDateDTO != null)
            {
                updateChangedWorkEndModel = new List<ChangedWorkEndModel>();

                // 変換
                DbUtil.SetDTOListValueFromDTOList<ChangedWorkEndModel, ChangedWorkEndDateDTO>(updateChangedWorkEndModel, changedWorkEndDateDTO);
            }

            return updateChangedWorkEndModel;
        }

        /// <summary>
        /// 作業完了予定日時更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public void UpdateChangedWorkEnd(ChangedWorkEndDateDTO info)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 作業完了予定日時の更新
            context.NotifyVisitInfomationService.UpdateWorkEndDateTime(decimal.Parse(info.CdRtt), null, null, info.DdWorkEnd, info.TmWorkEnd);

            m_UpdateCdRttList.Add(info.CdRtt);

            // 更新対象を出力する
            Log.Trace(string.Format("** 作業完了日時 変更 **  info.CdRtt:{0}", info.CdRtt.ToString()));
        }

#if false
        /// <summary>
        /// 作業完了予定日時更新処理
        /// </summary>
        private void UpdateChangedWorkEnd(CommonKey ck)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 作業完了予定日時の変更対象を取得する
            List<ChangedWorkEndDateDTO> changedWorkEndDateDtoList = DbContext.VehicleWorkStatus.GetChangedWorkEnd(ck.KaisyaCd, ck.TenpoCd, m_DtLastUpdate, m_FromDate);

            // 変更対象件数が0件の場合
            if (changedWorkEndDateDtoList != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (ChangedWorkEndDateDTO info in changedWorkEndDateDtoList)
                {
                    // NSKさんAPI使用
                    context.NotifyVisitInfomationService.UpdateWorkEndDateTime(decimal.Parse(info.CdRtt), null, null, info.DdWorkEnd, info.TmWorkEnd);

                    m_UpdateCdRttList.Add(info.CdRtt);

                    // 更新対象を出力する
                    Log.Trace(string.Format("** 作業完了日時 変更 **  info.CdRtt:{0}", info.CdRtt.ToString()));
                }

                // 更新件数を出力する
                Log.Trace(string.Format("作業完了日時 更新件数=[m_UpdateCdRttList.Count:{0}]", m_UpdateCdRttList.Count().ToString()));
            }
            else 
            {
                // 更新件数を出力する
                Log.Trace(string.Format("作業完了日時 更新件数 COUNT=[0]"));
            }
        }
#endif

        /// <summary>
        /// 作業状況更新処理
        /// </summary>
        private void UpdateWorkStatus(CommonKey ck)
        {
            // ストール予約明細変更分を取得する

            // 作業実績登録対象の取得（おもてなし）
            List<WorkStatusOmotenashiDTO> workStatusOmotenashiList = DbContext.VehicleWorkStatus.GetWorkStatusOmotenashiList(ck.KaisyaCd, ck.TenpoCd, m_FromDate);

            // 変更件数が0件の場合
            if (workStatusOmotenashiList != null)
            {
                // 表SMBから作業実績を取得する
                List<string> cdSMBYoyakuList = workStatusOmotenashiList.Select(data => data.CdSMBYoyaku).ToList();
                List<WorkStatusSMBDTO> workStatusSMBList = DbContext.VehicleWorkStatus.GetWorkStatusSMBList(ck.KaisyaCd, ck.TenpoCd, m_DtLastUpdate, cdSMBYoyakuList);

                if (workStatusSMBList != null)
                {
                    // SMBの更新日時に変更が有無判定
                    if (m_DtLastUpdate < workStatusSMBList.Select(s => s.DtKosin).Max())
                    {   /* SMBの更新日時に変更が有る場合 */
                        // 最終更新日を更新する
                        m_DtLastUpdateSMB = workStatusSMBList.Select(s => s.DtKosin).Max();

                        // ログを出力する
                        Log.Trace(string.Format("*** SMB作業更新日時 更新*** m_DtLastUpdateSMB{0}", m_DtLastUpdateSMB));
                    }

                    // コレクションを結合する
                    var workStatusDTOList = workStatusSMBList.Join(workStatusOmotenashiList, 
                                                                   smb => smb.noYoyakuID,
                                                                   omotenashi => omotenashi.CdSMBYoyaku,
                                                                   (smb, omotenashi) => new WorkStatusDTO()
                    {
                        CdJissekiStatus = smb.CdJissekiStatus,
                        CdWorkStatus    = omotenashi.CdSttsWork,
                        DtChudan        = smb.DtChudan,
                        DtKosin         = smb.DtKosin,
                        KbKoutei        = smb.KbKoutei,
                        CdRtt = omotenashi.CdRtt,
                        CdVcl = omotenashi.CdVcl,
                    });

                    string workStatus = string.Empty;
                    // 変更件数だけ作業実績の変更有無をチェックし、更新対象リストを作成する
                    foreach (WorkStatusDTO info in workStatusDTOList)
                    {
                        // おもてなしのｽﾃｰﾀｽとSMBのｽﾃｰﾀｽに差異有無判定を行う
                        if (this.CheckChangedWorkStatus(info, ref workStatus) == true)
                        {   // 差異が有る場合
                            // 作業実績テーブルへの更新を行う
                            DbContext.VehicleWorkStatus.UpdeteWorkJiSeki(ck.KaisyaCd, ck.TenpoCd, info.CdVcl, workStatus, info.DtKosin);

                            m_UpdateCdRttList.Add(info.CdRtt);

                            // 更新対象を出力する
                            Log.Trace(string.Format("*** 作業実績登録 更新 *** CD_RTT:{0}", info.CdRtt));
                        }
                    }
                }

                // 更新件数を出力する
                Log.Trace(string.Format("*** 作業実績登録 更新件数 *** COUNT={0}", m_UpdateCdRttList.Count()));
            }
            else
            {
                // 更新件数を出力する
                Log.Trace(string.Format("作業実績登録 更新件数=[0]"));
            }
        }

        /// <summary>
        /// 作業実績変更ﾁｪｯｸ
        /// </summary>
        /// <param name="checkDTO"></param>
        /// <return> true：変更有 false：変更無 </return>
        private bool CheckChangedWorkStatus(WorkStatusDTO checkDTO, ref string workStatus)
        {
            bool checkResult = false;

            // SMB作業実績を基におもてなしのｽﾃｰﾀｽと変更比較
            switch (checkDTO.CdJissekiStatus)
            {
                case L3Constant.DB_SMB.CD_JISEKIST.MINYUUKO:    // 未入庫
                case L3Constant.DB_SMB.CD_JISEKIST.MIRAITEN:    // 未入庫（未来店）
                case L3Constant.DB_SMB.CD_JISEKIST.KARIOKI:     // 仮置き
                case L3Constant.DB_SMB.CD_JISEKIST.IKAN:        // 移管
                case L3Constant.DB_SMB.CD_JISEKIST.GAICHU:      // 外注
                case L3Constant.DB_SMB.CD_JISEKIST.HIKITORICHU: // 引取中

                    // おもてなしのｽﾃｰﾀｽが整備待ち以外の場合、変更有とする
                    checkResult = checkDTO.CdWorkStatus != L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT ? true : false;
                    workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT;
                    break;

                case L3Constant.DB_SMB.CD_JISEKIST.SAGYOMACHI:  // 作業待ち
                    if (String.IsNullOrEmpty(checkDTO.DtChudan))
                    {   // 中断の実績無しの場合

                        // おもてなしのｽﾃｰﾀｽが整備待ち以外の場合、変更有とする
                        checkResult = checkDTO.CdWorkStatus != L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT ? true : false;
                        workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT;
                    }
                    else
                    {   // 中断による作業待ちの場合
                        // おもてなしのｽﾃｰﾀｽが整備中以外の場合、変更有とする
                        checkResult = checkDTO.CdWorkStatus != L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN ? true : false;
                        workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN;
                    }
                    break;

                case L3Constant.DB_SMB.CD_JISEKIST.SAGYOCHU:    // 作業中
                case L3Constant.DB_SMB.CD_JISEKIST.CHUDAN:      // 中断中

                    // おもてなしのｽﾃｰﾀｽが整備中以外の場合、変更有とする
                    checkResult = checkDTO.CdWorkStatus != L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN ? true : false;
                    workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN;
                    break;

                case L3Constant.DB_SMB.CD_JISEKIST.SENSYAMACHI: // 洗車待ち
                case L3Constant.DB_SMB.CD_JISEKIST.SENSYACHU:   // 洗車中
                case L3Constant.DB_SMB.CD_JISEKIST.SEISANMACHI: // 精算待ち
                case L3Constant.DB_SMB.CD_JISEKIST.NOUSYAMACHI: // 納車待ち
                case L3Constant.DB_SMB.CD_JISEKIST.NOUSYACHU:   // 納車中
                case L3Constant.DB_SMB.CD_JISEKIST.KANRYO:      // 完了

                    if (checkDTO.KbKoutei == L3Constant.DB_SMB.KBN_KOTEI.LAST_SAGYO)
                    {   // 工程区分が最終作業の場合
                        // おもてなしのｽﾃｰﾀｽが整備完了以外の場合、変更有とする
                        checkResult = checkDTO.CdWorkStatus != L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE ? true : false;
                        workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE;
                    }
                    else if (checkDTO.KbKoutei == L3Constant.DB_SMB.KBN_KOTEI.NORMAL_SAGYO)
                    {   // 工程区分が通常作業の場合 
                        // おもてなしのｽﾃｰﾀｽが整備中以外の場合、変更有とする
                        checkResult = checkDTO.CdWorkStatus != L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN ? true : false;
                        workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN;
                    }
                    break;

                default:
                    break;
            }

            // チェック結果を出力する
            Log.Trace(string.Format("CheckChangedWorkStatus End. checkResult:{0}, workStatus:{1}", checkResult.ToString() , workStatus));

            return checkResult;
        }

        /// <summary>
        /// 最新更新日時更新処理
        /// </summary>
        private void UpdateLastUpdateDate(CommonKey ck)
        {
            // ストール予約明細変更分を取得する
            DbContext.VehicleWorkStatus.UpdateLastUpdate(ck.KaisyaCd, ck.TenpoCd, 1, m_DtLastUpdateSMB);
        }


        /// <summary>
        /// 作業状況登録メイン関数
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int SetWorkStatus(CommonKey ck, string fromDate)
        {
            var watch = Stopwatch.StartNew();
            this.m_FromDate = fromDate;

            // 最新更新日時日時を取得する
            this.GetLastUpdateDate(ck);

            // 作業完了予定日時更新処理
            //this.UpdateChangedWorkEnd(ck);

            // 作業実績更新処理
            this.UpdateWorkStatus(ck);

            // SMBの更新日時に変更が有無判定
            if (m_DtLastUpdate < m_DtLastUpdateSMB)
            {   // SMBの更新日時に変更が有る場合

                // 最新更新日時を更新する
                this.UpdateLastUpdateDate(ck);
            }

            return ReturnCode.SUCCESS;
        }


        /// <summary>
        /// 作業状況登録メイン関数
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public List<string> GetUpdateCdRttList()
        {
            List<string> l = new List<string>(m_UpdateCdRttList);
            l.Sort();
            string[] data_fix = l.Distinct().ToArray();

            m_UpdateCdRttList.Clear();
            m_UpdateCdRttList.AddRange(data_fix);

            return m_UpdateCdRttList;
        }
        #endregion

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "機能ID:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }
        #endregion
    }
}
