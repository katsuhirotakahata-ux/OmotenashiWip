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
        #region メンバ変数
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

        // 在店車両（来店目的：サービス）
        List<InStoreVehicleDTO> m_WorkStatusOmotenashiList;

        // SMB予約ID
        List<string> m_CdSMBYoyakuList;

        // 来店通知IDリスト
        private List<string> m_UpdateCdRttList;
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWorkStatusSerive(L3ServiceContext context)
            : base(context)
        {
            // 在店車両（来店目的：サービス）
            m_WorkStatusOmotenashiList = null;

            // SMB予約ID
            m_CdSMBYoyakuList = new List<string>();

            // 更新車両の来店通知ID（通知用）
            m_UpdateCdRttList = new List<string>();

            // 取得期間
            m_FromDate = "";
        }
        #endregion

        #region メソッド

        #region 最終更新日時取得・更新
        /// <summary>
        /// 最終更新日時設定処理
        /// </summary>
        /// <param name="setDateTime">設定値</param>
        /// <returns></returns>
        public void SetLastUpdateDate(DateTime setDateTime) 
        {
            m_DtLastUpdate = setDateTime;
        }

        /// <summary>
        /// 取得期間設定
        /// </summary>
        /// <param name="setDateTime">設定値</param>
        /// <returns></returns>
        public void SetFromDate(string setFromDate)
        {
            m_FromDate = setFromDate;
        }
        
        /// <summary>
        /// 最終更新日時取得処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public void GetLastUpdateDate(CommonKey ck)
        {
            // おもてなしシステムで保持している最新更新日時を取得する
            RenkeiDTO renkeiDTO = DbContext.VehicleWorkStatus.GetLastestUpdate(ck.KaisyaCd, ck.TenpoCd, 1);
            if (renkeiDTO != null && renkeiDTO.DtLastUpdate != null)
            {
                // 最新更新日時を設定する
                m_DtLastUpdate = (DateTime)renkeiDTO.DtLastUpdate;
            }
            else 
            {   // 取得に失敗した場合
                // 現在日時 - 1日を基準に取得を行う
                m_DtLastUpdate = DateTime.Today.AddDays(-1);
                Log.Trace(string.Format(" *** GetLastestUpdate 取得失敗 ***"));
            }

            // ログを出力する
            Log.Trace(string.Format("GetLastUpdateDate End. m_DtLastUpdate{0}", m_DtLastUpdate));

            return ;
        }


        /// <summary>
        /// 最新更新日時更新処理
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>終了コード</returns>
        public void UpdateLastUpdateDate(CommonKey ck)
        {
            // SMBの更新日時に変更が有無判定
            if (m_DtLastUpdate < m_DtLastUpdateSMB)
            {   // SMBの更新日時に変更が有る場合

                // ログを出力する
                Log.Trace(string.Format("*** SMB作業更新日時 更新*** m_DtLastUpdateSMB{0}", m_DtLastUpdateSMB));

                // 最新更新日時を更新する
                DbContext.VehicleWorkStatus.UpdateLastUpdate(ck.KaisyaCd, ck.TenpoCd, 1, m_DtLastUpdateSMB);
            }
        }

        #endregion  

        #region 作業完了予定日時取得・更新
        /// <summary>
        /// 作業完了予定日時更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<WorkEndDateModel> GetChangedWorkEnd(CommonKey ck) 
        {
            List<WorkEndDateModel> changedWorkEndModel = null;

            // 変更件数が0件の場合
            if (0 < m_CdSMBYoyakuList.Count)
            {
                // 作業完了予定日時取得(SMB)
                List<ChangedWorkEndDateDTO> workEndDateTime = DbContext.VehicleWorkStatus.GetWorkEndDateTime(ck.KaisyaCd, ck.TenpoCd, m_CdSMBYoyakuList);
#if false
                workEndDateTime = new List<ChangedWorkEndDateDTO>();
                workEndDateTime.Add(new ChangedWorkEndDateDTO() 
                {
                    noYoyakuID = "60969",
                    DdWorkEnd = "20170629",
                    TmWorkEnd = "1540"
                });
                workEndDateTime.Add(new ChangedWorkEndDateDTO()
                {
                    noYoyakuID = "85823",
                    DdWorkEnd = "20170629",
                    TmWorkEnd = "1420"
                });
#endif
                if (workEndDateTime != null)
                {
                    // コレクションを結合する
                    List<WorkEndDateModel> workEndModel
                                           = (List<WorkEndDateModel>)workEndDateTime.Join(m_WorkStatusOmotenashiList,
                                                                                          smb => smb.noYoyakuID,
                                                                                          omotenashi => omotenashi.CdSMBYoyaku,
                                                                                          (smb, omotenashi) => new WorkEndDateModel()
                                                                                          {
                                                                                              CdRtt        = omotenashi.CdRtt,
                                                                                              DdWorkEnd    = omotenashi.DdSagyoEnd,
                                                                                              TmWorkEnd    = omotenashi.TmSagyoEnd,
                                                                                              DdWorkEndSMB = smb.DdWorkEnd,
                                                                                              TmWorkEndSMB = smb.TmWorkEnd,
                                                                                              DtKosin      = smb.DtKosin,
                                                                                              DtUketsike   = omotenashi.DtUketsike,
                                                                                          }).Where(x => m_DtLastUpdate <= x.DtUketsike || m_DtLastUpdate <= x.DtKosin).ToList();
                    // 作業完了年月日・時間に差分が有る車両を取得する
                    changedWorkEndModel = workEndModel.Where(data => data.DdWorkEnd != data.DdWorkEndSMB ||
                                                                     data.TmWorkEnd != data.TmWorkEndSMB).ToList();
                }
            }

            return changedWorkEndModel;
        }

        /// <summary>
        /// 作業完了予定日時更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public void UpdateChangedWorkEnd(WorkEndDateModel info)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 作業完了予定日時の更新
            context.NotifyVisitInfomationService.UpdateWorkEndDateTime(decimal.Parse(info.CdRtt), null, null, info.DdWorkEndSMB, info.TmWorkEndSMB);

            m_UpdateCdRttList.Add(info.CdRtt);

        }
        #endregion

        #region 在店車両情報取得
        /// <summary>
        /// 在店車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public void GetInStoreVehicle(CommonKey ck)
        {
            // サービス在店車両の取得
            List<InStoreVehicleDTO> workStatusOmotenashiList = DbContext.VehicleWorkStatus.GetInStoreVehicleList(ck.KaisyaCd, ck.TenpoCd, m_FromDate);

            // 変更件数が0件の場合
            if (workStatusOmotenashiList != null)
            {
                m_WorkStatusOmotenashiList = new List<InStoreVehicleDTO>(workStatusOmotenashiList);

                // SMBの予約IDを保持する
                m_CdSMBYoyakuList = m_WorkStatusOmotenashiList.Select(data => data.CdSMBYoyaku).ToList();
            }
        }
        #endregion

        #region 作業実績 取得・実績
        /// <summary>
        /// 作業実績確認対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<WorkStatusModel> GetChangedWorkStatus(CommonKey ck) 
        {
            List<WorkStatusModel> workStatusModelList = null;

            // 変更件数が0件の場合
            if (0 < m_CdSMBYoyakuList.Count)
            {
                // 表SMBから作業実績を取得する
                List<WorkStatusSMBDTO> workStatusSMBList = DbContext.VehicleWorkStatus.GetWorkStatusSMBList(ck.KaisyaCd, ck.TenpoCd, m_CdSMBYoyakuList);
#if false
                workStatusSMBList = new List<WorkStatusSMBDTO>();
                workStatusSMBList.Add(new WorkStatusSMBDTO()
                {
                    noYoyakuID = "60969",
                    CdJissekiStatus = "10",
                    KbKoutei = "0"
                });
                workStatusSMBList.Add(new WorkStatusSMBDTO()
                {
                    noYoyakuID = "85823",
                    CdJissekiStatus = "10",
                    KbKoutei = "0"
                });
#endif

                if (workStatusSMBList != null)
                {
                    // SMBの更新日時に変更が有無判定
                    if (m_DtLastUpdate < workStatusSMBList.Select(s => s.DtKosin).Max())
                    {   /* SMBの更新日時に変更が有る場合 */
                        // 最終更新日を更新する
                        m_DtLastUpdateSMB = workStatusSMBList.Select(s => s.DtKosin).Max();
                    }

                    // コレクションを結合する
                    List<WorkStatusDTO> workStatusDTOlList = (List<WorkStatusDTO>)workStatusSMBList.Join(m_WorkStatusOmotenashiList,
                                                                                      smb => smb.noYoyakuID,
                                                                                      omotenashi => omotenashi.CdSMBYoyaku,
                                                                                      (smb, omotenashi) => new WorkStatusDTO()
                                                                                      {
                                                                                          CdJissekiStatus = smb.CdJissekiStatus,
                                                                                          CdWorkStatus = omotenashi.CdSttsWork,
                                                                                          DtChudan = smb.DtChudan,
                                                                                          DtKosin = smb.DtKosin,
                                                                                          KbKoutei = smb.KbKoutei,
                                                                                          CdRtt = omotenashi.CdRtt,
                                                                                          CdVcl = omotenashi.CdVcl,
                                                                                          DtUketsike = omotenashi.DtUketsike

                                                                                      }).Where(x => m_DtLastUpdate <= x.DtUketsike || m_DtLastUpdate <= x.DtKosin).ToList();

                    // 変換
                    workStatusModelList = new List<WorkStatusModel>();
                    DbUtil.SetDTOListValueFromDTOList<WorkStatusModel, WorkStatusDTO>(workStatusModelList, workStatusDTOlList);

                    // 更新件数を出力する
                    Log.Trace(string.Format("*** 作業実績登録 更新件数 *** COUNT={0}", workStatusModelList.Count()));
                }
                else 
                {
                    // 更新件数を出力する
                    Log.Trace(string.Format("*** 作業実績登録 更新件数 *** COUNT=[0]"));
                }
            }
            else
            {
                // 更新件数を出力する
                Log.Trace(string.Format("作業実績登録 更新件数=[0]"));
            }

            return workStatusModelList;
        }


        /// <summary>
        /// 作業実績更新処理
        /// </summary>
        /// <param name="CommonKey">共通クラス</param>
        /// <param name="WorkStatusModel">更新する作業実績情報モデル</param>
        /// <returns></returns>
        public void UpdeteWorkJiSeki(CommonKey ck, WorkStatusModel info)
        {
            WorkStatusDTO workStatusDTO = new WorkStatusDTO();

            // 変換
            DbUtil.SetDTOValueFromDTO<WorkStatusDTO, WorkStatusModel>(workStatusDTO, info);

            // おもてなしのｽﾃｰﾀｽとSMBのｽﾃｰﾀｽに差異有無判定を行う
            string workStatus = string.Empty;
            if (this.CheckChangedWorkStatus(workStatusDTO, ref workStatus) == true)
            {   // 差異が有る場合

                // 作業実績テーブルへの更新を行う
                DbContext.VehicleWorkStatus.UpdeteWorkJiSeki(ck.KaisyaCd, ck.TenpoCd, info.CdVcl, workStatus, info.DtKosin);
                m_UpdateCdRttList.Add(info.CdRtt);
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
        #endregion

        #region 実績更新通知
        /// <summary>
        /// 作業実績変更対象の来店通知ID取得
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


        #region セルフ洗車対応

        /// <summary>
        /// 洗車中車両情報リスト取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>洗車中車両情報リスト</returns>
        public List<WashingCarInfoModel> GetWashingCarInfoList(CommonKey ck)
        {
            List<WashingCarInfoModel> WashingCarInfoModelList = new List<WashingCarInfoModel>();

            // 洗車中の車両を取得する。
            List<WashingCarInfoDTO> washingCarInfoDTOList = DbContext.VehicleWorkStatus.GetWashingCarInfoList(ck.KaisyaCd, ck.TenpoCd);
            //レコードが0件のときNullが返るので処理を行わない
            if (washingCarInfoDTOList != null)
            {
                DbUtil.SetDTOListValueFromDTOList<WashingCarInfoModel, WashingCarInfoDTO>(WashingCarInfoModelList, washingCarInfoDTOList);
            }

            return WashingCarInfoModelList;
        }

        /// <summary>
        /// 1台当たりにかかる時間（分）の取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="washminute">洗車時間（分）</param>
        /// <returns></returns>
        public int GetOneCarWashMinute(CommonKey ck, int washminute)
        {
            return DbContext.VehicleWorkStatus.GetOneCarWashMinute(ck.KaisyaCd, ck.TenpoCd, washminute);
        }

        #endregion




        #endregion
    }
}
