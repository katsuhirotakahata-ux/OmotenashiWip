using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// おもてなし_顧客基本の情報を保持するクラス
    /// </summary>
    public class CustomerDetailsPersonInfoModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsPersonInfoModel()
        {
            CdCstmr = 0;
        }

        /// <summary>
        /// おもてなし_顧客基本DTOで初期化
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        public CustomerDetailsPersonInfoModel(TVWL010TDTO dto)
        {
            CdCstmr = dto.CdCstmr;
            CdDcstmr = dto.CdDcstmr;
            CdKaisya = dto.CdKaisya;
            KnOkyakuSe = dto.KnOkyakuse;
            KnOkyakuMe = dto.KnOkyakume;
            KjOkyakuM = dto.KjOkyakum;
            CdStaffTen = dto.CdStafften;
            CdStaff = dto.CdStaff;
            NoTel = dto.NoTel;
            NoKeitai = dto.NoKeitai;
            KbSex = dto.KbSex;
            KjKyYobiT1 = dto.KjKyyobit1;
            KjKyaYobi1 = dto.KjKyayobi1;
            KjKyYobiT2 = dto.KjKyyobit2;
            KjKyaYobi2 = dto.KjKyayobi2;
            CdKaotoroku = dto.CdKaotoroku; ;
            MjSKaoImg = dto.MjSkaoimg;
            MjLkaoImg = dto.MjLkaoimg;
            MjSSKaoImg = dto.MjSSkaoimg;
            MjRtmemo = dto.MjRtmemo;
        }

        /// <summary>
        /// おもてなし_顧客基本を取得
        /// </summary>
        /// <returns></returns>
        public OmotenashiKokyakuModel GetOmotenashiKokyakuModel()
        {
            var okm = new OmotenashiKokyakuModel();
            okm.CdCstmr = (decimal)CdCstmr;
            okm.CdDcstmr = CdDcstmr;
            okm.CdKaisya = CdKaisya;
            okm.KnOkyakuse = KnOkyakuSe;
            okm.KnOkyakume = KnOkyakuMe;
            okm.KjOkyakum = KjOkyakuM;
            okm.CdStafften = CdStaffTen;
            okm.CdStaff = CdStaff;
            okm.NoTel = NoTel;
            okm.NoKeitai = NoKeitai;
            okm.KbSex = KbSex;
            okm.KjKyyobit1 = KjKyYobiT1;
            okm.KjKyayobi1 = KjKyaYobi1;
            okm.KjKyyobit2 = KjKyYobiT2;
            okm.KjKyayobi2 = KjKyaYobi2;
            okm.CdKaotoroku = CdKaotoroku.HasValue ? CdKaotoroku.Value : 0;
            okm.MjSkaoimg = MjSKaoImg;
            okm.MjLkaoimg = MjLkaoImg;
            okm.MjSSkaoimg = MjSSKaoImg;
            okm.MjRtmemo = MjRtmemo;
            return okm;
        }

        /// <summary>
        /// 新規利用者用のおもてなし_顧客基本を取得
        /// </summary>
        /// <returns></returns>
        public OmotenashiKokyakuModel GetNewUserOmotenashiKokyakuModel()
        {
            var okm = new OmotenashiKokyakuModel();
            okm.CdKaisya = CdKaisya;
            okm.KnOkyakuse = KnOkyakuSe;
            okm.KnOkyakume = KnOkyakuMe;
            okm.KjOkyakum = KjOkyakuM;
            okm.CdKaotoroku = CdKaotoroku.HasValue ? CdKaotoroku.Value : 0;
            okm.MjSkaoimg = MjSKaoImg;
            okm.MjSSkaoimg = MjSSKaoImg;
            okm.MjLkaoimg = MjLkaoImg;
            return okm;
        }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "cstmrCd")]
        public decimal? CdCstmr { get; set; }

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "dcstmrCd")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [JsonProperty(PropertyName = "kaisyaCd")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [JsonProperty(PropertyName = "seiKana")]
        public string KnOkyakuSe { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [JsonProperty(PropertyName = "meiKana")]
        public string KnOkyakuMe { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [JsonProperty(PropertyName = "name")]
        public string KjOkyakuM { get; set; }

        /// <summary>
        /// 担当店舗コード
        /// </summary>
        [JsonProperty(PropertyName = "staffTenpoCd")]
        public string CdStaffTen { get; set; }

        /// <summary>
        /// 担当スタッフコード
        /// </summary>
        [JsonProperty(PropertyName = "staffCd")]
        public string CdStaff { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [JsonProperty(PropertyName = "telNo")]
        public string NoTel { get; set; }

        /// <summary>
        /// 携帯電話番号
        /// </summary>
        [JsonProperty(PropertyName = "keitaiNo")]
        public string NoKeitai { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        [JsonProperty(PropertyName = "sex")]
        public string KbSex { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル１
        /// </summary>
        [JsonProperty(PropertyName = "yobiTitle1")]
        public string KjKyYobiT1 { get; set; }

        /// <summary>
        /// 顧客予備区分値１
        /// </summary>
        [JsonProperty(PropertyName = "yobiValue1")]
        public string KjKyaYobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル２
        /// </summary>
        [JsonProperty(PropertyName = "yobiTitle2")]
        public string KjKyYobiT2 { get; set; }

        /// <summary>
        /// 顧客予備区分値２
        /// </summary>
        [JsonProperty(PropertyName = "yobiValue2")]
        public string KjKyaYobi2 { get; set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        [JsonProperty(PropertyName = "kaoTorokuCd")]
        public decimal? CdKaotoroku { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgSPath")]
        public string MjSKaoImg { get; set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgLPath")]
        public string MjLkaoImg { get; set; }

        /// <summary>
        /// 顔画像(SS)パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgSSPath")]
        public string MjSSKaoImg { get; set; }

        /// <summary>
        /// 来店者メモ
        /// </summary>
        [JsonProperty(PropertyName = "raitenMemo")]
        public string MjRtmemo { get; set; }
    }
}
