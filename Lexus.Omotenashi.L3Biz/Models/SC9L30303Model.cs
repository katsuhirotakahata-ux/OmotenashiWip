using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30303;

namespace Lexus.Omotenashi.L3Biz.Models.SC9L30303
{
    /// <summary>
    /// お客様詳細画面モデル
    /// </summary>
    public class SC9L30303Model
    {

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public int? cdVehicle { get; set; }

        /// <summary>
        /// 顧客ID    
        /// </summary>
        public int? cdCustomer { get; set; }

        /// <summary>
        /// 来店通知ID    
        /// </summary>
        public int idRtt { get; set; }


        /// <summary>
        /// パラメータを設定
        /// </summary>
        public void setParameter(SC9L30303_DTO para) 
        {
            this.cdVehicle = para.cdVehicle;       /* 車両ID */
            this.cdCustomer = para.cdCustomer;     /* 顧客ID */
        }
    }
}
