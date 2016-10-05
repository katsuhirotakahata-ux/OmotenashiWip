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
                
                //会社、店舗、お客様コード、予約ID
                string strCdKaisya = dto.CdKaisya;
                string strCdTenpo = string.Format("{0, -3}", dto.CDTENPO);
                
                string strCdOkyaku = "";
                if (dto.CDOKYAKU != null)
                {
                    strCdOkyaku = dto.CDOKYAKU;
                }

                //
                string strCdRaitenId = dto.CDRAITENID.PadLeft(10, '0');

                string strDtYotei = "";
                string strTmYotei = "";

                //来店予定日、予定時間の編集
                switch (dto.KBNOUSYA)
                {
                    // 待ち
                    case "0":
                        strDtYotei = dto.DDYOTEI;
                        strTmYotei = dto.TMYOTEI;
                        break;
                    // 納引
                    case "1":
                        if (dto.HDATE == strNow)
                        {
                            strDtYotei = dto.HDATE;
                            strTmYotei = dto.HTIME;
                        }
                        else
                        {
                            strDtYotei = dto.NDATE;
                            strTmYotei = dto.NTIME;
                        }
                        break;
                    // 納車
                    case "2":
                        if (dto.DDYOTEI == strNow)
                        {
                            strDtYotei = dto.DDYOTEI;
                            strTmYotei = dto.TMYOTEI;
                        }
                        else
                        {
                            strDtYotei = dto.NDATE;
                            strTmYotei = dto.NTIME;
                        }
                        break;
                    // 引取
                    case "3":
                        if (dto.HDATE == strNow)
                        {
                            strDtYotei = dto.HDATE;
                            strTmYotei = dto.HTIME;
                        }
                        else
                        {
                            strDtYotei = dto.DDYOTEI;
                            strTmYotei = dto.TMYOTEI;
                        }
                        break;
                    // 預り
                    case "4":
                        if (dto.DDYOTEI == strNow)
                        {
                            strDtYotei = dto.DDYOTEI;
                            strTmYotei = dto.TMYOTEI;
                        }
                        else
                        {
                            strDtYotei = dto.WDATE;
                            strTmYotei = dto.WTIME;
                        }
                        break;
                    default:
                        strDtYotei = dto.DDYOTEI;
                        strTmYotei = dto.TMYOTEI;
                        break;
                }
                //お客様名カナ（ユーティリティを使用）
                string strOkyakuKanaSe = "";
                string strOkuakuKanaMe = "";

                if (dto.KNOKYAKUSE != null)
                {
                    strOkyakuKanaSe = dto.KNOKYAKUSE;
                }
                if (dto.KNOKYAKUME != null)
                {
                    strOkuakuKanaMe = dto.KNOKYAKUME;
                }

                //お客様名漢字（ユーティリティを使用）
                string strOkyakum1 = "";
                string strOkyakum2 = "";

                if (dto.KJOKYAKUM1 != null)
                {
                    strOkyakum1 = dto.KJOKYAKUM1;
                }
                if (dto.KJOKYAKUM2 != null)
                {
                    strOkyakum2 = dto.KJOKYAKUM2;
                }

                //車両登録NO
                string strNoRikusi = dto.CDNORIKUSI;
                string strKjRikusim = dto.KJRIKUSIM;
                string strNoSyasyu = dto.KBNOSYASYU;
                string strCdNogyotai = dto.CDNOGYOTAI;
                string strNoseiri = dto.NONOSEIRI;

                //車名
                string strMjSyamei = "";
                if (dto.MJSYAMEI != null)
                {
                    strMjSyamei = dto.MJSYAMEI;
                }

                //車両色 （ユーティリティを使用）
                string strKjColor = "黒";
                string strCdColor = "";
                if (dto.CDCOLOR != null)
                {
                    strCdColor = dto.CDCOLOR;
                }

                //来店目的
                string strCdMokuteki = dto.CDMOKUTEKI;
                string strKjMokuteki = "";
                if (dto.KJSEIBIMEI == null)
                {
                    if (dto.KJSYOHINM == null)
                    {
                        strKjMokuteki = dto.KJKMNM;
                    }
                    else
                    {
                        strKjMokuteki = dto.KJSYOHINM;
                    }
                }                       
                else
                {
                    strKjMokuteki = dto.KJSEIBIMEI;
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
                    int intUpd = this.DbContext.Updreservation.UpdReservation(strCdKaisya, strCdTenpo, strCdOkyaku, strCdRaitenId, strDtYotei, strTmYotei, strOkyakuKanaSe, strOkuakuKanaMe, strOkyakum1, strOkyakum2, strNoRikusi, strKjRikusim, strNoSyasyu, strCdNogyotai, strNoseiri, strMjSyamei, strKjColor, strCdColor, strKjMokuteki, strCdMokuteki);
                }
            }

            return 0;
        }    
    }
}