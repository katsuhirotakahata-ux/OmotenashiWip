using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IL3VisitorService _l3Visitor = null;

        public IL3VisitorService L3Visitor
        {
            get { return _l3Visitor ?? (_l3Visitor = new L3VisitorService(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class L3VisitorService : BaseService<L3ServiceContext, L3DbAccessContext>, IL3VisitorService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public L3VisitorService(L3ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// スタッフ行動マスタ取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30321Model.WorkCategory> GetStaffActions(string funcId, CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart("L3Visitor", UserId));

            foreach (StaffActionM_DTO row in DbContext.Visitor.GetStaffActions(funcId, ck.KaisyaCd, ck.TenpoCd))
            {
                var item = new SC9L30321Model.WorkCategory(row.MjAction, row.KbAction, row.KbColor, row.KbDetail1, row.KbDetail2, row.NoOrder);
                yield return item;
            }
        }

        /// <summary>
        /// タブマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <returns></returns>
        public SC9L30336Model GetTabMaster(string funcId, CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart("L3Visitor", UserId));

            var result = new SC9L30336Model();
            foreach (TabM_DTO row in DbContext.Visitor.GetTabMaster(funcId, ck.KaisyaCd, ck.TenpoCd))
            {
                result.Tabs.AddNew(row.CdVtab, row.MjVtab, row.MjVtabUrl);
            }
            return result;
        }
    }
}
