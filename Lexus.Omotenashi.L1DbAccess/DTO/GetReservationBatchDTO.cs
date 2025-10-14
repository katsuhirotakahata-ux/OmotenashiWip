using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    /// <summary>
    /// 来店予定取得バッチ機能の取り込みデータ情報のDTOクラス
    /// </summary>
    public class GetReservationBatchDTO : ReservationBatchBaseDTO
    {
        /// <summary>
        /// 入庫予定年月日
        /// </summary>
        [Column("DT_NYUUKOYT")]
        public DateTime DTNYUUKOYT { get; set; }

        /// <summary>
        /// 出庫予定年月日
        /// </summary>
        [Column("DT_SYUKOYT")]
        public DateTime DTSYUKOYT { get; set; }

        /// <summary>
        /// 来店予定年月日
        /// </summary>
        [Column("DD_YOTEI")]
        public string DDYOTEI { get; set; }

        /// <summary>
        /// 来店予定時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TMYOTEI { get; set; }

        /// <summary>
        /// 使用開始日
        /// </summary>
        [Column("DD_SIYOST")]
        public string DDSIYOST { get; set; }

        /// <summary>
        /// 使用開始時間
        /// </summary>
        [Column("TM_SIYOST")]
        public string TMSIYOST { get; set; }

        /// <summary>
        /// 活動目的コード
        /// </summary>
        [Column("CD_KATUMOKU")]
        public string CDKATUMOKU { get; set; }

        /// <summary>
        /// 活動目的名
        /// </summary>
        [Column("KJ_KMNM")]
        public string KJKMNM { get; set; }

        /// <summary>
        /// 標準活動目的名	
        /// </summary>
        [Column("KJ_STDKMNM")]
        public string KJ_STDKMNM { get; set; }

        /// <summary>
        /// 納車区分
        /// </summary>
        [Column("KB_NOUSYA")]
        public string KBNOUSYA { get; set; }

        /// <summary>
        /// 納車名称
        /// </summary>
        [Column("MJ_NOUSYA")]
        public string MJNOUSYA { get; set; }

        /// <summary>
        /// 作業順
        /// </summary>
        [Column("NO_SAGYJUN")]
        public string NOSAGYJUN { get; set; }

        /// <summary>
        ///　工程区分
        /// </summary>
        [Column("KB_KOUTEI")]
        public string KBKOUTEI { get; set; }

        /// <summary>
        /// サービス入庫区分
        /// </summary>
        [Column("KB_SNYUUKO")]
        public string KBSNYUUKO { get; set; }

        /// <summary>
        /// サービス入庫名称
        /// </summary>
        [Column("MJ_SNYUUKO")]
        public string MJSNYUUKO { get; set; }

        /// <summary>
        /// SMB商品コード
        /// </summary>
        [Column("NO_SYOHIN")]
        public string NOSYOHIN { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [Column("KJ_SYOHINM")]
        public string KJSYOHINM { get; set; }

        /// <summary>
        /// 定点整備コード
        /// </summary>
        [Column("CD_TEITENSB")]
        public string CDTEITENSB { get; set; }

        /// <summary>
        /// 整備名称
        /// </summary>
        [Column("KJ_SEIBIMEI")]
        public string KJSEIBIMEI { get; set; }

        /// <summary>
        /// 代車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MJDAISYAME { get; set; }

        /// <summary>
        /// 一見顧客名漢字
        /// </summary>
        [Column("MJ_ICHKKKJ")]
        public string MJICHKKKJ { get; set; }

        /// <summary>
        /// 一見顧客名カナ
        /// </summary>
        [Column("MJ_ICHKKKN")]
        public string MJICHKKKN { get; set; }

        /// <summary>
        /// 車両メモ１
        /// </summary>
        [Column("MJ_SYAMEMO1")]
        public string MJSYAMEMO1 { get; set; }

        /// <summary>
        /// 車両メモ２
        /// </summary>
        [Column("MJ_SYAMEMO2")]
        public string MJSYAMEMO2 { get; set; }

        /// <summary>
        /// 登録NO陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CDNORIKUSI { get; set; }

        /// <summary>
        /// 登録NO陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KJRIKUSIM { get; set; }

        /// <summary>
        /// 登録NO車種コード
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KBNOSYASYU { get; set; }

        /// <summary>
        /// 登録NO業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CDNOGYOTAI { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NONOSEIRI { get; set; }

        /// <summary>
        /// 代車_登録NO陸支コード
        /// </summary>
        [Column("CD_DNORIKUSI")]
        public string CDDNORIKUSI { get; set; }

        /// <summary>
        /// 代車_登録NO陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KJDRIKUSIM { get; set; }

        /// <summary>
        /// 代車_登録NO車種コード
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KBDNOSYASYU { get; set; }

        /// <summary>
        /// 代車_登録NO業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CDDNOGYOTAI { get; set; }

        /// <summary>
        /// 代車_登録NO整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NODNOSEIRI { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MJSYAMEI { get; set; }

        /// <summary>
        /// カラーコード
        /// </summary>
        [Column("CD_COLOR")]
        public string CDCOLOR { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KJSYAINMEI { get; set; }

        ///// <summary>
        ///// ロイヤリティ（車両予備区分）
        ///// </summary>
        //[Column("KB_SYAYOBI1")]
        //public string KBSYAYOBI1 { get; set; }

        /// <summary>
        /// 顧客分類（新中区分）
        /// </summary>
        [Column("KB_SINCYU")]
        public string KBSINCYU { get; set; }

        /// <summary>
        /// ストール社員名(エンジニア単位）
        /// </summary>
        [Column("STALL_KJ_SYAINMEI")]
        public string STALLKJSYAINMEI { get; set; }

        /// <summary>
        /// ストール社員名（ストール単位）
        /// </summary>
        [Column("STALL_SYAINM")]
        public string STALLSYAINM { get; set; }

        /// <summary>
        /// 初度登録年月日
        /// </summary>
        [Column("DD_SYODOTOR")]
        public string DDSYODOTOR { get; set; }

        /// <summary>
        /// 車検満了日
        /// </summary>
        [Column("DD_SYKNMANR")]
        public string DDSYKNMANR { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MJSNTAGYME { get; set; }

        /// <summary>
        /// 走行キロ
        /// </summary>
        [Column("NU_SOUKOUKM")]
        public string NUSOUKOUKM { get; set; }

        // 2018/08/30 おもてなし-969対応 ken.takeuchi START
        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_MEM")]
        public string MjMem { get; set; }
        // 2018/08/30 おもてなし-969対応 ken.takeuchi END

        /// <summary>
        /// 店舗名
        /// </summary>
        [Column("KJ_TENPOMEI")]
        public string KJTENPOMEI { get; set; }

        /// <summary>
        /// スタッフ店舗コード
        /// </summary>
        [Column("CD_STAFFTEN")]
        public string CDSTAFFTEN { get; set; }

        /// <summary>
        /// スタッフコード
        /// </summary>
        [Column("CD_STAFF")]
        public string CDSTAFF { get; set; }

        /// <summary>
        /// スタッフ名
        /// </summary>
        [Column("MJ_STAFFTEN")]
        public string MJSTAFFTEN { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CDTENPO { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("NO_YOYAKUID")]
        public string NOYOYAKUID { get; set; }

        /// <summary>
        /// お客様コード
        /// </summary>
        [Column("CD_OKYAKU")]
        public string CDOKYAKU { get; set; }

        /// <summary>
        /// 予約明細コード
        /// </summary>
        [Column("CD_YOYKMSAI")]
        public string CDYOYKMSAI { get; set; }

        /// <summary>
        /// ストール社員コード
        /// </summary>
        [Column("STALL_SYAIN")]
        public string STALLSYAIN { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        [Column("MJ_GYME")]
        public string MJGYME { get; set; }

        /// <summary>
        /// 予約来店ID
        /// </summary>
        [Column("CD_RAITENID")]
        public string CDRAITENID { get; set; }

        /// <summary>
        /// 引取予定日(開始)
        /// </summary>
        [Column("H_DATE")]
        public string HDATE { get; set; }

        /// <summary>
        /// 引取予定時間(開始)
        /// </summary>
        [Column("H_TIME")]
        public string HTIME { get; set; }

        /// <summary>
        /// 引取予定日(終了)
        /// </summary>
        [Column("HE_DATE")]
        public string HEDATE { get; set; }

        /// <summary>
        /// 引取予定時間(終了)
        /// </summary>
        [Column("HE_TIME")]
        public string HETIME { get; set; }

        /// <summary>
        /// 納車予定日(開始)
        /// </summary>
        [Column("N_DATE")]
        public string NDATE { get; set; }

        /// <summary>
        /// 納車予定時間(開始)
        /// </summary>
        [Column("N_TIME")]
        public string NTIME { get; set; }

        /// <summary>
        /// 納車予定日(終了)
        /// </summary>
        [Column("NE_DATE")]
        public string NEDATE { get; set; }

        /// <summary>
        /// 納車予定時間(終了)
        /// </summary>
        [Column("NE_TIME")]
        public string NETIME { get; set; }

        /// <summary>
        /// 来店予定日
        /// </summary>
        [Column("W_DATE")]
        public string WDATE { get; set; }

        /// <summary>
        /// 来店予定時間
        /// </summary>
        [Column("W_TIME")]
        public string WTIME { get; set; }

        /// <summary>
        /// 納車区分名（引渡）
        /// </summary>
        //[Column("W_KJ_KMNM")]
        //public string WKJKMNM { get; set; }

        /// <summary>
        /// お客様名カナ（姓）
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KNOKYAKUSE { get; set; }

        /// <summary>
        /// お客様名カナ（名）
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KNOKYAKUME { get; set; }

        /// <summary>
        /// お客様名（姓）
        /// </summary>
        [Column("KJ_OKYAKUM1")]
        public string KJOKYAKUM1 { get; set; }

        /// <summary>
        /// お客様名（名）
        /// </summary>
        [Column("KJ_OKYAKUM2")]
        public string KJOKYAKUM2 { get; set; }

        /// <summary>
        /// 生年月日
        /// </summary>
        [Column("DD_SEINEN")]
        public string DDSEINEN { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        [Column("KB_SEIBETU")]
        public string KBSEIBETU { get; set; }

        /// <summary>
        /// 携帯電話番号
        /// </summary>
        [Column("NO_KEITAI")]
        public string NOKEITAI { get; set; }

        /// <summary>
        /// ストール予約DB　更新年月日
        /// </summary>
        [Column("DT_KOSIN")]
        public string DTKOSIN { get; set; }

        /// <summary>
        /// 納車日
        /// </summary>
        [Column("DD_NOUSYA")]
        public string DDNOUSYA { get; set; }

        /// <summary>
        /// 販売店舗名称
        /// </summary>
        [Column("KJ_TENTANMS")]
        public string KJTENTANMS { get; set; }

        /// <summary>
        /// カテゴリコード
        /// </summary>
        [Column("CD_SVKATEGR")]
        public string CDSVKATEGR { get; set; }

        /// <summary>
        /// カテゴリ名称
        /// </summary>
        [Column("MJ_KATEGRME")]
        public string MJKATEGRME { get; set; }

        /// <summary>
        /// 販売会社
        /// </summary>
        [Column("CD_HANKAISY")]
        public string CDHANKAISY { get; set; }

        /// <summary>
        /// 販売店舗コード
        /// </summary>
        [Column("CD_HANTENPO")]
        public string CDHANTENPO { get; set; }

        /// <summary>
        /// 使用者
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string MJSIYOSYA { get; set; }

        /// <summary>
        /// 車両識別区分
        /// </summary>
        [Column("KB_SYRYSKBT")]
        public string KBSYRYSKBT { get; set; }

        /// <summary>
        /// 担当SC社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CDSYAIN { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [Column("NO_TEL")]
        public string NOTEL { get; set; }

        /// <summary>
        /// 家族誕生日データ数
        /// </summary>
        [Column("FMLBTHCNT")]
        public int FMLBTHCNT { get; set; }

        /// <summary>
        /// 家族誕生日リスト
        /// </summary>
        public List<string> FMLBTHS { get; set; }

        /// <summary>
        /// 最新入庫日
        /// </summary>
        [Column("DD_SAISINNK")]
        public string DDSAISINNK { get; set; }

        /// <summary>
        /// フレーム型式
        /// </summary>
        [Column("MJ_FRAMEKAT")]
        public string MJFRAMEKAT { get; set; }

        /// <summary>
        /// フレームＮＯ
        /// </summary>
        [Column("NO_FRAME")]
        public string NOFRAME { get; set; }

        /// <summary>
        /// 顧客予備区分１
        /// </summary>
        [Column("KB_KYAYOBI1")]
        public string KBKYAYOBI1 { get; set; }

        /// <summary>
        /// 顧客予備区分２
        /// </summary>
        [Column("KB_KYAYOBI2")]
        public string KBKYAYOBI2 { get; set; }

        /// <summary>
        /// 顧客予備区分３
        /// </summary>
        [Column("KB_KYAYOBI3")]
        public string KBKYAYOBI3 { get; set; }

        /// <summary>
        /// 顧客予備区分４
        /// </summary>
        [Column("KB_KYAYOBI4")]
        public string KBKYAYOBI4 { get; set; }

        /// <summary>
        /// 顧客予備区分５
        /// </summary>
        [Column("KB_KYAYOBI5")]
        public string KBKYAYOBI5 { get; set; }

        /// <summary>
        /// 顧客予備区分６
        /// </summary>
        [Column("KB_KYAYOBI6")]
        public string KBKYAYOBI6 { get; set; }

        /// <summary>
        /// 顧客予備区分７
        /// </summary>
        [Column("KB_KYAYOBI7")]
        public string KBKYAYOBI7 { get; set; }

        /// <summary>
        /// 顧客予備区分８
        /// </summary>
        [Column("KB_KYAYOBI8")]
        public string KBKYAYOBI8 { get; set; }

        /// <summary>
        /// 顧客予備区分９
        /// </summary>
        [Column("KB_KYAYOBI9")]
        public string KBKYAYOBI9 { get; set; }

        /// <summary>
        /// 顧客予備区分１０
        /// </summary>
        [Column("KB_KYAYOB10")]
        public string KBKYAYOB10 { get; set; }

        ///<summary>
        /// 車両予備区分１ 	
        ///</summary>
        [Column("KB_SYAYOBI1")]
        public string KBSYAYOBI1 { get; set; }

        ///<summary>
        /// 車両予備区分２ 	
        ///</summary>
        [Column("KB_SYAYOBI2")]
        public string KBSYAYOBI2 { get; set; }

        ///<summary>
        /// 車両予備区分３ 	
        ///</summary>
        [Column("KB_SYAYOBI3")]
        public string KBSYAYOBI3 { get; set; }

        ///<summary>
        /// 車両予備区分４ 	
        ///</summary>
        [Column("KB_SYAYOBI4")]
        public string KBSYAYOBI4 { get; set; }

        ///<summary>
        /// 車両予備区分５ 	
        ///</summary>
        [Column("KB_SYAYOBI5")]
        public string KBSYAYOBI5 { get; set; }

        ///<summary>
        /// 車両予備区分６ 	
        ///</summary>
        [Column("KB_SYAYOBI6")]
        public string KBSYAYOBI6 { get; set; }

        ///<summary>
        /// 車両予備区分７ 	
        ///</summary>
        [Column("KB_SYAYOBI7")]
        public string KBSYAYOBI7 { get; set; }

        ///<summary>
        /// 車両予備区分８ 	
        ///</summary>
        [Column("KB_SYAYOBI8")]
        public string KBSYAYOBI8 { get; set; }

        ///<summary>
        /// 車両予備区分９ 	
        ///</summary>
        [Column("KB_SYAYOBI9")]
        public string KBSYAYOBI9 { get; set; }

        ///<summary>
        /// 車両予備区分１０ 	
        ///</summary>
        [Column("KB_SYAYOB10")]
        public string KBSYAYOB10 { get; set; }

        /// <summary>
        /// ソースシステム
        /// </summary>
        [Column("CD_SRSYSTEM")]
        public int CDSRCSYS { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? CDCSTMR { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal? CDVCL { get; set; }

        /// <summary>
        /// 入出庫区分(for icrop-j)
        /// </summary>
        [Column("KB_NYUSYUKO")]
        public string KBNYUSYUKO { get; set; }

        /// <summary>
        /// 活動項目ID(for icrop-j)
        /// </summary>
        [Column("CD_ACTITEM")]
        public string CDACTITEM { get; set; }

        /// <summary>
        /// 活動項目明細NO(for icrop-j)
        /// </summary>
        [Column("NO_ACTITMDT")]
        public string NOACTITMDT { get; set; }

        /// <summary>
        /// 活動種別コード(for icrop-j)
        /// </summary>
        [Column("CD_KIKKAKE")]
        public string CDKIKKAKE { get; set; }

        /// <summary>
        /// 活動種別名(for icrop-j)
        /// </summary>
        [Column("KJ_KIKKAKE")]
        public string KJKIKKAKE { get; set; }


        /// <summary>
        /// 使用開始日時
        /// </summary>
        [Column("DT_SIYOST")]
        public DateTime? DT_SIYOST { get; set; }

        /// <summary>
        /// 使用終了日時
        /// </summary>
        [Column("DT_SIYOED")]
        public DateTime? DT_SIYOED { get; set; }

        /// <summary>
        /// 予約時メモ
        /// </summary>
        [Column("MJ_YOYKMEMO")]
        public string MJ_YOYKMEMO { get; set; }

        /// <summary>
        /// 実績ステータス
        /// </summary>
        [Column("CD_JISEKIST")]
        public string CD_JISEKIST { get; set; }

        /// <summary>
        /// 引取実績ステータス
        /// </summary>
        [Column("H_CD_JISEKIST")]
        public string H_CD_JISEKIST { get; set; }

        /// <summary>
        /// 納車実績ステータス
        /// </summary>
        [Column("N_CD_JISEKIST")]
        public string N_CD_JISEKIST { get; set; }

        /// <summary>
        /// ストールNo
        /// </summary>
        [Column("NO_STALL")]
        public int NO_STALL { get; set; }

        /// <summary>
        /// DUO区分
        /// </summary>
        [Column("KB_DUO")]
        public string KBDUO { get; set; }

        /// <summary>
        /// 洗車区分
        /// </summary>
        [Column("KB_SENSHA")]
        public string KBSENSHA { get; set; }

        public Dictionary<string, string> GetDicKbkyayobiVal()
        {
            var dic = new Dictionary<string, string>();
            dic.Add("KB_KYAYOBI1", KBKYAYOBI1);
            dic.Add("KB_KYAYOBI2", KBKYAYOBI2);
            dic.Add("KB_KYAYOBI3", KBKYAYOBI3);
            dic.Add("KB_KYAYOBI4", KBKYAYOBI4);
            dic.Add("KB_KYAYOBI5", KBKYAYOBI5);
            dic.Add("KB_KYAYOBI6", KBKYAYOBI6);
            dic.Add("KB_KYAYOBI7", KBKYAYOBI7);
            dic.Add("KB_KYAYOBI8", KBKYAYOBI8);
            dic.Add("KB_KYAYOBI9", KBKYAYOBI9);
            dic.Add("KB_KYAYOB10", KBKYAYOB10);
            dic.Add("KB_SYAYOBI1", KBSYAYOBI1);
            dic.Add("KB_SYAYOBI2", KBSYAYOBI2);
            dic.Add("KB_SYAYOBI3", KBSYAYOBI3);
            dic.Add("KB_SYAYOBI4", KBSYAYOBI4);
            dic.Add("KB_SYAYOBI5", KBSYAYOBI5);
            dic.Add("KB_SYAYOBI6", KBSYAYOBI6);
            dic.Add("KB_SYAYOBI7", KBSYAYOBI7);
            dic.Add("KB_SYAYOBI8", KBSYAYOBI8);
            dic.Add("KB_SYAYOBI9", KBSYAYOBI9);
            dic.Add("KB_SYAYOB10", KBSYAYOB10);

            return dic;
        }
    }
}
