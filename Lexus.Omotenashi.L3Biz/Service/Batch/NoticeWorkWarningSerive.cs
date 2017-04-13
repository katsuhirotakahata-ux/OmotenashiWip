using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models;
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
        private INoticeWorkWarningSerive _NoticeWorkWarning = null;
        public INoticeWorkWarningSerive NoticeWorkWarning
        {
            get { return _NoticeWorkWarning ?? (_NoticeWorkWarning = new NoticeWorkWarningSerive(this)); }
        }
    }
    #endregion

    #region 引数クラス
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class NoticeWorkWarningSerive : BaseService<L3ServiceContext, L3DbAccessContext>, INoticeWorkWarningSerive
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30340";

        private readonly string TEITYA_HITSUYO = "1";


        // 警告通知
        List<MC9L30340Model> m_TeityaList;
        List<MC9L30340Model> m_WorkTienList;
        List<MC9L30340Model> m_WorkCompList;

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
        public NoticeWorkWarningSerive(L3ServiceContext context)
            : base(context)
        {
            m_TeityaList = new List<MC9L30340Model>();
            m_WorkTienList = new List<MC9L30340Model>();
            m_WorkCompList = new List<MC9L30340Model>();
        }
        #endregion

        #region メソッド


        private List<MC9L30340Model> ConvertDtoToModel(List<MC9L30340DTO> dtoList)
        {
            List<MC9L30340Model> modelList = null;

            if (dtoList != null)
            {
                modelList = new List<MC9L30340Model>();

                // リクエストの件数だけ結果をセットする
                foreach (MC9L30340DTO info in dtoList)
                {
                    modelList.Add(new MC9L30340Model()
                    {
                        CdKaisya = info.CdKaisya != null ? info.CdKaisya : "",
                        CdTenpo = info.CdTenpo != null ? info.CdTenpo : "",
                        CdRtt = info.CdRtt,
                        CdVcl = info.CdVcl,
                        CdCstmr = info.CdCstmr,
                        KnSiyoSei = info.KnSiyoSei != null ? info.KnSiyoSei : "",
                        KnSiyoMei = info.KnSiyoMei != null ? info.KnSiyoMei : "",
                        KjSiyoM = info.KjSiyoM != null ? info.KjSiyoM : "",
                        MjSyasyu = info.MjSyasyu != null ? info.MjSyasyu : "",
                        NoNoSeiri = info.NoNoSeiri != null ? info.NoNoSeiri : "",
                        MjUMokuteki = info.MjUMokuteki != null ? info.MjUMokuteki : "",
                        KjTanSCMei = info.KjTanSCMei != null ? info.KjTanSCMei : "",
                        DdSagyoEnd = info.DdSagyoEnd != null ? info.DdSagyoEnd : "",
                        TmSagyoEnd = info.TmSagyoEnd != null ? info.TmSagyoEnd : "",
                        CdTArea = info.CdTArea != null ? info.CdTArea : "",
                        KbTArea = info.KbTArea != null ? info.KbTArea : "",
                        CdSttsWork = info.CdSttsWork != null ? info.CdSttsWork : "",
                        MjTANameAW = info.MjTANameAW != null ? info.MjTANameAW : "",
                        CdTableNo = info.CdTableNo != null ? info.CdTableNo : "",
                        DtNTeicya = info.DtNTeicya != null ? info.DtNTeicya : null,
                        KbTeicyaHuyo = info.KbTeicyaHuyo != null ? info.KbTeicyaHuyo : "",
                        KbTienHokoku = info.KbTienHokoku != null ? info.KbTienHokoku : "",
                        KbKanryoHokoku = info.KbKanryoHokoku != null ? info.KbKanryoHokoku : "",
                    });
                }
            }

            return modelList;
        }

        /// <summary>
        /// 作業警告通知メイン関数
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int Notice(CommonParameter commonParam)
        {
            var watch = Stopwatch.StartNew();

            // 警告対象取得
            List<MC9L30340DTO> warningList = DbContext.NoticeWorkWarning.SelectWarning(commonParam.cdKaisya, commonParam.cdTenpo);

            if (warningList == null) return ReturnCode.SUCCESS;

            // 再呈茶対象抽出
            List<MC9L30340DTO> teityaList = warningList.Where(warning => warning.DtNTeicya < DateTime.Now &&                                                        // 再呈茶日時が現在日時より過去日時
                                                                         warning.FlgTSiji == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&                          // 再呈茶通知が未実施
                                                                         warning.KbTeicyaHuyo == TEITYA_HITSUYO &&                                                  // 再呈茶が必要
                                                                         (warning.KbTArea == L3Constant.DB.KB_TAREA.TENPO_AREA ||                                   // 店内エリア区分が店内エリア
                                                                          warning.KbTArea == L3Constant.DB.KB_TAREA.ENTRANCE ||                                     // 店内エリア区分が入口
                                                                          warning.KbTArea == L3Constant.DB.KB_TAREA.RECEPTION_COUNTER)).ToList();                   // 店内エリア区分が受付カウンタ

            foreach (MC9L30340DTO data in teityaList) 
            {
                DbContext.NoticeWorkWarning.UpdateNoticedTeicyaFlg(data, DateTime.Now);
            }


            // 作業完了対象抽出
            List<MC9L30340DTO> workCompList = warningList.Where(warning => Util.ConvDbDate(warning.DdSagyoEnd, warning.TmSagyoEnd) < DateTime.Now &&                // 作業完了日時が現在日付より過去日
                                                                                           warning.FlgWCompph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&      // 作業完了通知が未実施
                                                                                           IsWorkComped(warning) == true &&                                         // 作業完了している
                                                                                           warning.KbKanryoHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU).ToList();  // 作業完了報告が未実施
            foreach (MC9L30340DTO data in workCompList) 
            {
                // リスト件数分、更新処理を行う
                if (DbContext.NoticeWorkWarning.ExistsWorkHoukokuOtai(data.CdKaisya, data.CdTenpo, data.CdRtt.ToString()))    // 作業報告実績のデータ存在チェック
                {
                    // リスト件数分、更新処理を行う
                    DbContext.NoticeWorkWarning.UpdateNoticedWorkFlg(data, DateTime.Now, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP);
                }
                else
                {

                }
            }


            // 作業遅延対象抽出
            List<MC9L30340DTO> workTienList = warningList.Where(warning => Util.ConvDbDate(warning.DdSagyoEnd, warning.TmSagyoEnd) < DateTime.Now &&                // 作業完了日時が現在日付より過去
                                                                                           warning.FlgWDelayph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&     // 作業遅延通知が未実施
                                                                                           IsCheckWorkComped(warning) == true &&                                    // 作業報告対象で有る
                                                                                           IsWorkComped(warning) == false &&                                        // 作業完了していない
                                                                                           warning.KbTienHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU).ToList();    // 作業遅延報告が未実施

            foreach (MC9L30340DTO data in workTienList)
            {
                // リスト件数分、更新処理を行う
                if (DbContext.NoticeWorkWarning.ExistsWorkHoukokuOtai(data.CdKaisya, data.CdTenpo, data.CdRtt.ToString()))    // 作業報告実績のデータ存在チェック
                {
                    // リスト件数分、更新処理を行う
                    DbContext.NoticeWorkWarning.UpdateNoticedWorkFlg(data, DateTime.Now, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY);
                }
                else
                {

                }
            }

            m_TeityaList   = ConvertDtoToModel(teityaList);
            m_WorkTienList = ConvertDtoToModel(workTienList);
            m_WorkCompList = ConvertDtoToModel(workCompList);

            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 作業完了取得
        /// </summary>
        /// <param name="checkData"></param>
        /// <returns>true:作業完了  false:作業未完了</returns>
        private bool IsWorkComped(MC9L30340DTO checkData) 
        {
            bool isWorkComped = false;

            if(checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH && 
               checkData.CdSttsWork == L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE)
            {
                // 来店目的が「洗車」かつ作業ステータスが「拭上完了」 
                isWorkComped = true;
            }
            else if(checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE && 
                    checkData.CdSttsWork == L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE)
            {
                // 来店目的が「サービス」かつ作業ステータスが「整備完了」
                isWorkComped = true;
            }
            else if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT && 
                     checkData.CdSttsWork == L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE)
            {
                // 来店目的が「サービス飛込み」かつ作業ステータスが「整備完了」
                isWorkComped = true;
            }

            return isWorkComped;
        }

        /// <summary>
        /// 作業報告対象チェック
        /// </summary>
        /// <param name="checkData"></param>
        /// <returns>true:作業完了有  false:作業完了無</returns>
        private bool IsCheckWorkComped(MC9L30340DTO checkData)
        {
            bool isCheckWorkComped = false;

            if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
            {
                // 来店目的が「洗車」
                isCheckWorkComped = true;
            }
            else if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                // 来店目的が「サービス」
                isCheckWorkComped = true;
            }
            else if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT)
            {
                // 来店目的が「サービス飛込み」
                isCheckWorkComped = true;
            }

            return isCheckWorkComped;
        }


        /// <summary>
        /// 呈茶警告一覧
        /// </summary>
        /// <returns>終了コード</returns>
        public List<MC9L30340Model> GetTeityaList()
        {
            return m_TeityaList;
        }

        /// <summary>
        /// 作業完了一覧
        /// </summary>
        /// <returns>終了コード</returns>
        public List<MC9L30340Model> GetWorkCompList()
        {
            return m_WorkCompList;
        }

        /// <summary>
        /// 作業遅延一覧
        /// </summary>
        /// <returns>終了コード</returns>
        public List<MC9L30340Model> GetWorkTienList()
        {
            return m_WorkTienList;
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
