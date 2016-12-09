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
using Lexus.Omotenashi.L3.DbUtil;       // L3CommonUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30326;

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

            // 会社コード
            WebServiceUtil.CheckItemValue(kaisyaCd, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(tenpoCd, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            List<IC9L30326AreaInfoDataDTO> dto = DbContext.IC9L30326.GetTAreaInfo(kaisyaCd, tenpoCd);
            if (dto.Count < 1)
            {
                return null;
            }

            // 変換
            List<IC9L30326AreaInfoData> list = new List<IC9L30326AreaInfoData>();
            L3CommonUtil.SetDTOListValueFromDTOList<IC9L30326AreaInfoData, IC9L30326AreaInfoDataDTO>(list, dto);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return list;
        }

#if false
        /// <summary>
        /// DataTableの項目値をDTOに設定する
        /// </summary>
        /// <param name="dto">DTO</param>
        /// <param name="dt">DataTable</param>
        public static void SetDTOValueFromDataTable(object obj, DataTable dt)
        {
            // DB列名を設定されたDTOプロパティを取得する
            IEnumerable<PropertyInfo> properties = obj.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            if (dt.Rows.Count > 0)
            {
                // DTOのプロパティに紐付いたDataTableの値を設定する
                foreach (PropertyInfo p in properties)
                {
                    // DTO項目のColumnAttributeを取得する
                    CustomAttributeData columnAttribute = p.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                    // DTO項目がColumnAttributeを設定された場合
                    if (columnAttribute != null)
                    {
                        // 列名
                        string columnNm = columnAttribute.ConstructorArguments[0].Value.ToString();
                        if (dt.Columns.Contains(columnNm) && !(dt.Rows[0][columnNm] is DBNull))
                        {
                            SetValue(obj, p, columnNm, dt.Rows[0][columnNm]);
                        }
                    }
                }
            }
        }
#endif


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
            IC9L30326ResponseXmlData.RootDetail createRespDetail = new IC9L30326ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30326ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // AreaList値の設定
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
                        Capacity = info.CapacityTable.ToString(),
                        Space = info.EmptyTable.ToString(),
                        Manseki = info.KbnManseki
                    });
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
        public void CheckXmlData(IC9L30326RequestXmlData xmlData)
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
        }

        #endregion

    }
}
