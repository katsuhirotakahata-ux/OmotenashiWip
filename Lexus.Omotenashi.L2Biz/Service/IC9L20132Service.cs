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
    /// IC9L20132_カメラ設置場所一覧取得IF
    /// </summary>
    class IC9L20132Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20132Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20132Service(L2ServiceContext serviceContext)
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
        /// <returns>ゲートカメラ情報</returns>
        public List<IC9L20132GateCameraData> GetGateCameraInfo(string kaisyaCd, string tenpoCd)
        {
            // 非通知種別情報を取得
            DataTable dt = this.DbContext.IC9L20132Repository.GetGateCameraInfo(kaisyaCd, tenpoCd);
            
            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<IC9L20132GateCameraData> list = new List<IC9L20132GateCameraData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
        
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
        public IC9L20132ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L20132GateCameraData> data, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20132ResponseXmlData createResponse = new IC9L20132ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20132ResponseXmlData.RootHead createRespHead = new IC9L20132ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20132ResponseXmlData.DetailCommon detailCommon = new IC9L20132ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            IC9L20132ResponseXmlData.GateCameraList gateCameraList = new IC9L20132ResponseXmlData.GateCameraList();
            gateCameraList.GateCameraInformation = new List<IC9L20132ResponseXmlData.GateCameraInformation>();

            if (data != null)
            {
                data.ForEach(x => gateCameraList.GateCameraInformation.Add(new IC9L20132ResponseXmlData.GateCameraInformation()
                {
                    GateCameraCode = x.CdGcamera.Trim(),
                    GateCameraName = x.MjGcameranm,
                    DisplayOrder = x.NoDispodr.ToString(),
                    ParkingAreaCode = x.CdParea
                }));
            }

            // Detailクラスに値をセット
            IC9L20132ResponseXmlData.RootDetail createRespDetail = new IC9L20132ResponseXmlData.RootDetail()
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
