using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class GetReservationBatService : BaseService<L1ServiceContext, L1DbAccessContext>, IGetReservationBatService
    {
        public GetReservationBatService(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        public int GetReservationBat()
        {
            //処理当日を取得
            string strNow = DateTime.Now.ToString("yyyyMMdd");

            //会社コード、店舗コード、ブランド販売店コードを抽出（デバッグ時は固定）
            string strKaisya = "02";
            string strTenpo = "108";
            string strBland = "24702";
            strNow = "20160904";

            //SMB、ai21、i-CROP-jを抽出（プロトタイプ版は当日で検索）
            var Getlist = this.DbContext.GetreservationBat.GetReservationBat(strKaisya, strTenpo, strBland, strNow, strNow);

            //抽出したリストを１件ずつ検索し、項目を編集する
            foreach (GetReservationBatDTO dto in Getlist)
            {
                ReservationDTO update = new ReservationDTO();
                
                //会社、店舗、お客様コード、予約ID
                update.CdKaisya = dto.CdKaisya;
                update.CdTenpo = string.Format("{0, -3}", dto.CDTENPO);

                update.CdOkyaku = string.Empty;
                if (!string.IsNullOrEmpty(dto.CDOKYAKU))
                {
                    update.CdOkyaku = dto.CDOKYAKU;
                }

                //
                update.Cdraitenid = dto.CDRAITENID.PadLeft(10, '0');

                update.DtYoyaku = string.Empty;
                update.TmYotei = string.Empty;

                //来店予定日、予定時間の編集
                switch (dto.KBNOUSYA)
                {
                    // 待ち
                    case "0":
                        update.DtYoyaku = dto.DDYOTEI;
                        update.TmYotei = dto.TMYOTEI;
                        break;
                    // 納引
                    case "1":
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
                    case "2":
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
                    case "3":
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
                    case "4":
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
                //お客様名カナ（ユーティリティを使用）
                update.KnOkyakuse = dto.KNOKYAKUSE ?? string.Empty;
                update.KnOkyakume = dto.KNOKYAKUME ?? string.Empty;

                //お客様名漢字（ユーティリティを使用）
                update.KjOkyakum1 = dto.KJOKYAKUM1 ?? string.Empty;
                update.KjOkyakum2 = dto.KJOKYAKUM2 ?? string.Empty;

                //車両登録NO
                update.CdNorikusi = dto.CDNORIKUSI;
                update.KjNorikusime = dto.KJRIKUSIM;
                update.KbNosyasyu = dto.KBNOSYASYU;
                update.CdNogyotai = dto.CDNOGYOTAI;
                update.NoNoseiri = dto.NONOSEIRI;

                //車名
                update.MjSyamei = dto.MJSYAMEI ?? string.Empty;

                //車両色 （ユーティリティを使用）
                update.KjColor = "黒";
                update.CdColor = dto.CDCOLOR ?? string.Empty;
                if (!string.IsNullOrEmpty(update.CdColor))
                {
                    // TODO update.KjColor = 
                }

                //来店目的
                update.CdMokuteki = dto.CDMOKUTEKI;
                update.KjMokuteki = string.Empty;
                if (!string.IsNullOrEmpty(dto.KJSEIBIMEI))
                {
                    update.KjMokuteki = dto.KJSEIBIMEI;
                }
                else if (!string.IsNullOrEmpty(dto.KJSYOHINM))
                {
                    update.KjMokuteki = dto.KJSYOHINM;
                }
                else if (!string.IsNullOrEmpty(dto.KJKMNM))
                {
                    update.KjMokuteki = dto.KJKMNM;
                }
             
                Boolean blUpd = false;
                switch (dto.KBNOUSYA)
                {
                    // 待ち
                    case "0":
                        blUpd = true;
                        break;
                    // 納引
                    case "1":
                        if (dto.HDATE == strNow || dto.NDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    // 納車
                    case "2":
                        if (dto.DDYOTEI == strNow || dto.NDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    // 引取
                    case "3":
                        if (dto.DDYOTEI == strNow || dto.HDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    // 預り
                    case "4":
                        if (dto.DDYOTEI == strNow || dto.WDATE == strNow)
                        {
                            blUpd = true;
                        }
                        break;
                    default:
                        break;
                }
               

                //該当リストがおもてなしDBに存在するか検索
                //存在する場合は更新SQL、存在しない場合は挿入SQLを呼び出し
                if (blUpd)
                {
                    int intUpd = this.DbContext.Updreservation.UpdReservation(update);
                }
            }

            return 0;
        }    
    }
}