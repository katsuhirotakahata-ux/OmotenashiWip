using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30321Service _SC9L30321 = null;

        public ISC9L30321Service SC9L30321
        {
            get { return _SC9L30321 ?? (_SC9L30321 = BizProxy<ISC9L30321Service>.Create(new SC9L30321Service(this))); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30321Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30321Service
    {
        private const string FUNC_ID = "SC9L30321";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30321Service(L3ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        public SC9L30321Model GetStaffSchedule(CommonKey ck, string cdSyain)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var result = new SC9L30321Model();

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetMaxSeqNoStaffSchedule"));
            var seqNo = DbContext.Visitor.GetMaxSeqNoStaffSchedule(FUNC_ID, ck.KaisyaCd, ck.TenpoCd, cdSyain, DateTime.Now.Date, DbContext.TransactionHolder.Transaction);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetStaffSchedule"));
            var dto = DbContext.SC9L30321.GetStaffSchedule(ck.KaisyaCd, ck.TenpoCd, cdSyain, seqNo);

            result.Destination = dto.Destination.Trim();
            DateTime retTime = new DateTime();
            result.ReturnTime = DateTime.TryParse(dto.ReturnTime, out retTime) == true ? retTime.ToString("HH:mm") : "";
            result.Status = dto.Status;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return result;
        }

        /// <summary>
        /// スタッフスケジュール登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdSyain"></param>
        /// <param name="dst"></param>
        /// <param name="category"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public int RegistStaffSchedule(CommonKey ck, string cdSyain, string dst, string category, string startDate, string endDate)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId, cdSyain));

            var now = DateTime.Now;
            var sd = DateTime.Parse(startDate);
            var dto = new StaffScheduleT_DTO(FUNC_ID, UserId);
            dto.CdKaisya = ck.KaisyaCd;
            dto.CdTenpo = ck.TenpoCd;
            dto.CdSyain = cdSyain.PadRight(6);
            dto.KbSchedule = category;
            if (category == L3Constant.DB.KB_SCHEDULE.GOING_OUT)
            {
                dto.MjSchedule = dst;
            }
            dto.DtSchedule = sd.Date;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, dto.TableName + "-GetMaxSeqNoStaffSchedule"));
            dto.NoSeq = DbContext.Visitor.GetMaxSeqNoStaffSchedule(FUNC_ID, ck.KaisyaCd, ck.TenpoCd, cdSyain.PadRight(6), sd.Date, DbContext.TransactionHolder.Transaction) + 1;
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, dto.TableName + "-GetMaxSeqNoStaffSchedule"));

            dto.DtScheduleStart = DateTime.Parse(startDate);
            if (String.IsNullOrEmpty(endDate))
            {
                dto.DtScheduleEnd = null;
            }
            else
            {
                dto.DtScheduleEnd = DateTime.Parse(endDate);
            }
            dto.DtSakusei = now;
            dto.DtKosin = now;

            DbContext.Visitor.InsertStaffSchedule(ck.KaisyaCd, ck.TenpoCd, dto);
            //DbContext.Insert<StaffScheduleT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId, cdSyain));
            return ReturnCode.SUCCESS;
        }
    }
}
