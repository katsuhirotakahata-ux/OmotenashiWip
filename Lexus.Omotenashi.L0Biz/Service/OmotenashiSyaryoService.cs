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

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 車両基本操作API
    /// </summary>
    class OmotenashiSyaryoService : BaseService<L0ServiceContext, L0DbAccessContext>, IOmotenashiSyaryoService
    {
        #region コンストラクタ

        public OmotenashiSyaryoService(L0ServiceContext serviceContext)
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
        /// おもてなし_車両基本の作成及び更新.
        /// </summary>
        /// <param name="Syaryo">おもてなし_車両基本Model</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string CreateUpdate(OmotenashiSyaryoModel Syaryo)
        {
            // 引数チェック
            // おもてなし_車両基本Model
            if (Syaryo == null)
            {
                throw new ArgumentException("Invalid value of argument [Syaryo]");
            }

            if (Syaryo.CdVcl == 0)
            {
                if (Syaryo.CdCstmr != null && Syaryo.CdCstmr != 0)
                {
                    //引数.Syaryo.顧客ID<>0の場合
                    //おもてなし_車両基本を検索する
                    Syaryo.CdVcl = this.DbContext.OmotenashiSyaryo.GetCdVcl(ConvertDTO(Syaryo));
                    if (Syaryo.CdVcl != 0)
                    {
                        //＜該当あり＞
                        // おもてなし車両基本を更新
                        this.DbContext.OmotenashiSyaryo.UpdateTVWL011T(ConvertDTO(Syaryo));
                    }
                    else
                    {
                        //＜該当なし＞
                        // 車両IDを新規採番
                        Syaryo.CdVcl = this.DbContext.OmotenashiSyaryo.GetCdVcl();

                        // おもてなし車両基本を新規作成
                        this.DbContext.OmotenashiSyaryo.InsertTVWL011T(ConvertDTO(Syaryo));
                    }
                }
                else
                {
                    //引数.Syaryo.顧客ID＝0の場合
                    // 車両IDを新規採番
                    Syaryo.CdVcl = this.DbContext.OmotenashiSyaryo.GetCdVcl();

                    // おもてなし車両基本を新規作成
                    this.DbContext.OmotenashiSyaryo.InsertTVWL011T(ConvertDTO(Syaryo));
                }
            }
            else
            {
                // おもてなし車両基本を更新
                this.DbContext.OmotenashiSyaryo.UpdateTVWL011T(ConvertDTO(Syaryo));
            }

            return ResultCode.Success;
        }

        /// <summary>
        /// リコール・キャンペーン有無を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns>TRUE/FALSE</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public bool HasRecallSC(decimal CdVcl, decimal CdCstmr)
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

            bool ret = this.DbContext.OmotenashiSyaryo.GetRecallSC(CdVcl, CdCstmr);

            return ret;
        }

        /// <summary>
        /// リコール有無を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns>TRUE/FALSE</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public bool HasRecall(decimal CdVcl, decimal CdCstmr)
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

            // リコール情報の有無を取得
            return this.DbContext.OmotenashiSyaryo.GetRecall(CdVcl, CdCstmr);
        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// おもてなし_車両基本Modeをおもてなし_車両基本DTOへ変換
        /// </summary>
        /// <param name="target">おもてなし_車両基本Model</param>
        /// <returns>おもてなし_車両基本DTO</returns>
        private TVWL011TDTO ConvertDTO(OmotenashiSyaryoModel target)
        {
            return new TVWL011TDTO()
            {
                CdVcl = target.CdVcl,
                CdCstmr = target.CdCstmr,
                CdKaisya = target.CdKaisya,
                CdNorikusi = target.CdNorikusi,
                KjRikusim = target.KjRikusim,
                KbNosyasyu = target.KbNosyasyu,
                CdNogyotai = target.CdNogyotai,
                CdNogyotaid = target.CdNogyotaid,
                NoNoseiri = target.NoNoseiri,
                MjSyamei = target.MjSyamei,
                MjColor = target.MjColor,
                DdSyotoro = target.DdSyotoro,
                CdHankaisy = target.CdHankaisy,
                CdHantenpo = target.CdHantenpo,
                MjFramekat = target.MjFramekat,
                NoFrame = target.NoFrame,
                KbSyutoku = target.KbSyutoku,
                KbSyryskbt = target.KbSyryskbt
            };
        }

        #endregion
    }
}
