using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class HanbaitenCheckerService : BaseService<L0ServiceContext, L0DbAccessContext>, IHanbaitenCheckerService
    {
        public HanbaitenCheckerService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 販売店コードの存在チェック
        /// </summary>
        /// <param name="args">Main関数の引数</param>
        /// <returns>trueまたはfalse</returns>
        public string CheckHanbaitenCode(string[] args)
        {

            // 引数の存在チェック
            if (args == null || !args.Any())
            {
                return string.Empty;
            }

            // --dirを探す処理
            string hanbaitenCd = args.FirstOrDefault(value => value.StartsWith("--dir="))?.Substring("--dir=".Length);

            if (string.IsNullOrEmpty(hanbaitenCd))
            {
                throw new Exception("販売店コード必須エラー");
            }

            // 販売店コードを検索
            var getHanbaitenCd = this.DbContext.HanbaitenCheckerRepository.GetHanbaitenCd(hanbaitenCd);

            // 取得した販売店コードの存在チェック
            if (string.IsNullOrEmpty(getHanbaitenCd))
            {
                throw new Exception("販売店コード必須エラー");
            }

            return hanbaitenCd;
        }
    }
}
