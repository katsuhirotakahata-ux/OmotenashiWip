using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.L3Biz;           // DbUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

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

        #region コンストラクタ
        /// <summary>
        /// 洗車情報一覧取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>エリア情報</returns>
        public List<IC9L30907CarWashInfoData> GetTCarWashInfo(string kaisyaCd, string tenpoCd)
        {
            List<IC9L30907CarWashInfoData> tCarWashInfo = new List<IC9L30907CarWashInfoData>();

            return tCarWashInfo;
        }

        /// <summary>
        /// 拭き上げ情報一覧取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>エリア情報</returns>
        public List<IC9L30907WipeUpInfoData> GetTWipeUpInfo(string kaisyaCd, string tenpoCd)
        {
            List<IC9L30907WipeUpInfoData> tWipeUpInfo = new List<IC9L30907WipeUpInfoData>();

            return tWipeUpInfo;
        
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
            IC9L30907ResponseXmlData responseData = new IC9L30907ResponseXmlData();

            return responseData;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30907RequestXmlData xmlData)
        { 
        
        }

        #endregion

    }
}
