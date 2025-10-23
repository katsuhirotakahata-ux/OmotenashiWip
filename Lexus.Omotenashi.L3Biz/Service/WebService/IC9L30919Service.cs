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
    class IC9L30919Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30919Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30919";

        /// <summary>
        /// SMS完了ステータスArray
        /// </summary>
        private readonly string[] SMB_KANRYOUSTAUTS = new string[] { "09", "10", "11", "12", "13", "14"};

        #endregion


        #region コンストラクタ
        public IC9L30919Service(L3ServiceContext context)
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
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "004";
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
        }
        #endregion

        #region メソッド


        /// <summary>
        /// 洗車枠時間取得
        /// </summary>
        /// <param name="KaisyaCode"></param>
        /// <param name="TenpoCode"></param>
        /// <returns></returns>
        public int GetWashHourSpec(string KaisyaCode, string TenpoCode)
        {
            int washTime = 0;
            int washHourSpec = (DbContext.IC9L30919.GetHourSpec(KaisyaCode, TenpoCode, DateTime.Now.Hour)).noHourSpec;

            if (washHourSpec > 0)
            {
                washTime = (int)Math.Ceiling((decimal)(60 / washHourSpec));
            }

            return washTime;
        }


        /// <summary>
        /// 時間枠ごとの洗車対象の取得
        /// </summary>
        /// <param name="KaisyaCode"></param>
        /// <param name="TenpoCode"></param>
        /// <param name="washTime"></param>
        /// <returns></returns>
        public WashWaitList GetVechileWashInfoList(string KaisyaCode, string TenpoCode, int washTime)
        {
            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            return l0Context.VehicleWash.GetSelfAndServiceVechileWashInfoList(KaisyaCode, TenpoCode, washTime);
        }


        /// <summary>
        /// 投入車予定時間リストの取得
        /// </summary>
        /// <param name="KaisyaCode"></param>
        /// <param name="TenpoCode"></param>
        /// <param name="washWaitList"></param>
        /// <returns></returns>
        public List<IC9L30919WashInfoData> GetWashWaitDataList(string KaisyaCode, string TenpoCode, WashWaitList washWaitList)
        {
            // 洗車枠時間
            int washTime = 0;
            char[] chTrims = { '0' };
            // 投入した車両の待ち時間リスト
            List<IC9L30919WashInfoData> resList = new List<IC9L30919WashInfoData>();
            // 待ち時間情報データ
            IC9L30919WashInfoData washInfoData = new IC9L30919WashInfoData();

            // 最後に投入した車両の洗車開始時間取得
            DateTime lastVehicleWashTime = DbContext.IC9L30919.GetStartedWashInfo(KaisyaCode, TenpoCode).DtWashSt;

            // 1台当たり洗車時間取得
            int washHourSpec = (DbContext.IC9L30919.GetHourSpec(KaisyaCode, TenpoCode, DateTime.Now.Hour)).noHourSpec;
            if (washHourSpec > 0)
            {
                washTime = (int)Math.Ceiling((decimal)(60 / washHourSpec));
            }

            // 最後に投入した車両の待ち時間を取得する。
            int waitTime = washTime - (int)Math.Ceiling((DateTime.Now - lastVehicleWashTime).TotalMinutes);
            if (waitTime <= 0)
            {
                waitTime = 0;
            }

            // 最初の対象枠時間の取得
            DateTime firstWashTime = washWaitList.Data[0].DtWorkStartDisp;

            // 返却用データ作成
            foreach (WashInfoDTO dtoData in washWaitList.Data)
            {
                washInfoData = new IC9L30919WashInfoData();

                if (dtoData.KbLink == L3Constant.DB.KB_LINK.SMB)
                {
                    washInfoData.Sgyoed = GetDtDateFormat(dtoData.DdHkyoTei, dtoData.TmHkyoTei);
                    washInfoData.SMBStatus = GetSMBKanKyouStatus(dtoData.CdSmbJiseKiST);
                    washInfoData.mjWashChip = dtoData.mjNyusyukko;
                    washInfoData.kbWashChip = L3Constant.DB.KB_RFID_CHIP_WASH_MODE.SERVICE_WASH;
                }
                else if (dtoData.KbLink == L3Constant.DB.KB_LINK.OMOTENASHI)
                {
                    washInfoData.Sgyoed = null;
                    washInfoData.SMBStatus = null;
                    washInfoData.mjWashChip = "洗車";
                    washInfoData.kbWashChip = L3Constant.DB.KB_RFID_CHIP_WASH_MODE.SELF_WASH;
                }

                washInfoData.RFTagNo = string.IsNullOrEmpty(dtoData.MjTagInfo) ? null : dtoData.MjTagInfo.Substring(dtoData.MjTagInfo.Length - 2);
                washInfoData.noWaitTime = (int)Math.Ceiling((dtoData.DtWorkStartDisp - firstWashTime).TotalMinutes) + waitTime;
                resList.Add(washInfoData);
            }

            return resList;
        }

        /// <summary>
        /// 形式変更（yyyy/MM/dd hh:miに変更)
        /// </summary>
        /// <param name="DdDate"></param>
        /// <param name="TmTime"></param>
        /// <returns></returns>
        private string GetDtDateFormat(string DdDate, string TmTime)
        {
            if (string.IsNullOrEmpty(DdDate) || string.IsNullOrEmpty(TmTime))
            {
                return null;
            }

            return DdDate.Insert(4, "/").Insert(7, "/") + " " + TmTime.Insert(2, ":") + ":00";
        }

        /// <summary>
        /// SMBステータス取得（0：作業未完了、1：作業完了）
        /// </summary>
        /// <param name="CdSmbJiseKiST"></param>
        /// <returns></returns>
        private string GetSMBKanKyouStatus(string CdSmbJiseKiST)
        {
            if (string.IsNullOrEmpty(CdSmbJiseKiST))
            {
                return "0";
            }

            return (Array.IndexOf(SMB_KANRYOUSTAUTS, CdSmbJiseKiST) < 0 ? "0" : "1");
        }


        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">エリア情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30919ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30919WashInfoData> washWaitDataList, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30919ResponseXmlData createResponse = new IC9L30919ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30919ResponseXmlData.RootHead createRespHead = new IC9L30919ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30919ResponseXmlData.RootDetail createRespDetail = new IC9L30919ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30919ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // AreaList値の設定
            createRespDetail.WashList = new IC9L30919ResponseXmlData.WashList();
            createRespDetail.WashList.WashInfo = new List<IC9L30919ResponseXmlData.WashInfo>();

            if (washWaitDataList != null)
            {
                int noOrder = 1;

                // リクエストの件数だけ結果をセットする
                foreach (IC9L30919WashInfoData info in washWaitDataList)
                {
                    IC9L30919ResponseXmlData.WashInfo data = new IC9L30919ResponseXmlData.WashInfo();

                    data.RFTagNo = info.RFTagNo;
                    data.Sgyoed = info.Sgyoed;
                    data.SMBStatus = info.SMBStatus;
                    data.mjWashChip = info.mjWashChip;
                    data.kbWashChip = info.kbWashChip;
                    data.noWaitTime = info.noWaitTime.ToString();
                    data.noOrder = noOrder.ToString();

                    createRespDetail.WashList.WashInfo.Add(data);
                    noOrder++;
                }
            }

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
        public void CheckXmlData(IC9L30919RequestXmlData xmlData)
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
        }

        #endregion
    }
}
