using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class SC9L10101DTO
    {
        /// <summary>
        /// 来店予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// 予約日付
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYotei { get; set; }

        /// <summary>
        /// 名義人カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE_M")]
        public string MeigiKnOkyakuse { get; set; }

        /// <summary>
        /// 名義人カナ名
        /// </summary>
        [Column("KN_OKYAKUME_M")]
        public string MeigiKnOkyakume { get; set; }

        /// <summary>
        /// 名義人名漢字
        /// </summary>
        [Column("KJ_OKYAKUM_M")]
        public string MeigiKjOkyakum { get; set; }

        /// <summary>
        /// 使用者カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE_S")]
        public string SiyosyaKnOkyakuse { get; set; }

        /// <summary>
        /// 使用者カナ名
        /// </summary>
        [Column("KN_OKYAKUME_S")]
        public string SiyosyaKnOkyakume { get; set; }

        /// <summary>
        /// 使用者名漢字
        /// </summary>
        [Column("KJ_OKYAKUM_S")]
        public string SiyosyaKjOkyakum { get; set; }

        /// <summary>
        /// 登録NO陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録NO車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録NO業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録NO業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string CdNogyotaid { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MjSyamei { get; set; }

        /// <summary>
        /// カラー
        /// </summary>
        [Column("KJ_COLOR")]
        public string KjColor { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的分類
        /// </summary>
        [Column("KB_MOKUTEKI")]
        public string KbMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_MOKUP")]
        public string MjMokup { get; set; }

        /// <summary>
        /// 入出庫区分コード
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// 入出庫区分名称
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string MjNyusyukko { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 購入店舗コード
        /// </summary>
        [Column("CD_HANTENPO")]
        public string CdHantenpo { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        [Column("KJ_HANTENPO")]
        public string KjHantenpo { get; set; }

        /// <summary>
        /// 担当店舗コード
        /// </summary>
        [Column("CD_TANTENPO")]
        public string CdTantenpo { get; set; }

        /// <summary>
        /// 担当店舗
        /// </summary>
        [Column("KJ_TANTENPO")]
        public string KjTantenpo { get; set; }

        /// <summary>
        /// 担当SC社員コード
        /// </summary>
        [Column("CD_TNTSC")]
        public string CdTntsc { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("KJ_TANTO")]
        public string KjTanto { get; set; }

        /// <summary>
        /// ペアAS
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainmei { get; set; }

        /// <summary>
        /// 当日メカ（サービス）
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }

        /// <summary>
        /// 担当SCまはた担当店舗
        /// </summary>
        [Column("KJ_TANTO_OR_TENPO")]
        public string KjTantoOrTenpo { get; set; }

        /// <summary>
        /// 留意事項フラグ
        /// </summary>
        [Column("KB_RYUI")]
        public string KbRyui { get; set; }

        /// <summary>
        /// ご用命フラグ
        /// </summary>
        [Column("KB_GOYOMEI")]
        public string KbGoyomei { get; set; }

        /// <summary>
        /// 申し送りフラグ
        /// </summary>
        [Column("KB_TRANSFER")]
        public string KbTransfer { get; set; }

        /// <summary>
        /// VIPフラグ
        /// </summary>
        [Column("KB_EXTVIP")]
        public string KbExvip { get; set; }

        /// <summary>
        /// eケアフラグ
        /// </summary>
        [Column("KB_EXTECARE")]
        public string KbExtecare { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CdCstmr { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }

        /// <summary>
        /// ToDoID
        /// </summary>
        [Column("CD_TODOID")]
        public string CdTodoid { get; set; }

        /// <summary>
        /// ToDoフラグ
        /// </summary>
        [Column("KB_TODO")]
        public string KbTodo { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        [Column("KB_EXTBIRTH")]
        public string KbExtbirth { get; set; }

        /// <summary>
        /// L予約フラグ
        /// </summary>
        [Column("KB_LYOYAKU")]
        public string KbLyoyaku { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 車検満了日
        /// </summary>
        [Column("DD_SYKNMANR")]
        public string DdSyknmanr { get; set; }

        /// <summary>
        /// 初度登録日
        /// </summary>
        [Column("DD_SYODOTOR")]
        public string DdSyodotor { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [Column("NO_TEL")]
        public string NoTel { get; set; }

        /// <summary>
        /// 引渡年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyotei { get; set; }

        /// <summary>
        /// 顧客予備区分値1
        /// </summary>
        [Column("KJ_KYAYOBI1")]
        public string KjKyayobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分値2
        /// </summary>
        [Column("KJ_KYAYOBI2")]
        public string KjKyayobi2 { get; set; }

        /// <summary>
        /// 客属性
        /// </summary>
        [Column("KB_KYAKUZOKUSEI")]
        public string KbKyakuzokusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// 来店予約ID_複数
        /// </summary>
        [Column("CD_YOYAKUS")]
        public string CdYoyakus { get; set; }

        /// <summary>
        /// 来店目的コード_複数
        /// </summary>
        [Column("CD_MOKUTEKIS")]
        public string CdMokutekis { get; set; }

        /// <summary>
        /// 来店目的分類_複数
        /// </summary>
        [Column("KB_MOKUTEKIS")]
        public string KbMokutekis { get; set; }

        /// <summary>
        /// 代車_陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDrikusim { get; set; }

        /// <summary>
        /// 代車_車種区分
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDnosyasyu { get; set; }

        /// <summary>
        /// 代車_業態コード
        /// </summary>
        [Column("CD_DNOGYOTAID")]
        public string CdDnogyotaid { get; set; }

        /// <summary>
        /// 代車_整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDnoseiri { get; set; }

        /// <summary>
        /// ご用命情報
        /// </summary>
        [Column("MJ_GYME")]
        public string MjGyme { get; set; }

        //来店予定リストCSV出力対応 Tsubaki 2018/11/22 START
        /// <summary>
        /// 申し送りフラグ
        /// </summary>
        [Column("MJ_TRANSFER")]
        public string MjTransfer { get; set; }

        /// <summary>
        /// 留意事項フラグ
        /// </summary>
        [Column("MJ_RYUI")]
        public string MjRyui { get; set; }
        //来店予定リストCSV出力対応 Tsubaki 2018/11/22 END

        /// <summary>
        /// 予約優先順位
        /// </summary>
        [Column("NO_YUSEN")]
        public string NoYusen { get; set; }


        /// <summary>
        /// LTCフラグ
        /// </summary>
        [Column("KB_LTC")]
        public string KbLtc { get; set; }


        /// <summary>
        /// 最新の重要メモ
        /// </summary>
        public string ZyuyoMemo { get; set; }

        /// <summary>
        /// 誕生日
        /// </summary>
        [Column("DD_SEINEN")]
        public string DdSeinen { get; set; }

        /// <summary>
        /// 重要メモ
        /// </summary>
        [Column("MJ_ZYUYOMEM")]
        public string MjZyuyomem { get; set; }

        /// <summary>
        /// 車両位置
        /// </summary>
        [Column("KJ_SYARYOPOINT")]
        public string KjSyaryopoint { get; set; }

        /// <summary>
        /// 顧客分類
        /// </summary>
        [Column("KJ_BUNRUI")]
        public string KjBunrui { get; set; }

        /// <summary>
        /// 走行キロ
        /// </summary>
        [Column("NU_SOUKOUKM")]
        public string NuSoukoukm { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntagyme { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_MEM")]
        public string MjMem { get; set; }

        /// <summary>
        /// 作業開始年月日
        /// </summary>
        [Column("DD_SGYOST")]
        public string DdSgyost { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("TM_SGYOST")]
        public string TmSgyost { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSgyoed { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSgyoed { get; set; }

        /// <summary>
        /// 代車_陸支コード
        /// </summary>
        [Column("CD_DNORIKUSI")]
        public string CdDnorikusi { get; set; }

        /// <summary>
        /// 代車_業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CdDnogyotai { get; set; }

        /// <summary>
        /// 出庫予定日時
        /// </summary>
        [Column("DT_SYUKOYT")]
        public string DtSyukoyt { get; set; }

        /// <summary>
        /// 洗車区分
        /// </summary>
        [Column("KB_SENSHA")]
        public string KbSensha { get; set; }

        /// <summary>
        /// 当日担当コード
        /// </summary>
        [Column("CD_TNTTOJI")]
        public string CdTnttoji { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        [Column("KB_SEX")]
        public string KbSex { get; set; }

        /// <summary>
        /// 車両識別区分
        /// </summary>
        [Column("KB_SYRYSKBT")]
        public string KbSyryskbt { get; set; }
    }
}
