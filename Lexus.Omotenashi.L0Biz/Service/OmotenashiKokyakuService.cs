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
            //お客コード
            if (string.IsNullOrEmpty(CdOkyaku))
            {
                throw new ArgumentException("Invalid value of argument [CdOkyaku]");
            }
            //陸支コード
            if (string.IsNullOrEmpty(CdNorikusi))
            {
                throw new ArgumentException("Invalid value of argument [CdNorikusi]");
            }
            //車種区分
            if (string.IsNullOrEmpty(KbNosyasyu))
            {
                throw new ArgumentException("Invalid value of argument [KbNosyasyu]");
            }
            //業態コード
            if (string.IsNullOrEmpty(CdNogyotai))
            {
                throw new ArgumentException("Invalid value of argument [CdNogyotai]");
            }
            //整理No
            if (string.IsNullOrEmpty(NoNoseiri))
            {
                throw new ArgumentException("Invalid value of argument [NoNoseiri]");
            }
            //お客名１
            if (string.IsNullOrEmpty(KjOkyakum1))
            {
                throw new ArgumentException("Invalid value of argument [KjOkyakum1]");
            }
            //お客名2
            if (string.IsNullOrEmpty(KjOkyakum2))
            {
                throw new ArgumentException("Invalid value of argument [KjOkyakum2]");
            }
            //使用者名
            if (string.IsNullOrEmpty(KjSiyosya))
            {
                throw new ArgumentException("Invalid value of argument [KjSiyosya]");
            }

            OmotenashiKokyakuModel result = null;
            //REPLACE(TRIM(パラメータ.お客様名漢字１）	
            //＋TRIM(パラメータ.お客様名漢字２）、”全角スペース”、””）	
            //＜＞REPLACE(TRIM(パラメータ.使用者）、”全角スペース”、””）　の場合	
            if (!string.Equals(KjOkyakum1.Trim().Replace("　", "") + KjOkyakum2.Trim().Replace("　", ""), KjSiyosya.Trim().Replace("　", "")))
            {
                //車検証DB（TBAZ082M）を検索する
                DataTable syakenshoDt = this.DbContext.OmotenashiKokyaku.GetSiyosyaMei(CdKaisya, CdOkyaku, CdNorikusi, KbNosyasyu, CdNogyotai, NoNoseiri);

                OmotenashiKokyakuModel update = new OmotenashiKokyakuModel();
                if (syakenshoDt.Rows.Count > 0)
                {
                    update.KjOkyakum = syakenshoDt.Rows[0]["MJ_SIYOSYA"].ToString();
                    string siyosyaKn = syakenshoDt.Rows[0]["KN_SIYOSYA"].ToString();
                    string[] fullname = siyosyaKn.Split(' ');
                    string firstname = fullname[0];
                    string secondname = string.Empty;
                    if (firstname.Length>30)
                    {
                        secondname = firstname.Substring(30);
                        firstname = firstname.Substring(0, 30);
                    }

                    if (fullname.Count() > 1)
                    {
                        secondname = secondname + fullname[1];
                    }

                    update.KnOkyakuse = firstname;
                    update.KnOkyakume = secondname;
                }

                //おもてなし_顧客基本の検索
                update.CdCstmr = this.DbContext.OmotenashiKokyaku.GetCdCstmr(CdOkyaku);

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

                    var renkeiEntity = new TVWL013TDTO();
                    renkeiEntity.CdVcl = CdVcl;
                    renkeiEntity.CdCstmr = update.CdCstmr;
                    renkeiEntity.CdKanrencstmr = update.CdCstmr;
                    renkeiEntity.KbZokugara = "0";
                    renkeiEntity.DtSakusei = DateTime.Now;
                    renkeiEntity.DtKosin = DateTime.Now;
                    renkeiEntity.CdSksisya = this.ProgramId;
                    renkeiEntity.CdKsnsya = this.ProgramId;
                    renkeiEntity.CdSksikino = this.ProgramId;
                    renkeiEntity.CdKsnkino = this.ProgramId;

                    this.DbContext.OmotenashiKokyaku.SetRenkeiCustomerInfo(renkeiEntity);
                }

                var customerInfo = this.DbContext.OmotenashiKokyaku.GetCustomer(update.CdCstmr);
                result = new OmotenashiKokyakuModel();
                CommonUtil.SetDTOValueFromDataTable(result, customerInfo);
            }
            else
            {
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
                    Kokyaku.CdCstmr = this.DbContext.OmotenashiKokyaku.GetCdCstmr(Kokyaku.CdDcstmr);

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
            return new TVWL010TDTO() {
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
                MjRtmemo = target.MjRtmemo 
            };
        }

        #endregion
    }
}
