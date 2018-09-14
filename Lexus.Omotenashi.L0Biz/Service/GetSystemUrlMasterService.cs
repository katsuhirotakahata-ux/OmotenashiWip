using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// システムURLマスタ取得APIクラス
    /// </summary>
    public class GetSystemUrlMasterService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetSystemUrlMasterService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public GetSystemUrlMasterService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// システムURLマスタより設定値情報を取得する。
        /// </sammary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kbUrl">URL区分</param>
        /// <exception cref="ArgumentException">引数必須エラー時に送出</exception>
        /// <returns>null:取得0件</returns>
        /// <returns>SystemUrlMasterModel(システムURL情報)</returns>
        public SystemUrlMasterModel GetSystemUrlMaster(string kaisyaCd, string tenpoCd, string kbUrl)
        {
            // kaisyaCd, kbUrlいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrWhiteSpace(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrWhiteSpace(kbUrl))
            {
                throw new ArgumentException("kbUrl");
            }


            // DBアクセス層の呼び出し
            List<SystemUrlMasterDTO> systemurlmasterList = this.DbContext.GetSystemUrlMaster.GetSystemUrlMaster(kaisyaCd, tenpoCd, kbUrl);

            if (systemurlmasterList == null || !systemurlmasterList.Any())
            {
                return null;
            }

            return new SystemUrlMasterModel()
            {
                KbUrl = systemurlmasterList[0].KbUrl,
                MjUrl = systemurlmasterList[0].MjUrl
            };
        }

        #endregion
    }
}