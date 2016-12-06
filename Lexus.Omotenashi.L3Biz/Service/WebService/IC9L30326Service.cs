using System;
using System.Collections.Generic;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using System.Data;  //DataTable

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30326Service _IC9L30326 = null;
        public IIC9L30326Service IC9L30326Service
        {
            get { return _IC9L30326 ?? (_IC9L30326 = new IC9L30326Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    class IC9L30326Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30326Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30326";
        #endregion

        #region コンストラクタ
        public IC9L30326Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// </summary>
        /// エリア情報一覧を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>エリア情報</returns>
        public List<IC9L30326AreaInfoData> GetTAreaInfo(string kaisyaCd, string tenpoCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            DataTable dt = DbContext.IC9L30326.GetTAreaInfo("L3", "301");
            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<IC9L30326AreaInfoData> list = new List<IC9L30326AreaInfoData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return list;
        }


        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">エリア情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30326ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30326AreaInfoData> tAreaInfoData, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30326ResponseXmlData createResponse = new IC9L30326ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30326ResponseXmlData.RootHead createRespHead = new IC9L30326ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            // Common
            IC9L30326ResponseXmlData.DetailCommon detailCommon = new IC9L30326ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // AreaList
            IC9L30326ResponseXmlData.RootDetail createRespDetail = new IC9L30326ResponseXmlData.RootDetail();
            createRespDetail.AreaList = new List<IC9L30326ResponseXmlData.AreaList>();

            if (tAreaInfoData != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (IC9L30326AreaInfoData info in tAreaInfoData)
                {
                    createRespDetail.AreaList.Add(new IC9L30326ResponseXmlData.AreaList()
                    {
                        AreaCode = info.CdTarea,
                        AreaKbn = info.KbnTarea,
                        AreaName = info.MjTAName,
                        DisplayOrder = info.NoDispodr.ToString(),
                        CapacityClass = info.CapacityTanni,
                        Capacity = info.CapacityTable.ToString(),
                        Space = info.EmptyTable.ToString(),
                        Manseki = info.KbnManseki
                    });
                }
            }

            // メモ　コピーの仕方がおかしい　直す
            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;
            createResponse.Detail.Common = detailCommon;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }


        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30326RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                //throw new L2WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
//            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                //throw new L2WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }
            // 会社コード
            //WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            //WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

#if false
            // 来店通知ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.CdNotifyVisit, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdNotifyVisit, WebServiceUtil.ValueType.OTHER);

            // 来店目的コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdRaitenMokuteki, ItemID.CdRaitenMokuteki, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdRaitenMokuteki, WebServiceUtil.ValueType.OTHER);

            // 来店目的名称
            WebServiceUtil.CheckItemValue(xmlData.Detail.MjRaitenMokuteki, ItemID.MjRaitenMokuteki, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjRaitenMokuteki, WebServiceUtil.ValueType.OTHER);

            // 待ち/預かり区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbMatiazukari, ItemID.KbMatiazukari, WebServiceUtil.ItemType.MANDATORY, ItemSize.KbMatiazukari, WebServiceUtil.ValueType.OTHER);

            // 戻り日付
            WebServiceUtil.CheckItemValue(xmlData.Detail.DdModori, ItemID.DdModori, WebServiceUtil.ItemType.MANDATORY, ItemSize.DdModori, WebServiceUtil.ValueType.OTHER);

            // 戻り時間
            WebServiceUtil.CheckItemValue(xmlData.Detail.TmModori, ItemID.TmModori, WebServiceUtil.ItemType.MANDATORY, ItemSize.TmModori, WebServiceUtil.ValueType.OTHER);
#endif
        }

        #endregion

    }
}
