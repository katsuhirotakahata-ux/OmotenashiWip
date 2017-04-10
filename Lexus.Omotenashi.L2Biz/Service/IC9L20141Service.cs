using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Lexus.Omotenashi.Common.Util;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20141_来店目的登録IF
    /// </summary>
    class IC9L20141Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20141Service
    {
        #region コンストラクタ

        public IC9L20141Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
            l0ServiceContent = new L0ServiceContext("IC9L20141");
        }

        #endregion

        #region プロパティ

        /// <summary>
        /// L0サービスコンテキスト
        /// </summary>
        private L0ServiceContext l0ServiceContent = null;

        #endregion

        #region 非公開定数

        /// <summary>
        /// 来店目的分類：サービス
        /// </summary>
        private const string RaitenMokutekiService = "1";

        /// <summary>
        /// 来店目的分類：洗車
        /// </summary>
        private const string RaitenMokutekiSensha = "2";

        /// <summary>
        /// 来店目的：退店
        /// </summary>
        private const string RaitenMokutekiTaiten = "XX";

        #endregion
        
        #region 公開定数

        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日時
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
            /// 来店通知ID
            /// </summary>
            public static readonly string CdNotifyVisit = "004";

            /// <summary>
            /// 来店目的コード
            /// </summary>
            public static readonly string CdRaitenMokuteki = "005";

            /// <summary>
            /// 来店目的名称
            /// </summary>
            public static readonly string MjRaitenMokuteki = "006";

            /// <summary>
            /// 待ち/外出区分
            /// </summary>
            public static readonly string KbGaisyutu = "007";

            /// <summary>
            /// 戻り日付
            /// </summary>
            public static readonly string DdModori = "008";

            /// <summary>
            /// 戻り時間
            /// </summary>
            public static readonly string TmModori = "009";

            /// <summary>
            /// ご用命
            /// </summary>
            public static readonly string CdSntagyme = "010";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            ///  来店通知ID
            /// </summary>
            public static readonly int CdNotifyVisit = 10;

            /// <summary>
            /// 来店目的コード
            /// </summary>
            public static readonly int CdRaitenMokuteki = 2;

            /// <summary>
            /// 来店目的名称
            /// </summary>
            public static readonly int MjRaitenMokuteki = 10;

            /// <summary>
            ///  待ち/外出区分
            /// </summary>
            public static readonly int KbGaisyutu = 1;

            /// <summary>
            /// 戻り日付
            /// </summary>
            public static readonly int DdModori = 8;

            /// <summary>
            /// 戻り時間
            /// </summary>
            public static readonly int TmModori = 4;

            /// <summary>
            /// ご用命
            /// </summary>
            public static readonly int CdSntagyme = 40;
        }

        /// <summary>
        /// 処理結果の項目を識別するID
        /// </summary>
        public static class ResultId
        {
            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly int ResultCode = 0;

            /// <summary>
            /// メッセージ
            /// </summary>
            public static readonly int Message = 1;
        }

        /// <summary>
        /// エラー発生時の処理終了コード
        /// </summary>
        public static class ItemError
        {
            /// <summary>
            /// データ存在エラー
            /// </summary>
            public static readonly string MandatoryError = "1101";

            /// <summary>
            /// データ登録エラー
            /// </summary>
            public static readonly string SaveError = "9001";
        }

        /// <summary>
        /// エラー発生時の処理終了メッセージ
        /// </summary>
        public static class ItemErrorMessage
        {
            /// <summary>
            /// データ存在エラー
            /// </summary>
            public static readonly string MandatoryError = "来店通知_" + WebServiceUtil.ErrorTypeMessage.Existence;

            /// <summary>
            /// データ登録エラー
            /// </summary>
            public static readonly string SaveError = "来店通知_更新エラー";

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20141ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20141ResponseXmlData createResponse = new IC9L20141ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20141ResponseXmlData.RootHead createRespHead = new IC9L20141ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20141ResponseXmlData.RootDetail createRespDetail = new IC9L20141ResponseXmlData.RootDetail()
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
        /// プロパティに読み込んだ要求XML設定値をチェックし、
        /// データをDBに登録する
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>実行結果</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckAndSaveData(IC9L20141RequestXmlData xmlData)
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
            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 来店通知ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.CdNotifyVisit, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdNotifyVisit, WebServiceUtil.ValueType.OTHER);

            // 待ち/外出区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbGaisyutu, ItemID.KbGaisyutu, WebServiceUtil.ItemType.MANDATORY, ItemSize.KbGaisyutu, WebServiceUtil.ValueType.OTHER);

            // 戻り日付
            WebServiceUtil.CheckItemValue(xmlData.Detail.DdModori, ItemID.DdModori, WebServiceUtil.ItemType.OPTIONAL, ItemSize.DdModori, WebServiceUtil.ValueType.OTHER);
            DateTime dataTime = new DateTime();
            if (!string.IsNullOrEmpty(xmlData.Detail.DdModori) && 
                !DateTime.TryParseExact(xmlData.Detail.DdModori, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dataTime))
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Type + ItemID.DdModori, WebServiceUtil.ErrorTypeMessage.Type);
            }

            // 戻り時間
            WebServiceUtil.CheckItemValue(xmlData.Detail.TmModori, ItemID.TmModori, WebServiceUtil.ItemType.OPTIONAL, ItemSize.TmModori, WebServiceUtil.ValueType.OTHER);
            if (!string.IsNullOrEmpty(xmlData.Detail.TmModori) &&
                !DateTime.TryParseExact(xmlData.Detail.TmModori, "HHmm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dataTime))
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Type + ItemID.TmModori, WebServiceUtil.ErrorTypeMessage.Type);
            }

            // ご用命
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdSntagyme, ItemID.CdSntagyme, WebServiceUtil.ItemType.OPTIONAL, ItemSize.CdSntagyme, WebServiceUtil.ValueType.OTHER);

            // 排他チェック
            // 来店通知情報を取得
            TVWL225TDTO dto = GetNotifyVisitInfo(xmlData.Detail.CdNotifyVisit);
            if (!L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(dto.CdUkest))
            {
                throw new WebServiceException("5001", "排他チェックエラー");
            }
        }

        /// <summary>
        /// 来店目的の登録処理
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        public void ResistVisitPurpose(IC9L20141RequestXmlData xmlData)
        {
            var ret = 0;
            try
            {
                TVWL225TDTO dto = GetNotifyVisitInfo(xmlData.Detail.CdNotifyVisit);

                string cdMokuteki = xmlData.Detail.CdRaitenMokuteki;
                string mjMokuteki = xmlData.Detail.MjRaitenMokuteki;

                // 来店目的コード、来店目的名称が指定されていない場合
                if (string.IsNullOrWhiteSpace(cdMokuteki) && string.IsNullOrWhiteSpace(mjMokuteki))
                {
                    if (L2Constant.TVWL225TConst.FG_YOTEI.On.Equals(dto.FgYotei))
                    {
                        // 予約有の場合は、予約から来店目的コード、来店目的名称を取得
                        DataTable yoyakuDt = this.DbContext.IC9L20141Repository.GetYoyakuInfo(dto.CdYoyaku);
                        if (yoyakuDt.Rows.Count > 0)
                        {
                            TVWL101TDTO yoyakuDto = new TVWL101TDTO();
                            CommonUtil.SetDTOValueFromDataTable(yoyakuDto, yoyakuDt);
                            cdMokuteki = yoyakuDto.CdMokuteki;
                            mjMokuteki = yoyakuDto.KjMokup;
                        }
                    }
                }

                // 来店目的が「22:洗車来店」の場合、洗車へ変更
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit.Equals(cdMokuteki))
                {
                    // 来店目的情報を取得
                    DataTable dt = this.DbContext.IC9L20141Repository.GetKbRaitenMokuteki(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash);
                    cdMokuteki = L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash;
                    if (dt != null && dt.Rows.Count != 0)
                    {
                        mjMokuteki = dt.Rows[0]["MJ_MOKUTEKI"].ToString();
                    }
                }

                var loSvcCon = new L0ServiceContext(this.ProgramId, this.ServiceContext);
                var rttDto = loSvcCon.ReceptionService.GetRaitenTuti(decimal.Parse(xmlData.Detail.CdNotifyVisit));

                // 来店目的の登録
                ret = this.DbContext.IC9L20141Repository.UpdateIC9L20141(decimal.Parse(xmlData.Detail.CdNotifyVisit),
                    rttDto.CdCstmr, rttDto.CdVcl, cdMokuteki, mjMokuteki, xmlData.Detail.KbGaisyutu,
                    xmlData.Detail.DdModori, xmlData.Detail.TmModori);

                // 対象0件の場合
                if (ret == 0)
                {
                    throw new WebServiceException("5001", "排他チェックエラー");
                }
            
                this.DbContext.IC9L20141Repository.UpdateRtt(decimal.Parse(xmlData.Detail.CdNotifyVisit),
                    rttDto.CdCstmr, rttDto.CdVcl, cdMokuteki, mjMokuteki, xmlData.Detail.KbGaisyutu,
                    xmlData.Detail.DdModori, xmlData.Detail.TmModori);

                // その他ご用命情報の登録
                if (!string.IsNullOrWhiteSpace(xmlData.Detail.CdSntagyme))
                {
                    // 既にご用命欄に値が設定されている場合
                    string[] cdSntagymeList = xmlData.Detail.CdSntagyme.Split(',');

                    DataTable dt = this.DbContext.IC9L20141Repository.GetSonotaGoyomeList(xmlData.Detail.CdKaisya,
                        xmlData.Detail.CdTenpo, cdSntagymeList);

                    if (dt.Rows.Count > 0)
                    {
                        List<TVWL220MDTO> list = new List<TVWL220MDTO>();
                        CommonUtil.SetDTOListValueFromDataTable(list, dt);

                        // 取得したご用命情報分レコードを作成
                        foreach (var item in list)
                        {
                            this.DbContext.IC9L20141Repository.CreateGoyomeiZikou(rttDto.CdKaisya, rttDto.CdTenpo, rttDto.CdCstmr, rttDto.CdVcl, item.CdGoyomei, item.MjValue);
                        }
                    }
                }
            }
            catch (WebServiceException web)
            {
                throw web;
            }
            catch (Exception)
            {
                throw new WebServiceException(ItemError.SaveError, ItemErrorMessage.SaveError);
            }

            if (ret == 0)
            {
                throw new WebServiceException(ItemError.MandatoryError, ItemErrorMessage.MandatoryError);
            }
        }

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public TVWL225TDTO GetNotifyVisitInfo(string notifyVisitId)
        {
            DataTable dt = this.DbContext.IC9L20141Repository.GetNotifyVisitInfo(notifyVisitId);

            // 来店通知情報該当無の場合
            if (dt.Rows.Count <= 0)
            {
                return null;
            }

            TVWL225TDTO dto = new TVWL225TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }
        
        /// <summary>
        /// 来店目的分類を確認し洗車以外の場合、洗車予約をキャンセル
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns></returns>
        public void CheckCarWashCancel(IC9L20141RequestXmlData xmlData)
        {
            DataTable dt = this.DbContext.IC9L20141Repository.GetKbRaitenMokuteki(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdRaitenMokuteki);

            L0ServiceContext l0SvcCon = new L0ServiceContext("IC9L20141", this.ServiceContext);

            foreach (DataRow dr in dt.Rows)
            {
                string kbMokuteki = dr["KB_MOKUTEKI"].ToString();
                if ((kbMokuteki != RaitenMokutekiSensha) && (kbMokuteki != RaitenMokutekiService))
                {
                    // 来店目的が洗車でもサービスでもない場合、洗車予約をキャンセル
                    l0SvcCon.ReceptionService.CarWashReservationCancel(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, decimal.Parse(xmlData.Detail.CdNotifyVisit), string.Empty);
                    break;
                }
            }

        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// プッシュ送信
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="parameters">パラメータ</param>
        private void SendPush(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null)
        {
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd.PadRight(3, ' '), tutiCd, parameters);
        }
        #endregion
    }
}
