using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Configuration;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Util;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20123_顧客車両情報検索サービス
    /// </summary>
    public class SC9L20123Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20123Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20123Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        public List<SC9L20123Detail> GetInitData(string kaisyaCd, string tenpoCd, string tuutiDt)
        {
            List<SC9L20123Detail> dto = new List<SC9L20123Detail>();

            //DataTable dt = this.DbContext.SC9L20123Repository.GetCarAndCostomerInfoList(kaisyaCd, tenpoCd, tuutiDt);
            //CommonUtil.SetDTOListValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        public List<SC9L20123Detail> SearchDetail(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel)
        {
            List<SC9L20123Detail> dto = new List<SC9L20123Detail>();

            DataTable AllInOne = this.DbContext.SC9L20123Repository.GetCarAndCostomerInfoList(kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel);

            CommonUtil.SetDTOListValueFromDataTable(dto, AllInOne);

            return dto;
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
        public string CreateNewCustomer(string kaisyaCd, string tenpoCd, string userId, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string flgToho, string visitPurposeSel,string mode, ref decimal? OutCdVcl, ref decimal? OutCdCstmr)
        {

            var customerEntity = new TVWL010TDTO();
            var carEntity = new TVWL011TDTO();
            TVWL013TDTO renkeiEntity = null;

            //AI21車両情報顧客情報取得
            DataTable dtAi21j = this.DbContext.SC9L20123Repository.GetCarAndCostomerInfoListForAi21(
                     kaisyaCd,
                     tenpoCd,
                     rikusimKj,
                     noSyasyuKb,
                     noGyotaiCd,
                     noSeiriNo, null, null, null, null, CdDcstmr);

            //i-CROP-J車両情報顧客情報取得
            DataTable dtIcj = this.DbContext.SC9L20123Repository.GetCarAndCostomerInfoListForICJ(
                     kaisyaCd,
                     tenpoCd,
                     rikusimKj,
                     noSyasyuKb,
                     noGyotaiCd,
                     noSeiriNo, null, null, null, null, CdDcstmr);

            //おもてなし車両情報顧客情報取得
            DataTable dtOmtns = this.DbContext.SC9L20123Repository.GetCarAndCostomerInfoListForOmtns(
                     kaisyaCd,
                     tenpoCd,
                     rikusimKj,
                     noSyasyuKb,
                     noGyotaiCd,
                     noSeiriNo, null, null, null, null,CdDcstmr);

            L2ServiceContext l2ServiceContext = new L2ServiceContext(ProgramId);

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

                    //顧客予備区分のタイトルと値名称の取得  ai21J
                    l2ServiceContext.IC9L20101Service.GetCustomersYobiKbn(kaisyaCd, tenpoCd, true, customerEntity.CdDcstmr,ref customerEntity);
                }
                else if (dtIcj != null && dtIcj.Rows.Count != 0)
                {
                    // i-CROP-Jのデータからおもてなしデータを作成する
                    CommonUtil.SetDTOValueFromDataTable(carEntity, dtIcj);
                    CommonUtil.SetDTOValueFromDataTable(customerEntity, dtIcj);

                    //顧客予備区分のタイトルと値名称の取得  i-CROP-J
                    l2ServiceContext.IC9L20101Service.GetCustomersYobiKbn(kaisyaCd, tenpoCd, false, customerEntity.CdDcstmr, ref customerEntity);
                }

                if (dtOmtns != null && dtOmtns.Rows.Count != 0)
                {
                    var customer = new TVWL010TDTO();
                    var car = new TVWL011TDTO();
                    CommonUtil.SetDTOValueFromDataTable(customer, dtOmtns);
                    CommonUtil.SetDTOValueFromDataTable(car, dtOmtns);
                    if (customer.CdCstmr!=null)
                    {
                        customerEntity.CdCstmr = customer.CdCstmr;
                    }
                    else
                    {
                        customerEntity.CdCstmr = l2ServiceContext.IC9L20101Service.GetCstmrCd();
                    }
                    if (car.CdVcl!=null)
                    {
                        carEntity.CdVcl = car.CdVcl;
                    }
                    else
                    {
                        carEntity.CdVcl = l2ServiceContext.IC9L20101Service.GetVclCd();
                    }
                }
                else
                {
                    customerEntity.CdCstmr = l2ServiceContext.IC9L20101Service.GetCstmrCd();
                    carEntity.CdVcl = l2ServiceContext.IC9L20101Service.GetVclCd();
                }

                customerEntity.CdKaisya = kaisyaCd;
                customerEntity.KjOkyakum = ChangeUtility.ChangecompanyName(customerEntity.KjOkyakum);
                customerEntity.DtSakusei = DateTime.Now;
                customerEntity.DtKosin = DateTime.Now;
                customerEntity.CdSksisya = userId;
                customerEntity.CdKsnsya = userId;
                customerEntity.CdSksikino = ProgramId;
                customerEntity.CdKsnkino = ProgramId;

                // 店舗コード
                carEntity.CdKaisya = kaisyaCd;
                carEntity.CdCstmr = customerEntity.CdCstmr;
                carEntity.KjRikusim = rikusimKj;
                carEntity.CdNogyotaid = noGyotaiCd;
                carEntity.MjColor = ChangeUtility.ChangeColorName(carEntity.MjColor);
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
                var CdCstmr = l2ServiceContext.IC9L20101Service.GetCstmrCd();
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
                var CdVcl = l2ServiceContext.IC9L20101Service.GetVclCd();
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

                carEntity.DtSakusei = DateTime.Now;
                carEntity.DtKosin = DateTime.Now;
                carEntity.CdSksisya = userId;
                carEntity.CdKsnsya = userId;
                carEntity.CdSksikino = ProgramId;
                carEntity.CdKsnkino = ProgramId;
            }
            else
            {
                return WebServiceUtil.Succeed;
            }

            if (dtOmtns == null || dtOmtns.Rows.Count == 0)
            {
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
            }

            OutCdCstmr = customerEntity.CdCstmr;
            OutCdVcl = carEntity.CdVcl;

            var cnt = l2ServiceContext.IC9L20101Service.RegistNotifyVisitinfo(customerEntity, carEntity, renkeiEntity);
            if (string.IsNullOrEmpty(mode))
            {
                return WebServiceUtil.Succeed;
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
                KbRtt = "0"
            };

            var resultCode = l2ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
            {
                Notification = notifyEntity,
                VehicleInfo = carEntity,
                CustomerInfo = customerEntity,
                FgToho = flgToho ?? "0",
                FgSraiten = "0",
                DtZraiten = null
            });

            return resultCode;
        }

        #endregion

        #region 非公開関数


        #endregion
    }
}
