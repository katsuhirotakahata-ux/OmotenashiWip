using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class FloorInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, IFloorInfoService
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public FloorInfoService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 店内フロア一覧取得
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <returns></returns>
        public List<TFloorInfo> GetTFloorInfo(CommonParameter cp)
        {
            var result = new List<TFloorInfo>();
            result.Add(new TFloorInfo { 
                TFloorCd = "01",
                TAreaCd = "04",
                TAreaMj = "1Fラウンジ"
            });
            result.Add(new TFloorInfo
            {
                TFloorCd = "02",
                TAreaCd = "14",
                TAreaMj = "2Fラウンジ"
            });
            result.Add(new TFloorInfo
            {
                TFloorCd = "02",
                TAreaCd = "18",
                TAreaMj = "Lラウンジ"
            });
            result.Add(new TFloorInfo
            {
                TFloorCd = "02",
                TAreaCd = "15",
                TAreaMj = "個室"
            });
            result.Add(new TFloorInfo
            {
                TFloorCd = "06",
                TAreaCd = "06",
                TAreaMj = "1Fショールーム"
            });
            result.Add(new TFloorInfo
            {
                TFloorCd = "02",
                TAreaCd = "17",
                TAreaMj = "2Fショールーム"
            });

            return result;
        }
    }
}
