using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class SC9L30336Service : BaseService<L3ServiceContext, L3DbAccessContext>
    {
        private const string FUNC_ID = "SC9L30336";

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30336Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// お客様タブマスタ取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public SC9L30336Model GetTabMaster(CommonParameter cp)
        {
            Log.Trace(cp.TraceProgress("GetTabMaster"));
            var model = ServiceContext.L3Visitor.GetTabMaster(FUNC_ID, cp);
#if DEBUG
            model.Tabs = model.Tabs.Select(t =>
            {
                t.Address = t.Address.Replace("/L3", string.Empty);
                return t;
            }).ToList();
#endif
            return model;
        }
    }
}
