using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class TenpoFloorService : BaseService<L0ServiceContext, L0DbAccessContext>, ITenpoFloorService
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public TenpoFloorService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド
        /// <summary>
        /// 店内フロア一覧取得
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <returns></returns>
        public List<TenpoFloorModel> GetTFloorInfo(CommonParameter cp)
        {

            // 入力チェック
            if (string.IsNullOrEmpty(cp.cdKaisya))
            {
                throw new ArgumentException("Argment Err (AC9L30335  kaisyaCd)");
            }
            if (string.IsNullOrEmpty(cp.cdTenpo))
            {
                throw new ArgumentException("Argment Err (AC9L30335  tenpoCd)");
            }

            // 店内フロア情報を取得
            List<TenpoFloorDTO> list = new List<TenpoFloorDTO>();
            Log.Trace(cp.TraceProgress(string.Format("GetTFloorInfo. kaisyaCd:{0}, tenpoCd:{1}", cp.cdKaisya, cp.cdTenpo)));
            list = this.DbContext.TenpoFloorRepository.GetTFloorInfo(cp.cdKaisya, cp.cdTenpo);

            // 取得情報の格納
            var floorInfo = new List<TenpoFloorModel>();
            foreach (TenpoFloorDTO dto in list)
            {
                var data = new TenpoFloorModel
                {
                    TFloorCd = dto.CdTfloor,
                    TAreaCd = dto.CdTarea,
                    TAreaMj = dto.MjTaname
                };

                floorInfo.Add(data);
            }

            return floorInfo;
        }
        #endregion
    }
}
