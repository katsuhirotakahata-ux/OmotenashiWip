using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class OptionReservationModel:IComparable<OptionReservationModel>
    {
        /*****101T*****/
       
        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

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
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }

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
        /// 登録ＮＯ陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CdNorikusi { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string CdNogyotaid { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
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
        /// カラーコード
        /// </summary>
        [Column("CD_COLOR")]
        public string CdColor { get; set; }

        /// <summary>
        /// 車両位置
        /// </summary>
        [Column("KJ_SYARYOPOINT")]
        public string KjSyaryopoint { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 通知用来店目的名称(AppleWatch)
        /// </summary>
        [Column("MJ_MOKUA")]
        public string MjMokua { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PCモニタ)
        /// </summary>
        [Column("MJ_MOKUP")]
        public string MjMokup { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("KJ_MOKUTEKI")]
        public string KjMokuteki { get; set; }

        /// <summary>
        /// 通知用来店目的名称
        /// </summary>
        [Column("KJ_TUTIMOKU")]
        public string KjTutimoku { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 代車登録ＮＯ陸支コード
        /// </summary>
        [Column("CD_DNORIKUSI")]
        public string CdDnorikusi { get; set; }

        /// <summary>
        /// 代車登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDrikusim { get; set; }

        /// <summary>
        /// 代車登録ＮＯ車種区分
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDnosyasyu { get; set; }

        /// <summary>
        /// 代車登録ＮＯ業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CdDnogyotai { get; set; }

        /// <summary>
        /// 代車登録ＮＯ業態コード
        /// </summary>
        [Column("CD_DNOGYOTAID")]
        public string CdDnogyotaid { get; set; }

        /// <summary>
        /// 代車登録ＮＯ整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDnoseiri { get; set; }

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
        /// 当日メカ
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }

        /// <summary>
        /// ロイヤリティ（繋がり度）
        /// </summary>
        [Column("KB_ROYAL")]
        public string KbRoyal { get; set; }

        /// <summary>
        /// フリーチェック
        /// </summary>
        [Column("KB_FREECHK")]
        public string KbFreechk { get; set; }

        /// <summary>
        /// 車検満了日
        /// </summary>
        [Column("DD_SYKNMANR")]
        public DateTime DdSyknmanr { get; set; }

        /// <summary>
        /// 初度登録日
        /// </summary>
        [Column("DD_SYODOTOR")]
        public DateTime DdSyodotor { get; set; }

        /// <summary>
        /// 走行キロ
        /// </summary>
        [Column("NU_SOUKOUKM")]
        public decimal NuSoukoukm { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_MEM")]
        public string MjMem { get; set; }

        /// <summary>
        /// SMBその他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntagyme { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string MjSiyosya { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// ToDoID
        /// </summary>
        [Column("CD_TODOID")]
        public decimal CdTodoid { get; set; }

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
        /// L予約フラグ
        /// </summary>
        [Column("KB_LYOYAKU")]
        public string KbLyoyaku { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// 作成ユーザＩＤ
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// 更新ユーザＩＤ
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// 作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// 更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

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
        /// 削除フラグ
        /// </summary>
        [Column("KB_DELETE")]
        public string KbDelete { get; set; }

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
        /// 洗車区分
        /// </summary>
        [Column("KB_SENSHA")]
        public string KbSensha { get; set; }

        /// <summary>
        /// 登録元区分
        /// </summary>
        [Column("KB_TOROKMOT")]
        public string KbTorokumot { get; set; }

        /// <summary>
        /// 実績ステータス(前回)
        /// </summary>
        [Column("CD_JISEKIST_PREV")]
        public string CdJisekistPrev { get; set; }

        /// <summary>
        /// 実績ステータス
        /// </summary>
        [Column("CD_JISEKIST")]
        public string CdJisekist { get; set; }

        /// <summary>
        /// 出庫予定日時
        /// </summary>
        [Column("DT_SYUKOYT")]
        public DateTime DtSyukoyt { get; set; }

        /// <summary>
        /// SMB予約明細ID
        /// </summary>
        [Column("CD_YOYKMSAI")]
        public decimal CdYoykmsai { get; set; }

        /// <summary>
        /// 複製元予約ID
        /// </summary>
        [Column("CD_ORIGYOYAKU")]
        public decimal CdOrigyoyaku { get; set; }

        /// <summary>
        /// 複製フラグ
        /// </summary>
        [Column("KB_COPY")]
        public string KbCopy { get; set; }

        /*****010T*****/
        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 担当店舗コード
        /// </summary>
        [Column("CD_STAFFTEN")]
        public string CdStafften { get; set; }

        /// <summary>
        /// 担当スタッフコード
        /// </summary>
        [Column("CD_STAFF")]
        public string CdStaff { get; set; }
        
        /// <summary>
        /// 携帯電話番号
        /// </summary>
        [Column("NO_KEITAI")]
        public string NoKeitai { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        [Column("KB_SEX")]
        public string KbSex { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル1
        /// </summary>
        [Column("KJ_KYYOBIT1")]
        public string KjKyyobit1 { get; set; }

        /// <summary>
        /// 顧客予備区分値1
        /// </summary>
        [Column("KJ_KYAYOBI1")]
        public string KjKyayobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル2
        /// </summary>
        [Column("KJ_KYYOBIT2")]
        public string KjKyyobit2 { get; set; }

        /// <summary>
        /// 顧客予備区分値2
        /// </summary>
        [Column("KJ_KYAYOBI2")]
        public string KjKyayobi2 { get; set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        [Column("CD_KAOTOROKU")]
        public decimal? CdKaotoroku { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoimg { get; set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        [Column("MJ_LKAOIMG")]
        public string MjLkaoimg { get; set; }

        /// <summary>
        /// 来店者メモ
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string MjRtmemo { get; set; }

        
        /// <summary>
        /// 顔画像(SS)パス
        /// </summary>
        [Column("MJ_SSKAOIMG")]
        public string MjSSkaoimg { get; set; }

        /// <summary>
        /// 一見客区分
        /// </summary>
        [Column("KB_ITIGEN")]
        public string KbItigen { get; set; }

        /*****011T*****/
        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// 初度登録年月日
        /// </summary>
        [Column("DD_SYOTORO")]
        public DateTime? DdSyotoro { get; set; }

        /// <summary>
        /// 販売会社
        /// </summary>
        [Column("CD_HANKAISY")]
        public string CdHankaisy { get; set; }

        /// <summary>
        /// 販売店舗コード
        /// </summary>
        [Column("CD_HANTENPO")]
        public string CdHantenpo { get; set; }

        /// <summary>
        /// フレーム型式
        /// </summary>
        [Column("MJ_FRAMEKAT")]
        public string MjFramekat { get; set; }

        /// <summary>
        /// フレームＮＯ
        /// </summary>
        [Column("NO_FRAME")]
        public string NoFrame { get; set; }

        /// <summary>
        /// データ取得先区分（0：おもてなし、1：基幹）
        /// </summary>
        [Column("KB_SYUTOKU")]
        public string KbSyutoku { get; set; }

        /// <summary>
        /// 車両識別区分
        /// </summary>
        [Column("KB_SYRYSKBT")]
        public string KbSyryskbt { get; set; }

        /****その他****/
        /// <summary>
        /// 来店通知来店目的名称
        /// </summary>
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// 複数予約フラグ
        /// </summary>
        public string FgYoyaku { get; set; }

        // <summary>
        /// お客様名同一フラグ
        /// </summary>
        public string KbOnaji { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        public string FgNew { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        public string FgRyuui { get; set; }

        /// <summary>
        /// 特別関係有無フラグ
        /// </summary>
        public string FgTokubetu { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        public string CdUkest { get; set; }

        /// <summary>
        /// お出迎え応答日時
        /// </summary>
        public DateTime DtWel { get; set; }

        /// <summary>
        /// 受付ユーザーID
        /// </summary>
        public string CdUkesya { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        public string KbUmatigaisyutu { get; set; }

        /// <summary>
        /// 休憩外出フラグ（0:休憩外出でない、1:休憩外出である）
        /// </summary>
        public string FgKyukeigaisyutu { get; set; }

        /// <summary>
        /// 応対SC社員コード
        /// </summary>
        public string CdOutaisc { get; set; }

        /// <summary>
        /// 再来店フラグ
        /// </summary>
        public string FgSraiten { get; set; }

        /// <summary>
        /// 前回来店日時
        /// </summary>
        public DateTime? DtZraiten { get; set; }
       
        /// <summary>
        /// 洗車No
        /// </summary>
        public decimal? NoWash { get; set; }

        /// <summary>
        /// 洗車予約取得元区分
        /// </summary>
        public string KbWashMoto { get; set; }

        /// <summary>
        /// 類似予約有無フラグ
        /// </summary>
        public string FgRuijiyoyaku { get; set; }

        /// <summary>
        /// 未来来店予定日
        /// </summary>
        public string DdMiraiyotei { get; set; }

        /// <summary>
        /// 未来来店予定時
        /// </summary>
        public string TmMiraiyotei { get; set; }

        /// <summary>
        /// 未来来店予定目的
        /// </summary>
        public string MjMiraiyotei { get; set; }

        public int CompareTo(OptionReservationModel other)
        {
            if (this.CdMokuteki.CompareTo(other.CdMokuteki) > 0)
            {
                return 1;
            }
            else if (this.CdMokuteki.CompareTo(other.CdMokuteki) < 0)
            {
                return -1;
            }
            else
            {
                if (this.CdYoyaku > other.CdYoyaku)
                {
                    return 1;
                }
                else if (this.CdYoyaku < other.CdYoyaku)
                {
                    return -1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}