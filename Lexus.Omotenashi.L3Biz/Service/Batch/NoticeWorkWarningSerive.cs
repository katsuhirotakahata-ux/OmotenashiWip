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
using PushNotify = Lexus.Omotenashi.L3Biz.Common.PushNotify;
using System.Configuration;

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

        CommonParameter m_commonParam;

        // 警告通知
        List<MC9L30340Model> m_TeityaList;
        List<MC9L30340Model> m_WorkTienList;
        List<MC9L30340Model> m_WorkCompList;


        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public NoticeWorkWarningSerive(L3ServiceContext context)
            : base(context)
        {
            m_commonParam = new CommonParameter(FUNC_ID);
            m_TeityaList = new List<MC9L30340Model>();
            m_WorkTienList = new List<MC9L30340Model>();
            m_WorkCompList = new List<MC9L30340Model>();
        }
        #endregion

        #region 公開メソッド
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

            if (warningList == null)
            {
                Log.Info(string.Format("  ***** 警告通知０件 *****"));
                return ReturnCode.SUCCESS;
            }

            // 作業完了警告通知フラグ更新
            this.NoticeWorkComp(warningList);

            // 作業遅延警告通知フラグ更新
            this.NoticeWorkTien(warningList);

            // 再呈茶警告通知フラグ更新
            this.NoticeTeitya(warningList);

            // 作業完了警告通知
            this.SendWorkWaningWatch(commonParam, "1", m_WorkCompList);

            // 作業遅延警告通知
            this.SendWorkWaningWatch(commonParam, "2", m_WorkTienList);

            // 再呈茶警告通知
            this.SendWorkWaningWatch(commonParam, "3", m_TeityaList);

            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 再呈茶警告通知
        /// </summary>
        private void NoticeTeitya(List<MC9L30340DTO> warningList)
        {
            // 再呈茶対象抽出
            List<MC9L30340DTO> teityaList = warningList.Where(warning => warning.DtNTeicya < DateTime.Now &&                                                        // 再呈茶日時が現在日時より過去日時
                                                                         warning.FlgTSiji == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&                          // 再呈茶通知が未実施
                                                                         warning.KbTeicyaHuyo == TEITYA_HITSUYO &&                                                  // 再呈茶が必要
                                                                         warning.KbTArea == L3Constant.DB.KB_TAREA.TENPO_AREA).ToList();                            // 店内エリア区分が店内エリア

            foreach (MC9L30340DTO data in teityaList)
            {
                DbContext.NoticeWorkWarning.UpdateNoticedTeicyaFlg(data, DateTime.Now);

                this.OutputLog("*** 再呈茶フラグ更新 ***  UPDATE ", data);
            }

            m_TeityaList = ConvertDtoToModel(teityaList);
        }

        /// <summary>
        /// 作業完了警告通知
        /// </summary>
        private void NoticeWorkComp(List<MC9L30340DTO> warningList)
        {
            // 作業完了対象抽出
            List<MC9L30340DTO> workCompList = warningList.Where(warning => warning.FlgWCompph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&      // 作業完了通知が未実施
                                                                           IsWorkComped(warning) == true &&                                         // 作業完了している
                                                                           warning.KbKanryoHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU).ToList();  // 作業完了報告が未実施

            foreach (MC9L30340DTO data in workCompList)
            {
                // 作業報告実績のデータ存在チェック
                if (DbContext.NoticeWorkWarning.ExistsWorkHoukokuOtai(data.CdKaisya, data.CdTenpo, data.CdRtt.ToString()))
                {
                    // 作業報告実績を更新する
                    DbContext.NoticeWorkWarning.UpdateNoticedWorkFlg(data, DateTime.Now, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP);

                    this.OutputLog("*** 作業完了フラグ更新 ***  UPDATE ", data);
                }
                else
                {
                    // 作業報告実績を作成する
                    DbContext.NoticeWorkWarning.InsertWorkHoukoku(data, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP);

                    this.OutputLog("*** 作業完了フラグ更新 ***  INSERT ", data);
                }
            }

            m_WorkCompList = ConvertDtoToModel(workCompList);
        }

        /// <summary>
        /// 作業遅延警告通知
        /// </summary>
        private void NoticeWorkTien(List<MC9L30340DTO> warningList)
        {
            // 作業遅延対象抽出
            List<MC9L30340DTO> workTienList = warningList.Where(warning => Util.ConvDbDate(warning.DdSagyoEnd, warning.TmSagyoEnd) <= DateTime.Now &&               // 作業完了日時が現在日付より過去
                                                                                           warning.FlgWDelayph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&     // 作業遅延通知が未実施
                                                                                           IsCheckWorkComped(warning) == true &&                                    // 作業報告対象で有る
                                                                                           IsWorkComped(warning) == false &&                                        // 作業完了していない
                                                                                           warning.KbTienHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU).ToList();    // 作業遅延報告が未実施

            foreach (MC9L30340DTO data in workTienList)
            {
                // 作業報告実績のデータ存在チェック
                if (DbContext.NoticeWorkWarning.ExistsWorkHoukokuOtai(data.CdKaisya, data.CdTenpo, data.CdRtt.ToString()))
                {
                    // 作業報告実績を更新する
                    DbContext.NoticeWorkWarning.UpdateNoticedWorkFlg(data, DateTime.Now, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY);

                    this.OutputLog("*** 作業遅延フラグ更新 ***  UPDATE ", data);
                }
                else
                {
                    // 作業報告実績を作成する
                    DbContext.NoticeWorkWarning.InsertWorkHoukoku(data, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY);

                    this.OutputLog("*** 作業遅延フラグ更新 ***  INSERT ", data);
                }
            }

            m_WorkTienList = ConvertDtoToModel(workTienList);
        }

        /// <summary>
        /// プッシュ送信
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="parameters">パラメータ</param>
        private void SendPush(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null)
        {
            L0ServiceContext L0cont = new L0ServiceContext(FUNC_ID);

            L0cont.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd.PadRight(3, ' '), tutiCd, parameters);
            
        }


        /// <summary>
        /// 通知送信
        /// </summary>
        /// <param name="commonParam">共通クラス</param>
        /// <param name="kbnOtai">応対区分</param>
        /// <param name="sendData">送信データ</param>
        private void SendWorkWaningWatch(CommonParameter commonParam, string kbnOtai, List<MC9L30340Model> sendData) 
        {
            // パラメータ配列
            Dictionary<string, string> Parameter = new Dictionary<string, string>();

            //サービスコンテキスト生成
            L3ServiceContext l3ServiceContext = new L3ServiceContext(FUNC_ID);

            foreach (MC9L30340Model data in sendData) 
            {
                // 来店通知ID
                Parameter["TUTI"] = data.CdRtt.ToString();
                // 応対区分
                Parameter["OTAIKBN"] = kbnOtai;
                // 顧客ID
                Parameter["CUSTOMERID"] = data.CdCstmr.ToString();
                // チップNo
                Parameter["CHIPNO"] = data.NoRChip.ToString();
                // 警告日時
                Parameter["KEIKOKUJIKOKU"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff");
                // 顧客表示名称(ｶﾅ)
                Parameter["KANAMEI"] = data.KnSiyoSei+ data.KnSiyoMei;
                // 顧客表示名称(漢字)
                Parameter["KANJIMEI"] = data.KjSiyoM;
                // 様不要フラグ
                Parameter["FGSAMA"] = data.FlgNew;
                // 車種
                Parameter["SYASYU"] = data.MjSyasyu;
                // 車色
                Parameter["IRO"] = data.MjColor;
                // 登録番号
                Parameter["SYABAN"] = data.NoNoSeiri;
                Parameter["SYABAN"] = Parameter["SYABAN"].PadLeft(4, '0');
                //担当SCまたは店舗
                Parameter["TANTO"] = data.MjWTanto;
                //担当SCコード
                Parameter["TANTOCODE"] = data.CdStaff;
                //自店舗客フラグ
                Parameter["FGOWN"] = (data.CdStaffTen == data.CdTenpo ? "1" : "0");
                //来店目的
                Parameter["MOKUTEKI"] = data.MjUMokuteki;
                //作業完了時間
                Parameter["KANRYO"] = data.DdSagyoEnd + data.TmSagyoEnd;
                //店内エリアコード
                Parameter["AREA"] = data.CdTArea;
                //テーブルNO
                Parameter["TABLE"] = data.CdTableNo;
                //テーブルNO
                Parameter["TABLENAME"] = data.MjTableNo;
                // 画像URL
                if (!string.IsNullOrEmpty(data.MjSKaoImg))
                    Parameter["IMAGEURL"] = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW] + data.MjSKaoImg;
                // 前回呈茶内容
                Parameter["TEANAME"] = string.IsNullOrEmpty(data.MjDName2) ? data.MjDName : data.MjDName + "/" + data.MjDName2;
                // 前回呈茶時間
                DateTime dtTJisseki = new DateTime();
                if (data.DtTJisseki.HasValue) 
                {
                    dtTJisseki = (DateTime)data.DtTJisseki;
                }
                Parameter["TEADATE"] = data.DtTJisseki.HasValue ? dtTJisseki.ToString("yyyyMMddHHmm") : "";
                // お好み
                Parameter["TEAFAV"] = data.MjRtMemo;
                //3-1.	iPhone（AS用)へ来店通知する
                Log.Info(" iPhone（AppleWatch用)へ警告通知 開始");
                SendPush(commonParam.cdKaisya, commonParam.cdTenpo, "4310", Parameter);
                Log.Info(" iPhone（AppleWatch用)へ警告通知 終了");
            }

            return;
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

        #region 非公開メソッド
        /// <summary>
        /// 作業完了取得
        /// </summary>
        /// <param name="checkData"></param>
        /// <returns>true:作業完了  false:作業未完了</returns>
        private bool IsWorkComped(MC9L30340DTO checkData) 
        {
            bool isWorkComped = false;

            switch (checkData.CdUMokuteki)
            {
                case L3Constant.DB_L2.CD_MOKUTEKI.WASH:      // 無料洗車

                    // 「洗車」と「拭上」が完了時
                    if (checkData.CdWashStts == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                        checkData.CdWipeStts == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                    {
                        isWorkComped = true;
                    }
                    break;
                case L3Constant.DB_L2.CD_MOKUTEKI.SERVICE:   // SMB洗車

                    // 洗車がキャンセルされていない
                    if (checkData.WashCancel == null)
                    {
                        // 「整備」と「洗車」と「拭上」まで完了している
                        if (checkData.CdMntStts == L3Constant.DB.CD_MAINTSTAT.COMPLETE &&
                            checkData.CdWashStts == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                            checkData.CdWipeStts == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                        {
                            isWorkComped = true;
                        }
                    }
                    else
                    {
                        // 「整備」が完了している
                        if (checkData.CdMntStts == L3Constant.DB.CD_MAINTSTAT.COMPLETE)
                        {
                            isWorkComped = true;
                        }
                    }
                    break;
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

            return isCheckWorkComped;
        }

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
                        CdCstmr = info.CdCstmr,
                        NoRChip = info.NoRChip,
                        KnSiyoSei = info.KnSiyoSei != null ? info.KnSiyoSei : "",
                        KnSiyoMei = info.KnSiyoMei != null ? info.KnSiyoMei : "",
                        KjSiyoM = info.KjSiyoM != null ? info.KjSiyoM : "",
                        FlgNew = info.FlgNew != null ? info.FlgNew : "",
                        MjSyasyu = info.MjSyasyu != null ? info.MjSyasyu : "",
                        MjColor = info.MjColor != null ? info.MjColor : "",
                        NoNoSeiri = info.NoNoSeiri != null ? info.NoNoSeiri : "",
                        MjWTanto = info.MjWTanto != null ? info.MjWTanto : "",
                        CdStaff = info.CdStaff != null ? info.CdStaff : "",
                        CdStaffTen = info.CdStaffTen != null ? info.CdStaffTen : "",
                        MjUMokuteki = info.MjUMokuteki != null ? info.MjUMokuteki : "",
                        DdSagyoEnd = info.DdSagyoEnd != null ? info.DdSagyoEnd : "",
                        TmSagyoEnd = info.TmSagyoEnd != null ? info.TmSagyoEnd : "",

                        CdTArea = info.CdTArea != null ? info.CdTArea : "",
                        KbTArea = info.KbTArea != null ? info.KbTArea : "",

                        MjSKaoImg = info.MjSKaoImg != null ? info.MjSKaoImg : "",

                        MjTANameWatch = info.MjTANameWatch != null ? info.MjTANameWatch : "",
                        CdTableNo = info.CdTableNo != null ? info.CdTableNo : "",
                        MjTableNo = info.MjTableNo != null ? info.MjTableNo : "",

                        DtTJisseki = info.DtTJisseki != null ? info.DtTJisseki : null,
                        MjDName = info.MjDName != null ? info.MjDName : "",
                        MjDName2 = info.MjDName2 != null ? info.MjDName2 : "",
                        MjRtMemo = info.MjRtMemo != null ? info.MjRtMemo : "",

                        DtNTeicya = info.DtNTeicya != null ? info.DtNTeicya : null,
                        KbTeicyaHuyo = info.KbTeicyaHuyo != null ? info.KbTeicyaHuyo : "",
                        KbTienHokoku = info.KbTienHokoku != null ? info.KbTienHokoku : "",
                        KbKanryoHokoku = info.KbKanryoHokoku != null ? info.KbKanryoHokoku : "",
                    });
                }
            }

            return modelList;
        }

        private void OutputLog(string message, MC9L30340DTO data) 
        {
            Log.Info(string.Format(message + " " + "[cdRtt={0}][NoRChip={1}][DdSagyoEnd={2}][TmSagyoEnd={3}][KjSiyoM={4}]"
                                                 + "[MjUMokuteki={5}][CdMntStts={6}][CdWashStts={7}][CdWipeStts={8}]"
                                                    , data.CdRtt, data.NoRChip, data.DdSagyoEnd, data.TmSagyoEnd, data.KjSiyoM
                                                    , data.MjUMokuteki, data.CdMntStts, data.CdWashStts, data.CdWipeStts));
        }

        #endregion
    }
}
