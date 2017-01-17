using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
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
        /// 各部品へのパラメータ
        /// </summary>
        public parameter parameter { get; set; }


        /// <summary>
        /// 各部品のパラメータの保持
        /// </summary>
        public DetailPartsModel partsData { get; set; }


        /// <summary>
        /// パラメータを設定
        /// </summary>
        public void setParameter(SC9L30303_DTO para) 
        {

            this.parameter.idVehicle = para.idVehicle;            /* 車両ID */
            this.parameter.idCustomer = para.idCustomer;          /* 顧客ID */
            this.parameter.idCustomerChip = para.idCustomerChip;  /* 顧客ID(チップ) */
            this.parameter.idTodo = para.idTodo;                  /* ToDoID */
            this.parameter.cdYoyaku = para.cdYoyaku;              /* 予約ID */
            this.parameter.dtYoyaku = para.dtYoyaku;              /* 予約日 */

        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30303Model() 
        {
            // 初期化
            parameter = new parameter();
            partsData = new DetailPartsModel();
        }
    }

    public class parameter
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
        /// チップ番号
        /// </summary>
        public decimal noChip { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal? idVehicle { get; set; }

        /// <summary>
        /// 顧客ID(チップ)    
        /// </summary>
        public decimal? idCustomerChip { get; set; }

        /// <summary>
        /// 顧客ID    
        /// </summary>
        public decimal? idCustomer { get; set; }

        /// <summary>
        /// 来店通知ID    
        /// </summary>
        public decimal? idRtt { get; set; }

        /// <summary>
        /// ToDoID    
        /// </summary>
        public decimal? idTodo { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? cdYoyaku { get; set; }

        /// <summary>
        /// 予約日    
        /// </summary>
        public string dtYoyaku { get; set; }
    }
}
