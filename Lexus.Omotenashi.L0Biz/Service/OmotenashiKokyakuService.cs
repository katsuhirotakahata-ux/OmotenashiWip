using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 顧客基本操作API
    /// </summary>
    class OmotenashiKokyakuService : BaseService<L0ServiceContext, L0DbAccessContext>, IOmotenashiKokyakuService
    {
        #region コンストラクタ

        public OmotenashiKokyakuService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            ///<summary>
            /// 正常終了
            ///</summary>
            public static readonly string Success = "0";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 顧客関連性の作成及び更新
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdSiyosha">使用者顧客ID</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string CreateUpdateRelation(decimal CdVcl, decimal CdCstmr, decimal? CdSiyosha)
        {
            // 引数チェック
            // 車両ID
            if (CdVcl == 0)
            {
                throw new ArgumentException("Invalid value of argument [CdVcl]");
            }
            // 顧客ID
            if (CdCstmr == 0)
            {
                throw new ArgumentException("Invalid value of argument [CdCstmr]");
            }

            // 顧客関連性を削除
            this.DbContext.OmotenashiKokyaku.DeleteTVWL013T(CdVcl, CdCstmr);

            // 顧客関連性を作成
            if (CdSiyosha == null)
            {
                // 使用者の顧客ID指定無の場合
                this.DbContext.OmotenashiKokyaku.InsertTVWL013T(CdVcl, CdCstmr, CdCstmr);
            }
            else
            {
                // 使用者の顧客ID指定有の場合
                this.DbContext.OmotenashiKokyaku.InsertTVWL013T(CdVcl, CdCstmr, (decimal)CdSiyosha);
            }

            return ResultCode.Success;
        }

        /// <summary>
        /// 使用者更新
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdOkyaku">お客コード</param>
        /// <param name="CdNorikusi">陸支コード</param>
        /// <param name="KbNosyasyu">車種区分</param>
        /// <param name="CdNogyotai">業態コード</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <param name="KjOkyakum1">お客名１</param>
        /// <param name="KjOkyakum2">お客名２</param>
        /// <param name="KjSiyosya">使用者名</param>
        /// <returns>おもてなし_顧客基本</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public OmotenashiKokyakuModel CreateUpdateSiyosya(string CdKaisya, decimal CdVcl, decimal CdCstmr, string CdOkyaku, string CdNorikusi, string KbNosyasyu, string CdNogyotai, string NoNoseiri, string KjOkyakum1, string KjOkyakum2, string KjSiyosya)
        {
            OmotenashiKokyakuModel result = null;

            //使用者が取得できない場合
            if (string.IsNullOrEmpty(Trim(KjSiyosya)))
            {
                // 顧客IDと、関連顧客IDが不一致のレコードが存在する場合
                // 顧客IDと一致させる
                UpdateRelationWithCustomerMismatch(CdVcl, CdCstmr);
                return null;
            }

            //REPLACE(TRIM(パラメータ.お客様名漢字１）	
            //＋TRIM(パラメータ.お客様名漢字２）、”全角スペース”、””）	
            //＜＞REPLACE(TRIM(パラメータ.使用者）、”全角スペース”、””）　の場合	
            if (!string.Equals(Trim(KjOkyakum1) + Trim(KjOkyakum2), Trim(KjSiyosya)))
            {
                //使用者登録情報
                OmotenashiKokyakuModel update = new OmotenashiKokyakuModel();
                update.CdKaisya = CdKaisya;

                //車検証DB（TBAZ082M）を検索する
                DataTable syakenshoDt = this.DbContext.OmotenashiKokyaku.GetSiyosyaMei(CdKaisya, CdOkyaku, CdNorikusi, KbNosyasyu, CdNogyotai, NoNoseiri);

                if (syakenshoDt.Rows.Count > 0)
                {
                    update.KjOkyakum = syakenshoDt.Rows[0]["MJ_SIYOSYA"].ToString();

                    //使用者取得できない場合
                    if (string.IsNullOrEmpty(Trim(update.KjOkyakum)))
                    {
                        // 引数の使用者名で使用者を作成する
                        update.KjOkyakum = KjSiyosya;   //使用者名
                        update.KnOkyakume = string.Empty;
                        update.KnOkyakuse = string.Empty;

                    }
                    else
                    {
                        if (!string.Equals(Trim(KjOkyakum1) + Trim(KjOkyakum2), Trim(update.KjOkyakum)))
                        {
                            string siyosyaKn = syakenshoDt.Rows[0]["KN_SIYOSYA"].ToString().Trim();
                            string[] fullname = siyosyaKn.Split(' ');
                            string firstname = fullname[0];
                            string secondname = string.Empty;

                            foreach (var item in fullname)
                            {

                                if (item.Length > 30)
                                {
                                    //要素が30文字を超える場合は、単純分割
                                    firstname = siyosyaKn.Substring(0, 30);
                                    secondname = siyosyaKn.Substring(30);
                                    break;
                                }
                            }

                            if (secondname.Equals(string.Empty))
                            {
                                if (fullname.Count() > 2)
                                {
                                    if (siyosyaKn.Length > 30)
                                    {
                                        //要素が2を超える場合は、単純分割
                                        firstname = siyosyaKn.Substring(0, 30);
                                        secondname = siyosyaKn.Substring(30);
                                    }
                                    else {
                                        firstname = siyosyaKn;
                                    }
                                }
                                else
                                {
                                    secondname = (fullname.Count() == 2) ? fullname[1] : string.Empty;
                                }
                            }

                            update.KnOkyakuse = firstname.Trim();
                            update.KnOkyakume = secondname.Trim();
                        }
                        else
                        {
                            // 顧客IDと、関連顧客IDが不一致のレコードが存在する場合
                            // 顧客IDと一致させる
                            UpdateRelationWithCustomerMismatch(CdVcl, CdCstmr);
                            return result;
                        }
                    }
                }
                else
                {
                    // 車検証DBが存在しない場合は、引数の使用者名で使用者を作成する

                    update.KjOkyakum = KjSiyosya;   //使用者名
                    update.KnOkyakume = string.Empty;
                    update.KnOkyakuse = string.Empty;
                }

                //名称短縮
                update.KjOkyakum = ChangeUtility.ChangecompanyName(update.KjOkyakum).Trim();
                update.KnOkyakuse = ChangeUtility.ChangecompanyName(update.KnOkyakuse).Trim();
                update.KnOkyakume = ChangeUtility.ChangecompanyName(update.KnOkyakume).Trim();

                //おもてなし_顧客基本の検索
                update.CdCstmr = this.DbContext.OmotenashiKokyaku.IsHasTVWL013T(CdVcl, CdCstmr);

                if (update.CdCstmr != 0)
                {
                    //＜該当有り＞
                    // おもてなし顧客基本を更新
                    this.DbContext.OmotenashiKokyaku.UpdateTVWL010T(update.KnOkyakuse, update.KnOkyakume, update.KjOkyakum, update.CdCstmr);
                }
                else
                {
                    //＜該当なし＞
                    // 顧客IDを新規採番
                    update.CdCstmr = this.DbContext.OmotenashiKokyaku.GetCdCstmr();

                    // おもてなし顧客基本を新規作成
                    this.DbContext.OmotenashiKokyaku.InsertTVWL010T(ConvertDTO(update));

                    //顧客関連性を削除して登録
                    this.DbContext.OmotenashiKokyaku.DeleteTVWL013T(CdVcl, CdCstmr);
                    this.DbContext.OmotenashiKokyaku.InsertTVWL013T(CdVcl, CdCstmr, update.CdCstmr);
                }

                var customerInfo = this.DbContext.OmotenashiKokyaku.GetCustomer(update.CdCstmr);
                result = new OmotenashiKokyakuModel();
                CommonUtil.SetDTOValueFromDataTable(result, customerInfo);
            }
            else
            {
                // 顧客IDと、関連顧客IDが不一致のレコードが存在する場合
                // 顧客IDと一致させる
                UpdateRelationWithCustomerMismatch(CdVcl, CdCstmr);

                //それ以外
                result = null;
            }

            return result;
        }

        /// <summary>
        /// おもてなし_顧客基本の作成及び更新.
        /// </summary>
        /// <param name="Kokyaku">おもてなし_顧客基本Model(名義人用)</param>
        /// <param name="Siyosha">おもてなし_顧客基本Model(使用者用)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        public string CreateUpdate(OmotenashiKokyakuModel Kokyaku, OmotenashiKokyakuModel Siyosha)
        {
            // 引数チェック
            // 名義人用・使用者用共に未設定の場合
            if (Kokyaku == null)
            {
                throw new ArgumentException("Arguments [Kokyaku] and [Siyosha] are both unset");
            }

            // 名義人情報の更新処理
            if (Kokyaku != null)
            {
                CreateUpdateMeigininData(Kokyaku);
            }

            // 使用者情報の更新処理
            if (Siyosha != null)
            {
                CreateUpdateSiyosyaData(Kokyaku, Siyosha);
            }

            return ResultCode.Success;
        }


        /// <summary>
        /// お客様属性の更新
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="KbSyutokuMoto">取得元</param>
        /// <param name="KbSyryskbt">車両識別区分</param>
        /// <param name="CdHanbaiKaisya">販売会社コード</param>
        /// <param name="CdHanbaiTenpo">販売店舗コード</param>
        /// <param name="CdStaffTenpo">スタッフ担当店舗</param>
        /// <param name="KjSyamei">車名</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns>属性コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string SetKyakuzokusei(string CdKaisya, string CdTenpo, string KbSyutokuMoto, string KbSyryskbt, string CdHanbaiKaisya, string CdHanbaiTenpo, string CdStaffTenpo, string KjSyamei, decimal CdCstmr)
        {
            if (CdCstmr == 0)
            {
                throw new ArgumentException("Invalid value of argument [CdCstmr]");
            }
            if (!string.IsNullOrEmpty(KjSyamei))
            {
                KjSyamei = ToDBC(KjSyamei).ToUpper();
            }

            string hanbaitnCd = "";
            string lexhanCd = "";

            if (!string.IsNullOrEmpty(CdKaisya) && !string.IsNullOrEmpty(CdTenpo))
            {
                this.DbContext.NotifyVisitRepository.GetHanbaitenCode(CdKaisya, CdTenpo, ref hanbaitnCd, ref lexhanCd);
            }

            string kbType = "";

            if (KbSyutokuMoto == "2")
            {
                kbType = "15";
            }
            else if (KbSyutokuMoto == "3")
            {
                kbType = "16";
            }
            else if (KbSyutokuMoto == "4")
            {
                kbType = "17";
            }
            else if (KbSyutokuMoto == "1")
            {
                var reg = new System.Text.RegularExpressions.Regex("^[LlＬｌ]");
                var isL = reg.IsMatch(string.IsNullOrWhiteSpace(KjSyamei) ? string.Empty : KjSyamei);

                if (KbSyryskbt == "6")
                {
                    if (CdHanbaiKaisya == hanbaitnCd)
                    {
                        if (CdHanbaiTenpo == CdTenpo)
                        {
                            if (CdStaffTenpo == CdTenpo)
                            {
                                if (isL)
                                {
                                    kbType = "01";
                                }
                                else
                                {
                                    kbType = "02";
                                }
                            }
                            else
                            {
                                if (isL)
                                {
                                    kbType = "03";
                                }
                                else
                                {
                                    kbType = "04";
                                }
                            }
                        }
                        else
                        {
                            if (CdStaffTenpo == CdTenpo)
                            {
                                if (isL)
                                {
                                    kbType = "05";
                                }
                                else
                                {
                                    kbType = "06";
                                }
                            }
                            else
                            {
                                if (isL)
                                {
                                    kbType = "07";
                                }
                                else
                                {
                                    kbType = "08";
                                }
                            }
                        }
                    }
                    else
                    {
                        if (CdStaffTenpo == CdTenpo)
                        {
                            kbType = "09";
                        }
                        else
                        {
                            kbType = "10";
                        }
                    }
                }
                else
                {
                    if (CdHanbaiKaisya == hanbaitnCd)
                    {
                        if (CdHanbaiTenpo == CdTenpo)
                        {
                            if (!string.IsNullOrEmpty(KjSyamei) && KjSyamei.Substring(0, 1) == "L")
                            {
                                kbType = "11";
                            }
                            else
                            {
                                kbType = "12";
                            }
                        }
                        else
                        {
                            // おもてなし-1242 2019/11/15 sh.ka START
                            if (CdStaffTenpo == CdTenpo)
                            {
                                kbType = "20";
                            }
                            else
                            {
                                kbType = "13";
                            }
                            // おもてなし-1242 2019/11/15 sh.ka END
                        }
                    }
                    else
                    {
                        kbType = "14";
                    }
                }
            }
            this.DbContext.OmotenashiKokyaku.UpdateKyakuZokusei(CdCstmr, kbType);

            return kbType;
        }

        /// <summary>
        /// 受信ナンバーからAi21の車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種番号</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報顧客情報</returns>
        public DataTable GetCarAndCostomerInfoForAi21j(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DataTable dataTable = this.DbContext.NotifyVisitRepository.GetCarAndCostomerInfoForAi21j(
                kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            // 該当無の場合
            if (dataTable.Rows.Count <= 0)
            {
                return null;
            }

            return dataTable;
        }

        /// <summary>
        /// 受信ナンバーからi-CROP-Jの車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForICJ(string kaisyaCd, string tenpoCd, string rikusimKj,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DataTable dataTable = this.DbContext.NotifyVisitRepository.GetCarAndCostomerInfoForICJ(
                kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            // 該当無の場合
            if (dataTable.Rows.Count <= 0)
            {
                return null;
            }

            return dataTable;
        }

        /// <summary>
        /// 受信ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種番号</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報顧客情報</returns>
        public DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DataTable dataTable = this.DbContext.NotifyVisitRepository.GetCarAndCostomerInfoForOmotenashi(
                kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            // 該当無の場合
            if (dataTable.Rows.Count <= 0)
            {
                return null;
            }

            return dataTable;
        }


        /// <summary>
        /// 顧客IDを新規で採番
        /// </summary>
        /// <returns>顧客ID</returns>
        public decimal GetCdCstmr()
        {
            return DbContext.OmotenashiKokyaku.GetCdCstmr();
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 名義人情報を作成又は更新
        /// </summary>
        /// <param name="Kokyaku">おもてなし_顧客基本Model(名義人用)</param>
        private void CreateUpdateMeigininData(OmotenashiKokyakuModel Kokyaku)
        {
            if (Kokyaku.CdCstmr == 0)
            {
                //引数.Kokyaku.基幹顧客ID <> 0　の場合
                if (!string.IsNullOrEmpty(Kokyaku.CdDcstmr) && Kokyaku.CdDcstmr != "0")
                {
                    //おもてなし_顧客基本の検索
                    Kokyaku.CdCstmr = this.DbContext.OmotenashiKokyaku.GetCdCstmr(Kokyaku.CdDcstmr, Kokyaku.CdKaisya);

                    if (Kokyaku.CdCstmr != 0)
                    {
                        //＜該当有り＞
                        // おもてなし顧客基本を更新
                        this.DbContext.OmotenashiKokyaku.UpdateTVWL010T(ConvertDTO(Kokyaku));
                    }
                    else
                    {
                        //＜該当なし＞
                        // 顧客IDを新規採番
                        Kokyaku.CdCstmr = this.DbContext.OmotenashiKokyaku.GetCdCstmr();

                        // おもてなし顧客基本を新規作成
                        this.DbContext.OmotenashiKokyaku.InsertTVWL010T(ConvertDTO(Kokyaku));
                    }
                }
                else
                {
                    //引数.Kokyaku.基幹顧客ID ＝ 0　の場合
                    // 顧客IDを新規採番
                    Kokyaku.CdCstmr = this.DbContext.OmotenashiKokyaku.GetCdCstmr();

                    // おもてなし顧客基本を新規作成
                    this.DbContext.OmotenashiKokyaku.InsertTVWL010T(ConvertDTO(Kokyaku));
                }
            }
            else
            {
                // おもてなし顧客基本を更新
                this.DbContext.OmotenashiKokyaku.UpdateTVWL010T(ConvertDTO(Kokyaku));
            }
        }

        /// <summary>
        /// 使用者情報を作成又は更新
        /// </summary>
        /// <param name="Kokyaku">おもてなし_顧客基本Model(名義人用)</param>
        /// <param name="Siyosha">おもてなし_顧客基本Model(使用者用)</param>
        private void CreateUpdateSiyosyaData(OmotenashiKokyakuModel Kokyaku, OmotenashiKokyakuModel Siyosha)
        {
            if (Siyosha.CdCstmr == 0)
            {
                // 顧客IDを新規採番
                Siyosha.CdCstmr = this.DbContext.OmotenashiKokyaku.GetCdCstmr();

                // 名義人の顔情報を引き継ぐ
                TVWL010TDTO dto = ConvertDTO(Siyosha);
                dto.CdKaotoroku = Kokyaku.CdKaotoroku;
                dto.MjSkaoimg = Kokyaku.MjSkaoimg;
                dto.MjLkaoimg = Kokyaku.MjLkaoimg;
                dto.MjSSkaoimg = Kokyaku.MjSSkaoimg;

                // おもてなし顧客基本を新規作成
                this.DbContext.OmotenashiKokyaku.InsertTVWL010T(dto);

                // 引数.Kokyakuの顔情報を初期化
                dto = ConvertDTO(Kokyaku);
                dto.CdKaotoroku = null;
                dto.MjSkaoimg = null;
                dto.MjLkaoimg = null;
                dto.MjSSkaoimg = null;
                this.DbContext.OmotenashiKokyaku.ClearFaceInfoOfNominee(dto);
            }
            else
            {
                // おもてなし顧客基本を更新
                this.DbContext.OmotenashiKokyaku.UpdateTVWL010T(ConvertDTO(Siyosha));
            }
        }

        /// <summary>
        /// おもてなし_顧客基本Modeをおもてなし_顧客基本DTOへ変換
        /// </summary>
        /// <param name="target">おもてなし_顧客基本Model</param>
        /// <returns>おもてなし_顧客基本DTO</returns>
        private TVWL010TDTO ConvertDTO(OmotenashiKokyakuModel target)
        {
            return new TVWL010TDTO()
            {
                CdCstmr = target.CdCstmr,
                CdDcstmr = target.CdDcstmr,
                CdKaisya = target.CdKaisya,
                KnOkyakuse = target.KnOkyakuse,
                KnOkyakume = target.KnOkyakume,
                KjOkyakum = target.KjOkyakum,
                CdStafften = target.CdStafften,
                CdStaff = target.CdStaff,
                NoTel = target.NoTel,
                NoKeitai = target.NoKeitai,
                KbSex = target.KbSex,
                KjKyyobit1 = target.KjKyyobit1,
                KjKyayobi1 = target.KjKyayobi1,
                KjKyyobit2 = target.KjKyyobit2,
                KjKyayobi2 = target.KjKyayobi2,
                CdKaotoroku = target.CdKaotoroku,
                MjSkaoimg = target.MjSkaoimg,
                MjLkaoimg = target.MjLkaoimg,
                MjRtmemo = target.MjRtmemo,
                KbItigen = target.KbItigen
            };
        }

        /// <summary>
        /// 全角を半角に変換
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private String ToDBC(String input)
        {
            char[] c = input.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == 12288)
                {
                    c[i] = (char)32;
                    continue;
                }
                if (c[i] > 65280 && c[i] < 65375)
                    c[i] = (char)(c[i] - 65248);
            }
            return new String(c);
        }

        /// <summary>
        /// 全角半角スペースをトリム
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private string Trim(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            return str.Trim().Replace("　", "");
        }

        /// <summary>
        /// 指定された車両・顧客の顧客関連性に対して、顧客IDと関連顧客IDを一致させる。
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        private void UpdateRelationWithCustomerMismatch(decimal CdVcl, decimal CdCstmr)
        {
            decimal dbKanrenCstmr = this.DbContext.OmotenashiKokyaku.IsHasTVWL013T(CdVcl, CdCstmr);

            // 顧客IDと、関連顧客IDが不一致のレコードが存在する場合
            // 顧客IDと一致させる
            if (dbKanrenCstmr != 0)
            {
                //顧客関連性を削除して登録
                this.DbContext.OmotenashiKokyaku.DeleteTVWL013T(CdVcl, CdCstmr);
                this.DbContext.OmotenashiKokyaku.InsertTVWL013T(CdVcl, CdCstmr, CdCstmr);
            }
        }

        #endregion
    }
}
