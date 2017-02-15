using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L3Biz; 
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Interface.WebService;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30414Service _IC9L30414 = null;
        public IIC9L30414Service IC9L30414Service
        {
            get { return _IC9L30414 ?? (_IC9L30414 = new IC9L30414Service((L3ServiceContext)this)); }
        }
    }
    #endregion
        
    /// <summary>
    /// 洗車待ち時間取得IFのサービスクラスのインターフェース
    /// </summary>
    class IC9L30414Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30414Service
    {
        #region コンストラクタ
        public IC9L30414Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="carWashWaitTime">洗車待ち時間</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30414ResponseXmlData CreateResponseXml(string retCode, string msg, int carWashWaitTime, DateTime rcvDate)
        {
            IC9L30414ResponseXmlData response = new IC9L30414ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30414ResponseXmlData.RootHead respHead = new IC9L30414ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30414ResponseXmlData.RootDetail respDetail = new IC9L30414ResponseXmlData.RootDetail()
            {
                ResultCode = retCode,
                Message = msg,
                DispKbn = string.Empty, // TODO:バレンタイン対応時点では空で返す。
                WaitTime = carWashWaitTime.ToString()
            };

            //Header,Detailにセットした値をResponseに反映
            response.Head = respHead;
            response.Detail = respDetail;

            return response;
        }
        #endregion
    }
}
