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
    /// IC9L20136_顔認証紐付結果取得IF
    /// </summary>
    class IC9L20136Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20136Service
    {
        #region コンストラクタ

        public IC9L20136Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20136ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)//,List<IC9L20136ResultLinkingInfomation> data)
        {
            // Responseクラス生成
            IC9L20136ResponseXmlData createResponse = new IC9L20136ResponseXmlData();
            
            // Headerクラスに値をセット
            IC9L20136ResponseXmlData.RootHead createRespHead = new IC9L20136ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Commonクラス生成
            IC9L20136ResponseXmlData.DetailCommon createRespCommon = new IC9L20136ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // ResultLinkingKaoImageListクラス生成
            IC9L20136ResponseXmlData.DetailResultLinkingKaoImageList ResultLinkingKaoImageList = new IC9L20136ResponseXmlData.DetailResultLinkingKaoImageList();
            ResultLinkingKaoImageList.ResultLinkingInfomation = new List<IC9L20136ResponseXmlData.ResultLinkingInfomation>();
            ResultLinkingKaoImageList.ResultLinkingInfomation.Add(new IC9L20136ResponseXmlData.ResultLinkingInfomation()
            {
                IdKaoTouroku = "dummy",
                IdCustomer = "dummy",
                MjKaoImageSPath = "dummy",
                MjKaoImageLPath = "dummy"
            });
            // TODO: DB設計が決まり次第、値を格納
            /* if (data != null)
             * {
             *      data.ForEach(x => ResultLinkingKaoImageList.ResultLinkingInfomation.Add(new IC9L20132ResponseXmlData.ResultLinkingInfomation()
             *      {
             *          IdKaoTouroku = x.XXXX,
             *          IdCustomer = x.XXXX,
             *          MjKaoImageSPath = x.XXXX,
             *          MjKaoImageLPath = x.XXXX
             *      }));
             * }
             */

            // Detailクラス生成
            IC9L20136ResponseXmlData.RootDetail createRespDetail = new IC9L20136ResponseXmlData.RootDetail()
            {
                Common = createRespCommon,
                ResultLinkingKaoImageList = ResultLinkingKaoImageList
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            return createResponse;
        }

        #endregion
    }
}
