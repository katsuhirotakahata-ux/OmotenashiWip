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
        #endregion
    }
}
