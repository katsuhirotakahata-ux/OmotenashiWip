using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30321Repository _SC9L30321 = null;
        public ISC9L30321Repository SC9L30321
        {
            get { return _SC9L30321 ?? (_SC9L30321 = new SC9L30321Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30321Repository : L3BaseRepository, ISC9L30321Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30321Repository(L3DbAccessContext context)
            : base(context)
        {
        }

        public int RegistStaffSchedule(string cdKaisya, string cdTenpo, string cdSyain, string dst, string category, DateTime startDate, DateTime endDate)
        {
            return 0;
        }
    }
}
