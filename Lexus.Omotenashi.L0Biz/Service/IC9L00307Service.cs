using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class IC9L00307Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L00307Service
    {
        #region コンストラクタ
        public IC9L00307Service(L0ServiceContext serviceContext)
            : base(serviceContext)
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
            /// 社員コード
            /// </summary>
            public static readonly string ShainCode = "004";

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
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 社員コード
            /// </summary>
            public static readonly int ShainCode = 6;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;
        }

        /// <summary>
        /// 成否を表す定数
        /// </summary>
        public static class BOOL
        {
            /// <summary>
            /// False
            /// </summary>
            public static readonly string False = "0";

            /// <summary>
            /// True
            /// </summary>
            public static readonly string True = "1";
        }

        #endregion

        #region メソッド
        /// <summary>
        /// 工程情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>工程情報</returns>
        public List<IC9L00307DTO> GetProcessList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            // 工程情報取得
            List<IC9L00307DTO> list = this.DbContext.IC9L00307Repository.GetProcessList(kaisyaCd, tenpoCd, shainCd);

            foreach (IC9L00307DTO dto in list)
            {
                // ウォッチ表示選択状態に登録がないレコードは追加
                if (dto.FlSelection == null)
                {
                    dto.FlSelection = BOOL.True;
                    dto.FlNotification = BOOL.True;
                    dto.FlOwnAssignedOnly = BOOL.False;
                    DbContext.IC9L00305Repository.InsertProcessWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, dto.CdProcess, dto.FlSelection, dto.FlNotification, dto.FlOwnAssignedOnly);
                }
            }

            return list;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="creCommon">Common値</param>
        /// <param name="list">工程情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L00307ResponseXmlData CreateResponseXml(IC9L00307ResponseXmlData.DetailCommon creCommon, List<IC9L00307DTO> list, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L00307ResponseXmlData createResponse = new IC9L00307ResponseXmlData();

            // Headerクラスに値をセット
            IC9L00307ResponseXmlData.RootHead createRespHead = new IC9L00307ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L00307ResponseXmlData.RootDetail createRespDetail = new IC9L00307ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = creCommon;


            // ProcessList値の設定
            createRespDetail.ProcessList = new List<IC9L00307ResponseXmlData.ProcessList>();
            foreach (IC9L00307DTO dto in list)
            {
                createRespDetail.ProcessList.Add(new IC9L00307ResponseXmlData.ProcessList(dto));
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
        public void CheckXmlData(IC9L00307RequestXmlData xmlData)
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

            // 社員コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdShain, ItemID.ShainCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.ShainCode, WebServiceUtil.ValueType.OTHER);
        }
        #endregion
    }
}