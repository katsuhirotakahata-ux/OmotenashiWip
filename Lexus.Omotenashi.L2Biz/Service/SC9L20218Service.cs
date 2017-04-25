using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20218_洗車一覧ボードサービス
    /// </summary>
    public class SC9L20218Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20218Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20218Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 洗車一覧を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns></returns>
        public List<SC9L20218Detail> GetWashCarList(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
        {
            L0ServiceContext l0SvcCon = new L0ServiceContext("SC9L20218", this.ServiceContext);

            var list = new List<SC9L20218Detail>();
            list = getTestData();
            return list;
        }

        private List<SC9L20218Detail> getTestData()
        {
            DateTime today = DateTime.Now.Date;
            SC9L20218Detail item;
            var list = new List<SC9L20218Detail>();

            item = new SC9L20218Detail();
            list.Add(item);
            item.CdStatus = "32";
            item.userSei = "ｱｲﾁ";
            item.userMei = "ｲﾁﾛｳ";
            item.user = "愛知 一郎";
            item.model = "RX";
            item.riksim = "名古屋";
            item.kbsyasyu = "300";
            item.gyotai = "あ";
            item.addNumber = "3645";
            item.mjSensya = "無料洗車";
            item.mjMatigaisyutsu = "待ち";
            item.Hikiwatasi = "";
            item.ryui = "留意事項";
            item.Sntagyme = "ご用命";
            item.workStartTime = today.AddHours(13).AddMinutes(7);
            item.workActStartTime =  today.AddHours(13).AddMinutes(7);
            item.workEndTime = today.AddHours(13).AddMinutes(15);
            item.workActEndTime = today.AddHours(13).AddMinutes(15);
            item.mainteFlg = "";
            item.FgExpress = "";



            item = new SC9L20218Detail();
            list.Add(item);
            item.CdStatus = "10";
            item.userSei = "ｱｲﾁ";
            item.userMei = "ｼﾞﾛｳ";
            item.user = "愛知 次郎";
            item.model = "LX";
            item.riksim = "尾張小牧";
            item.kbsyasyu = "300";
            item.gyotai = "い";
            item.addNumber = "1234";
            item.mjSensya = "車検";
            item.mjMatigaisyutsu = "預り";
            item.Hikiwatasi = "1549";
            item.ryui = "留意事項A,留意事項B";
            item.Sntagyme = "ご用命1,ご用命2";
            item.workStartTime = today.AddHours(13).AddMinutes(7);
            item.workActStartTime = today.AddHours(13).AddMinutes(7);
            item.workEndTime = today.AddHours(13).AddMinutes(15);
            item.workActEndTime = null;
            item.mainteFlg = "1";
            item.FgExpress = "";


            item = new SC9L20218Detail();
            list.Add(item);
            item.CdStatus = "00";
            item.userSei = "ｱｲﾁ";
            item.userMei = "ｼﾞﾛｳ";
            item.user = "あいうえおかきくけこ";
            item.model = "ABCDEFG-XXHHKKKKK";
            item.riksim = "尾張小牧";
            item.kbsyasyu = "300";
            item.gyotai = "い";
            item.addNumber = "9999";
            item.mjSensya = "来店目的来店目的来店目的";
            item.mjMatigaisyutsu = "待ち預り外出待ち預り外出";
            item.Hikiwatasi = "1549";
            item.ryui = "留意事項A,留意事項B,留意事項C,留意事項D,留意事項E,留意事項F,留意事項G";
            item.Sntagyme = "ご用命1,ご用命2,ご用命3,ご用命4,ご用命5,ご用命6,ご用命7";
            item.workStartTime = today.AddHours(13).AddMinutes(7);
            item.workActStartTime = null;
            item.workEndTime = today.AddHours(13).AddMinutes(15);
            item.workActEndTime = null;
            item.mainteFlg = "";
            item.FgExpress = "";


            return list;
        }
    }
}
