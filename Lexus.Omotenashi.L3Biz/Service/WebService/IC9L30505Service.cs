using System;
using System.Collections.Generic;
using System.Data;                      // DataTable
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.L3Biz;           // DbUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{

    class IC9L30505Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30505Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30505";
        #endregion

        #region コンストラクタ
        public IC9L30505Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion


        #region 公開定数
        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string KaisyaCode = "002";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string TenpoCode = "003";

            /// <summary>
            /// 車両ID
            /// </summary>
            public static readonly string VehicleCode = "004";

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly string NotifyVisitCode = "005";

            /// <summary>
            /// ステータスコード
            /// </summary>
            public static readonly string StatusCode = "006";

            /// <summary>
            /// 社員コード
            /// </summary>
            public static readonly string SyainCode = "007";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "008";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly int NotifyVisitCode = 10;

            /// <summary>
            /// チップNO
            /// </summary>
            public static readonly int ChipNo = 2;

            /// <summary>
            /// 応対くぶん
            /// </summary>
            public static readonly int OtaiKbn = 2;

            /// <summary>
            /// 社員コード
            /// </summary>
            public static readonly int SyainCode = 6;
        }
        #endregion


        #region メソッド
        /// <summary>
        /// 作業応対登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="noChip">お客様チップNO</param>
        /// <param name="cdOtai">応対区分</param>
        /// <param name="syainCd">社員コード</param>
        public int UpdateWorkOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string cdOtai, string syainCd)
        {
            int UpdateNum = 0;

            // 作業応対登録する
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-UpdateWorkOtai"));

            switch (cdOtai)
            { 
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKCOMP_ANS:
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKCOMP_COMP:
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKCOMP_CANCEL:
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKTIEN_ANS:
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKTIEN_COMP:
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKTIEN_CANCEL:

                    // 作業完了応対登録
                    UpdateNum = DbContext.IC9L30505.UpdateWorkOtai(kaisyaCd, tenpoCd, notifyVisitCd, cdOtai, syainCd);
                    break;

                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.TEITYA_ANS:
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.TEITYA_COMP:
                case L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.TEITYA_CANCEL:

                    // 再呈茶応対登録
                    UpdateNum = DbContext.IC9L30505.UpdateTeityaOtai(kaisyaCd, tenpoCd, notifyVisitCd, cdOtai, syainCd);
                    break;
            }

            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-UpdateWorkOtai"));

            return UpdateNum;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30505ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30505ResponseXmlData createResponse = new IC9L30505ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30505ResponseXmlData.RootHead createRespHead = new IC9L30505ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30505ResponseXmlData.RootDetail createRespDetail = new IC9L30505ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30505ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }


        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30505RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 販売店コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 来店通知ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.NotifyVisitCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.NotifyVisitCode, WebServiceUtil.ValueType.NUMERIC);

            // 応対区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbnOtai, ItemID.StatusCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.OtaiKbn, WebServiceUtil.ValueType.OTHER);

            // 社員コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdSyain, ItemID.SyainCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.SyainCode, WebServiceUtil.ValueType.OTHER);
        }

        #endregion

    }
}
