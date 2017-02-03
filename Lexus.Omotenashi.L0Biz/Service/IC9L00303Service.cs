using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class IC9L00303Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L00303Service
    {
        #region コンストラクタ
        public IC9L00303Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// Beacon設定を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>Beacon設定</returns>
        public IC9L00303Model GetBeaconSetting(string kaisyaCd, string tenpoCd)
        {
            var model = new IC9L00303Model();
            // Beacon取得数取得
            model.beaconNumber = this.DbContext.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd);

            if (model.beaconNumber != 0)
            {
                // Beacon設定取得
                model.beaconSettingList = this.DbContext.IC9L00303Repository.GetBeaconSettingList(kaisyaCd, tenpoCd);
            }
            return model;
        }
        #endregion
    }
}