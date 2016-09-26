using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)のモデルクラス
    /// </summary>
    public class SC9L20115Model
    {
        /// <summary>
        /// 端末ID
        /// </summary>
        public string cdTanmatu { get; set; }

        /// <summary>
        /// 通知除外設定
        /// </summary>
        public string cdZyogai { get; set; }

        /// <summary>
        /// ゲートカメラ情報リスト
        /// </summary>
        public List<TVWL201MDTO> gkameraInfoList { get; set; }

        /// <summary>
        /// 来店通知情報リスト
        /// </summary>
        public List<RaitenInfoData> raitenInfoList { get; set; }

        /// <summary>
        /// 来店目的マスタリスト
        /// </summary>
        public List<RaitenmoketekiData> raitenmokutekiList { get; set; }
    }
}
