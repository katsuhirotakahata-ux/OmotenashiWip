using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using static Lexus.Omotenashi.Common.Constant.L2Constant.TVWL225TConst;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L00225_新規登録・お客様検索サービス
    /// </summary>
    public class SC9L00225Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L00225Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L00225Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 定数
        /// <summary>
        /// 取得元 1:ai21	2:J	3:NOA	4:おもてなし
        /// </summary>
        public static class DB_KBN
        {
            public static readonly string AI21 = "1";
            public static readonly string ICJ = "2";
            public static readonly string NOA = "3";
            public static readonly string OMTNS = "4";
        }

        /// <summary>
        /// お客様名カナ(姓)の変換クラス
        /// </summary>
        private static class Henkan
        {
            /// <summary>
            /// 濁点文字変換前文字列
            /// </summary>
            public static readonly string[] BeforeDakutenArray = { "ﾁﾞ", "ﾂﾞ" };

            /// <summary>
            /// 濁点変換後文字列
            /// </summary>
            public static readonly string[] AfterDakutenArray = { "ｼﾞ", "ｽﾞ" };

            /// <summary>
            /// 小文字変換前文字列
            /// </summary>
            public static readonly string[] BeforeKomojiArray = { "ｧ", "ｨ", "ｩ", "ｪ", "ｫ", "ｯ", "ｬ", "ｭ", "ｮ" };

            /// <summary>
            /// 小文字変換後文字列
            /// </summary>
            public static readonly string[] AfterKomojiArray = { "ｱ", "ｲ", "ｳ", "ｴ", "ｵ", "ﾂ", "ﾔ", "ﾕ", "ﾖ" };

            /// <summary>
            /// 濁点
            /// </summary>
            public static readonly string Dakuten = "ﾞ";

            /// <summary>
            /// 半濁点
            /// </summary>
            public static readonly string HanDakuten = "ﾟ";

            /// <summary>
            /// オ行音変換前文字列
            /// </summary>
            public static readonly string[] BeforeOgyouArray = { "ｵｳ", "ｵｰ", "ｺｳ", "ｺｰ", "ｿｳ", "ｿｰ", "ﾄｳ", "ﾄｰ", "ﾉｳ", "ﾉｰ", "ﾎｳ", "ﾎｰ", "ﾓｳ", "ﾓｰ", "ﾖｳ", "ﾖｰ", "ﾛｳ", "ﾛｰ", "ｦｳ", "ｦｰ" };

            /// <summary>
            /// 長音
            /// </summary>
            public static readonly string ChoOn = "ｰ";
        }

        #endregion

        #region 列挙体
        private enum RetDataTypes
        {
            Int,
            DataTable
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L00225Model GetInitData(string kaisyaCd, string tenpoCd)
        {
            SC9L00225Model model = new SC9L00225Model();

            // 設定値マスタよりSC役職コードを取得する
            string scCode = GetSetteingMasterValue(kaisyaCd, tenpoCd, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.ScYakusyokuCode.CdSetting, "04");

            //担当Scリスト取得
            List<SC9L00225SelectItems> ScList = new List<SC9L00225SelectItems>();
            DataTable ScDt = this.DbContext.SC9L00225.GetSCSyainList(kaisyaCd, tenpoCd, scCode);
            CommonUtil.SetDTOListValueFromDataTable(ScList, ScDt);
            model.ScList = ScList;

            // 陸支名称取得
            List<SC9L00225SelectItems> RikusiList = new List<SC9L00225SelectItems>();
            DataTable RiDt = this.DbContext.SC9L00225.GetRikusiList(kaisyaCd);
            CommonUtil.SetDTOListValueFromDataTable(RikusiList, RiDt);
            model.RikusiList = RikusiList;

            return model;
        }

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">陸支名称</param>
        /// <param name="noSyasyuKb">車種区分</param>
        /// <param name="noGyotaiCd">業態コード</param>
        /// <param name="noSeiriNo">登録No整理番号</param>
        /// <param name="KnOkyakuse">お客様カナ姓</param>
        /// <param name="KnOkyakume">お客様カナ名</param>
        /// <param name="KjOkyakum">お客さま名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種名</param>
        /// <param name="CdTantoSc">担当SCコード</param>
        /// <param name="CdDealer">ディーラーコード</param>
        /// <param name="AllStoreFlg">全店舗検索フラグ</param>
        /// <param name="searchPattern">検索方式</param>
        /// <returns>検索結果</returns>
        public List<SC9L00225Detail> SearchDetail(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc,  string CdDealer, string AllStoreFlg, string[] customerType)
        {
            List<SC9L00225Detail> allInOne = new List<SC9L00225Detail>();
            List<SC9L00225Detail> resultList = new List<SC9L00225Detail>();
            bool IsExistCdTanto = string.IsNullOrEmpty(CdTantoSc);
            int resultCount = 0;
            string rikushiCd = null;
            string henkanKnOkyakuse = KnOkyakuse;

            //陸支名称が条件指定されている場合
            if (!string.IsNullOrWhiteSpace(rikusimKj))
            {
                rikushiCd = this.DbContext.SC9L00225.GetRikushiCd(kaisyaCd, rikusimKj);
            }

            //お客様名カナ(姓)が条件指定されている場合
            if (!string.IsNullOrWhiteSpace(KnOkyakuse))
            {
                //お客様名カナ(姓)を変換
                henkanKnOkyakuse = ChangeKanaOkyakuSei(KnOkyakuse);
            }

            if (Array.Exists(customerType, value => value == "0"))
            {
                int count = 0;
                if (IsExistCdTanto)
                {
                    count = (int)GetFuriwakeData(this.DbContext.SC9L00225.GetCarAndCostomerInfoListForAi21Count(kaisyaCd, tenpoCd, rikusimKj, rikushiCd, noSyasyuKb, noGyotaiCd, noSeiriNo, henkanKnOkyakuse, KnOkyakume, KjOkyakum, NoTel, NoSaysyu, CdTantoSc, null, AllStoreFlg), RetDataTypes.Int).GetAwaiter().GetResult();
                }
                resultCount += count;
                if (resultCount >= 100)
                {
                    SC9L00225Detail sC9L00225Detail = new SC9L00225Detail
                    {
                        count = resultCount
                    };
                    resultList.Add(sC9L00225Detail);
                    return resultList;
                }
                List<SC9L00225Detail> ai21 = new List<SC9L00225Detail>();
                DataTable mainDt = (DataTable)GetFuriwakeData(this.DbContext.SC9L00225.GetCarAndCostomerInfoListForAi21Search(kaisyaCd, tenpoCd, rikusimKj, rikushiCd, noSyasyuKb, noGyotaiCd, noSeiriNo, henkanKnOkyakuse, KnOkyakume, KjOkyakum, NoTel, NoSaysyu, CdTantoSc, null, AllStoreFlg), RetDataTypes.DataTable).GetAwaiter().GetResult();
                DataTable leftDt = this.DbContext.SC9L00225.GetReservationList(kaisyaCd, tenpoCd, false);
                DataTable ai21Dt = LeftJoiner(mainDt, leftDt);
                //ai21を検索する
                CommonUtil.SetDTOListValueFromDataTable(ai21, ai21Dt);
                ai21 = ai21
                    .OrderBy(ai => ai.CdDcstmr == null)
                    .ThenBy(ai => ai.CdDcstmr)
                    .ThenBy(ai => ai.KbNosyasyu)
                    .ToList();
                foreach (var item in ai21)
                {
                    if (
                        (
                                string.IsNullOrWhiteSpace(item.KjRikusim)
                            || string.IsNullOrWhiteSpace(item.CdNogyotai)
                            || string.IsNullOrWhiteSpace(item.KbNosyasyu)
                        )
                        ||
                        !allInOne.Exists(
                        t => t.KjRikusim == item.KjRikusim
                        && t.CdNogyotai == item.CdNogyotai
                        && t.KbNosyasyu == item.KbNosyasyu
                        && t.NoNoseiri == item.NoNoseiri)
                        )
                    {
                        allInOne.Add(item);
                    }
                }
            }
            if (Array.Exists(customerType, value => value == "1"))
            {
                int count = 0;
                if (IsExistCdTanto)
                {
                    count = (int)GetFuriwakeData(this.DbContext.SC9L00225.GetCarAndCostomerInfoListForICJCount(kaisyaCd, tenpoCd, rikusimKj, rikushiCd, noSyasyuKb, noGyotaiCd, noSeiriNo, henkanKnOkyakuse, KnOkyakume, KjOkyakum, NoTel, NoSaysyu, CdTantoSc, null, AllStoreFlg), RetDataTypes.Int).GetAwaiter().GetResult();
                }
                resultCount += count;
                if (resultCount >= 100)
                {
                    SC9L00225Detail sC9L00225Detail = new SC9L00225Detail
                    {
                        count = resultCount
                    };
                    resultList.Add(sC9L00225Detail);
                    return resultList;
                }
                List<SC9L00225Detail> Icj = new List<SC9L00225Detail>();
                DataTable mainDt = (DataTable)GetFuriwakeData(this.DbContext.SC9L00225.GetCarAndCostomerInfoListForICJSearch(kaisyaCd, tenpoCd, rikusimKj, rikushiCd, noSyasyuKb, noGyotaiCd, noSeiriNo, henkanKnOkyakuse, KnOkyakume, KjOkyakum, NoTel, NoSaysyu, CdTantoSc, null, AllStoreFlg), RetDataTypes.DataTable).GetAwaiter().GetResult();
                DataTable leftDt = this.DbContext.SC9L00225.GetReservationList(kaisyaCd, tenpoCd, true);
                DataTable icjDt = LeftJoiner(mainDt, leftDt);
                CommonUtil.SetDTOListValueFromDataTable(Icj, icjDt);
                Icj = Icj
                   .OrderBy(icj => icj.CdDcstmr == null)
                   .ThenBy(icj => icj.CdDcstmr)
                   .ThenBy(icj => icj.KbNosyasyu)
                   .ToList();
                foreach (var item in Icj)
                {
                    if (
                        (
                           (   string.IsNullOrWhiteSpace(item.KjRikusim)
                            || string.IsNullOrWhiteSpace(item.CdNogyotai)
                            || string.IsNullOrWhiteSpace(item.KbNosyasyu))&& (!allInOne.Exists(
                        t => t.CdDcstmr == item.CdDcstmr)
                        )
                        )
                        ||
                        !allInOne.Exists(
                        t => t.KjRikusim == item.KjRikusim
                        && t.CdNogyotai == item.CdNogyotai
                        && t.KbNosyasyu == item.KbNosyasyu
                        && t.NoNoseiri == item.NoNoseiri)
                        )
                    {
                        allInOne.Add(item);
                    }
                }
            }
            if (Array.Exists(customerType, value => value == "2"))
            {
                int count = 0;
                if (IsExistCdTanto)
                {
                    count = this.DbContext.SC9L00225.GetCarAndCustomerInfoListForOmtnsCount(kaisyaCd, tenpoCd, rikusimKj, rikushiCd, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, NoSaysyu, CdTantoSc, AllStoreFlg);  
                }
                resultCount += count;
                if (resultCount >= 100)
                {
                    SC9L00225Detail sC9L00225Detail = new SC9L00225Detail
                    {
                        count = resultCount
                    };
                    resultList.Add(sC9L00225Detail);
                    return resultList;
                }
                var omtns = new List<SC9L00225Detail>();
                DataTable omtnsDt = this.DbContext.SC9L00225.GetCarAndCustomerInfoListForOmtns(kaisyaCd, tenpoCd, rikusimKj, rikushiCd , noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, NoSaysyu, CdTantoSc, AllStoreFlg);
                CommonUtil.SetDTOListValueFromDataTable(omtns, omtnsDt);
                omtns = omtns
                    .OrderBy(omt => omt.CdCstmr == null)  
                    .ThenBy(omt => omt.CdCstmr)
                    .ThenBy(omt => omt.KbNosyasyu)
                    .ToList();
                foreach (var item in omtns)
                {
                    //重複削除して登録
                    //※新規登録の場合は整理番号しか登録しないのでそれらは出す
                    if (
                        (
                                string.IsNullOrWhiteSpace(item.KjRikusim)
                            || string.IsNullOrWhiteSpace(item.CdNogyotai)
                            || string.IsNullOrWhiteSpace(item.KbNosyasyu)
                        )
                        ||
                        !allInOne.Exists(
                        t => t.KjRikusim == item.KjRikusim
                        && t.CdNogyotai == item.CdNogyotai
                        && t.KbNosyasyu == item.KbNosyasyu
                        && t.NoNoseiri == item.NoNoseiri)
                        )
                    {
                        allInOne.Add(item);
                    }
                }
            }


            if (!IsExistCdTanto)
            {
                allInOne = allInOne.Where(item => item.CdStaff != null && item.CdStaff.Equals(CdTantoSc)).ToList();
            }


            foreach (var item in allInOne)
            {
                item.count = allInOne.Count;
                // 車体(色)情報を設定
                item.Color = item.MjSyamei;
                if (!string.IsNullOrWhiteSpace(item.MjColor))
                {
                    item.Color = item.Color + " ( ";
                    if (string.IsNullOrWhiteSpace(item.KjColor))
                    {
                        item.Color = item.Color + item.MjColor;
                    }
                    else
                    {
                        item.Color = item.Color + item.KjColor;
                    }

                    item.Color = item.Color + " )";
                }

                // 来店予定内容を設定
                string strTime = "-";
                string strMokuteki = "-";

                if (!string.IsNullOrWhiteSpace(item.MjMokupList))
                {

                    strTime = item.TmYotei.Insert(2, ":");

                    strMokuteki = item.MjMokupList;

                }
                else if (!string.IsNullOrWhiteSpace(item.MjMokupListId))
                {
                    strTime = item.TmYoteiId.Insert(2, ":");

                    strMokuteki = item.MjMokupListId;
                }

                item.YoteiCell = strTime + "<div class=\"Ellipsis\">" + strMokuteki + "</div>";

            }



            //検索結果のソート(当日予約があるお客様、お客様カナ姓、お客様カナ名)
            var sortList = allInOne.OrderBy(list =>
                {
                    int todayReserve = 1;

                    if (!string.IsNullOrEmpty(list.TmYotei))
                    {
                        todayReserve = 0;
                    }

                    return todayReserve;
                })
                .ThenBy(list => list.KnOkyakuse)
                .ThenBy(list => list.KnOkyakume);

            return sortList.ToList();
        }

        /// <summary>
        /// 画面入力値より新規におもてなし顧客車両情報を作成（おもてなしDB更新・追加）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="KnOkyakuse">お客様カナ姓</param>
        /// <param name="KnOkyakume">お客様カナ名</param>
        /// <param name="KjOkyakum">お客さま名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="mode">表示モード</param>
        /// <param name="NoSaysyu">車種名</param>
        /// <param name="CdTantoSc">担当SCコード</param>
        /// <param name="OutCdVcl">おもてなし車両の車両ID</param>
        /// <param name="OutCdCstmr">おもてなし顧客の顧客ID</param>
        /// <returns></returns>
        public string CreateVclAndCustFromNew(string kaisyaCd, string tenpoCd, string userId, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse
            , string KnOkyakume, string KjOkyakum, string NoTel, string flgToho, string mode, string NoSaysyu, string CdTantoSc
            , ref decimal? OutCdVcl, ref decimal? OutCdCstmr)
        {

            TVWL010TDTO customerEntity = null;
            TVWL011TDTO carEntity = null;
            TVWL013TDTO renkeiEntity = null;

            // おもてなし顧客基本を作成
            // お客様カナ姓
            string KnOkyakuseReg = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                        Microsoft.VisualBasic.VbStrConv.Katakana |
                        Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);


            // お客様カナ名
            string KnOkyakumeReg = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                        Microsoft.VisualBasic.VbStrConv.Katakana |
                        Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);

            // お客様漢字名
            string KjOkyakumVal = string.Empty;
            if (string.IsNullOrWhiteSpace(KjOkyakum))
            {
                string KnOkyakuseZenReg = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);

                string KnOkyakumeZenReg = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);

                if (!string.IsNullOrWhiteSpace(KnOkyakuseZenReg) && !string.IsNullOrWhiteSpace(KnOkyakumeZenReg))
                {
                    KjOkyakumVal = KnOkyakuseZenReg + " " + KnOkyakumeZenReg;
                }
                else
                {
                    KjOkyakumVal = !string.IsNullOrWhiteSpace(KnOkyakuseZenReg) ? KnOkyakuseZenReg : KnOkyakumeZenReg;
                }

            }
            else
            {
                KjOkyakumVal = KjOkyakum;
            }


            //仮フラグ
            string kbTemp = L0Constant.TVWL101TConst.KB_TEMP.DEFAULT;
            if(mode != "1")
            {
                if (String.IsNullOrEmpty(rikusimKj) && String.IsNullOrEmpty(noSyasyuKb) && String.IsNullOrEmpty(noGyotaiCd) && !String.IsNullOrEmpty(noSeiriNo))
                {
                    kbTemp = L0Constant.TVWL101TConst.KB_TEMP.TEMP;
                }
            }

            var CdCstmr = this.ServiceContext.NotifyVisitService.GetCstmrCd();
            customerEntity = new TVWL010TDTO()
            {
                CdCstmr = CdCstmr,
                CdKaisya = kaisyaCd,
                KnOkyakuse = KnOkyakuseReg,
                KnOkyakume = KnOkyakumeReg,
                KjOkyakum = KjOkyakumVal,
                NoTel = NoTel,
                DtSakusei = DateTime.Now,
                DtKosin = DateTime.Now,
                CdSksisya = userId,
                CdKsnsya = userId,
                CdSksikino = ProgramId,
                CdKsnkino = ProgramId,
                KbTemp = kbTemp
            };

            // 担当SCが選択されている場合のみ登録
            if (!string.IsNullOrWhiteSpace(CdTantoSc))
            {
                customerEntity.CdStafften = tenpoCd;
                customerEntity.CdStaff = CdTantoSc;
            }

            // おもてなし車両基本を作成
            // 車両ID新規採番
            var CdVcl = this.ServiceContext.NotifyVisitService.GetVclCd();

            // 登録NO業態コード(半角カナ変換)
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                        Microsoft.VisualBasic.VbStrConv.Katakana |
                        Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);

            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo;
            if (string.IsNullOrWhiteSpace(noSeiriNo))
            {
                keyNoSeiriNo = string.Empty;
            }
            else
            {
                keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
            }

            carEntity = new TVWL011TDTO()
            {
                CdVcl = CdVcl,
                CdCstmr = CdCstmr,
                CdKaisya = kaisyaCd,
                KjRikusim = rikusimKj,
                KbNosyasyu = noSyasyuKb,
                CdNogyotai = keyNoGyotaiCd,
                CdNogyotaid = noGyotaiCd,
                NoNoseiri = keyNoSeiriNo,
                MjSyamei = NoSaysyu,
                KbSyutoku = L0Constant.TVWL011TConst.KB_SYUTOKU.Omtns,
                DtSakusei = DateTime.Now,
                DtKosin = DateTime.Now,
                CdSksisya = userId,
                CdKsnsya = userId,
                CdSksikino = ProgramId,
                CdKsnkino = ProgramId,
                KbTemp = kbTemp
            };

            // 顧客関連性
            renkeiEntity = new TVWL013TDTO()
            {
                CdVcl = CdVcl,
                CdCstmr = CdCstmr,
                CdKanrencstmr = CdCstmr,
                KbZokugara = L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal,
                DtSakusei = DateTime.Now,
                DtKosin = DateTime.Now,
                CdSksisya = userId,
                CdKsnsya = userId,
                CdSksikino = ProgramId,
                CdKsnkino = ProgramId
            };

            OutCdCstmr = customerEntity.CdCstmr;
            OutCdVcl = carEntity.CdVcl;

            // DB更新
            var cnt = this.ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, renkeiEntity);

            //お客様属性取得呼び出し
            this.ServiceContext.OmotenashiKokyakuService.SetKyakuzokusei(kaisyaCd, tenpoCd, DB_KBN.OMTNS, carEntity.KbSyryskbt, carEntity.CdHankaisy, carEntity.CdHantenpo, customerEntity.CdStafften, carEntity.MjSyamei, OutCdCstmr.Value);

            if (string.IsNullOrEmpty(mode))
            {
                return "0";
            }

            // 来店通知処理
            TVWL225TDTO notifyEntity = new TVWL225TDTO()
            {
                CdKaisya = kaisyaCd,
                CdTenpo = tenpoCd,
                DtKenti = DateTime.Now,
                KjRikusim = rikusimKj,
                KbNosyasyu = noSyasyuKb,
                CdNogyotai = noGyotaiCd,
                NoNoseiri = keyNoSeiriNo,
                CdGcamera = string.Empty,
                KbSyasyu = null,
                MjVclpicnm = null,
                KbInout = null,
                KbRtt = L2Constant.TVWL225TConst.KB_RTT.NotificationTarget
            };

            var resultCode = "0";
            try
            {
                resultCode = this.ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
                {
                    Notification = notifyEntity,
                    VehicleInfo = carEntity,
                    CustomerInfo = customerEntity,
                    FgToho = flgToho ?? L2Constant.TVWL225TConst.FG_TOHO.CarIn,
                    FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit,
                    DtZraiten = null,
                    TutiIds = new string[] { "2110", "4200" }
                });
            }
            catch (Exception)
            {
                resultCode = "9999";
            }

            return resultCode;
        }

        /// <summary>
        /// 来店通知と予約の紐づけ解除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="oldNotifyVisitModel">元の来店通知</param>
        /// <param name="OutCdVcl">登録した車両ID</param>
        /// <param name="OutCdCstmr">登録した顧客ID</param>
        /// <returns></returns>
        public string InitRaitenTuti(string kaisyaCd, string tenpoCd, string userId, NotifyVisitModel oldNotifyVisitModel,ref decimal? OutCdVcl, ref decimal? OutCdCstmr)
        {
            Log.Trace(string.Format("InitRaitenTuti Begin."));
            var watch = Stopwatch.StartNew();

            TVWL010TDTO customerEntity = null;
            TVWL011TDTO carEntity = null;
            TVWL013TDTO renkeiEntity = null;

            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo;
            if (string.IsNullOrWhiteSpace(oldNotifyVisitModel.NoNoseiri))
            {
                keyNoSeiriNo = string.Empty;
            }
            else
            {
                keyNoSeiriNo = oldNotifyVisitModel.NoNoseiri.PadLeft(4, '0');
            }
            // 登録NO業態コード(半角カナ変換)
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(oldNotifyVisitModel.CdNogyotai,
                        Microsoft.VisualBasic.VbStrConv.Katakana |
                        Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);

            //AI21車両情報顧客情報取得
            DataTable dtAi21j = this.ServiceContext.OmotenashiKokyakuService.GetCarAndCostomerInfoForAi21j(
                     kaisyaCd,
                     tenpoCd,
                     oldNotifyVisitModel.KjRikusim,
                     oldNotifyVisitModel.KbNosyasyu,
                     oldNotifyVisitModel.CdNogyotai,
                     keyNoSeiriNo);

            //i-CROP-J車両情報顧客情報取得
            DataTable dtIcj = this.ServiceContext.OmotenashiKokyakuService.GetCarAndCostomerInfoForICJ(
                     kaisyaCd,
                     tenpoCd,
                     oldNotifyVisitModel.KjRikusim,
                     oldNotifyVisitModel.KbNosyasyu,
                     oldNotifyVisitModel.CdNogyotai,
                     keyNoSeiriNo);

            //おもてなし車両情報顧客情報取得
            DataTable dtOmtns = this.ServiceContext.OmotenashiKokyakuService.GetCarAndCostomerInfoForOmotenashi(
                     kaisyaCd,
                     tenpoCd,
                     oldNotifyVisitModel.KjRikusim,
                     oldNotifyVisitModel.KbNosyasyu,
                     oldNotifyVisitModel.CdNogyotai,
                     keyNoSeiriNo);

            if (dtOmtns == null)
            {
                #region おもてなし登録無し（初回来店）*******************************
                var dbKbn = string.Empty;
                if (dtAi21j != null || dtIcj != null)
                {
                    #region 基幹から登録>>>>>>>>>>>>>>>>>>>>

                    // 顧客情報を保持
                    customerEntity = new TVWL010TDTO();
                    carEntity = new TVWL011TDTO();
                    carEntity.KbSyutoku = L0Constant.TVWL011TConst.KB_SYUTOKU.Kikan;
                    if (dtAi21j != null)
                    {
                        // ai21Jのデータからおもてなしデータを作成する
                        CommonUtil.SetDTOValueFromDataTable(carEntity, dtAi21j);
                        CommonUtil.SetDTOValueFromDataTable(customerEntity, dtAi21j);
                        // UT-758、761暫定対応
                        try
                        {
                            this.ServiceContext.NotifyVisitService.GetCustomersYobiKbn(kaisyaCd, tenpoCd, true, customerEntity.CdDcstmr, carEntity.CdNorikusi, carEntity.KbNosyasyu, carEntity.CdNogyotai, carEntity.NoNoseiri, ref customerEntity);
                        }
                        catch (Exception e)
                        {
                            Log.Error("SC9L20101 IsError LogicRoot:[001]");
                            Log.Error(e.Message);
                            Log.Error(e.StackTrace);
                        }
                        dbKbn = DB_KBN.AI21;
                    }
                    else if (dtIcj != null)
                    {
                        // i-CROP-Jのデータからおもてなしデータを作成する
                        CommonUtil.SetDTOValueFromDataTable(carEntity, dtIcj);
                        CommonUtil.SetDTOValueFromDataTable(customerEntity, dtIcj);
                        // UT-758、761暫定対応
                        try
                        {
                            this.ServiceContext.NotifyVisitService.GetCustomersYobiKbn(kaisyaCd, tenpoCd, true, customerEntity.CdDcstmr, carEntity.CdNorikusi, carEntity.KbNosyasyu, carEntity.CdNogyotai, carEntity.NoNoseiri, ref customerEntity);
                        }
                        catch (Exception e)
                        {
                            Log.Error("SC9L20101 IsError LogicRoot:[002]");
                            Log.Error(e.Message);
                            Log.Error(e.StackTrace);
                        }
                        dbKbn = DB_KBN.ICJ;
                    }

                    //※車両はなくても顧客情報は別の車両来店時に作成されている可能性があるので検索して判断
                    DataTable dt = this.ServiceContext.NotifyVisitService.GetCarAndCostomerInfoListForOmtns(kaisyaCd, customerEntity.CdDcstmr);

                    if (dt != null)
                    {
                        var customer = new TVWL010TDTO();
                        CommonUtil.SetDTOValueFromDataTable(customer, dt);
                        if (customer.CdCstmr != null)
                        {
                            customerEntity.CdCstmr = customer.CdCstmr;
                        }
                        else
                        {
                            customerEntity.CdCstmr = this.ServiceContext.NotifyVisitService.GetCstmrCd();
                        }
                        carEntity.CdVcl = this.ServiceContext.NotifyVisitService.GetVclCd();
                    }
                    else
                    {
                        customerEntity.CdCstmr = this.ServiceContext.NotifyVisitService.GetCstmrCd();
                        carEntity.CdVcl = this.ServiceContext.NotifyVisitService.GetVclCd();
                    }

                    customerEntity.CdKaisya = kaisyaCd;
                    customerEntity.KnOkyakuse = ChangeUtility.ChangecompanyName(Trim(customerEntity.KnOkyakuse));
                    customerEntity.KnOkyakume = ChangeUtility.ChangecompanyName(Trim(customerEntity.KnOkyakume));
                    customerEntity.KjOkyakum = ChangeUtility.ChangecompanyName(customerEntity.KjOkyakum);
                    customerEntity.DtSakusei = DateTime.Now;
                    customerEntity.DtKosin = DateTime.Now;
                    customerEntity.CdSksisya = userId;
                    customerEntity.CdKsnsya = userId;
                    customerEntity.CdSksikino = ProgramId;
                    customerEntity.CdKsnkino = ProgramId;

                    carEntity.CdKaisya = kaisyaCd;
                    carEntity.CdCstmr = customerEntity.CdCstmr;
                    carEntity.KjRikusim = oldNotifyVisitModel.KjRikusim;
                    carEntity.CdNogyotaid = oldNotifyVisitModel.CdNogyotai;
                    carEntity.MjColor = ChangeUtility.ChangeColorName(kaisyaCd, carEntity.MjColor);
                    //車両情報を保持
                    carEntity.DtSakusei = DateTime.Now;
                    carEntity.DtKosin = DateTime.Now;
                    carEntity.CdSksisya = userId;
                    carEntity.CdKsnsya = userId;
                    carEntity.CdSksikino = ProgramId;
                    carEntity.CdKsnkino = ProgramId;

                    #endregion
                }
                else
                {
                    #region 新規客>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

                    //新規顧客/車両でおもてなしデータを作成する
                    // 顧客情報を保持
                    decimal CstmrCd = this.ServiceContext.NotifyVisitService.GetCstmrCd();
                    customerEntity = new TVWL010TDTO();
                    customerEntity.CdKaisya = kaisyaCd;
                    customerEntity.CdCstmr = CstmrCd;
                    customerEntity.DtSakusei = DateTime.Now;
                    customerEntity.DtKosin = DateTime.Now;
                    customerEntity.CdSksisya = userId;
                    customerEntity.CdKsnsya = userId;
                    customerEntity.CdSksikino = ProgramId;
                    customerEntity.CdKsnkino = ProgramId;

                    //車両情報を保持
                    var VclCd = this.ServiceContext.NotifyVisitService.GetVclCd();
                    carEntity = new TVWL011TDTO();
                    carEntity.CdKaisya = kaisyaCd;
                    //carEntity.CdTenpo = CdTenpo;
                    carEntity.CdVcl = VclCd;
                    carEntity.CdCstmr = CstmrCd;
                    carEntity.KjRikusim = oldNotifyVisitModel.KjRikusim;
                    carEntity.CdNogyotai = oldNotifyVisitModel.CdNogyotai;
                    carEntity.CdNorikusi = string.Empty;
                    carEntity.KbNosyasyu = oldNotifyVisitModel.KbNosyasyu;
                    carEntity.CdNogyotaid = oldNotifyVisitModel.CdNogyotai;
                    carEntity.CdNogyotai = keyNoGyotaiCd;
                    carEntity.NoNoseiri = keyNoSeiriNo;
                    carEntity.KbSyutoku = L0Constant.TVWL011TConst.KB_SYUTOKU.Omtns;

                    carEntity.DtSakusei = DateTime.Now;
                    carEntity.DtKosin = DateTime.Now;
                    carEntity.CdSksisya = userId;
                    carEntity.CdKsnsya = userId;
                    carEntity.CdSksikino = ProgramId;
                    carEntity.CdKsnkino = ProgramId;
                    dbKbn = DB_KBN.OMTNS;

                    #endregion

                }

                //おもてなしＤＢ更新・新規
                renkeiEntity = new TVWL013TDTO();
                renkeiEntity.CdVcl = (decimal)carEntity.CdVcl;
                renkeiEntity.CdCstmr = (decimal)carEntity.CdCstmr;
                renkeiEntity.CdKanrencstmr = (decimal)carEntity.CdCstmr;
                renkeiEntity.KbZokugara = "0";
                renkeiEntity.DtSakusei = DateTime.Now;
                renkeiEntity.DtKosin = DateTime.Now;
                renkeiEntity.CdSksisya = userId;
                renkeiEntity.CdKsnsya = userId;
                renkeiEntity.CdSksikino = ProgramId;
                renkeiEntity.CdKsnkino = ProgramId;
                if (ServiceContext.NotifyVisitService.GetRenKeiInfo(renkeiEntity.CdVcl, renkeiEntity.CdCstmr, renkeiEntity.CdKanrencstmr) == 0)
                {
                    // DB更新
                    int registCnt = this.ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, renkeiEntity);
                }
                else
                {
                    // DB更新
                    int registCnt = this.ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, null);
                }

                //使用者登録
                if (dtAi21j != null && !string.IsNullOrEmpty(customerEntity.CdDcstmr))
                {
                    var result = this.ServiceContext.OmotenashiKokyakuService.CreateUpdateSiyosya(
                        carEntity.CdKaisya
                        , carEntity.CdVcl.Value
                        , carEntity.CdCstmr.Value
                        , customerEntity.CdDcstmr
                        , carEntity.CdNorikusi
                        , carEntity.KbNosyasyu
                        , carEntity.CdNogyotai
                        , carEntity.NoNoseiri
                        , customerEntity.KjOkyakum1
                        , customerEntity.KjOkyakum2
                        , customerEntity.MjSiyosya);
                }

                //お客様属性取得呼び出し
                this.ServiceContext.OmotenashiKokyakuService.SetKyakuzokusei(kaisyaCd, tenpoCd, dbKbn, carEntity.KbSyryskbt, carEntity.CdHankaisy, carEntity.CdHantenpo, customerEntity.CdStafften, carEntity.MjSyamei, carEntity.CdCstmr.Value);

                #endregion

            }
            else
            {
                #region おもてなし登録有り****************************

                // おもてなし顧客情報を保持
                customerEntity = new TVWL010TDTO();
                CommonUtil.SetDTOValueFromDataTable(customerEntity, dtOmtns);

                // おもてなし車両情報を保持
                carEntity = new TVWL011TDTO();
                CommonUtil.SetDTOValueFromDataTable(carEntity, dtOmtns);

                if (dtAi21j != null || dtIcj != null)
                {
                    //AI21J顧客情報
                    var customerEntityAi21j = new TVWL010TDTO();
                    var carEntityAi21j = new TVWL011TDTO();
                    var dbKbn = string.Empty;
                    if (dtAi21j != null)
                    {
                        // ai21Jのデータからおもてなしデータを作成する
                        CommonUtil.SetDTOValueFromDataTable(carEntityAi21j, dtAi21j);
                        CommonUtil.SetDTOValueFromDataTable(customerEntityAi21j, dtAi21j);
                        // UT-758、761暫定対応
                        try
                        {
                            this.ServiceContext.NotifyVisitService.GetCustomersYobiKbn(kaisyaCd, tenpoCd, true, customerEntityAi21j.CdDcstmr, carEntityAi21j.CdNorikusi, carEntityAi21j.KbNosyasyu, carEntityAi21j.CdNogyotai, carEntityAi21j.NoNoseiri, ref customerEntity);
                        }
                        catch (Exception e)
                        {
                            Log.Error("SC9L20101 IsError LogicRoot:[005]");
                            Log.Error(e.Message);
                            Log.Error(e.StackTrace);
                        }
                        dbKbn = DB_KBN.AI21;
                    }
                    else if (dtIcj != null)
                    {
                        // i-CROP-Jのデータからおもてなしデータを作成する
                        CommonUtil.SetDTOValueFromDataTable(carEntityAi21j, dtIcj);
                        CommonUtil.SetDTOValueFromDataTable(customerEntityAi21j, dtIcj);
                        try
                        {
                            this.ServiceContext.NotifyVisitService.GetCustomersYobiKbn(kaisyaCd, tenpoCd, false, customerEntityAi21j.CdDcstmr, carEntityAi21j.CdNorikusi, carEntityAi21j.KbNosyasyu, carEntityAi21j.CdNogyotai, carEntityAi21j.NoNoseiri, ref customerEntity);
                        }
                        catch (Exception e)
                        {
                            // UT-758、761暫定対応
                            Log.Error("SC9L20101 IsError LogicRoot:[006]");
                            Log.Error(e.Message);
                            Log.Error(e.StackTrace);
                        }
                        dbKbn = DB_KBN.ICJ;
                    }

                    customerEntity.KbSex = customerEntityAi21j.KbSex;
                    customerEntity.CdDcstmr = customerEntityAi21j.CdDcstmr;
                    customerEntity.KnOkyakuse = ChangeUtility.ChangecompanyName(Trim(customerEntityAi21j.KnOkyakuse));
                    customerEntity.KnOkyakume = ChangeUtility.ChangecompanyName(Trim(customerEntityAi21j.KnOkyakume));
                    customerEntity.KjOkyakum = ChangeUtility.ChangecompanyName(customerEntityAi21j.KjOkyakum);
                    customerEntity.CdStaff = customerEntityAi21j.CdStaff;
                    customerEntity.CdStafften = customerEntityAi21j.CdStafften;
                    customerEntity.NoKeitai = customerEntityAi21j.NoKeitai;
                    customerEntity.NoTel = customerEntityAi21j.NoTel;
                    customerEntity.DtKosin = DateTime.Now;
                    customerEntity.CdKsnsya = userId;
                    customerEntity.CdKsnkino = ProgramId;
                    customerEntity.MjSiyosya = customerEntityAi21j.MjSiyosya;

                    //AI21J車両情報
                    carEntity.MjSyamei = carEntityAi21j.MjSyamei;
                    carEntity.MjColor = ChangeUtility.ChangeColorName(kaisyaCd, carEntityAi21j.MjColor);
                    carEntity.DdSyotoro = carEntityAi21j.DdSyotoro;
                    carEntity.CdHankaisy = carEntityAi21j.CdHankaisy;
                    carEntity.CdHantenpo = carEntityAi21j.CdHantenpo;
                    carEntity.MjFramekat = carEntityAi21j.MjFramekat;
                    carEntity.NoFrame = carEntityAi21j.NoFrame;
                    carEntity.DtKosin = DateTime.Now;
                    carEntity.CdKsnsya = userId;
                    carEntity.CdKsnkino = ProgramId;
                    carEntity.KbSyryskbt = carEntityAi21j.KbSyryskbt;

                    //おもてなしＤＢ更新・新規
                    this.ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, null);

                    //使用者登録
                    if (dtAi21j != null && !string.IsNullOrEmpty(customerEntity.CdDcstmr))
                    {
                        var result = this.ServiceContext.OmotenashiKokyakuService.CreateUpdateSiyosya(
                            carEntity.CdKaisya
                            , carEntity.CdVcl.Value
                            , carEntity.CdCstmr.Value
                            , customerEntity.CdDcstmr
                            , carEntity.CdNorikusi
                            , carEntity.KbNosyasyu
                            , carEntity.CdNogyotai
                            , carEntity.NoNoseiri
                            , customerEntityAi21j.KjOkyakum1
                            , customerEntityAi21j.KjOkyakum2
                            , customerEntityAi21j.MjSiyosya);
                    }

                    //お客様属性取得呼び出し
                    this.ServiceContext.OmotenashiKokyakuService.SetKyakuzokusei(kaisyaCd, tenpoCd, dbKbn, carEntity.KbSyryskbt, carEntity.CdHankaisy, carEntity.CdHantenpo, customerEntity.CdStafften, carEntity.MjSyamei, carEntity.CdCstmr.Value);
                }
                #endregion
            }

            OutCdCstmr = customerEntity.CdCstmr;
            OutCdVcl = carEntity.CdVcl;

            string delstr;
            if (String.IsNullOrEmpty(oldNotifyVisitModel.CdGcamera))
            {
                delstr = this.ServiceContext.HanbaitenCd + "\\" + oldNotifyVisitModel.CdKaisya.Trim() + "\\" + oldNotifyVisitModel.CdTenpo.Trim() + "\\" + oldNotifyVisitModel.DtKenti.ToString("yyyyMMdd") + "\\";
            }
            else
            {
                delstr = this.ServiceContext.HanbaitenCd + "\\" + oldNotifyVisitModel.CdKaisya.Trim() + "\\" + oldNotifyVisitModel.CdTenpo.Trim() + "\\" + oldNotifyVisitModel.DtKenti.ToString("yyyyMMdd") + "\\" + oldNotifyVisitModel.CdGcamera.Trim() + "\\";
            }
            oldNotifyVisitModel.MjVclpicnm = oldNotifyVisitModel.MjVclpicnm.Replace(delstr,"");
            
            // 来店通知処理
            TVWL225TDTO notifyEntity = new TVWL225TDTO()
            {
                CdKaisya = oldNotifyVisitModel.CdKaisya,
                CdTenpo = oldNotifyVisitModel.CdTenpo,
                DtKenti = oldNotifyVisitModel.DtKenti,
                KjRikusim = oldNotifyVisitModel.KjRikusim,
                KbNosyasyu = oldNotifyVisitModel.KbNosyasyu,
                CdNogyotai = oldNotifyVisitModel.CdNogyotai,
                NoNoseiri = keyNoSeiriNo,
                CdGcamera = String.IsNullOrEmpty(oldNotifyVisitModel.CdGcamera) ? "": oldNotifyVisitModel.CdGcamera,
                KbSyasyu = String.IsNullOrEmpty(oldNotifyVisitModel.KbSyasyu) ? "" : oldNotifyVisitModel.KbSyasyu,
                MjVclpicnm = String.IsNullOrEmpty(oldNotifyVisitModel.MjVclpicnm) ? "" : oldNotifyVisitModel.MjVclpicnm,
                KbInout = String.IsNullOrEmpty(oldNotifyVisitModel.KbInout) ? "" : oldNotifyVisitModel.KbInout,
                KbRtt = L2Constant.TVWL225TConst.KB_RTT.NotificationTarget,
                CdUkest = oldNotifyVisitModel.CdUkest
            };

            try
            {
                int delCnt = this.ServiceContext.NotifyVisitService.DeleteRaitentuti(oldNotifyVisitModel);
            }
            catch
            {
                return "9999";
            }

            var resultCode = "0";
            try
            {
                resultCode = this.ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
                {
                    Notification = notifyEntity,
                    VehicleInfo = carEntity,
                    CustomerInfo = customerEntity,
                    FgToho = L2Constant.TVWL225TConst.FG_TOHO.CarIn,
                    FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit,
                    DtZraiten = null,
                    TutiIds = new string[] { "2110", "4200" }
                });

                Log.Trace(string.Format("InitRaitenTuti End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));
            }
            catch (Exception)
            {
                resultCode = "9999";
            }

            return resultCode;
        }

        /// <summary>
        /// おもてなし顧客新規作成（おもてなしDB更新・追加）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rikusimKj"></param>
        /// <param name="noSyasyuKb"></param>
        /// <param name="noGyotaiCd"></param>
        /// <param name="noSeiriNo"></param>
        /// <param name="KnOkyakuse"></param>
        /// <param name="KnOkyakume"></param>
        /// <param name="KjOkyakum"></param>
        /// <param name="NoTel"></param>
        /// <returns></returns>
        public string CreateNewCustomer(string kaisyaCd, string tenpoCd, string userId, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string orgCdCstmr, string orgCdVcl, string flgToho, string visitPurposeSel, string mode, ref decimal? OutCdVcl, ref decimal? OutCdCstmr)
        {

            TVWL010TDTO customerEntity = null;
            TVWL011TDTO carEntity = null;
            TVWL013TDTO renkeiEntity = null;

            DataTable dtAi21j = null;
            DataTable dtIcj = null;
            if (!string.IsNullOrWhiteSpace(rikusimKj) &&
                !string.IsNullOrWhiteSpace(noSyasyuKb) &&
                !string.IsNullOrWhiteSpace(noGyotaiCd) &&
                !string.IsNullOrWhiteSpace(noSeiriNo))
            {
                // 車番がすべて指定されている場合(車両あり)
                //AI21車両情報顧客情報取得
                dtAi21j = string.IsNullOrWhiteSpace(CdDcstmr) ? null : this.DbContext.SC9L00225.GetCarAndCostomerInfoListForAi21(
                         kaisyaCd,
                         tenpoCd,
                         rikusimKj,
                         noSyasyuKb,
                         noGyotaiCd,
                         noSeiriNo, null, null, null, null, null, null, CdDcstmr);

                //i-CROP-J車両情報顧客情報取得
                dtIcj = string.IsNullOrWhiteSpace(CdDcstmr) ? null : this.DbContext.SC9L00225.GetCarAndCostomerInfoListForICJ(
                         kaisyaCd,
                         tenpoCd,
                         rikusimKj,
                         noSyasyuKb,
                         noGyotaiCd,
                         noSeiriNo, null, null, null, null, null, null, CdDcstmr);

            }
            else
            {
                // 車番がすべて指定されている場合(車両なし) 
                dtAi21j = string.IsNullOrWhiteSpace(CdDcstmr) ? null : this.DbContext.SC9L00225.GetCarAndCostomerInfoListForAi21NoCar(
                         kaisyaCd,
                         tenpoCd,
                         CdDcstmr);

                //i-CROP-J車両情報顧客情報取得
                dtIcj = string.IsNullOrWhiteSpace(CdDcstmr) ? null : this.DbContext.SC9L00225.GetCarAndCostomerInfoListForICJNoCar(
                         kaisyaCd,
                         tenpoCd,
                         CdDcstmr);
            }

            //おもてなし車両情報顧客情報取得
            DataTable dtOmtns = null;

            // 車番がすべて指定されている場合は、車番でおもてなし情報を検索する。
            if (!string.IsNullOrWhiteSpace(rikusimKj) &&
                !string.IsNullOrWhiteSpace(noSyasyuKb) &&
                !string.IsNullOrWhiteSpace(noGyotaiCd) &&
                !string.IsNullOrWhiteSpace(noSeiriNo))
            {
                dtOmtns = this.DbContext.SC9L00225.GetCarAndCustInfoForOmtns(
                             kaisyaCd,
                             tenpoCd,
                             rikusimKj,
                             noSyasyuKb,
                             noGyotaiCd,
                             noSeiriNo);
            }

            // 車番での検索で取得できない場合
            // 又は、車番が指定されていない場合は、基幹の顧客IDで検索する
            if (dtOmtns == null)
            {
                dtOmtns = this.DbContext.SC9L00225.GetCarAndCostomerInfoListForOmtns(
                             kaisyaCd,
                             tenpoCd,
                             rikusimKj,
                             noSyasyuKb,
                             noGyotaiCd,
                             noSeiriNo, null, null, null, null, CdDcstmr, orgCdCstmr);
            }

            var dbKbn = string.Empty;//1:ai21	2:J	3:NOA	4:おもてなし

            if ((dtAi21j != null && dtAi21j.Rows.Count != 0)
                || (dtIcj != null && dtIcj.Rows.Count != 0))
            {
                // 顧客情報を保持
                customerEntity = new TVWL010TDTO();
                carEntity = new TVWL011TDTO();
                if (dtAi21j != null && dtAi21j.Rows.Count != 0)
                {
                    // ai21Jのデータからおもてなしデータを作成する
                    CommonUtil.SetDTOValueFromDataTable(carEntity, dtAi21j);
                    CommonUtil.SetDTOValueFromDataTable(customerEntity, dtAi21j);
                    dbKbn = DB_KBN.AI21;

                    //顧客予備区分のタイトルと値名称の取得  ai21J
                    this.ServiceContext.NotifyVisitService.GetCustomersYobiKbn(kaisyaCd, tenpoCd, true, customerEntity.CdDcstmr, carEntity.CdNorikusi, carEntity.KbNosyasyu, carEntity.CdNogyotai, carEntity.NoNoseiri, ref customerEntity);
                }
                else if (dtIcj != null && dtIcj.Rows.Count != 0)
                {
                    // i-CROP-Jのデータからおもてなしデータを作成する
                    CommonUtil.SetDTOValueFromDataTable(carEntity, dtIcj);
                    CommonUtil.SetDTOValueFromDataTable(customerEntity, dtIcj);
                    dbKbn = DB_KBN.ICJ;

                    //顧客予備区分のタイトルと値名称の取得  i-CROP-J
                    this.ServiceContext.NotifyVisitService.GetCustomersYobiKbn(kaisyaCd, tenpoCd, false, customerEntity.CdDcstmr, carEntity.CdNorikusi, carEntity.KbNosyasyu, carEntity.CdNogyotai, carEntity.NoNoseiri, ref customerEntity);
                }

                if (dtOmtns != null && dtOmtns.Rows.Count != 0)
                {
                    var customer = new TVWL010TDTO();
                    var car = new TVWL011TDTO();
                    CommonUtil.SetDTOValueFromDataTable(customer, dtOmtns);
                    CommonUtil.SetDTOValueFromDataTable(car, dtOmtns);
                    if (customer.CdCstmr != null)
                    {
                        customerEntity.CdCstmr = customer.CdCstmr;
                    }
                    else
                    {
                        customerEntity.CdCstmr = this.ServiceContext.NotifyVisitService.GetCstmrCd();
                    }
                    if (car.CdVcl != null)
                    {
                        carEntity.CdVcl = car.CdVcl;
                    }
                    else
                    {
                        carEntity.CdVcl = this.ServiceContext.NotifyVisitService.GetVclCd();
                    }
                }
                else
                {
                    customerEntity.CdCstmr = this.ServiceContext.NotifyVisitService.GetCstmrCd();
                    carEntity.CdVcl = this.ServiceContext.NotifyVisitService.GetVclCd();
                }

                customerEntity.CdKaisya = kaisyaCd;
                customerEntity.KnOkyakuse = ChangeUtility.ChangecompanyName(customerEntity.KnOkyakuse);
                customerEntity.KnOkyakume = ChangeUtility.ChangecompanyName(customerEntity.KnOkyakume);
                customerEntity.KjOkyakum = ChangeUtility.ChangecompanyName(customerEntity.KjOkyakum);
                customerEntity.DtSakusei = DateTime.Now;
                customerEntity.DtKosin = DateTime.Now;
                customerEntity.CdSksisya = userId;
                customerEntity.CdKsnsya = userId;
                customerEntity.CdSksikino = ProgramId;
                customerEntity.CdKsnkino = ProgramId;

                // 店舗コード
                carEntity.CdKaisya = kaisyaCd;
                carEntity.CdCstmr = (decimal)customerEntity.CdCstmr;
                carEntity.KjRikusim = rikusimKj;
                carEntity.CdNogyotaid = noGyotaiCd;
                carEntity.MjColor = ChangeUtility.ChangeColorName(kaisyaCd, carEntity.MjColor);
                carEntity.KbSyutoku = L0Constant.TVWL011TConst.KB_SYUTOKU.Kikan;
                //車両情報を保持
                carEntity.DtSakusei = DateTime.Now;
                carEntity.DtKosin = DateTime.Now;
                carEntity.CdSksisya = userId;
                carEntity.CdKsnsya = userId;
                carEntity.CdSksikino = ProgramId;
                carEntity.CdKsnkino = ProgramId;
            }
            else if (dtOmtns == null || dtOmtns.Rows.Count == 0)
            {
                //新規顧客/車両でおもてなしデータを作成する
                // 顧客情報を保持
                var CdCstmr = this.ServiceContext.NotifyVisitService.GetCstmrCd();
                customerEntity = new TVWL010TDTO();
                customerEntity.CdKaisya = kaisyaCd;
                customerEntity.KnOkyakuse = KnOkyakuse;
                customerEntity.KnOkyakume = KnOkyakume;
                customerEntity.KjOkyakum = KjOkyakum;
                customerEntity.NoTel = NoTel;
                customerEntity.CdCstmr = CdCstmr;
                customerEntity.DtSakusei = DateTime.Now;
                customerEntity.DtKosin = DateTime.Now;
                customerEntity.CdSksisya = userId;
                customerEntity.CdKsnsya = userId;
                customerEntity.CdSksikino = ProgramId;
                customerEntity.CdKsnkino = ProgramId;

                //車両情報を保持
                var CdVcl = this.ServiceContext.NotifyVisitService.GetVclCd();
                carEntity = new TVWL011TDTO();
                carEntity.CdKaisya = kaisyaCd;
                //carEntity.CdTenpo = CdTenpo;
                carEntity.CdVcl = CdVcl;
                carEntity.CdCstmr = CdCstmr;
                carEntity.KjRikusim = rikusimKj;
                carEntity.CdNogyotai = noGyotaiCd;
                carEntity.KbNosyasyu = noSyasyuKb;
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                carEntity.CdNogyotaid = keyNoGyotaiCd;
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                carEntity.NoNoseiri = keyNoSeiriNo;
                carEntity.KbSyutoku = L0Constant.TVWL011TConst.KB_SYUTOKU.Omtns;

                carEntity.DtSakusei = DateTime.Now;
                carEntity.DtKosin = DateTime.Now;
                carEntity.CdSksisya = userId;
                carEntity.CdKsnsya = userId;
                carEntity.CdSksikino = ProgramId;
                carEntity.CdKsnkino = ProgramId;
                dbKbn = DB_KBN.OMTNS;
            }

            if (customerEntity != null && carEntity != null)
            {
                // 顧客関連性テーブルにご本人のデータが存在しない場合作成する
                if (ServiceContext.NotifyVisitService.GetRenKeiInfo((decimal)carEntity.CdVcl, (decimal)carEntity.CdCstmr, (decimal)carEntity.CdCstmr) == 0)
                {
                    //おもてなしＤＢ更新・新規
                    renkeiEntity = new TVWL013TDTO();
                    renkeiEntity.CdVcl = (decimal)carEntity.CdVcl;
                    renkeiEntity.CdCstmr = (decimal)carEntity.CdCstmr;
                    renkeiEntity.CdKanrencstmr = (decimal)carEntity.CdCstmr;
                    renkeiEntity.KbZokugara = L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal;
                    renkeiEntity.DtSakusei = DateTime.Now;
                    renkeiEntity.DtKosin = DateTime.Now;
                    renkeiEntity.CdSksisya = userId;
                    renkeiEntity.CdKsnsya = userId;
                    renkeiEntity.CdSksikino = ProgramId;
                    renkeiEntity.CdKsnkino = ProgramId;
                }

                OutCdCstmr = customerEntity.CdCstmr;
                OutCdVcl = carEntity.CdVcl;
                //var cnt = this.ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, renkeiEntity);
                var cnt = this.ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(
                     customerEntity
                   , carEntity
                   , (dtOmtns == null || dtOmtns.Rows.Count == 0 || dtOmtns.Rows[0]["CD_VCL"] is DBNull) ? renkeiEntity : null);  //おもてなしで検索できていれば関連性は作らない

            }
            else
            {
                customerEntity = new TVWL010TDTO();
                carEntity = new TVWL011TDTO();
                var dt = this.DbContext.SC9L00225.GetCarAndCostomerInfo(kaisyaCd, orgCdCstmr, orgCdVcl);
                CommonUtil.SetDTOValueFromDataTable(customerEntity, dt);
                CommonUtil.SetDTOValueFromDataTable(carEntity, dt);

                OutCdCstmr = customerEntity.CdCstmr;
                OutCdVcl = carEntity.CdVcl;
                dbKbn = DB_KBN.OMTNS;
            }

            //使用者登録
            if (dtAi21j != null && !string.IsNullOrEmpty(customerEntity.CdDcstmr))
            {
                var result = this.ServiceContext.OmotenashiKokyakuService.CreateUpdateSiyosya(
                    carEntity.CdKaisya
                    , carEntity.CdVcl.Value
                    , carEntity.CdCstmr.Value
                    , customerEntity.CdDcstmr
                    , carEntity.CdNorikusi
                    , carEntity.KbNosyasyu
                    , carEntity.CdNogyotai
                    , carEntity.NoNoseiri
                    , customerEntity.KjOkyakum1
                    , customerEntity.KjOkyakum2
                    , customerEntity.MjSiyosya);
            }

            //お客様属性取得呼び出し
            this.ServiceContext.OmotenashiKokyakuService.SetKyakuzokusei(kaisyaCd, tenpoCd, dbKbn, carEntity.KbSyryskbt, carEntity.CdHankaisy, carEntity.CdHantenpo, customerEntity.CdStafften, carEntity.MjSyamei, OutCdCstmr.Value);

            if (string.IsNullOrEmpty(mode) || mode == L0Constant.DisplayMode.SC9L00225.MODE_11)
            {
                return "0";
            }

            TVWL225TDTO notifyEntity = new TVWL225TDTO()
            {
                CdKaisya = kaisyaCd,
                CdTenpo = tenpoCd,
                DtKenti = DateTime.Now,
                KjRikusim = rikusimKj,
                KbNosyasyu = noSyasyuKb,
                CdNogyotai = noGyotaiCd,
                NoNoseiri = noSeiriNo,
                CdGcamera = visitPurposeSel,
                KbSyasyu = null,
                MjVclpicnm = null,
                KbInout = null,
                KbRtt = L2Constant.TVWL225TConst.KB_RTT.NotificationTarget
            };
            //LTCフラグ更新
            if (customerEntity != null)
            {
                if (customerEntity.CdCstmr != null)
                {
                    UpdateLtcFlg(kaisyaCd, customerEntity.CdDcstmr,(decimal)customerEntity.CdCstmr);
                }
                
            }
           
            // 予約情報の取得
            List<ReservationModel> resInfoList = null;
            if (!string.IsNullOrWhiteSpace(rikusimKj)
                && !string.IsNullOrWhiteSpace(noSyasyuKb)
                && !string.IsNullOrWhiteSpace(noGyotaiCd)
                && !string.IsNullOrWhiteSpace(noSeiriNo))
            {
                // 登録番号が全て存在する場合、登録番号で予約を検索

                // 登録NO業態コード(半角カナ変換)
                string NoGyotaiCdReg = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                // 登録NO整理番号(左0埋め)
                string NoSeiriNoReg = noSeiriNo.PadLeft(4, '0');

                resInfoList = this.ServiceContext.Reservation.GetReservationList(
                        kaisyaCd,
                        tenpoCd,
                        DateTime.Now.Date.ToString("yyyyMMdd"),
                        rikusimKj,
                        noSyasyuKb,
                        NoGyotaiCdReg,
                        NoSeiriNoReg,
                        0           // PC用
                        );
            }
            else if ((OutCdVcl != null && OutCdVcl != 0) && (OutCdCstmr != null && OutCdCstmr != 0))
            {
                // 顧客ID・車両IDが存在する場合は、顧客ID・車両IDで予約を検索
                resInfoList = this.ServiceContext.Reservation.GetReservationList(
                            kaisyaCd,
                            tenpoCd,
                            DateTime.Now.Date.ToString("yyyyMMdd"),
                            (decimal)OutCdVcl,
                            (decimal)OutCdCstmr,
                            0           // PC用
                );
            }

            List<TVWL101TDTO> reservationEntityList = new List<TVWL101TDTO>();
            if (resInfoList != null && resInfoList.Any())
            {
                //// TODO:顧客ID/車両IDで検索できるAPIへ変更すること（暫定：予約来店済みの場合も取得できるので、未来店のものに絞る）
                //foreach (ReservationModel item in resInfoList.Where(model => model.CdStatus == "01" || model.CdStatus == null))
                //{

                // AF対応：未来店で予約時間(昇順)、目的(昇順）、予約ID(昇順）を予約とする
                var resInfoListSorted = resInfoList.Where(model => model.CdStatus == "01" || model.CdStatus == null).OrderBy(a => a.TmYotei).ThenBy(a => int.Parse(a.CdMokuteki)).ThenBy(a => a.CdYoyaku);

                // 先頭の予約データを取り出し
                var firstItem = resInfoListSorted.First();

                // 予約時間が同じである複数来店目的の予約リスト作成
                var resInfoFirstGroup = resInfoListSorted.Where(model => model.TmYotei == firstItem.TmYotei);

                // 予定リストテーブルEntityを生成
                foreach (ReservationModel item in resInfoFirstGroup)
                {
                    reservationEntityList.Add(new TVWL101TDTO()
                    {
                        CdYoyaku = string.IsNullOrWhiteSpace(item.CdYoyaku) ? 0 : decimal.Parse(item.CdYoyaku),
                        CdKaisya = item.CdKaisya,
                        CdTenpo = item.CdTenpo,
                        CdOkyaku = item.CdOkyaku,
                        DtYoyaku = item.DtYoyaku,
                        TmYotei = item.TmYotei,
                        KnOkyakuse = item.KnOkyakuse,
                        KnOkyakume = item.KnOkyakume,
                        KjOkyakum1 = item.KjOkyakum1,
                        KjOkyakum2 = item.KjOkyakum2,
                        CdNorikusi = item.CdNorikusi,
                        KjRikusim = item.KjRikusim,
                        KbNosyasyu = item.KbNosyasyu,
                        CdNogyotai = item.CdNogyotai,
                        NoNoseiri = item.NoNoseiri,
                        MjSyamei = item.MjSyamei,
                        KjColor = item.KjColor,
                        CdColor = item.CdColor,
                        KjSyaryopoint = item.KjSyaryopoint,
                        CdMokuteki = item.CdMokuteki,
                        KjMokuteki = item.MjMokup,
                        KjTutimoku = item.MjMokua,
                        CdNyusyukko = item.CdNyushukko,
                        MjDaisyame = item.MjDaisyame,
                        KjDrikusim = item.KjDrikusim,
                        KbDnosyasyu = item.KbDnosyasyu,
                        CdDnogyotai = item.CdDnogyotai,
                        NoDnoseiri = item.NoDnoseiri,
                        KjHantenpo = item.KjHantenpo,
                        KjTanto = item.KjTanto,
                        KjMeka = item.KjMeka,
                        DdSyknmanr = item.DdSyknmanr,
                        DdSyodotor = item.DdSyodotor,
                        MjMem = item.MjMem,
                        MjSiyosya = item.MjSiyosya,
                        CdStatus = item.CdStatus,
                        CdVcl = string.IsNullOrWhiteSpace(item.CdVcl) ? 0 : decimal.Parse(item.CdVcl),
                        CdCstmr = string.IsNullOrWhiteSpace(item.CdCstmr) ? 0 : decimal.Parse(item.CdCstmr),
                        CdTodoid = string.IsNullOrWhiteSpace(item.CdTodoid) ? 0 : decimal.Parse(item.CdTodoid),
                        CdTntsc = item.CdTntsc,
                        NoTel = item.NoTel,
                        DdHkyotei = item.DdHkyotei,
                        TmHkyotei = item.TmHkyotei,
                        MjSntagyme = item.MjSntagyme,
                        DdSgyoed = item.DdSgyoed,
                        TmSgyoed = item.TmSgyoed,
                        KbSensha = item.KbSensha,
                        KbTorokumot = item.KbTorokumot,
                        CdSmbyoyaku = item.CdSmbyoyaku
                    });
                }
                //}

                //予約情報にSMB予約IDがある かつ 洗車区分が「洗車あり」または「エンジニア洗車」 かつ 登録元区分が「SMB」の場合
                if (!string.IsNullOrEmpty(reservationEntityList[0].CdSmbyoyaku) &&
                (reservationEntityList[0].KbSensha == Common.Constant.L1Constant.TVWL101TConst.KB_SENSHA.SenshaAri ||
                    reservationEntityList[0].KbSensha == Common.Constant.L1Constant.TVWL101TConst.KB_SENSHA.EnjiniaSensha) &&
                reservationEntityList[0].KbTorokumot == Common.Constant.L1Constant.TVWL101TConst.KB_TOROKMOT.SMB)
                {
                    //notifyEntity.NoWash = DbContext.ReservationRepository.GetNoWash(reservationEntityList[0].CdYoyaku, reservationEntityList[0].CdKaisya, reservationEntityList[0].CdTenpo);
                    //残課題対応_21PRJ00165　配信後の不具合対応のため追加
                    notifyEntity.NoWash = null;
                }
            }
            var resultCode = "0";
            try
            {
                resultCode = this.ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
                {
                    Notification = notifyEntity,
                    VehicleInfo = carEntity,
                    CustomerInfo = customerEntity,
                    PlanInfoList = reservationEntityList,
                    FgToho = flgToho ?? L2Constant.TVWL225TConst.FG_TOHO.CarIn,
                    FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit,
                    DtZraiten = null,
                    TutiIds = new string[] { "2110", "4200" }
                });
            }
            catch (Exception)
            {
                resultCode = "9999";
            }

            return resultCode;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string kaisyaCd, string tenpoCd, string cdGmBlock, string cdSetting, string defaultValue)
        {
            var settingData = this.ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }

            return settingData.SettingValue.Trim();
        }

        /// <summary>
        /// お客様名カナ(姓)を変換する
        /// </summary>
        /// <param name="knOkyakuse">お客様名カナ(姓)</param>
        /// <returns>変換後のお客様名カナ(姓)</returns>
        private string ChangeKanaOkyakuSei(string knOkyakuse)
        {
            #region 濁点文字の変換

            for (int i = 0; Henkan.BeforeDakutenArray.Length > i; i++)
            {
                //お客様名カナ(姓)に変換対象の濁点文字が含まれる場合
                if (knOkyakuse.Contains(Henkan.BeforeDakutenArray[i]))
                {
                    knOkyakuse = knOkyakuse.Replace(Henkan.BeforeDakutenArray[i], Henkan.AfterDakutenArray[i]);
                }
            }
            #endregion

            #region 促音、拗音の大文字変換

            for (int i = 0; Henkan.BeforeKomojiArray.Length > i; i++)
            {
                //お客様名カナ(姓)に促音、拗音が含まれる場合
                if (knOkyakuse.Contains(Henkan.BeforeKomojiArray[i]))
                {
                    //大文字に変換
                    knOkyakuse = knOkyakuse.Replace(Henkan.BeforeKomojiArray[i], Henkan.AfterKomojiArray[i]);
                }
            }
            #endregion

            #region 濁点、半濁点の除去
            if (knOkyakuse.Contains(Henkan.Dakuten))
            {
                //濁点の削除
                knOkyakuse = knOkyakuse.Replace(Henkan.Dakuten, "");
            }
            if (knOkyakuse.Contains(Henkan.HanDakuten))
            {
                //半濁点の削除
                knOkyakuse = knOkyakuse.Replace(Henkan.HanDakuten, "");
            }
            #endregion

            #region オ行音文字の変換

            List<int> henkanIndexList = new List<int>();

            for (int i = 0; Henkan.BeforeOgyouArray.Length > i; i++)
            {
                for (int henkanIndex = 0; knOkyakuse.Length > henkanIndex; )
                {
                    //お客様名カナ(姓)にオ行音文字に続く「ｳ」「ｰ」がある場合
                    if (knOkyakuse.IndexOf(Henkan.BeforeOgyouArray[i], henkanIndex) != -1)
                    {
                        //次回検索開始箇所を指定
                        henkanIndex = knOkyakuse.IndexOf(Henkan.BeforeOgyouArray[i], henkanIndex) + 1;
                        //変換箇所をリストに追加
                        henkanIndexList.Add(henkanIndex);
                    }
                    else
                    {
                        break;
                    }
                }
            }

            for (int i = 0; henkanIndexList.Count > i; i++)
            {
                //お客様名カナ(姓)にオ行音文字に続く「ｳ」「ｰ」を削除して「ｵ」を挿入
                knOkyakuse = knOkyakuse.Remove(henkanIndexList[i], 1);
                knOkyakuse = knOkyakuse.Insert(henkanIndexList[i], "ｵ");
            }

            #endregion

            #region 長音の除去
            if (knOkyakuse.Contains(Henkan.ChoOn))
            {
                knOkyakuse = knOkyakuse.Replace(Henkan.ChoOn, "");
            }
            #endregion

            return knOkyakuse;
        }

        /// <summary>
        /// 文字列の空白を除去
        /// </summary>
        /// <param name="value">変換前文字列</param>
        /// <returns>変換後文字列</returns>
        private string Trim(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return value.Trim();
        }

        /// <summary>
        /// LtcフラグをON
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客</param>
        private int UpdateLtcFlg(string kaisyaCd, string cdDcstmr, decimal cdCstmr)
        {
            int ret = 0;
            string ltcValue = ConfigurationManager.AppSettings["LtcValue"];
            if (!String.IsNullOrEmpty(ltcValue) && cdCstmr != 0)
            {
                string[] ltcValues = ltcValue.Split(',');
                int i = 0;
                if (!string.IsNullOrEmpty(cdDcstmr))
                {
                    i = this.ServiceContext.ZyuyoMemoService.CheckLTCById(kaisyaCd, cdDcstmr, ltcValues);
                }
                else
                {
                    i = this.ServiceContext.ZyuyoMemoService.CheckLTC(kaisyaCd, cdCstmr, ltcValues);
                }
                if (i > 0)
                {
                    ret = this.ServiceContext.CustomerDetailsService.UpdateLtcFlag(cdCstmr, "1");
                }
            }
            return ret;
        }

        /// <summary>
        /// ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <param name="type">返却するデータ種別</param>
        /// <returns>引数で指定したデータ種別</returns>
        private async Task<object> GetFuriwakeData(string sqlText, RetDataTypes type)
        {
            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.DbContext.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == int.Parse(HttpStatusCode.OK.ToString())))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }

            // 配列の準備
            DataTable dt = new DataTable();

            // 引数で指定したデータ種別に加工
            switch (type)
            {
                case RetDataTypes.Int:
                    // Jsonデータをデシリアライズ
                    dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
                    // 取得データから件数（最初行の最初列）を取得
                    int count = -1;
                    count = Convert.ToInt32(dt.Rows[0][0]);
                    return count;
                case RetDataTypes.DataTable:
                default:
                    // Jsonデータをデシリアライズ
                    dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
                    return dt;
            }
        }

        /// <summary>
        /// テーブル同士の外部結合
        /// </summary>
        /// <param name="mainDt">ai21（レプリカDB）／i-CROP-J（レプリカDB）の顧客車両情報</param>
        /// <param name="leftDt">来店予定情報</param>
        /// <returns>外部結合結果</returns>
        private DataTable LeftJoiner(DataTable mainDt, DataTable leftDt)
        {
            // mainテーブルとleftテーブルを外部結合
            var query = from left in leftDt.AsEnumerable()
                        join main in mainDt.AsEnumerable()
                        on new
                        {
                            Key1 = left.Field<string>("CD_KAISYA"),
                            Key2 = left.Field<string>("CD_TENPO"),
                            Key3 = left.Field<string>("CD_OKYAKU")
                        }
                        equals new
                        {
                            Key1 = main.Field<string>("CD_KAISYA"),
                            Key2 = main.Field<string>("CD_TENPO"),
                            Key3 = main.Field<string>("CD_DCSTMR")
                        }
                        into temp
                        from main in temp.DefaultIfEmpty()
                        select new
                        {
                            LEFT_TM_YOTEI = left.Field<string>("TM_YOTEI"),
                            LEFT_MJ_MOKUP_LIST = left.Field<string>("MJ_MOKUP_LIST"),
                            RightRow = main
                        };

            // 返却テーブルを作成
            DataTable resultTable = new DataTable();

            // leftテーブルの対象カラムを追加
            resultTable.Columns.Add("TM_YOTEI", typeof(string));
            resultTable.Columns.Add("MJ_MOKUP_LIST", typeof(string));

            // mainテーブルの全カラムを追加
            foreach (DataColumn col in mainDt.Columns)
            {
                resultTable.Columns.Add(col.ColumnName, col.DataType);
            }

            // LINQ結果を返却テーブルに追加
            foreach (var item in query)
            {
                DataRow newRow = resultTable.NewRow();
                newRow["TM_YOTEI"] = item.LEFT_TM_YOTEI;
                newRow["MJ_MOKUP_LIST"] = item.LEFT_MJ_MOKUP_LIST;

                if (item.RightRow != null)
                {
                    foreach (DataColumn col in mainDt.Columns)
                    {
                        newRow[col.ColumnName] = item.RightRow[col.ColumnName];
                    }
                }
                resultTable.Rows.Add(newRow);
            }

            return resultTable;
        }

        #endregion
    }
}
