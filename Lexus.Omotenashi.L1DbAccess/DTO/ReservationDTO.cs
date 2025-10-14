using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class ReservationDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// お客様コード
        /// </summary>
        [Column("CD_OKYAKU")]
        public string CdOkyaku { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }

        /// <summary>
        /// SMB予約明細ID
        /// </summary>
        [Column("CD_YOYKMSAI")]
        public string CdSmbyoyakuMsai { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYotei { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客さま名漢字１
        /// </summary>
        [Column("KJ_OKYAKUM1")]
        public string KjOkyakum1 { get; set; }

        /// <summary>
        /// お客さま名漢字２
        /// </summary>
        [Column("KJ_OKYAKUM2")]
        public string KjOkyakum2 { get; set; }

        /// <summary>
        /// 登録NO陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CdNorikusi { get; set; }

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
        /// 代車_登録NO陸支コード
        /// </summary>
        [Column("CD_DNORIKUSI")]
        public string CdDNorikusi { get; set; }

        /// <summary>
        /// 代車_登録NO陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDRikusim { get; set; }

        /// <summary>
        /// 代車_登録NO車種コード
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDNosyasyu { get; set; }

        /// <summary>
        /// 代車_登録NO業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CdDNogyotai { get; set; }

        /// <summary>
        /// 代車_登録NO業態コード(表示)
        /// </summary>
        [Column("CD_DNOGYOTAID")]
        public string CdDNogyotaid { get; set; }

        /// <summary>
        /// 代車_登録NO整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDNoseiri { get; set; }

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
        /// カラーコード
        /// </summary>
        [Column("CD_COLOR")]
        public string CdColor { get; set; }

        /// <summary>
        /// 車両場所
        /// </summary>
        [Column("KJ_SYARYOPOINT")]
        public string KjSyaryopoint { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 通知用来店目的名称(AppleWatch用)
        /// </summary>
        [Column("MJ_MOKUA")]
        public string MjMokua { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PC用)
        /// </summary>
        [Column("MJ_MOKUP")]
        public string MjMokup { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyushukko { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 顧客分類
        /// </summary>
        [Column("KJ_BUNRUI")]
        public string KjBunrui { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        [Column("KJ_HANTENPO")]
        public string KjHantenpo { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("KJ_TANTO")]
        public string KjTanto { get; set; }

        /// <summary>
        /// 担当サービス
        /// </summary>
        [Column("STALL_KJ_SYAINMEI")]
        public string StallKjSyainmei { get; set; }

        /// <summary>
        /// 車検満了日
        /// </summary>
        [Column("DD_SYKNMANR")]
        public DateTime DdSyknmanr { get; set; }

        /// <summary>
        /// 年式（初度登録日）
        /// </summary>
        [Column("DD_SYODOTOR")]
        public DateTime DdSyodotor { get; set; }

        /// <summary>
        /// 走行キロ
        /// </summary>
        [Column("NU_SOUKOUKM")]
        public string NuSokoukm { get; set; }

        // 2018/08/30 おもてなし-969対応 ken.takeuchi START
        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_MEM")]
        public string MjMem { get; set; }
        // 2018/08/30 おもてなし-969対応 ken.takeuchi END

        /// <summary>
        /// 使用者
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string MjSiyosya { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }

        /// <summary>
        /// TodoID
        /// </summary>
        [Column("CD_TODOID")]
        public string CdTodoid { get; set; }

        /// <summary>
        /// 担当SC社員コード
        /// </summary>
        [Column("CD_TNTSC")]
        public string CdTntsc { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>        
        [Column("NO_TEL")]
        public string NoTel { get; set; }

        /// <summary>
        /// 引渡予定年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyotei { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        [Column("KB_EXTBIRTH")]
        public string KbExtbirth { get; set; }

        /// <summary>
        /// eケアフラグ
        /// </summary>
        [Column("KB_EXTECARE")]
        public string KbExtecare { get; set; }

        /// <summary>
        /// VIPフラグ
        /// </summary>
        [Column("KB_EXTVIP")]
        public string KbExtvip { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntagyme { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DD_SGYOED { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TM_SGYOED { get; set; }

        /// <summary>
        /// ステータス
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 作成日
        /// </summary>
        [Column("DT_SAKUSEI")]
        public string DtSakusei { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }

        /// <summary>
        /// 作成者
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// 更新者
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// 作成アプリ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// 更新アプリ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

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
        /// 実績ステータス
        /// </summary>
        public string CdJisekiSt { get; set; }

        /// <summary>
        /// 出庫予定日時
        /// </summary>
        [Column("DT_SYUKOYT")]
        public DateTime DtSyukoyt { get; set; }

        /// <summary>
        /// 洗車区分
        /// </summary>
        [Column("KB_SENSHA")]
        public string KbSensha { get; set; }

        /// <summary>
        /// 登録元区分
        /// </summary>
        [Column("KB_TOROKMOT")]
        public string KbTorokmot { get; set; }
    }
}
