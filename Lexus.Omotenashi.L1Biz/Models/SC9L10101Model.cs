using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10101_来店予定リストのモデルクラス
    /// </summary>
    public class SC9L10101Model
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 来店予定の合計件数
        /// </summary>
        public int totalReservation { get; set; }

        /// <summary>
        /// 来店予定の未来店の件数
        /// </summary>
        public int delayReservation { get; set; }

        /// <summary>
        /// 洗車の合計件数
        /// </summary>
        public int totalSensya { get; set; }

        /// <summary>
        /// 洗車の未来店の件数
        /// </summary>
        public int delaySensya { get; set; }

        /// <summary>
        /// ｻｰﾋﾞｽの合計件数
        /// </summary>
        public int totalService { get; set; }

        /// <summary>
        /// ｻｰﾋﾞｽの未来店の件数
        /// </summary>
        public int delayService { get; set; }

        /// <summary>
        /// 商談の合計件数
        /// </summary>
        public int totalSyoudan { get; set; }

        /// <summary>
        /// 商談の未来店の件数
        /// </summary>
        public int delaySyoudan { get; set; }

        /// <summary>
        /// その他の合計件数
        /// </summary>
        public int totalSonota { get; set; }

        /// <summary>
        /// その他の未来店の件数
        /// </summary>
        public int delaySonota { get; set; }

        /// <summary>
        /// 来店予定リスト
        /// </summary>
        public List<SC9L10101DTO> reservationList { get; set; }

        /// <summary>
        /// ステータスフィルター
        /// </summary>
        public List<FilterDTO> statusFilter { get; set; }

        /// <summary>
        /// 来店目的フィルター
        /// </summary>
        public List<FilterDTO> mokutekiFilter { get; set; }

        /// <summary>
        /// 入出庫区分フィルター
        /// </summary>
        public List<FilterDTO> katudoFilter { get; set; }

        /// <summary>
        /// 担当SCフィルター
        /// </summary>
        public List<FilterDTO> tantoFilter { get; set; }

        /// <summary>
        /// サービスフィルター
        /// </summary>
        public List<FilterDTO> serviceFilter { get; set; }

        /// <summary>
        /// 出力ファイル名
        /// </summary>
        public string csvName { get; set; }

        /// <summary>
        /// 出力データ
        /// </summary>
        public string csvData { get; set; }

        /// <summary>
        /// 来店グラフ
        /// </summary>
        public List<GraphModel> graphList { get; set; }
    }
}
