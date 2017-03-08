using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// お客様表示名取得サービス
    /// </summary>
    public class GetCustomerDisplayNameService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetCustomerDisplayNameService
    {
        #region コンストラクタ
        public GetCustomerDisplayNameService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 予約がある時の表示名
        /// </summary>
        private const string RESERVATION_CUSTOMERS = "予約お客様";

        /// <summary>
        /// 予約がない時の表示名
        /// </summary>
        private const string NEW_CUSTOMERS = "新規お客様";

        /// <summary>
        /// 項目コード：おもてなし顧客基本
        /// </summary>
        private const string TVWL010T_CODE = "01";
        #endregion

        /// <summary>
        /// お客様表示名を取得する
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>お客様表示名</returns>
        public CustomerDisplayNameModel GetCustomerDisplayName(decimal cstmrCd)
        {
            // お客様名と予約IDを取得
            CustomerDisplayNameDTO dto = this.DbContext.GetCustomerDisplayName.GetCustomerDisplayName(cstmrCd);

            // データが取得出来なかった場合、データ存在エラーを返す
            if (dto == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Existence + TVWL010T_CODE, WebServiceUtil.ErrorTypeMessage.Existence);
            }

            // 戻り値作成
            CustomerDisplayNameModel model = new CustomerDisplayNameModel();

            // お客様カナ名があれば、お客様カナ名をセットする
            if (!string.IsNullOrEmpty(dto.KnOkyakuse) || !string.IsNullOrEmpty(dto.KnOkyakume))
            {
                model.KnOkyakum = dto.KnOkyakuse;
                if (!string.IsNullOrEmpty(model.KnOkyakum) && !string.IsNullOrEmpty(dto.KnOkyakume))
                {
                    model.KnOkyakum += " ";
                }
                model.KnOkyakum += dto.KnOkyakume;
            }

            // お客様名漢字があれば、お客様名漢字をセットする
            if (!string.IsNullOrEmpty(dto.KjOkyakum))
            {
                model.KjOkyakum = dto.KjOkyakum;
            }
            
            // お客様表示名が取得出来なかった場合、予約情報を元にお客様表示名をセットする
            if (string.IsNullOrEmpty(model.KnOkyakum) && string.IsNullOrEmpty(model.KjOkyakum))
            {
                // 予約IDがあれば予約お客様、なければ新規お客様をセットする
                if (!string.IsNullOrEmpty(dto.CdYoyaku))
                {
                    model.KjOkyakum = RESERVATION_CUSTOMERS;
                }
                else
                {
                    model.KjOkyakum = NEW_CUSTOMERS;
                }
            }
            return model;
        }
    }
}
