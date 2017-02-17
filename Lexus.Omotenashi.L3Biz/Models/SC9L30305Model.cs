using System;
using System.Collections.Generic;
using System.Globalization;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Models
{

    /// <summary>
    /// 退店リストモデル
    /// </summary>
    public class SC9L30305Model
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

        #region メソッド
        /// <summary>
        /// パラメータを設定
        /// </summary>
        public void setParameter(string kaisyaCd, string tenpoCd, List<SC9L30305_Visitor_DTO> visitorDTO, List<SC9L30305_VisitorImg_DTO> visitorImgDTO)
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
                    data.CdVehicle = visitor.cdVehicle;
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
                    data.uketukeStatus = visitor.UketukeStatus;
                    data.vehicleStatus = visitor.VehicleStatus != null ? visitor.VehicleStatus : "00";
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
                    data.CdUmokuteki = visitor.CdUmokuteki != null ? visitor.CdUmokuteki : "10";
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
                        DateTime.TryParseExact(visitor.DdHkyotei + visitor.TmHkyotei, "yyyyMMddHHmm", new CultureInfo("ja-JP"), DateTimeStyles.None, out dateTime)) {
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
    /// 退店チップ情報
    /// </summary>
    public class TaitenCustomer
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVehicle { get; set; }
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
        /// 受付ステータス
        /// </summary>
        public string uketukeStatus { get; set; }

        /// <summary>
        /// 車両ステータス
        /// </summary>
        public string vehicleStatus { get; set; }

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
