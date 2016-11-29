using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30328Service _SC9L30328 = null;

        public ISC9L30328Service SC9L3032
        {
            get { return _SC9L30328 ?? (_SC9L30328 = new SC9L30328Service(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30328Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30328Service
    {
        private const string FUNC_ID = "SC9L30328";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30328Service(L3ServiceContext context)
            : base(context)
        {
        }

        public class AreaDate
        {

            /// <summary>
            /// 席数
            /// </summary>
            public string sekiSu { get; set; }

            /// <summary>
            /// 利用中テーブル数
            /// </summary>
            public string tableSu { get; set; }

            /// <summary>
            /// 残テーブル数
            /// </summary>
            public string zanTableSu { get; set; }

            /// <summary>
            /// 満席フラグ
            /// </summary>
            public string manseki { get; set; }
        }

        /// <summary>
        /// エリア単位情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="areaCd"></param>
        //public Area GetAreaData(CommonKey ck, string areaCd)
        //{
        //    var areaData = this.DbContext.SC9L30302.GetAreaData(ck.KaisyaCd, ck.TenpoCd, areaCd);
        //    var dict = CreateDict(areaData);

        //    return JoinVisitorInfo(ck, dict).First();
        //}

        /// <summary>
        /// DBからの取得データを辞書に詰め替え
        /// </summary>
        /// <param name="areaInfo"></param>
        /// <returns></returns>
        private Dictionary<string, Area> CreateDict(DataTable areaInfo)
        {
            var dict = new Dictionary<string, Area>();
            foreach (DataRow row in areaInfo.Rows)
            {
                var tarea = row[TenpoAreaM_DTO.CD_TAREA].ToString();
                if (!dict.ContainsKey(tarea))
                {
                    dict[tarea] = new Area()
                    {
                        areaCd = tarea,
                        name = row[TenpoAreaM_DTO.MJ_TANAME].ToString(),
                        category = row[TenpoAreaM_DTO.KB_TAREA].ToString(),
                        cameraCd = row[WebCameraM_DTO.CD_CAMERA].ToString(),
                        kbManseki = row[TenpoAreaM_DTO.KB_MANSEKI].ToString(),
                        seatAvailableCategory = row[TenpoAreaM_DTO.KB_DISPCAPA].ToString(),
                        visitors = new List<Visitor>()
                    };
                    if (row[VisitorDispAreaM_DTO.NO_DISPAREA] != DBNull.Value)
                    {
                        dict[tarea].dispAreaNo.Add(Decimal.ToInt32((decimal)row[VisitorDispAreaM_DTO.NO_DISPAREA]));
                    }
                }
                else
                {
                    if (row[VisitorDispAreaM_DTO.NO_DISPAREA] != DBNull.Value)
                    {
                        dict[tarea].dispAreaNo.Add(Decimal.ToInt32((decimal)row[VisitorDispAreaM_DTO.NO_DISPAREA]));
                    }
                }
                var dt = DbContext.SC9L30302.GetTableNums(row[TenpoAreaM_DTO.CD_KAISYA].ToString(), row[TenpoAreaM_DTO.CD_TENPO].ToString(), tarea);
                dict[tarea].tables = dt.AsEnumerable()
                    .Select(r => new Table { no = r[TenpoAreaTableM_DTO.CD_TABLE_NO].ToString(), people = Decimal.ToInt32((decimal)r[TenpoAreaTableM_DTO.NO_PEOPLE]) })
                    .ToList();
            }

            // 表示区画設定を画面側で利用しやすい形に整形
            //FormatDisplayLayout(dict);

            return dict;
        }
    }
}
