using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    class ReservationBatchModel
    {
        //　抽出した他システムデータをおもてなし（来店予定リスト：TVWL101T）
        // 項目未確定部分
        //「予約ID」：DBに定義する必要があるか
        //「来店目的コード」：NSKさんからの依頼であるが（1:サービス,2:洗車,3:商談,9:その他)、どこから取得するか不明
        //「当日メカ」：星が丘独自の仕様。他の店舗はストール単位なので、ストール名称を代入する？

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// お客様コード
        /// </summary>
        public string CdOkyaku { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約ID？
        /// </summary>
        public string Cdraitenid { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        public string TmYotei { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客さま名漢字１
        /// </summary>
        public string KjOkyakum1 { get; set; }

        /// <summary>
        /// お客さま名漢字２
        /// </summary>
        public string KjOkyakum2 { get; set; }

        /// <summary>
        /// 登録NO陸支名称
        /// </summary>
        public string CdNorikusi { get; set; }

        /// <summary>
        /// 登録NO陸支名称
        /// </summary>
        public string KjNorikusime { get; set; }

        /// <summary>
        /// 登録NO車種区分
        /// </summary>
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録NO業態コード
        /// </summary>
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        public string MjSyamei { get; set; }

        /// <summary>
        /// カラー
        /// </summary>
        public string KjColor { get; set; }

        /// <summary>
        /// カラーコード
        /// </summary>
        public string CdColor { get; set; }

        /// <summary>
        /// 車両場所
        /// </summary>
        public string KjSyaryopoint { get; set; }

        /// <summary>
        /// 来店目的コード？
        /// </summary>
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        public string KjMokuteki { get; set; }

        /// <summary>
        /// 活動
        /// </summary>
        public string KjKatsudo { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 代車登録NO陸支コード
        /// </summary>
        public string CDDAINORIKUSI { get; set; }

        /// <summary>
        /// 代車登録NO陸支名称
        /// </summary>
        public string KJDAINORIKUSIME { get; set; }

        /// <summary>
        /// 代車登録NO車種区分
        /// </summary>
        public string KBDAINOSYASYU { get; set; }

        /// <summary>
        /// 代車登録NO業態コード
        /// </summary>
        public string CDDAINOGYOTAI { get; set; }

        /// <summary>
        /// 代車登録NO整理番号
        /// </summary>
        public string NODAINOSEIRI { get; set; }

        /// <summary>
        /// 顧客分類
        /// </summary>
        public string KjBunrui { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        public string KJKOUNYUTENPO { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        public string KjTanto { get; set; }

        /// <summary>
        /// 当日メカ
        /// </summary>
        public string KjMeka { get; set; }

        /// <summary>
        /// ロイヤリティ（繋がり度？）
        /// </summary>
        public string KbRoyal { get; set; }

        /// <summary>
        /// フリーチェック
        /// </summary>
        public string KbFreechk { get; set; }


        /// <summary>
        /// 車検満了日
        /// </summary>
        public DateTime DdSyknmanr { get; set; }

        /// <summary>
        /// 年式（初度登録日）
        /// </summary>
        public DateTime DdSyodotor { get; set; }

        /// <summary>
        /// 走行キロ
        /// </summary>
        public string NuSokoukm { get; set; }

        /// <summary>
        /// 重要メモ
        /// </summary>
        public string MjZyuyomem { get; set; }

        /// <summary>
        /// SMBメモ
        /// </summary>
        public string MjSmbmem { get; set; }

        /// <summary>
        /// 作成日
        /// </summary>
        public string Dtsakusei { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        public string Dtkosin { get; set; }

        /// <summary>
        /// 作成者
        /// </summary>
        public string CDSKSISYA { get; set; }

        /// <summary>
        /// 更新者
        /// </summary>
        public string CdKsnsya { get; set; }

        /// <summary>
        /// 作成アプリ
        /// </summary>
        public string CdSksiapp { get; set; }

        /// <summary>
        /// 更新アプリ
        /// </summary>
        public string CDKSNAPP { get; set; }
    }
}
