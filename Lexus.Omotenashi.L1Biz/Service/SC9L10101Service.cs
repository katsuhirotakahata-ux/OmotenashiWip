using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using System.Configuration;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class SC9L10101Service : BaseService<L1ServiceContext, L1DbAccessContext>, ISC9L10101Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L10101Service(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyskuDt">予約年月日</param>
        /// <returns></returns>
        public SC9L10101Model GetReservationData(string kaisyaCd, string tenpoCd, string yoyskuDt)
        {
            DataTable dtList = this.DbContext.SC9L10101Repository.GetReservationList(kaisyaCd, tenpoCd, yoyskuDt);
            DataTable statusFilter = this.DbContext.SC9L10101Repository.GetStatusFilter(kaisyaCd, tenpoCd);
            DataTable mokutekiFilter = this.DbContext.SC9L10101Repository.GetMokutekiFilter(kaisyaCd, tenpoCd);
            DataTable katudoFilter = this.DbContext.SC9L10101Repository.GetKatudoFilter(kaisyaCd, tenpoCd);
            DataTable tantoFilter = this.DbContext.SC9L10101Repository.GetTantoFilter(kaisyaCd, tenpoCd);
            DataTable serviceFilter = this.DbContext.SC9L10101Repository.GetServiceFilter(kaisyaCd, tenpoCd);
            var list = new List<SC9L10101DTO>();
            var statusList = new List<FilterDTO>();
            var mokuteList = new List<FilterDTO>();
            var katudoList = new List<FilterDTO>();
            var tantoList = new List<FilterDTO>();
            var serviceList = new List<FilterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dtList);
            CommonUtil.SetDTOListValueFromDataTable(statusList, statusFilter);
            CommonUtil.SetDTOListValueFromDataTable(mokuteList, mokutekiFilter);
            CommonUtil.SetDTOListValueFromDataTable(katudoList, katudoFilter);
            CommonUtil.SetDTOListValueFromDataTable(tantoList, tantoFilter);
            CommonUtil.SetDTOListValueFromDataTable(serviceList, serviceFilter);
            
            var model = new SC9L10101Model();
            model.CdKaisya = kaisyaCd;
            model.CdTenpo = tenpoCd;
            model.DtYoyaku = yoyskuDt.Substring(4, 2) + "月" + yoyskuDt.Substring(6, 2) + "日";
            model.totalReservation = 0;
            model.totalSensya = 0;
            model.totalService = 0;
            model.totalSyoudan = 0;
            model.totalSonota = 0;
            StringBuilder sb = new StringBuilder();
            sb.Append("予約時間");
            sb.Append(",");
            sb.Append("お客様カナ姓");
            sb.Append(",");
            sb.Append("お客様カナ名");
            sb.Append(",");
            sb.Append("お客さま名漢字１");
            sb.Append(",");
            sb.Append("お客さま名漢字２");
            sb.Append(",");
            sb.Append("登録ＮＯ陸支名称");
            sb.Append(",");
            sb.Append("登録ＮＯ車種区分");
            sb.Append(",");
            sb.Append("登録ＮＯ業態コード");
            sb.Append(",");
            sb.Append("登録ＮＯ整理番号");
            sb.Append(",");
            sb.Append("車名");
            sb.Append(",");
            sb.Append("カラー");
            sb.Append(",");
            sb.Append("来店目的名称");
            sb.Append(",");
            sb.Append("活動名称");
            sb.Append(",");
            sb.Append("代車車名");
            sb.Append(",");
            sb.Append("代車登録ＮＯ陸支名称");
            sb.Append(",");
            sb.Append("代車登録ＮＯ車種区分");
            sb.Append(",");
            sb.Append("代車登録ＮＯ業態コード");
            sb.Append(",");
            sb.Append("代車登録ＮＯ整理番号");
            sb.Append(",");
            sb.Append("購入店舗");
            sb.Append(",");
            sb.Append("担当SC");
            sb.Append(",");
            sb.Append("当日メカ");
            sb.Append(",");
            sb.Append("車検満了日");
            sb.Append(",");
            sb.Append("初度登録日");
            sb.Append(",");
            sb.Append("使用者名");
            sb.Append(",");
            sb.Append("電話番号");
            sb.Append(",");
            sb.Append("引渡年月日");
            sb.Append(",");
            sb.AppendLine("引渡時間");
            foreach (SC9L10101DTO dto in list)
            {
                // 件数作成
                if (dto.CdStatus == "01")
                {
                    model.totalReservation++;
                    if (dto.CdMokuteki == "10")
                    {
                        model.totalService++;

                    }
                    else if (dto.CdMokuteki == "20")
                    {
                        model.totalSensya++;
                    }
                    else if (dto.CdMokuteki == "30")
                    {
                        model.totalSyoudan++;
                    }
                    else if (dto.CdMokuteki == "99")
                    {
                        model.totalSonota++;
                    }
                }

                // CSV作成
                sb.Append(dto.TmYotei);
                sb.Append(",");
                sb.Append(dto.KnOkyakuse);
                sb.Append(",");
                sb.Append(dto.KnOkyakume);
                sb.Append(",");
                sb.Append(dto.KjOkyakum1);
                sb.Append(",");
                sb.Append(dto.KjOkyakum2);
                sb.Append(",");
                sb.Append(dto.KjRikusim);
                sb.Append(",");
                sb.Append(dto.KbNosyasyu);
                sb.Append(",");
                sb.Append(dto.CdNogyotai);
                sb.Append(",");
                sb.Append(dto.NoNoseiri);
                sb.Append(",");
                sb.Append(dto.MjSyamei);
                sb.Append(",");
                sb.Append(dto.KjColor);
                sb.Append(",");
                sb.Append(dto.KjMokuteki);
                sb.Append(",");
                sb.Append(dto.MjKatudo);
                sb.Append(",");
                sb.Append(dto.MjDaisyame);
                sb.Append(",");
                sb.Append(dto.KjDrikusim);
                sb.Append(",");
                sb.Append(dto.KbDnosyasyu);
                sb.Append(",");
                sb.Append(dto.CdDnogyotai);
                sb.Append(",");
                sb.Append(dto.NoDnoseiri);
                sb.Append(",");
                sb.Append(dto.KjHantenpo);
                sb.Append(",");
                sb.Append(dto.KjTanto);
                sb.Append(",");
                sb.Append(dto.KjMeka);
                sb.Append(",");
                sb.Append(dto.DdSyknmanr);
                sb.Append(",");
                sb.Append(dto.DdSyodotor);
                sb.Append(",");
                sb.Append(dto.MjSiyosya);
                sb.Append(",");
                sb.Append(dto.NoTel);
                sb.Append(",");
                sb.Append(dto.DdHkyotei);
                sb.Append(",");
                sb.AppendLine(dto.TmHkyotei);
            }
            model.reservationList = list;
            model.statusFilter = statusList;
            model.mokutekiFilter = mokuteList;
            model.katudoFilter = katudoList;
            model.tantoFilter = tantoList;
            model.serviceFilter = serviceList;
            model.csvName = yoyskuDt + "_来店実績.csv";
            model.csvData = sb.ToString();
            return model;
        }
    }
}
