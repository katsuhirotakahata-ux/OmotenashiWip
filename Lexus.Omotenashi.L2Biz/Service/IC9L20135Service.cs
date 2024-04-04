using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20135_カメラ設置場所一覧取得IF
    /// </summary>
    class IC9L20135Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20135Service
    {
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

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20135Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>ゲートカメラ情報</returns>
        public List<IC9L20135GateCameraData> GetGateCameraInfo(string kaisyaCd, string tenpoCd, string shainCd)
        {
            // 非通知種別情報を取得
            DataTable dt = this.DbContext.IC9L20135Repository.GetGateCameraInfo(kaisyaCd, tenpoCd, shainCd);
            
            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<IC9L20135GateCameraData> list = new List<IC9L20135GateCameraData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            foreach (IC9L20135GateCameraData data in list)
            {
                // ウォッチ表示選択状態に登録がないレコードは追加
                if (data.FlSelection == null)
                {
                    data.FlSelection = BOOL.True;
                    DbContext.IC9L20133Repository.InsertGateCameraWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdGcamera, data.FlSelection);
                }
            }

            return list;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="data">ゲートカメラ情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20135ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L20135GateCameraData> data, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20135ResponseXmlData createResponse = new IC9L20135ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20135ResponseXmlData.RootHead createRespHead = new IC9L20135ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20135ResponseXmlData.DetailCommon detailCommon = new IC9L20135ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            IC9L20135ResponseXmlData.GateCameraList gateCameraList = new IC9L20135ResponseXmlData.GateCameraList();
            gateCameraList.GateCameraInformation = new List<IC9L20135ResponseXmlData.GateCameraInformation>();

            if (data != null)
            {
                data.ForEach(x => gateCameraList.GateCameraInformation.Add(new IC9L20135ResponseXmlData.GateCameraInformation()
                {
                    GateCameraCode = x.CdGcamera.Trim(),
                    GateCameraName = x.MjGcameranm,
                    DisplayOrder = x.NoDispodr.ToString(),
                    ParkingAreaCode = x.CdParea,
                    Selection = x.FlSelection,
                }));
            }

            // Detailクラスに値をセット
            IC9L20135ResponseXmlData.RootDetail createRespDetail = new IC9L20135ResponseXmlData.RootDetail()
            {
                Common = detailCommon,
                GateCameraList = gateCameraList
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            return createResponse;
        }

        #endregion
    }
}
