using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20137_顔認証登録結果受信IF
    /// </summary>
    class IC9L20137Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20137Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20137Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 非公開関数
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
            /// 顔登録ID
            /// </summary>
            public static readonly string IdKaoTouroku = "004";

            /// <summary>
            /// 顧客ID
            /// </summary>
            public static readonly string IdCustomer = "005";

            /// <summary>
            /// 顔通知ID
            /// </summary>
            public static readonly string IdKaoTuuti = "006";

            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly string ResultCode = "007";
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
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public static readonly int IdKaoTouroku = 10;

            /// <summary>
            /// 顧客ID
            /// </summary>
            public static readonly int IdCustomer = 10;

            /// <summary>
            /// 顔通知ID
            /// </summary>
            public static readonly int IdKaoTuuti = 10;

            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly int ResultCode = 4;
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="resultList">終了結果リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20137ResponseXmlData CreateResponseXml(List<IC9L20137ResponseXmlData.ResultInformation> resultList, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20137ResponseXmlData createResponse = new IC9L20137ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20137ResponseXmlData.RootHead createRespHead = new IC9L20137ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20137ResponseXmlData.RootDetail createRespDetail = new IC9L20137ResponseXmlData.RootDetail()
            {
                ResultInformationList = new IC9L20137ResponseXmlData.ResultInformationList()
                {
                    ResultInformation = resultList
                }
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckData(IC9L20137RequestXmlData xmlData, ref List<IC9L20137ResponseXmlData.ResultInformation> ResultList)
        {
            ResultList = new List<IC9L20137ResponseXmlData.ResultInformation>();
            try
            {
                // 送信日付
                WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);
            }
            catch (L2WebServiceException wex)
            {
                ResultList.Add(new IC9L20137ResponseXmlData.ResultInformation()
                {
                    ResultCode = wex.ResultCode,
                    Message = wex.Message
                });
                return;
            }

            if (xmlData == null
                || xmlData.Detail == null
                || xmlData.Detail.KaoTourokuResultInformationList == null
                || xmlData.Detail.KaoTourokuResultInformationList.KaoTourokuResultInformation == null
                || xmlData.Detail.KaoTourokuResultInformationList.KaoTourokuResultInformation.Count == 0)
            {
                throw new L2WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            foreach (var item in xmlData.Detail.KaoTourokuResultInformationList.KaoTourokuResultInformation)
            {
                var result = new IC9L20137ResponseXmlData.ResultInformation()
                {
                    ResultCode = WebServiceUtil.Succeed,
                    Message = string.Empty
                };

                try
                {
                    // 会社コード
                    WebServiceUtil.CheckItemValue(item.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

                    // 店舗コード
                    WebServiceUtil.CheckItemValue(item.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

                    // 顔登録ID
                    WebServiceUtil.CheckItemValue(item.IdKaoTouroku, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

                    // 顧客ID
                    WebServiceUtil.CheckItemValue(item.IdCustomer, ItemID.IdCustomer, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdCustomer, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

                    // 顔通知ID
                    WebServiceUtil.CheckItemValue(item.IdKaoTuuti, ItemID.IdKaoTuuti, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTuuti, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

                    // 終了コード
                    WebServiceUtil.CheckItemValue(item.ResultCode, ItemID.ResultCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.ResultCode, WebServiceUtil.ValueType.OTHER);
                }
                catch (L2WebServiceException wex)
                {
                    result.ResultCode = wex.ResultCode;
                    result.Message = wex.Message;
                    //continue;
                }
                finally
                {
                    ResultList.Add(result);
                }
            }
        }


        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <param name="IdCustomer">顧客ID</param>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <param name="ResultCode">終了コード</param>
        /// <returns></returns>
        public void UpdateFaceCheckInfo(IC9L20137RequestXmlData xmlData, ref List<IC9L20137ResponseXmlData.ResultInformation> resultList)
        {
            for (int i = 0; i < resultList.Count; i++)
            {
                var KaoTourokuResultInformation = xmlData.Detail.KaoTourokuResultInformationList.KaoTourokuResultInformation[i];
                var result = resultList[i];
                int ret = -100;

                if (result.ResultCode == WebServiceUtil.Succeed)
                {
                    try
                    {
                        if (KaoTourokuResultInformation.ResultCode == WebServiceUtil.Succeed) {
                            // 顔認証登録結果の登録
                            this.DbContext.IC9L20137Repository.UpdateFaceNotificationHisInfo(KaoTourokuResultInformation.IdKaoTouroku,
                                                                                                       KaoTourokuResultInformation.IdCustomer,
                                                                                                       KaoTourokuResultInformation.IdKaoTuuti,
                                                                                                       ref ret);
                            //おもてなし_顧客基本テーブルに該当データが存在しない場合
                            if (ret == -10) {
                                result.ResultCode = "1102";
                                result.Message = WebServiceUtil.ErrorTypeMessage.Existence;
                            }

                            //顔通知履歴テーブルに該当データが存在しない場合
                            if (ret == -20)
                            {
                                result.ResultCode = "1101";
                                result.Message = WebServiceUtil.ErrorTypeMessage.Existence;
                            } 
                        }
                        else
                        {
                            try
                            {
                                // 顔認証登録結果の登録
                                ret = this.DbContext.IC9L20137Repository.UpdateFaceNotificationHisInfo(KaoTourokuResultInformation.IdKaoTuuti);

                                // 更新結果0件の場合、データ存在エラーとする。
                                if (ret == 0)
                                {
                                    result.ResultCode = "1101";
                                    result.Message = WebServiceUtil.ErrorTypeMessage.Existence;
                                }
                            }
                            catch (Exception)
                            {
                                result.ResultCode = "9001";
                                result.Message = WebServiceUtil.ErrorTypeMessage.Update;
                            }
                        }
                    }
                    catch (Exception)
                    {
                        if (ret == -100)
                        {
                            result.ResultCode = "9002";
                        }
                        else
                        {
                            result.ResultCode = "9001";
                        }
                        result.Message = WebServiceUtil.ErrorTypeMessage.Update;
                    }
                }
            }
        }

        #endregion
    }
}
