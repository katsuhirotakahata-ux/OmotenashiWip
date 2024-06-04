using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary> 
    /// おもてなし_顧客基本DTO
    /// </summary> 
    public class TVWL010TDTO
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? CdCstmr { get; set; }

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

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
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// お客さま名漢字1
        /// </summary>
        [Column("KJ_OKYAKUM1")]
        public string KjOkyakum1 { get; set; }

        /// <summary>
        /// お客さま名漢字2
        /// </summary>
        [Column("KJ_OKYAKUM2")]
        public string KjOkyakum2 { get; set; }     
   
        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string MjSiyosya { get; set; }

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
        /// 電話番号
        /// </summary>
        [Column("NO_TEL")]
        public string NoTel { get; set; }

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
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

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

        /// <summary>
        /// 仮フラグ
        /// </summary>
        [Column("KB_TEMP")]
        public string KbTemp { get; set; }


        /// <summary>
        /// LTCフラグ
        /// </summary>
        [Column("KB_LTC")]
        public string KbLtc { get; set; }
    }
}
