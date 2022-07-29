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
                    // 取得した更新対象情報の内、納車区分が「待ち」の情報は
                    // 来店予定日の中で最大の作業完了予定時間を持つ情報に絞込み、
                    // 完了予定更新対象情報として取得する
                    List<ChangedWorkEndDateDTO> filterdWorkEndDateTime = new List<ChangedWorkEndDateDTO>();
                    var groupedDTO = workEndDateTime.GroupBy((smb => new { smb.noYoyakuID, smb.KbNousya, smb.DtRaitenYotei }));

                    foreach (var group in groupedDTO)
                    {
                        if (group.Key.KbNousya == L3Constant.DB_SMB.KBN_NOUSYA.WAIT)
                        {
                            // 納車区分が「待ち」なら完了予定時間が最も大きいレコードを抽出してリストに追加
                            ChangedWorkEndDateDTO lastWork = group.OrderByDescending(item => item.TmWorkEnd).FirstOrDefault();
                            filterdWorkEndDateTime.Add(lastWork);
                        }
                        else
                        {
                            // 納車区分が「待ち」以外なら最終作業のデータを絞込み後のリストに追加
                            foreach (ChangedWorkEndDateDTO item in group)
                            {
                                if (item.KbKoutei == L3Constant.DB_SMB.KBN_KOTEI.LAST_SAGYO)
                                {
                                    filterdWorkEndDateTime.Add(item);

                                }
                            }
                        }
                    }

                    // コレクションを結合する
                    List<WorkEndDateModel> workEndModel
                                           = (List<WorkEndDateModel>)filterdWorkEndDateTime.Join(m_WorkStatusOmotenashiList,
                                                                                          smb => new { CdSmbYoyaku = smb.noYoyakuID, DtRaitenYotei = smb.DtRaitenYotei },
                                                                                          omotenashi => new { CdSmbYoyaku = omotenashi.CdSMBYoyaku, DtRaitenYotei = omotenashi.DtYoyaku },
                                                                                          (smb, omotenashi) => new WorkEndDateModel()
                                                                                          {
                                                                                              CdRtt = omotenashi.CdRtt,
                                                                                              DdWorkEnd = omotenashi.DdSagyoEnd,
                                                                                              TmWorkEnd = omotenashi.TmSagyoEnd,
                                                                                              DdWorkEndSMB = smb.DdWorkEnd,
                                                                                              TmWorkEndSMB = smb.TmWorkEnd,
                                                                                              DtKosin = smb.DtKosin,
                                                                                              DtUketsike = omotenashi.DtUketsike,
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

                    // SMB予約コード、来店予定でグループ化
                    List<JudgedWorkStatusModel> judgedWorkStatusList = convertJudgedWorkStatusList(workStatusSMBList);

                    // コレクションを結合する
                    workStatusModelList = (List<WorkStatusModel>)judgedWorkStatusList.Join(m_WorkStatusOmotenashiList,
                                                                                      judged => new { noYoyakuID = judged.noYoyakuID, dtRaitenyoti = judged.DtRaitenYotei },
                                                                                      omotenashi => new { noYoyakuID = omotenashi.CdSMBYoyaku, dtRaitenyoti = omotenashi.DtYoyaku },
                                                                                      (judged, omotenashi) => new WorkStatusModel()
                                                                                      {
                                                                                          CdRtt = omotenashi.CdRtt,
                                                                                          CdVcl = omotenashi.CdVcl,
                                                                                          CdSttsWorkUpd = judged.CdSttsWork,
                                                                                          CdSttsWorkCurrent = omotenashi.CdSttsWork,
                                                                                          CdMaintStatUpd = judged.CdMaintStat,
                                                                                          CdMaintStatCurrent = omotenashi.CdMaintStat,
                                                                                          DtJisekiStUpd = judged.DtJisekiSt,
                                                                                          DtJisekiStCurrent = omotenashi.DtMaintSt,
                                                                                          DtJisekiEndUpd = judged.DtJisekiEnd,
                                                                                          DtJisekiEndCurrent = omotenashi.DtMaintEd,
                                                                                          DtUketsike = omotenashi.DtUketsike,
                                                                                          DtKosin = judged.DtKosin

                                                                                      }).Where(x => m_DtLastUpdate <= x.DtUketsike || m_DtLastUpdate <= x.DtKosin).ToList();
                    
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
            // おもてなしのｽﾃｰﾀｽとSMBのｽﾃｰﾀｽに差異有無判定を行う
            bool isUpdate = CheckChangedWorkStatus(info);

            string workStatus = string.Empty;
            if (isUpdate)
            {   
                // 作業実績テーブルへの更新を行う
                DbContext.VehicleWorkStatus.UpdeteWorkJiSeki(ck.KaisyaCd, info.CdVcl,info.DtJisekiStUpd,info.DtJisekiEndUpd,info.CdMaintStatUpd,info.CdSttsWorkUpd);
                m_UpdateCdRttList.Add(info.CdRtt);
            }
        }

        
        /// <summary>
        /// 更新対象の作業実績情報(SMB)を登録用作業実績情報に変換
        /// </summary>
        /// <param name="workStatusSMBList"></param>
        /// <return></return>
        private List<JudgedWorkStatusModel> convertJudgedWorkStatusList(List<WorkStatusSMBDTO> workStatusSMBList){
            
            List<JudgedWorkStatusModel> judgedWorkStatusList = new List<JudgedWorkStatusModel>();

            // 来店予定日単位のSMB予約となるようにグループ化する
            var groupedDTO = workStatusSMBList.GroupBy((smb => new { noYoyakuID = smb.noYoyakuID, DtRaitenYotei = smb.DtRaitenYotei }));
                   
            // グループ毎に登録用情報を作成
            foreach (var group in groupedDTO)
            {
                // 登録用情報DTO
                JudgedWorkStatusModel judgedStatus = new JudgedWorkStatusModel();

                // グループ内の作業実績ステータスを全て取得する
                var cdStatusList = group.Select(item => item.CdJissekiStatus).Distinct();

                // おもてなし登録用作業ステータスの判定
                judgedStatus.CdSttsWork = judgeWorkStatus(cdStatusList);

                // おもてなし登録用整備ステータスの判定とセット
                judgedStatus.CdMaintStat = judgeMaintenanceStatus(judgedStatus.CdSttsWork);

                // 開始実績が最も小さいレコードを抽出してセット
                WorkStatusSMBDTO minDtJisekiStDto = group.OrderBy(item => !item.DtJisekiSt.HasValue)
                                                         .ThenBy(item => item.DtJisekiSt)
                                                         .FirstOrDefault();
                judgedStatus.DtJisekiSt = minDtJisekiStDto.DtJisekiSt;
                
                // 同日内で全て完了している場合のみ整備終了の実績日時を登録する為、
                // 事前にNULLの終了実績をもっているかチェックする
                var maxJisekiDtoList = group.GroupBy(
                    (smb => smb.CdYoykMsai),
                    (k,v) => v.OrderByDescending(o => o.NoJiseki).FirstOrDefault()
                );
                var hasNullDtJisekiEnDto = maxJisekiDtoList.Where(item => item.DtJisekiEnd == null);
                if (hasNullDtJisekiEnDto.Count() > 0)
                {
                    judgedStatus.DtJisekiEnd = null;
                }
                else
                {
                    var hasChudanDto = maxJisekiDtoList.Where(item => item.DtChudan != null);
                    if (hasChudanDto.Count() > 0)
                    {
                        judgedStatus.DtJisekiEnd = null;
                    }
                    else
                    {
                        // 終了実績が最も大きいレコードを抽出
                        WorkStatusSMBDTO maxDtJisekiEnDto = maxJisekiDtoList.OrderByDescending(item => item.DtJisekiEnd).FirstOrDefault();
                        judgedStatus.DtJisekiEnd = maxDtJisekiEnDto.DtJisekiEnd;
                    }
                }
                
                // その他の基本項目を抽出してセット
                judgedStatus.noYoyakuID = group.Key.noYoyakuID;
                judgedStatus.DtRaitenYotei = group.Key.DtRaitenYotei;
                judgedStatus.DtKosin = group.Select(item => item.DtKosin).Max();

                // 返却リストに格納
                judgedWorkStatusList.Add(judgedStatus);

            }

            return judgedWorkStatusList;
        }
        
        /// <summary>
        /// おもてなし登録様作業ステータスの判定
        /// </summary>
        /// <param name="cdStatusList"></param>
        /// <return>作業ステータスコード</return>
        private string judgeWorkStatus(IEnumerable<string> cdStatusList)
        {
            string workStatus = "";

            // おもてなし登録用の作業ステータスを判定する為のフラグ
            bool isWaiting = false;
            bool isWorking = false;
            bool isStop = false;
            bool isComplete = false;

            // 作業実績ステータスに応じた作業状況を判定する
            foreach (string cdStatus in cdStatusList)
            {

                switch (cdStatus)
                {
                    case L3Constant.DB_SMB.CD_JISEKIST.MINYUUKO:
                    case L3Constant.DB_SMB.CD_JISEKIST.MIRAITEN:
                    case L3Constant.DB_SMB.CD_JISEKIST.KARIOKI:
                    case L3Constant.DB_SMB.CD_JISEKIST.IKAN:
                    case L3Constant.DB_SMB.CD_JISEKIST.GAICHU:
                    case L3Constant.DB_SMB.CD_JISEKIST.HIKITORICHU:
                    case L3Constant.DB_SMB.CD_JISEKIST.SAGYOMACHI:
                        isWaiting = true;
                        break;
                    case L3Constant.DB_SMB.CD_JISEKIST.SAGYOCHU:
                        isWorking = true;
                        break;
                    case L3Constant.DB_SMB.CD_JISEKIST.CHUDAN:
                        isStop = true;
                        break;
                    case L3Constant.DB_SMB.CD_JISEKIST.SENSYAMACHI:
                    case L3Constant.DB_SMB.CD_JISEKIST.SENSYACHU:
                    case L3Constant.DB_SMB.CD_JISEKIST.SEISANMACHI:
                    case L3Constant.DB_SMB.CD_JISEKIST.NOUSYAMACHI:
                    case L3Constant.DB_SMB.CD_JISEKIST.NOUSYACHU:
                    case L3Constant.DB_SMB.CD_JISEKIST.KANRYO:
                        isComplete = true;
                        break;

                }
            }

            // おもてなし登録用整備ステータスの判定とセット
            if (isWaiting && !isWorking && !isStop && !isComplete)
            {
                // 全て作業待ちの場合
                workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT;
            }
            else if (!isWaiting && !isWorking && !isStop && isComplete)
            {
                // 全て作業完了の場合
                workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE;
            }
            else
            {
                // 混在している場合
                workStatus = L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN;
            }

            return workStatus;
        }
        
        /// <summary>
        /// おもてなし登録用整備ステータスの判定
        /// </summary>
        /// <param name="cdSttsWork"></param>
        /// <return>整備ステータスコード</return>
        private string judgeMaintenanceStatus(string cdSttsWork)
        {
            string maintStatus = L3Constant.DB.CD_MAINTSTAT.WAIT;

            // おもてなし登録用整備ステータスの判定とセット
            switch (cdSttsWork)
            {
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT:
                    maintStatus = L3Constant.DB.CD_MAINTSTAT.WAIT;
                    break;
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN:
                    maintStatus = L3Constant.DB.CD_MAINTSTAT.WORKING;
                    break;
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE:
                    maintStatus = L3Constant.DB.CD_MAINTSTAT.COMPLETE;
                    break;
            }

            return maintStatus;
        }


        /// <summary>
        /// 作業実績変更チェック
        /// </summary>
        /// <param name="workStatus"></param>
        /// <return> true：変更有 false：変更無 </return>
        private bool CheckChangedWorkStatus(WorkStatusModel workStatus)
        {
            bool checkResult = false;

            if (workStatus.CdSttsWorkUpd != workStatus.CdSttsWorkCurrent
               || workStatus.CdMaintStatUpd != workStatus.CdMaintStatCurrent
               || workStatus.DtJisekiStUpd != workStatus.DtJisekiStCurrent
               || workStatus.DtJisekiEndUpd != workStatus.DtJisekiEndCurrent)
            {
                checkResult  =  true;
            }

            
            // チェック結果を出力する
            Log.Trace(string.Format("CheckChangedWorkStatus End. checkResult:{0}", checkResult.ToString()));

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
