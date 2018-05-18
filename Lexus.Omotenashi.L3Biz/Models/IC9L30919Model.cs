using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
        /// <summary>
    /// IC9L30919_PIM/Watch用洗車待ち時間取得モデル
        /// </summary>
    public class IC9L30919WaitWashListModel
    {
        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string DdWashplan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        public int NoWash { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        public string KbReserv { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        public string KbLink { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// セルフ洗車紐づけ日時
        /// </summary>
        public string DtRfidLink { get; set; }

        /// <summary>
        /// 洗車RFタグ情報
        /// </summary>
        public string MjTagInfo { get; set; }

        /// <summary>
        /// 入出庫区分名称
        /// </summary>
        public string mjNyusyukko { get; set; }

        /// <summary>
        /// チップタイトル
        /// </summary>
        public string TagName { get; set; }
    }

    /// <summary>
    /// IC9L30919_PIM/Watch用洗車待ち時間取得モデル（洗車を開始している車両）
    /// </summary>
    public class IC9L30919StartedWashListModel
    {
        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        public DateTime DtWashSt { get; set; }
    }
}
