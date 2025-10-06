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
using Lexus.Omotenashi.L0Biz.Models;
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
using System.Reflection;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using static Lexus.Omotenashi.L2Biz.Models.IC9L20137RequestXmlData;
using System.Configuration;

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
            l0ServiceContent = new L0ServiceContext("IC9L20141", this.ServiceContext.HanbaitenCd);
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

        /// <summary>
        /// 洗車を含む来店目的の重複カウント
        /// </summary>
        private const int CarWashDuplicateCount = 2;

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

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "011";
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
            /// データ存在エラー(1101)
            /// </summary>
            public static readonly string MandatoryError = "1101";

            /// <summary>
            /// モジュール固有エラー(5001)
            /// </summary>
            /// <remarks>洗車を実施する目的が複数指定されている</remarks>
            public static readonly string CarWashDuplicateInputError = "5001";

            /// <summary>
            /// モジュール固有エラー(5002)
            /// </summary>
            /// <remarks>洗車を実施する目的を登録する際に、既に洗車を実施する目的が登録されている</remarks>
            public static readonly string CarWashExclusiveError = "5002";

            /// <summary>
            /// モジュール固有エラー(5003)
            /// </summary>
            /// <remarks>更新対象の来店通知情報のステータスがお出迎え中でない場合</remarks>
            public static readonly string StatusError = "5003";

            /// <summary>
            /// モジュール固有エラー(5004)
            /// </summary>
            /// <remarks>対象の来店通知情報が当日の来店通知情報でない場合</remarks>
            public static readonly string NotVisitStoreTodayError = "5004";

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
            /// モジュール固有エラー
            /// </summary>
            public static readonly string ModuleError = "来店通知_" + WebServiceUtil.ErrorTypeMessage.Module;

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
        public List<IC9L20141ResultData> CheckAndSaveData(IC9L20141RequestXmlData xmlData)
        {
            List<IC9L20141ResultData> resultList = new List<IC9L20141ResultData>();

            // チェック結果
            IC9L20141ResultData result = new IC9L20141ResultData()
            {
                resultCode = WebServiceUtil.Succeed,
                resultMessage = string.Empty
            };
            try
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
                WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.OPTIONAL, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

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

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    this.DbContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    this.DbContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

                // 排他チェック
                // 来店通知情報を取得
                Lexus.Omotenashi.L2DbAccess.DTO.TVWL225TDTO dto = GetNotifyVisitInfo(xmlData.Detail.CdNotifyVisit);

                // 来店通知情報が取得できない場合(当日の来店通知でない)
                if (dto == null)
                {
                    Log.Info("対象の来店通知情報が当日の来店通知情報でない_対象来店通知ID：" + xmlData.Detail.CdNotifyVisit);
                    result.resultCode = ItemError.NotVisitStoreTodayError;
                    result.resultMessage = ItemErrorMessage.ModuleError;
                }
                // ステータスがお出迎え中でない場合
                else if (!L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(dto.CdUkest))
                {
                    throw new WebServiceException(ItemError.StatusError, "排他チェックエラー");
                }
            }
            catch (WebServiceException wex)
            {
                //項目チェックエラー
                result.resultCode = wex.ResultCode;
                result.resultMessage = wex.Message;
                if (wex.ResultCode.Equals(ItemError.StatusError))
                {
                    Log.Info("更新対象の来店通知情報のステータスがお出迎え中でない場合、モジュール固有エラーが発生した方、レスポンスXML生成処理を行うで問題無し");
                }
                else
                {
                    Log.Error(wex.ToString());
                }
            }
            catch (Exception ex)
            {
                //システムエラー
                result.resultCode = WebServiceUtil.SystemError;
                result.resultMessage = ex.Message;
                Log.Error(ex.ToString());
            }
            resultList.Add(result);
            return resultList;
        }

        /// <summary>
        /// 来店目的の登録処理
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        public void ResistVisitPurpose(IC9L20141RequestXmlData xmlData)
        {
            var ret = 0;
            TVWL106TDTO dto = new TVWL106TDTO();
            L0DbAccessContext l0DbAc = new L0DbAccessContext("IC9L20141");
            l0DbAc.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
            L0ServiceContext l0SvcCon = new L0ServiceContext("IC9L20141", this.ServiceContext);

            try
            {
                //来店リストView情報取得
                DataTable dt240v = this.DbContext.IC9L20141Repository.GetNotifyVisitInfo(xmlData.Detail.CdNotifyVisit);
                if (dt240v.Rows.Count > 0) {
                    dto.CdYoyaku = Convert.ToDecimal(dt240v.Rows[0]["CD_YOYAKU"]);
                    dto.CdRtt = Convert.ToDecimal(dt240v.Rows[0]["CD_RTT"]);
                    dto.CdKaisya = dt240v.Rows[0].Field<string>("CD_KAISYA");
                    dto.CdTenpo = dt240v.Rows[0].Field<string>("CD_TENPO");
                    dto.CdVcl = Convert.ToDecimal(dt240v.Rows[0]["CD_VCL"]);
                    dto.CdCstmr = Convert.ToDecimal(dt240v.Rows[0]["CD_CSTMR"]);
                    dto.DtRaiten = dt240v.Rows[0].Field<DateTime>("DT_KENTI").ToString("yyyyMMdd");
                }

                bool isAddMokuteki = false;

                //予約なし来店の場合
                if (dto.CdYoyaku == 0)
                {
                    if (!string.IsNullOrEmpty(xmlData.Detail.CdRaitenMokuteki))
                    {
                        var carWashCancelflag = true;

                        // 画面側で目的登録されている可能性があるため目的情報を取得
                        DataTable dt107v = l0DbAc.VisitPurposeInfo.GetVisitPurposeDataFromView(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdCstmr, dto.DtRaiten);
                        var yoteiRows = dt107v.Rows.Cast<DataRow>();

                        // 「洗車」を実施する目的が存在する場合
                        if (yoteiRows.Any(p => L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Contains(p.Field<string>("CD_MOKUTEKI"))))
                        {
                            carWashCancelflag = false;
                        }

                        var cdmokutekis = xmlData.Detail.CdRaitenMokuteki.Split(',');
                        foreach (var cdmokuteki in cdmokutekis)
                        {
                            // すでに登録されている目的の場合は無視
                            if (yoteiRows.Any(p => p.Field<string>("CD_MOKUTEKI") == cdmokuteki))
                            {
                                continue;
                            }

                            //目的コードに「洗車」、「洗車来店」、「ｻｰﾋﾞｽ」、「ｻｰﾋﾞｽ飛込み」が含まれている場合
                            if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Contains(cdmokuteki))
                            {
                                // すでに洗車予約が含まれている場合はエラー
                                if (!carWashCancelflag)
                                {
                                    throw new WebServiceException(ItemError.CarWashExclusiveError, "排他チェックエラー");
                                }
                                else
                                {
                                    carWashCancelflag = false;
                                }
                            }
                        }

                        //来店目的ワーク登録
                        List<string> compCdMokutekiList = new List<string>();
                        string resultCode = l0SvcCon.VisitPurposeInfo.CreateVisitPurpose(dto.CdRtt, cdmokutekis, ref compCdMokutekiList);

                        if (resultCode != VisitPurposeInfoService.ResultCode.Success)
                        {
                            throw new WebServiceException(ItemError.CarWashExclusiveError, ItemErrorMessage.ModuleError);
                        }
                        
                        isAddMokuteki = true;

                        //洗車予約キャンセルを行う
                        if (carWashCancelflag)
                        {
                            l0SvcCon.ReceptionService.CarWashReservationCancel(dto.CdKaisya, dto.CdTenpo, dto.CdRtt, string.Empty);
                        }
                    }
                }
                else
                {
                    //予約あり来店の場合
                    //来店目的View情報取得
                    DataTable dt107v = l0DbAc.VisitPurposeInfo.GetVisitPurposeDataFromView(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdCstmr, dto.DtRaiten);
                    var yoteiRows = dt107v.Rows.Cast<DataRow>();

                    var cdmokutekis = xmlData.Detail.CdRaitenMokuteki.Split(',');
                    foreach (var cdmokuteki in cdmokutekis)
                    {
                        // 予約の情報に含まれている目的の場合、目的を追加はしない
                        if (yoteiRows.Any(p => p.Field<string>("CD_MOKUTEKI") == cdmokuteki))
                        {
                            continue;
                        }

                        // 「洗車」を実施する目的が存在する際に来店目的「洗車」が来た場合はエラーとする
                        if (yoteiRows.Any(p => L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Contains(p.Field<string>("CD_MOKUTEKI"))) && 
                            L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(cdmokuteki))
                        {
                            throw new WebServiceException(ItemError.CarWashExclusiveError, "排他チェックエラー");
                        }

                        // 予約ID採番
                        dto.CdYoyaku = l0DbAc.CustomerDetails.GetYoyakuId();
                        // 来店目的
                        dto.CdMokuteki = cdmokuteki;
                        // 来店目的ワーク登録
                        l0DbAc.VisitPurposeInfo.InsertVisitPurposeForEdit(dto);

                        // 新規で来店目的「洗車」を登録した場合は無料洗車枠を取得する
                        if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(cdmokuteki))
                        {
                            WashWaitInfo washInfo = l0SvcCon.ReceptionService.GetCarWashReservation(
                                dto.CdKaisya, dto.CdTenpo, dto.CdRtt, L2Constant.TVWL225TConst.KB_WASHMOTO.AppleWatch);
                        }
                        isAddMokuteki = true;
                    }

                    // 予約に洗車来店がある場合は洗車へ変更する
                    for (var i = 0; i < dt107v.Rows.Count; i++)
                    {
                        if (dt107v.Rows[i].Field<string>("CD_MOKUTEKI") == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit)
                        {
                            l0SvcCon.VisitPurposeInfo.ChangePurposeCarWashVisit(Convert.ToDecimal(dt107v.Rows[i]["CD_YOYAKU"]), dto.CdRtt);
                        }
                    }
                }

                // 目的の追加を行った場合
                if (isAddMokuteki)
                {
                    l0SvcCon.VisitorService.SetMainChipCustomer(dto.CdKaisya, dto.CdTenpo, dto.CdRtt);
                }

                // 来店目的の登録
                ret = this.DbContext.IC9L20141Repository.UpdateIC9L20141(decimal.Parse(xmlData.Detail.CdNotifyVisit),
                    dto.CdCstmr, dto.CdVcl, string.Empty, string.Empty, xmlData.Detail.KbGaisyutu,
                    xmlData.Detail.DdModori, xmlData.Detail.TmModori);

                // 対象0件の場合
                if (ret == 0)
                {
                    throw new WebServiceException(ItemError.MandatoryError, ItemErrorMessage.MandatoryError);
                }

                //来店通知情報を登録
                ret = this.DbContext.IC9L20141Repository.UpdateRtt(decimal.Parse(xmlData.Detail.CdNotifyVisit),
                            dto.CdCstmr, dto.CdVcl, xmlData.Detail.KbGaisyutu, xmlData.Detail.DdModori, xmlData.Detail.TmModori);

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
                            this.DbContext.IC9L20141Repository.CreateGoyomeiZikou(dto.CdKaisya, dto.CdTenpo, dto.CdCstmr, dto.CdVcl, item.CdGoyomei, item.MjValue);
                        }
                        l0SvcCon.GoyomeiService.UpdateGoyomeiAggregation(new GoyomeiAggregationModel { CdKaisya = dto.CdKaisya, CdTenpo = dto.CdTenpo, CdCstmr = dto.CdCstmr, CdVcl = dto.CdVcl, CdRtuke = decimal.Parse(xmlData.Detail.CdNotifyVisit) });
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

        }

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public Lexus.Omotenashi.L2DbAccess.DTO.TVWL225TDTO GetNotifyVisitInfo(string notifyVisitId)
        {
            DataTable dt = this.DbContext.IC9L20141Repository.GetNotifyVisitInfo(notifyVisitId);

            // 来店通知情報該当無の場合
            if (dt.Rows.Count <= 0)
            {
                return null;
            }

            Lexus.Omotenashi.L2DbAccess.DTO.TVWL225TDTO dto = new Lexus.Omotenashi.L2DbAccess.DTO.TVWL225TDTO();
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

        /// <summary>
        /// 来店目的ワーク削除処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>処理結果</returns>
        public int DeleteVisitPurpose(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr)
        {
            var ret = 0;
            var l0DbAc = new L0DbAccessContext("IC9L20141");
            l0DbAc.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
            ret = l0DbAc.VisitPurposeInfo.DeleteVisitPurpose(cdKaisya, cdTenpo, cdVcl, cdCstmr);

            return ret;  
        }

        /// <summary>
        /// モジュール固有の入力チェック
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <exception cref="WebServiceException">洗車を実施する目的が複数指定されている場合に送出する</exception>
        public void CheckModuleInput(IC9L20141RequestXmlData xmlData)
        {
            // 来店目的コード
            string[] cdmokutekis = xmlData.Detail.CdRaitenMokuteki.Split(',');
            // 洗車の実施を含む来店目的のカウント
            int carWashCount = cdmokutekis.Count(IsCarWash);

            // 洗車の実施が複数含まれる場合はエラー
            if (CarWashDuplicateCount <= carWashCount)
            {
                Log.Info(string.Format("{0} CdRaitenMokuteki: {1} ",
                                        MethodBase.GetCurrentMethod().Name,
                                        xmlData.Detail.CdRaitenMokuteki));

                throw new WebServiceException(ItemError.CarWashDuplicateInputError, ItemErrorMessage.ModuleError);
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

        /// <summary>
        /// 洗車の実施を含む来店目的コードか判定
        /// </summary>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <returns>洗車の実施を含む場合はtrue、そうでない場合はfalse</returns>
        private bool IsCarWash(string cdMokuteki)
        {
            return L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Contains(cdMokuteki);
        }

        #endregion
    }
}
