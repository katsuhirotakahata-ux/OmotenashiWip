using System;
using System.Collections.Generic;
using System.Data;                      // DataTable
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.L3Biz;           // DbUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class IC9L30920Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30920Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30920";

        /// <summary>
        /// 無効化区分：オン(洗車予約を無効にする)
        /// </summary>
        public static readonly string DISABLED_ON = "1";

        /// <summary>
        /// 無効化区分：オン(洗車予約を有効にする)
        /// </summary>
        public static readonly string DISABLED_OFF = "0";

        /// <summary>
        /// エラーコード：SMB予約IDに紐づく来店予定の取得結果が0件で、洗車予約の切替を実行しなかった
        /// </summary>
        public static readonly string SmbNotLinked = "5001";

        /// <summary>
        /// エラーコード：洗車予約無効化処理(既存処理)でエラーが発生した
        /// </summary>
        public static readonly string OperationFailed = "5002";

        /// <summary>
        /// エラーコード：洗車予約無効化処理の対象外データが指定された
        /// </summary>
        public static readonly string OperationNotSupported = "5003";
        #endregion

        #region コンストラクタ
        public IC9L30920Service(L3ServiceContext context)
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
            /// SMB予約ID
            /// </summary>
            public static readonly string SmbYoyakuId = "004";

            /// <summary>
            /// 無効化区分
            /// </summary>
            public static readonly string IsDisabled = "005";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "006";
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
            /// SMB予約ID
            /// </summary>
            public static readonly int SmbYoyakuId = 10;

            /// <summary>
            /// 無効化区分
            /// </summary>
            public static readonly int IsDisabled = 1;
        }
        #endregion

        #region メソッド

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30920RequestXmlData xmlData)
        {
            // フレームワークの作法により以下の条件が成立するケースは考慮不要
            Debug.Assert(xmlData != null);
            Debug.Assert(xmlData.Head != null);
            Debug.Assert(xmlData.Detail != null);

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            // 販売店コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // SMB予約ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.NoYoyakuId, ItemID.SmbYoyakuId, WebServiceUtil.ItemType.MANDATORY, ItemSize.SmbYoyakuId, WebServiceUtil.ValueType.OTHER);

            // 無効化区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.IsDisabled, ItemID.IsDisabled, WebServiceUtil.ItemType.MANDATORY, ItemSize.IsDisabled, WebServiceUtil.ValueType.RANGE, new string[] { DISABLED_OFF, DISABLED_ON });
        }


        /// <summary>
        /// 洗車予約の有効無効を切り替える
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        public void DisableCarWash(IC9L30920RequestXmlData xmlData)
        {
            // XMLから引数を取り出す
            string cdKaisya = xmlData.Detail.CdKaisya;
            string cdTenpo = xmlData.Detail.CdTenpo;
            decimal noSmbYoyakuId = Decimal.Parse(xmlData.Detail.NoYoyakuId);
            bool disable = !DISABLED_ON.Equals(xmlData.Detail.IsDisabled);

            // SMB予約IDを10桁前ゼロ埋めのコードに変換
            string cdSmbYoyaku = string.Format("{0:0000000000}", noSmbYoyakuId);

            // おもてなし予約IDを取得
            decimal? noYoyakuId = DbContext.IC9L30920.GetYoyakuIdBySmbYoyakuId(cdKaisya, cdTenpo, cdSmbYoyaku);
            if (noYoyakuId == null)
            {
                throw new WebServiceException(SmbNotLinked, "指定されたSMB予約に紐づく来店予約が存在しません");
            }

            // L0サービス作成
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            // L0サービスからDBコンテキストを取得
            var L0DbContext = (L0DbAccess.L0DbAccessContext)L0Service.DbContext;

            // 予約IDに紐付くTVWL101Tを取得
            var reservation = L0DbContext.CustomerDetails.GetReservation((decimal)noYoyakuId);

            // アプリ仕様より以下の条件が成立するケースは考慮不要
            Debug.Assert(reservation != null);
            Debug.Assert(!string.IsNullOrEmpty(reservation.CdVcl));
            Debug.Assert(!string.IsNullOrEmpty(reservation.CdYoyaku));
            Debug.Assert(noYoyakuId == Decimal.Parse(reservation.CdYoyaku));

            // 来店予約の入出庫区分が預りの場合、処理対象外とする
            if (L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_AZUKARI.Equals(reservation.CdNyushukko))
            {
                throw new WebServiceException(OperationNotSupported, "入出庫区分が預りの場合、洗車有無を切替できません");
            }

            // 車両IDと来店通知IDを数値に変換
            var cdVcl = Decimal.Parse(reservation.CdVcl);
            var rttId = !string.IsNullOrEmpty(reservation.CdRtt) ? Decimal.Parse(reservation.CdRtt) : (decimal?)null;

            // 来店予約に紐付く洗車計画を取得
            var washPlanInfo = L0Service.VehicleWash.GetWashPlanInfo(cdKaisya, cdTenpo, cdVcl, noYoyakuId, rttId).FirstOrDefault();

            // 洗車計画を取得できない場合はエラーとする
            if (washPlanInfo == null
                || String.IsNullOrEmpty(washPlanInfo.ddWashPlan)
                || 0 == washPlanInfo.noWash)
            {
                throw new WebServiceException(OperationFailed, "指定された洗車予約が存在しません");
            }

            // 洗車計画日と洗車Noを取得
            var washPlan = washPlanInfo.ddWashPlan;
            var washNo = (int)washPlanInfo.noWash;

            try
            {
                // 洗車予約の有効無効を切替
                var ret = L0Service.VehicleWash.SwitchReservWash(cdKaisya, cdTenpo, washPlan, washNo, disable);

                // 更新件数が0件だった場合
                if (0 == ret)
                {
                    Log.Trace("洗車リストは更新されませんでした");
                }
            }
            catch (InvalidOperationException oex) //洗車予約の状態エラー
            {
                throw new WebServiceException(OperationFailed, oex.Message);
            }
        }
 
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30920ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30920ResponseXmlData createResponse = new IC9L30920ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30920ResponseXmlData.RootHead createRespHead = new IC9L30920ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30920ResponseXmlData.RootDetail createRespDetail = new IC9L30920ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30920ResponseXmlData.DetailCommon()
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

        #endregion
    }
}
