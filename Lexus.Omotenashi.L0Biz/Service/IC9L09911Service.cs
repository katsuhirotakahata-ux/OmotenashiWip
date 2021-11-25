using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// ai21運用情報連携登録サービスクラス
    /// </summary>
    public class IC9L09911Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L09911Service
    {
        #region 定数

        /// <summary>
        /// プログラムID定数
        /// </summary>
        private const string StrProgramId = "IC9L09911";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L09911Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="detail">Detailクラス</param>
        /// <param name="rcvDate">受信時間</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L09911ResponseXmlData CreateResponseXml(IC9L09911ResponseXmlData.RootDetail detail, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L09911ResponseXmlData createResponse = new IC9L09911ResponseXmlData();

            // Headerクラスに値をセット
            IC9L09911ResponseXmlData.RootHead createRespHead = new IC9L09911ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = detail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }
        #endregion
    }
}
