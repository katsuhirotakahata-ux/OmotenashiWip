using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class GoyomeiModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public GoyomeiModel()
        {
        }

        /// <summary>
        /// ご用命リストDTOで初期化
        /// </summary>
        /// <param name="dto">ご用命リストDTO</param>
        public GoyomeiModel(GoyomeiDTO dto)
        {
            CdGymelist = dto.CdGymelist;
            CdRtuke = dto.CdRtuke;
            CdGoyomei = dto.CdGoyomei;
            MjValue = dto.MjValue;
            CdStatus = dto.CdStatus;
            if (dto.CdSksikino == "BC9L10104 ")
            {
                KbSmb = 1;
            }
            else
            {
                KbSmb = 0;
            }
            KbDelete = 0;
        }

        /// <summary>
        /// ご用命リストID
        /// </summary>
        public decimal CdGymelist { get; set; }

        /// <summary>
        /// 来店受付ID
        /// </summary>
        public decimal CdRtuke { get; set; }

        /// <summary>
        /// ご用命コード
        /// </summary>
        public string CdGoyomei { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string MjValue { get; set; }

        /// <summary>
        /// ステータス
        /// </summary>
        public string CdStatus { get; set; }
        

        /// <summary>
        /// SMBご用命フラグ
        /// </summary>
        public int KbSmb { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        public int KbDelete { get; set; }
    }
}
