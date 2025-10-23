using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Xml.Serialization;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Xml;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20136_顔認証紐付結果取得IF
    /// </summary>
    class IC9L20136Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20136Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20136Service(L2ServiceContext serviceContext)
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
            /// 取得区分
            /// </summary>
            public static readonly string KbGet = "004";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "005";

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
            /// 取得区分
            /// </summary>
            public static readonly int KbGet = 1;

        }

        /// <summary>
        /// 取得区分
        /// </summary>
        public static class GetKubun
        {
            /// <summary>
            /// 1:新規情報
            /// </summary>
            public static readonly string New = "1";

            /// <summary>
            /// 2:非通知登録済み情報
            /// </summary>
            public static readonly string NonNotif = "2";

            /// <summary>
            /// 取得区分の取りうる値の範囲
            /// </summary>
            public static string[] Range
            {
                get
                {
                    return new string[] { New, NonNotif };
                }
            }

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="resultList">終了結果リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20136ResponseXmlData CreateResponseXml(IC9L20136ResponseXmlData.Common creCommon, IC9L20136ResponseXmlData.ResultLinkingKaoImageList resultList, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20136ResponseXmlData createResponse = new IC9L20136ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20136ResponseXmlData.RootHead createRespHead = new IC9L20136ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20136ResponseXmlData.RootDetail createRespDetail = new IC9L20136ResponseXmlData.RootDetail()
            {
                Common = creCommon,
                ResultLinkingKaoImageList = resultList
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
        public void CheckData(IC9L20136RequestXmlData xmlData)
        {
                if (xmlData.Head == null)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
                }

                if (xmlData.Detail == null)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
                }

                // 送信日付
                WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

                // 販売店コード
                WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

                // 会社コード
                WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

                // 店舗コード
                WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

                // 取得区分
                WebServiceUtil.CheckItemValue(xmlData.Detail.KbGet, ItemID.KbGet, WebServiceUtil.ItemType.MANDATORY, ItemSize.KbGet, WebServiceUtil.ValueType.RANGE, GetKubun.Range);
        }


        /// <summary>
        /// 顔認証紐付結果取得更新
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="KbGet">取得区分</param>
        /// <param name="resultList">顔認証紐付結果リスト</param>
        /// <returns></returns>
        public void GetAndUpdateFaceLinkingInfo(string CdKaisya, string CdTenpo, string KbGet, ref IC9L20136ResponseXmlData.ResultLinkingKaoImageList resultList)
        {
            List<IC9L20136ResponseXmlData.ResultLinkingInformation> list = new List<IC9L20136ResponseXmlData.ResultLinkingInformation>();

            //リクエストXML．取得区分が「2:非通知登録済み情報」の場合
            if (KbGet == GetKubun.NonNotif)
            {
                //非通知情報取得
                DataTable dtKaoHtt = this.DbContext.IC9L20136Repository.GetNonNotifFaceInfo(CdKaisya, CdTenpo, false);

                foreach (DataRow item in dtKaoHtt.Rows)
                {
                    if (string.IsNullOrEmpty(item["CD_KAOTOROKU"].ToString()) ||
                        string.IsNullOrEmpty(item["CD_KAOHTT"].ToString()) ||
                        string.IsNullOrEmpty(item["MJ_SKAOIMG"].ToString()))
                    {
                        Log.Error("顔非通知ID(" + item["CD_KAOHTT"].ToString() + ")に不正データが存在する");
                    }
                    else
                    {
                        list.Add(new IC9L20136ResponseXmlData.ResultLinkingInformation()
                        {
                            IdKaoTouroku = item["CD_KAOTOROKU"].ToString(),
                            IdCustomer = "0",
                            IdKaoTuuti = item["CD_KAOTUTI"].ToString(),
                            MjKaoImageSPath = item["MJ_SKAOIMG"].ToString(),
                            IdNonNotification = item["CD_KAOHTT"].ToString()
                        });
                    }
                }
                resultList.ResultLinkingInformation = list;
            }

            //リクエストXML．取得区分が「1:新規情報」の場合
            if (KbGet == GetKubun.New)
            {
                //非通知情報取得
                DataTable dtKaoHtt = this.DbContext.IC9L20136Repository.GetNonNotifFaceInfo(CdKaisya, CdTenpo, true);

                foreach (DataRow item in dtKaoHtt.Rows)
                {
                    if (string.IsNullOrEmpty(item["CD_KAOTOROKU"].ToString()) ||
                        string.IsNullOrEmpty(item["CD_KAOHTT"].ToString()) ||
                        string.IsNullOrEmpty(item["MJ_SKAOIMG"].ToString()))
                    {
                        Log.Error("顔非通知ID(" + item["CD_KAOHTT"].ToString() + ")に不正データが存在する");
                    }
                    else
                    {
                        list.Add(new IC9L20136ResponseXmlData.ResultLinkingInformation()
                        {
                            IdKaoTouroku = item["CD_KAOTOROKU"].ToString(),
                            IdCustomer = "0",
                            IdKaoTuuti = item["CD_KAOTUTI"].ToString(),
                            MjKaoImageSPath = item["MJ_SKAOIMG"].ToString(),
                            IdNonNotification = item["CD_KAOHTT"].ToString()
                        });
                    }
                }

                // 設定値マスタ取得APIを使用して「顔認証有無フラグ」を取得する
                L0ServiceContext l0SvcCon = new L0ServiceContext(this.ProgramId, this.DbContext.HanbaitenCd);
                SettingMasterModel set = l0SvcCon.SettingMaster.GetSettingMaster(CdKaisya, CdTenpo, "L02", "0009");

                // 顔認証ありの場合のみ紐づけデータを取得する
                if (set != null && set.SettingValue == "1")
                {
                    // 顔認証紐付結果取得
                    DataTable dt = this.DbContext.IC9L20136Repository.GetFaceLinkingInfo(CdKaisya, CdTenpo);

                    foreach (DataRow dr in dt.Rows)
                    {
                        if (string.IsNullOrEmpty(dr["CD_KAOTOROKU"].ToString()) ||
                            string.IsNullOrEmpty(dr["CD_CSTMR"].ToString()) ||
                            string.IsNullOrEmpty(dr["MJ_SKAOIMG"].ToString()))
                        {
                            Log.Error("顔通知ID(" + dr["CD_KAOTUTI"].ToString() + ")に不正データが存在する");
                        }
                        else
                        {
                            var ri = new IC9L20136ResponseXmlData.ResultLinkingInformation()
                            {
                                IdKaoTouroku = dr["CD_KAOTOROKU"].ToString(),
                                IdCustomer = dr["CD_CSTMR"].ToString(),
                                IdKaoTuuti = dr["CD_KAOTUTI"].ToString(),
                                MjKaoImageSPath = dr["MJ_SKAOIMG"].ToString(),
                                IdNonNotification = "0"
                            };
                            list.Add(ri);
                        }
                    }

                    try
                    {
                        //顔認証紐付情報の更新
                        int ret = this.DbContext.IC9L20136Repository.UpdateFaceLinkingInfo(CdKaisya, CdTenpo);
                    }
                    catch (Exception)
                    {
                        throw new WebServiceException("9001", WebServiceUtil.ErrorTypeMessage.Update);
                    }
                }
                resultList.ResultLinkingInformation = list;
            }
        }

        #endregion
    }
}
