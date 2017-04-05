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

        private readonly string TEITYA_HUYO = "1";


        // 警告通知
        List<MC9L30340Model> m_TeityaList;
        List<MC9L30340Model> m_DelayList;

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
            m_DelayList = new List<MC9L30340Model>();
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
                        MjTANameAW = info.MjTANameAW != null ? info.MjTANameAW : "",
                        CdTableNo = info.CdTableNo != null ? info.CdTableNo : "",
                        DtNTeicya = info.DtNTeicya != null ? info.DtNTeicya : "",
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

            try
            {
                // 警告対象取得
                List<MC9L30340DTO> warningList = DbContext.NoticeWorkWarning.SelectWarning(commonParam.cdKaisya, commonParam.cdTenpo);

                // 再呈茶対象抽出
                List<MC9L30340DTO> teityaList = warningList.Where(warning => Util.ConvDbDate(warning.DdSagyoEnd, warning.TmSagyoEnd) < DateTime.Now &&
                                                                                             warning.KbTeicyaHuyo == TEITYA_HUYO).ToList();

                // 作業遅延対象抽出
                List<MC9L30340DTO> delayList = warningList.Where(warning => Util.ConvDbDate(warning.DdSagyoEnd, warning.TmSagyoEnd) < DateTime.Now &&
                                                                                            warning.KbTienHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU && 
                                                                                            warning.KbKanryoHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU).ToList();

                m_TeityaList = ConvertDtoToModel(teityaList);
                m_DelayList = ConvertDtoToModel(delayList);
            }
            catch(Exception e)
            {
                string a = e.Message;
            }

            return ReturnCode.SUCCESS;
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
        /// 呈茶警告一覧
        /// </summary>
        /// <returns>終了コード</returns>
        public List<MC9L30340Model> GetDelayList()
        {
            return m_DelayList;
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
