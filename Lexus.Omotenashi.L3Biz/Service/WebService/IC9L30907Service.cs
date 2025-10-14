using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L3Biz;           // DbUtil
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30907;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30907Service _IC9L30907 = null;
        public IIC9L30907Service IC9L30907Service
        {
            get { return _IC9L30907 ?? (_IC9L30907 = new IC9L30907Service((L3ServiceContext)this)); }
        }
    }
    #endregion
    public class IC9L30907Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30907Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30907";
        #endregion

        #region コンストラクタ
        public IC9L30907Service(L3ServiceContext context)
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
            /// 社員コード
            /// </summary>
            public static readonly string SyainCode = "004";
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
            public static readonly int SyainCode = 6;
        }
        #endregion
        
        #region メソッド
        /// <summary>
        /// 洗車情報一覧取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>洗車情報</returns>
        public List<IC9L30907CarWashInfoData> GetTCarWashInfo(string kaisyaCd, string tenpoCd, string syainCd)
        {
            // 洗車情報一覧を取得する
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetCarWashInfo"));

            L0ServiceContext l0ServiceContext = new L0ServiceContext("IC9L30907", this.ServiceContext.HanbaitenCd);
            List<WashWaitVehicleInfo> dto = l0ServiceContext.VehicleWash.GetVehicleWashList(kaisyaCd, tenpoCd, syainCd);

            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetCarWashInfo"));
            if (dto.Count < 1)
            {
                return null;
            }

            // 変換
            List<IC9L30907CarWashInfoData> list = new List<IC9L30907CarWashInfoData>();
            foreach(var item in dto){
                IC9L30907CarWashInfoData newItem = new IC9L30907CarWashInfoData();
                newItem.CD_VCL = item.cdVcl.ToString();
                newItem.CD_RTT = item.rttId.ToString();
                newItem.CD_STATUS = "";
                newItem.KN_OKYAKUSE = item.custmrSei;
                newItem.KN_OKYAKUME = item.custmrMei;
                newItem.KN_SIYOSEI = item.userSei;
                newItem.KN_SIYOMEI = item.userMei;
                newItem.DT_SAGYOKAISI = item.workStartTime.ToString("HHmm");
                newItem.DT_SAGYOKANRYO = item.workEndTime.ToString("HHmm");
                newItem.MJ_SYAMEI = item.model;
                newItem.MJ_COLOR = item.color;
                newItem.NO_NOSEIRI = item.addNumber;
                newItem.MJ_RYUUI = item.ryui;
                newItem.MJ_SNTAGYME = item.Sntagyme;    // 受付時その他ご用命
                newItem.FG_SITSUSEISO = item.interiorOnly;
                newItem.FG_SERVICE = item.fgService;    // サービス判断フラグ
                list.Add(newItem);
            }

            return list;
        }

        /// <summary>
        /// 拭き上げ情報一覧取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>拭き上げ情報</returns>
        public List<IC9L30907WipeUpInfoData> GetTWipeUpInfo(string kaisyaCd, string tenpoCd, string syainCd)
        {
            List<IC9L30907WipeUpInfoData> tWipeUpInfo = new List<IC9L30907WipeUpInfoData>();

            // 拭き上げ情報一覧取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetWipeUpInfo"));

            L0ServiceContext l0ServiceContext = new L0ServiceContext("IC9L30907", this.ServiceContext.HanbaitenCd);
            List<WashWaitVehicleInfo> dto = l0ServiceContext.VehicleWash.GetVehicleWipeList(kaisyaCd, tenpoCd, syainCd);

            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetWipeUpInfo"));
            if (dto.Count < 1)
            {
                return null;
            }

            // 変換
            List<IC9L30907WipeUpInfoData> list = new List<IC9L30907WipeUpInfoData>();
            foreach (var item in dto)
            {
                IC9L30907WipeUpInfoData newItem = new IC9L30907WipeUpInfoData();
                newItem.CD_VCL = item.cdVcl.ToString();
                newItem.CD_RTT = item.rttId.ToString();
                newItem.CD_STATUS = "";
                newItem.KN_OKYAKUSE = item.custmrSei;
                newItem.KN_OKYAKUME = item.custmrMei;
                newItem.KN_SIYOSEI = item.userSei;
                newItem.KN_SIYOMEI = item.userMei;
                newItem.DT_SAGYOKAISI = item.workStartTime.ToString("HHmm");
                newItem.DT_SAGYOKANRYO = item.workEndTime.ToString("HHmm");
                newItem.MJ_SYAMEI = item.model;
                newItem.MJ_COLOR = item.color;
                newItem.NO_NOSEIRI = item.addNumber;
                newItem.MJ_RYUUI = item.ryui;
                newItem.MJ_SNTAGYME = item.Sntagyme;    // 受付時その他ご用命
                newItem.FG_SERVICE = item.fgService;    // サービス判断フラグ
                list.Add(newItem);
            }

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
        public IC9L30907ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30907CarWashInfoData> tCarWashInfoData, List<IC9L30907WipeUpInfoData> tWipeUpInfoData, DateTime rcvDate)
        {
            IC9L30907ResponseXmlData createResponse = new IC9L30907ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30907ResponseXmlData.RootHead createRespHead = new IC9L30907ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30907ResponseXmlData.RootDetail createRespDetail = new IC9L30907ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30907ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // CarWashList値の設定
            createRespDetail.CarWashList = new IC9L30907ResponseXmlData.CarWashList();
            createRespDetail.CarWashList.CarWashInfo = new List<IC9L30907ResponseXmlData.CarWashInfo>();

            if (tCarWashInfoData != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (IC9L30907CarWashInfoData info in tCarWashInfoData)
                {
                    createRespDetail.CarWashList.CarWashInfo.Add(new IC9L30907ResponseXmlData.CarWashInfo()
                    {
                        CdVehicle = info.CD_VCL,
                        CdNotifyVisit = info.CD_RTT,
                        CdStatus = info.CD_STATUS,
                        Okyakusei = info.KN_OKYAKUSE,
                        Okyakumei = info.KN_OKYAKUME,
                        Siyousei = info.KN_SIYOSEI,
                        Siyoumei = info.KN_SIYOMEI,
                        TmKaishi = info.DT_SAGYOKAISI,
                        TmKanryo = info.DT_SAGYOKANRYO,
                        Syasyu = info.MJ_SYAMEI,
                        Iro = info.MJ_COLOR,
                        Syaban = info.NO_NOSEIRI,
                        Ryui = info.MJ_RYUUI,
                        Sntagyme = info.MJ_SNTAGYME,
                        FgSeiso = info.FG_SITSUSEISO,
                        FgService = info.FG_SERVICE,
                    });
                }
            }

            // WipeUpList値の設定
            createRespDetail.WipeUpList = new IC9L30907ResponseXmlData.WipeUpList();
            createRespDetail.WipeUpList.WipeUpInfo = new List<IC9L30907ResponseXmlData.WipeUpInfo>();

            if (tWipeUpInfoData != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (IC9L30907WipeUpInfoData info in tWipeUpInfoData)
                {
                    createRespDetail.WipeUpList.WipeUpInfo.Add(new IC9L30907ResponseXmlData.WipeUpInfo()
                    {
                        CdVehicle = info.CD_VCL,
                        CdNotifyVisit = info.CD_RTT,
                        CdStatus = info.CD_STATUS,
                        Okyakusei = info.KN_OKYAKUSE,
                        Okyakumei = info.KN_OKYAKUME,
                        Siyousei = info.KN_SIYOSEI,
                        Siyoumei = info.KN_SIYOMEI,
                        TmKaishi = info.DT_SAGYOKAISI,
                        TmKanryo = info.DT_SAGYOKANRYO,
                        Syasyu = info.MJ_SYAMEI,
                        Iro = info.MJ_COLOR,
                        Syaban = info.NO_NOSEIRI,
                        Ryui = info.MJ_RYUUI,
                        Sntagyme = info.MJ_SNTAGYME,
                        FgService = info.FG_SERVICE,
                    });
                }
            }

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            return createResponse;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30907RequestXmlData xmlData)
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
        
            // 社員コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdSyain, ItemID.SyainCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.SyainCode, WebServiceUtil.ValueType.OTHER);
        }

        #endregion

    }
}
