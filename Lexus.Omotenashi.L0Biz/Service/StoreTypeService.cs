using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 店舗種類サービス
    /// </summary>
    public class StoreTypeService : BaseService<L0ServiceContext, L0DbAccessContext>, IStoreTypeService
    {
        #region コンストラクタ
        public StoreTypeService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        /// <summary>
        /// レクサス店か判定する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>True:レクサス店 False:レクサス店以外</returns>
        public bool IsLexus(string cdKaisya, string cdTenpo, string cdHanbaiten)
        {
            try
            {
                TBV0201MDTO dto = this.DbContext.Syamei.GetKyotuTenpoDb(cdKaisya, cdTenpo, cdHanbaiten);

                if (dto == null) return false;

                if (!string.IsNullOrWhiteSpace(dto.CdLexhan) && dto.KbDuoTenpo == "6")
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                // 例外発生時、引数の情報とエラー内容をログに出力
                Log.Info(string.Format("StoreTypeService.IsLexus Param cdKaisya:{0} cdTenpo:{1}", cdKaisya, cdTenpo));
                Log.Info(ex.Message);
                Log.Info(ex.StackTrace);

                throw;
            }
        }
    }
}
