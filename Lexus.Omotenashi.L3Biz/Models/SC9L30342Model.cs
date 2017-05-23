using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;

namespace Lexus.Omotenashi.L3Biz.Models
{
    #region 検索
    /// <summary>
    /// 検索結果情報
    /// </summary>
    public class SC9L30342Model
    {
        #region 変数

        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 検索種別
        /// </summary>
        public int KbSearch { get; set; }

        /// <summary>
        /// 検索入力
        /// </summary>
        public string MjSearch { get; set; }

        /// <summary>
        /// 検索結果顧客情報
        /// </summary>
        public SearchCustomerInfo[] searchCustomers { get; set; }

        #endregion


        /// <summary>
        /// 検索結果顧客情報
        /// </summary>
        public class SearchCustomerInfo
        {
            /// <summary>
            /// 来店通知ID
            /// </summary>
            public decimal CdRtt { get; set; }

            /// <summary>
            /// チップNo
            /// </summary>
            public decimal NoRchip { get; set; }

            /// <summary>
            /// 使用者名漢字
            /// </summary>
            public string KjSiyo { get; set; }

            /// <summary>
            /// 車番
            /// </summary>
            public string MjNoToroku { get; set; }

            /// <summary>
            /// 受付時来店目的名称
            /// </summary>
            public string MjUmokuteki { get; set; }

            /// <summary>
            /// エリア名
            /// </summary>
            public string MjAName { get; set; }

            /// <summary>
            /// フロアコード
            /// </summary>
            public string CdTFloor { get; set; }

            /// <summary>
            /// Url
            /// </summary>
            public string Url { get; set; }

        }

        #region メソッド
        /// <summary>
        /// 検索結果パラメータ設定
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="customerDTO">顧客情報が格納されているDTO</param>
        /// </summary>
        public void setParameter(string kaisyaCd, string tenpoCd, int searchKb, string searchMj, List<SearchCustomerInfo> customerDTO)
        {
            //会社コード
            CdKaisya = kaisyaCd;
            //店舗コード
            CdTenpo  = tenpoCd;
            //検索対象
            KbSearch = searchKb;
            //検索条件
            MjSearch = searchMj;

            List<SearchCustomerInfo> sList = new List<SearchCustomerInfo>();
            if (customerDTO != null && customerDTO.Count > 0)
            {
                foreach (var customer in customerDTO)
                {
                    SearchCustomerInfo data = new SearchCustomerInfo();

                    //来店通知ID
                    data.CdRtt = customer.CdRtt;
                    //チップ番号
                    data.NoRchip = customer.NoRchip;
                    //使用者名漢字
                    data.KjSiyo = customer.KjSiyo;
                    //車番
                    data.MjNoToroku = customer.MjNoToroku;
                    //受付時来店目的名称
                    data.MjUmokuteki = customer.MjUmokuteki;
                    //エリア名
                    data.MjAName = customer.MjAName;
                    //フロアコード
                    data.CdTFloor = customer.CdTFloor;
                    //Url
                    data.Url = customer.Url;

                    sList.Add(data);
                }
                searchCustomers = sList.ToArray();
            }
        }
        #endregion


    }
    #endregion
}
