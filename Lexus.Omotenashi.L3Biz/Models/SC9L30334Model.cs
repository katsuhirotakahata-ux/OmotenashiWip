using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;
using Lexus.Omotenashi.L3Biz.Common;


namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)モデル
    /// </summary>
    public class SC9L30334Model
    {
        #region 変数

        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 退店チップ情報
        /// </summary>
        public TaitenCustomer[] TaitenCustomer { get; set; }

        #endregion


        /// <summary>
        /// 呈茶マスタ(DB内)
        /// </summary>
        public L30313_DrinkData_noda DrinkData { get; set; }

        /// <summary>
        /// エラーメッセージ(ローカル用)
        /// </summary>
        public Dictionary<string, string> errMsg { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30334Model()
        {
            DrinkData = null;
            errMsg = new Dictionary<string,string>{};
        }


        #region メソッド
        /// <summary>
        /// パラメータを設定
        /// </summary>
        public void setParameter(string kaisyaCd, string tenpoCd, List<SC9L30334_Visitor_DTO> visitorDTO, List<SC9L30334_VisitorImg_DTO> visitorImgDTO)
        {
            CdKaisya = kaisyaCd;
            CdTenpo = tenpoCd;

            List<TaitenCustomer> tList = new List<TaitenCustomer>();
            if (visitorDTO != null && visitorDTO.Count > 0)
            {
                foreach (var visitor in visitorDTO)
                {
                    TaitenCustomer data = new TaitenCustomer();
                    data.CdRtt = visitor.CdRtt;
                    data.NoRchip = visitor.NoRchip;
                    data.KbRchip = visitor.KbRchip;
                    data.CdCstmr = visitor.CdCstmr;
                    data.KbOnaji = visitor.KbOnaji;
                    data.KnMeigise = visitor.KnOkyakuse;
                    data.KnMeigime = visitor.KnOkyakume;
                    data.KnSiyosei = visitor.KnSiyosei;
                    data.KnSiyomei = visitor.KnSiyomei;
                    data.FgNew = visitor.FgNew;
                    data.DtUketsike = visitor.DtUketsike;
                    var date = visitor.DdUmodori;
                    var time = visitor.TmUmodori;
                    DateTime dateTime = DateTime.MaxValue;
                    if (DateTime.TryParseExact(date + time, "yyyyMMddHHmm", new CultureInfo("ja-JP"), DateTimeStyles.AssumeLocal, out dateTime))
                    {
                        data.TmUmodori = dateTime;
                    }
                    else
                    {
                        data.TmUmodori = null;
                    }
                    data.MJSyasyu = Util.GetShortenVehicleModelName(visitor.MjSyasyu);
                    data.NoNoseiri = visitor.NoNoseiri;
                    data.CdUmokuteki = visitor.CdUmokuteki;
                    if (!string.IsNullOrEmpty(visitor.MjUmokuteki) && visitor.UketukeStatus == L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE)
                    {
                        data.MjMokuteki = visitor.MjUmokuteki;
                    }
                    else if (!string.IsNullOrEmpty(visitor.MjRtmokuteki))
                    {
                        // 受付来店目的が存在しない場合は来店通知来店目的を表示する
                        data.MjMokuteki = visitor.MjRtmokuteki.Split('/')[0];
                    }
                    else
                    {
                        data.MjMokuteki = string.Empty;
                    }
                    data.CdTableNo = visitor.CdTableNo;
                    data.KjTanscmei = visitor.KjTanscmei;
                    data.FgTakubetu = visitor.FgTokubetu;
                    data.KbRyuui = visitor.FgRyuui;
                    data.CdTodoId = visitor.CdTodoId;
                    data.FgTanjyobi = visitor.FgTanjyobi;
                    if (!string.IsNullOrEmpty(visitor.DdHkyotei) && !string.IsNullOrEmpty(visitor.TmHkyotei) &&
                        DateTime.TryParseExact(visitor.DdHkyotei + visitor.TmHkyotei, "yyyyMMddHHmm", new CultureInfo("ja-JP"), DateTimeStyles.None, out dateTime))
                    {
                        data.HkDate = dateTime;
                    }

                    data.CdStatusWork = visitor.CdStatusWork;
                    data.DdTaiten = visitor.DdTaiten;

                    List<string> imgList = new List<string>();
                    foreach (var vDTO in visitorImgDTO)
                    {
                        if (visitor.CdRtt == vDTO.CdRtt)
                        {
                            // 退店客情報DTOと退店客顔写真情報DTOで重複する顧客IDの画像を来店客顔写真、それ以外を同伴者顔写真リストに格納する
                            if (visitor.CdCstmr == vDTO.CdCstmr)
                            {
                                data.MjSkaoimg = vDTO.MjSkaoimg;
                            }
                            else
                            {
                                imgList.Add(vDTO.MjSkaoimg);
                            }

                        }

                    }
                    data.MjSkaoimgs = imgList.ToArray();
                    tList.Add(data);
                }
                TaitenCustomer = tList.ToArray();
            }
        }
        #endregion

    }

    /// <summary>
    /// 呈茶マスタリスト
    /// </summary>
    public class L30313_DrinkData_noda
    {
        /// <summary>
        /// 呈茶マスタ(編集)
        /// </summary>
        public L30313_Drink[] DrinkList { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public void SetRepository(List<SC9L30313_DTO> list)
        {
            List<L30313_Drink> wData = new List<L30313_Drink>(0);
            if (list != null && list.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    L30313_Drink data = new L30313_Drink();
                    data.cdDrink = list[i].cdDrink;
                    data.dispOrder = list[i].dispOrder;
                    data.drinkName = list[i].drinkName;
                    data.drinkNameAW = list[i].drinkNameAW;
                    data.isDelete = list[i].isDelete;
                    data.kbDisp = list[i].kbDisp;
                    wData.Add(data);
                }
            }
            DrinkList = wData.ToArray();
        }
    }





    /// <summary>
    /// 退店チップ情報
    /// </summary>
    public class TaitenCustomer_noda
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal NoRchip { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        public string KbRchip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// お客様名同一フラグ
        /// </summary>
        public string KbOnaji { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        public string KnMeigise { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        public string KnMeigime { get; set; }

        /// <summary>
        /// 使用者カナ姓
        /// </summary>
        public string KnSiyosei { get; set; }

        /// <summary>
        /// 使用者カナ名
        /// </summary>
        public string KnSiyomei { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        public string FgNew { get; set; }

        /// <summary>
        /// 来店時間
        /// </summary>
        public DateTime DtUketsike { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        public DateTime? TmUmodori { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        public string MJSyasyu { get; set; }

        /// <summary>
        /// 整理ナンバー
        /// </summary>
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        public string MjMokuteki { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        public string CdTableNo { get; set; }

        /// <summary>
        /// 応対SC社員名
        /// </summary>
        public string KjTanscmei { get; set; }

        /// <summary>
        /// 特別関係有無フラグ
        /// </summary>
        public string FgTakubetu { get; set; }

        /// <summary>
        /// 留意事項区分
        /// </summary>
        public string KbRyuui { get; set; }

        /// <summary>
        /// TodoリストID
        /// </summary>
        public string CdTodoId { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        public string FgTanjyobi { get; set; }

        /// <summary>
        /// 来店者顔写真
        /// </summary>
        public string MjSkaoimg { get; set; }

        /// <summary>
        /// 引渡日時
        /// </summary>
        public DateTime? HkDate { get; set; }

        /// <summary>
        /// 作業状況
        /// </summary>
        public string CdStatusWork { get; set; }

        /// <summary>
        /// 同伴者顔写真リスト
        /// </summary>
        public string[] MjSkaoimgs { get; set; }

        /// <summary>
        /// 退店日時
        /// </summary>
        public DateTime? DdTaiten { get; set; }
    }

}
