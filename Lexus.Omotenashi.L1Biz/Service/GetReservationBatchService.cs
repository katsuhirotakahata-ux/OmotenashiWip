using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class GetReservationBatchService : BaseService<L1ServiceContext, L1DbAccessContext>, IGetReservationBatchService
    {
        // 納車区分定数定義
        const string strMati = "0";
        const string strNobiki = "1";
        const string strNousya = "2";
        const string strHikitori = "3";
        const string strAzukari = "4";

        // 来店目的コード編集用定数（1:サービス、2:洗車、9:その他）
        const string strCarwash = "洗車";
        const string strRaitenService = "1";
        const string strRaitenCarwash = "2";
        const string strRaitenOther = "9";

        // 店舗コードの項目長定義
        const int tenpoItemLength = 3;

        // 来店予定IDの項目長定義
        const int raitenIdItemLength = 10;

        public GetReservationBatchService(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        /// <summary>
        /// 他システムＤＢを抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        public void GetReservationBatch(string strKaisya, string strTenpo, string strNow = null)
        {
            // 処理当日を取得
            if (string.IsNullOrEmpty(strNow))
            {
                strNow = DateTime.Now.ToString("yyyyMMdd");
            }

            // SMB、ai21、i-CROP-jを抽出（プロトタイプ版は当日で検索）
            var Getlist = this.DbContext.GetReservationBatch.GetReservationBatch(strKaisya, strTenpo, strNow, strNow);

            // 抽出件数をログ出力
            Log.Info(string.Format("GetReservationBatch. count:{0} ", Getlist.Count));

            // 抽出したリストを１件ずつ検索し、項目を編集する
            foreach (GetReservationBatchDTO dto in Getlist)
            {
                ReservationDTO update = new ReservationDTO();

                // 会社、店舗、お客様コード
                update.CdKaisya = dto.CdKaisya;
                update.CdTenpo = dto.CDTENPO.PadRight(tenpoItemLength);

                update.CdOkyaku = string.Empty;
                if (!string.IsNullOrEmpty(dto.CDOKYAKU))
                {
                    update.CdOkyaku = dto.CDOKYAKU;
                }

                // 予約ID
                update.CdRaitenid = dto.CDRAITENID.PadLeft(raitenIdItemLength, '0');

                // 来店予定日、予定時間の編集
                update.DtYoyaku = string.Empty;
                update.TmYotei = string.Empty;
                switch (dto.KBNOUSYA)
                {
                    // 待ち
                    case strMati:
                        if (dto.DDYOTEI == strNow)
                        {
                            update.DtYoyaku = dto.DDYOTEI;
                            update.TmYotei = dto.TMYOTEI;
                        }
                        else
                        {
                            update.DtYoyaku = dto.DTNYUUKOYT.ToString("yyyyMMdd");
                            update.TmYotei = dto.DTNYUUKOYT.ToString("HHmm");
                        }
                        break;
                    // 納引
                    case strNobiki:
                        if (dto.HDATE == strNow)
                        {
                            update.DtYoyaku = dto.HDATE;
                            update.TmYotei = dto.HTIME;
                        }
                        else
                        {
                            update.DtYoyaku = dto.NDATE;
                            update.TmYotei = dto.NTIME;
                        }
                        break;
                    // 納車
                    case strNousya:
                        if (dto.DDYOTEI == strNow)
                        {
                            update.DtYoyaku = dto.DDYOTEI;
                            update.TmYotei = dto.TMYOTEI;
                        }
                        else
                        {
                            update.DtYoyaku = dto.NDATE;
                            update.TmYotei = dto.NTIME;
                        }
                        break;
                    // 引取
                    case strHikitori:
                        if (dto.HDATE == strNow)
                        {
                            update.DtYoyaku = dto.HDATE;
                            update.TmYotei = dto.HTIME;
                        }
                        else
                        {
                            update.DtYoyaku = dto.DDYOTEI;
                            update.TmYotei = dto.TMYOTEI;
                        }
                        break;
                    // 預り
                    case strAzukari:
                        if (dto.DDYOTEI == strNow)
                        {
                            update.DtYoyaku = dto.DDYOTEI;
                            update.TmYotei = dto.TMYOTEI;
                        }
                        else
                        {
                            update.DtYoyaku = dto.WDATE;
                            update.TmYotei = dto.WTIME;
                        }
                        break;
                    default:
                        update.DtYoyaku = dto.DDYOTEI;
                        update.TmYotei = dto.TMYOTEI;
                        break;
                }
                // お客様名カナ（ユーティリティを使用）
                update.KnOkyakuse = dto.KNOKYAKUSE ?? string.Empty;
                update.KnOkyakume = dto.KNOKYAKUME ?? string.Empty;
                if (!string.IsNullOrEmpty(dto.KNOKYAKUSE))
                {
                    update.KnOkyakuse = ChangeUtility.ChangecompanyName(dto.KNOKYAKUSE);
                }
                if (!string.IsNullOrEmpty(dto.KNOKYAKUME))
                {
                    update.KnOkyakume = ChangeUtility.ChangecompanyName(dto.KNOKYAKUME);
                }

                // お客様名漢字（ユーティリティを使用）
                update.KjOkyakum1 = dto.KJOKYAKUM1 ?? string.Empty;
                update.KjOkyakum2 = dto.KJOKYAKUM2 ?? string.Empty;
                if (!string.IsNullOrEmpty(dto.KJOKYAKUM1))
                {
                    update.KjOkyakum1 = ChangeUtility.ChangecompanyName(dto.KJOKYAKUM1);
                }
                if (!string.IsNullOrEmpty(dto.KJOKYAKUM2))
                {
                    update.KjOkyakum2 = ChangeUtility.ChangecompanyName(dto.KJOKYAKUM2);
                }

                // 車両登録NO
                update.CdNorikusi = dto.CDNORIKUSI;
                update.KjNorikusime = dto.KJRIKUSIM ?? string.Empty;
                update.KbNosyasyu = dto.KBNOSYASYU;
                update.CdNogyotai = dto.CDNOGYOTAI;
                update.NoNoseiri = dto.NONOSEIRI;

                // 車名
                update.MjSyamei = dto.MJSYAMEI ?? string.Empty;

                // 車両色 （ユーティリティを使用）
                update.KjColor = string.Empty;
                update.CdColor = dto.CDCOLOR ?? string.Empty;
                if (!string.IsNullOrEmpty(update.CdColor))
                {
                    update.KjColor = ChangeUtility.ChangeColorName(update.CdColor);
                }

                Boolean blUpd = false;
                switch (dto.KBNOUSYA)
                {
                    // 待ち
                    case strMati:
                        blUpd = true;
                        break;
                    // 納引
                    case strNobiki:
                        if (dto.HDATE == strNow || dto.NDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    // 納車
                    case strNousya:
                        if (dto.DDYOTEI == strNow || dto.NDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    // 引取
                    case strHikitori:
                        if (dto.DDYOTEI == strNow || dto.HDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    // 預り
                    case strAzukari:
                        if (dto.DDYOTEI == strNow || dto.WDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    default:
                        break;
                }

                // 来店目的 サービスカテゴリ名称を来店目的に格納
                update.CdMokuteki = strRaitenOther;
                update.KjMokuteki = string.Empty;
                if (!string.IsNullOrEmpty(dto.CDSVKATEGR))
                {
                    if (!string.IsNullOrEmpty(dto.MJKATEGRME))
                    {
                        update.KjMokuteki = dto.MJKATEGRME;
                        if (dto.MJKATEGRME.IndexOf(strCarwash) >= 0)
                        {
                            update.CdMokuteki = strRaitenCarwash;
                        }
                        else
                        {
                            update.CdMokuteki = strRaitenService;
                        }
                    }
                }
                else
                {
                    blUpd = false;
                }

                // おもてなし「来店予定リストＤＢ」更新呼び出し
                if (blUpd)
                {
                    this.DbContext.Updreservation.UpdReservation(update);
                }
            }
        }
    }
}