using System.Collections.Generic;
using System;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SC9L00254Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L00254Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L00254Service(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 人単位の座席またはエリア使用情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="dtMove">移動時間</param>
        /// <returns>人単位の座席またはエリア使用情報</returns>
        public List<SC9L00254Model> GetSearchClosedCustomerSeatList(string cdKaisya, string cdTenpo, decimal cdRtt, string dtMove)
        {
            List<SC9L00254Model> seatList = new List<SC9L00254Model>();

            var dto = this.DbContext.SC9L00254.GetSearchClosedCustomerSeatList(cdKaisya, cdTenpo, cdRtt, dtMove);

            foreach (SC9L00254DTO row in dto)
            {
                // お客さま名漢字の値変換
                if (row.KbRchip == L3Constant.DB.KB_RCHIP.CHILD)
                {
                    row.KjOkyakum = "同伴者";
                }
                SC9L00254Model data = new SC9L00254Model
                {
                    DtMove = row.DtMove.ToString("HH:mm"),
                    KjOkyakum = row.KjOkyakum ?? String.Empty,
                    MjTaname = row.MjTaname,
                    MjTableNo = row.MjTableNo ?? String.Empty,
                    MjTfloorp = row.MjTfloorp,
                };
                seatList.Add(data);
            }
            return seatList;
        }

    }
}
