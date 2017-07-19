using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class ReservationModel
    {
        #region コンストラクタ
        public ReservationModel()
        {
        }

        public ReservationModel(ReservationDTO dto)
        {
            CdYoyaku = dto.CdYoyaku;
            CdKaisya = dto.CdKaisya;
            CdTenpo = dto.CdTenpo;
            CdOkyaku = dto.CdOkyaku;
            DtYoyaku = dto.DtYoyaku;
            CdSmbyoyaku = dto.CdSmbyoyaku;
            TmYotei = dto.TmYotei;
            KnOkyakuse = dto.KnOkyakuse;
            KnOkyakume = dto.KnOkyakume;
            KjOkyakum1 = dto.KjOkyakum1;
            KjOkyakum2 = dto.KjOkyakum2;
            KjRikusim = dto.KjRikusim;
            KbNosyasyu = dto.KbNosyasyu;
            CdNogyotai = dto.CdNogyotai;
            CdNogyotaid = dto.CdNogyotaid;
            NoNoseiri = dto.NoNoseiri;
            MjSyamei = dto.MjSyamei;
            KjColor = dto.KjColor;
            CdColor = dto.CdColor;
            KjSyaryopoint = dto.KjSyaryopoint;
            CdMokuteki = dto.CdMokuteki;
            MjMokua = dto.MjMokua;
            MjMokup = dto.MjMokup;
            CdNyushukko = dto.CdNyushukko;
            MjDaisyame = dto.MjDaisyame;
            KjHantenpo = dto.KjHantenpo;
            KjTanto = dto.KjTanto;
            KjMeka = dto.KjMeka;
            DdSyknmanr = dto.DdSyknmanr;
            DdSyodotor = dto.DdSyodotor;
            NuSokoukm = dto.NuSokoukm;
            MjMem = dto.MjMem;
            MjSiyosya = dto.MjSiyosya;
            CdStatus = dto.CdStatus;
            CdVcl = dto.CdVcl;
            CdCstmr = dto.CdCstmr;
            CdTodoid = dto.CdTodoid;
            CdTntsc = dto.CdTntsc;
            NoTel = dto.NoTel;
            DdHkyotei = dto.DdHkyotei;
            TmHkyotei = dto.TmHkyotei;
            DdSgyoed = dto.DdSgyoed;
            TmSgyoed = dto.TmSgyoed;
            KbExtbirth = dto.KbExtbirth;
            KbExtecare = dto.KbExtecare;
            KbExtvip = dto.KbExtvip;
            MjSntagyme = dto.MjSntagyme;
            CdDnorikusi = dto.CdDnorikusi;
            KjDrikusim = dto.KjDrikusim;
            KbDnosyasyu = dto.KbDnosyasyu;
            CdDnogyotai = dto.CdDnogyotai;
            CdDnogyotaid = dto.CdDnogyotaid;
            NoDnoseiri = dto.NoDnoseiri;
        }
        #endregion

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
        /// 予約ID
        /// </summary>
        public string CdYoyaku { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        public string CdSmbyoyaku { get; set; }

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
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録NO車種区分
        /// </summary>
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録NO業態コード
        /// </summary>
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録NO業態コード(表示用)
        /// </summary>
        public string CdNogyotaid { get; set; }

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
        /// 来店目的コード
        /// </summary>
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 通知用来店目的名称(AppleWatch用)
        /// </summary>
        public string MjMokua { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PC用)
        /// </summary>
        public string MjMokup { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        public string CdNyushukko { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 代車_陸支コード
        /// </summary>
        public string CdDnorikusi { get; set; }

        /// <summary>
        /// 代車_陸支名称
        /// </summary>
        public string KjDrikusim { get; set; }

        /// <summary>
        /// 代車_車種区分
        /// </summary>
        public string KbDnosyasyu { get; set; }

        /// <summary>
        /// 代車_業態コード
        /// </summary>
        public string CdDnogyotai { get; set; }

        /// <summary>
        /// 代車_業態コード(表示用)
        /// </summary>
        public string CdDnogyotaid { get; set; }

        /// <summary>
        /// 代車_整理番号
        /// </summary>
        public string NoDnoseiri { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        public string KjHantenpo { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        public string KjTanto { get; set; }

        /// <summary>
        /// 当日メカ
        /// </summary>
        public string KjMeka { get; set; }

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
        /// メモ
        /// </summary>
        public string MjMem { get; set; }

        /// <summary>
        /// 使用者
        /// </summary>
        public string MjSiyosya { get; set; }

        /// <summary>
        /// ステータス
        /// </summary>
        public string CdStatus { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public string CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public string CdCstmr { get; set; }

        /// <summary>
        /// ToDoID
        /// </summary>
        public string CdTodoid { get; set; }

        /// <summary>
        /// 担当SC社員コード
        /// </summary>
        public string CdTntsc { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        public string NoTel { get; set; }

        /// <summary>
        /// 引渡年月日
        /// </summary>
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        public string TmHkyotei { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        public string DdSgyoed { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        public string TmSgyoed { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        public string KbExtbirth { get; set; }

        /// <summary>
        /// eケアフラグ
        /// </summary>
        public string KbExtecare { get; set; }

        /// <summary>
        /// VIPフラグ
        /// </summary>
        public string KbExtvip { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        public string MjSntagyme { get; set; }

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
        public string CdSksikino { get; set; }

        /// <summary>
        /// 更新アプリ
        /// </summary>
        public string CdKsnkino { get; set; }
    }
}
