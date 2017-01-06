using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30402Service _SC9L30402 = null;

        public ISC9L30402Service SC9L30402
        {
            get { return _SC9L30402 ?? (_SC9L30402 = new SC9L30402Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30402Service :  BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30402Service
    {
        /// <summary>
        /// ステータス文字
        /// </summary>
        private readonly string[] statuses = new[] { "待", "預", "外", "納" };

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30402Service(L3ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// エリア情報取得
        /// </summary>
        /// <param name="areaCds"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402Model.AreaInfo> GetAreaInfo(CommonKey ck)
        {
            foreach (var row in DbContext.SC9L30402.GetAreaInfo(ck.KaisyaCd, ck.TenpoCd))
            {
                var availabe = ServiceContext.parkingArea.Get(ck);
                var res = new SC9L30402Model.AreaInfo(row.AreaName, row.PAreaCd, availabe.Count);
                res.order = row.DispOrder;
                yield return res;
            }
        }

        /// <summary>
        /// エリアに紐づく車両データを取得
        /// </summary>
        /// <param name="areaCds"></param>
        /// <returns></returns>
        public IDictionary<string, IList<SC9L30402Model.CarInfo>> GetAreaData(CommonKey ck, IList<string> areaCds)
        {
            var dict = new Dictionary<string, IList<SC9L30402Model.CarInfo>>();

            foreach (var i in Enumerable.Range(0, 20))
            {
                var ci = new SC9L30402Model.CarInfo();

                ci.carId = i;
                ci.firstName = "名前";
                ci.lastName = "苗字";
                ci.carModel = "LS";
                ci.carColor = "黒";
                ci.carNo = "02" + i.ToString().PadLeft(2, '0');
                ci.purpose = "洗車";
                ci.status = statuses[i % statuses.Count()];
                ci.workStatusCode = i % 5;
                ci.date = "12/14";
                ci.time = "10:" + i.ToString().PadLeft(2, '0');
                ci.orderDate = "12/14";
                ci.orderTime = "10:" + i.ToString().PadLeft(2, '0');
                ci.redirectTime = "12:" + i.ToString().PadLeft(2, '0');
                ci.staffName = "スタッフ" + i + "姓";

                if (i < 5)
                {
                    if (!dict.ContainsKey("01"))
                        dict["01"] = new List<SC9L30402Model.CarInfo>();
                    dict["01"].Add(ci);
                }
                else
                {
                    if (!dict.ContainsKey("02"))
                        dict["02"] = new List<SC9L30402Model.CarInfo>();
                    dict["02"].Add(ci);
                }
            }

            return dict;
        }

        /// <summary>
        /// 回送車リスト取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402Model.CarInfo> GetKaisoList(CommonKey ck)
        {
            foreach (var i in Enumerable.Range(0, 16))
            {
                var ci = new SC9L30402Model.CarInfo();

                ci.carId = i;
                ci.firstName = "名前";
                ci.lastName = "苗字";
                ci.carModel = "LS";
                ci.carColor = "黒";
                ci.carNo = "02" + i.ToString().PadLeft(2, '0');
                ci.purpose = "洗車";
                ci.status = statuses[i % statuses.Count()];
                ci.workStatusCode = i % 5;
                ci.date = "12/14";
                ci.time = "10:" + i.ToString().PadLeft(2, '0');
                ci.orderDate = "12/14";
                ci.orderTime = "10:" + i.ToString().PadLeft(2, '0');
                ci.redirectTime = "12:" + i.ToString().PadLeft(2, '0');
                ci.staffName = "スタッフ" + i + "姓";

                yield return ci;
            }
        }
    }
}
