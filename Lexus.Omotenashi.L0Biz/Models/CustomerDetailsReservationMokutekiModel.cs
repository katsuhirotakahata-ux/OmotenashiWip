using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class CustomerDetailsReservationMokutekiModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsReservationMokutekiModel()
        {
        }

        /// <summary>
        /// 来店目的マスタDTOで初期化
        /// </summary>
        /// <param name="dto">来店目的マスタDTO</param>
        public CustomerDetailsReservationMokutekiModel(MokutekiDTO dto)
        {
            CdMokuteki = dto.CdMokuteki;
            KbMokuteki = dto.KbMokuteki;
            MjMokuteki = dto.MjMokuteki;
        }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [JsonProperty(PropertyName = "mokutekiCd")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的分類
        /// </summary>
        [JsonProperty(PropertyName = "mokutekiBunrui")]
        public string KbMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [JsonProperty(PropertyName = "mokutekiName")]
        public string MjMokuteki { get; set; }
    }
}
