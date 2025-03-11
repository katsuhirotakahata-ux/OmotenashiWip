using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店目的マスタ
    /// </summary>
    public class MokutekiMasterModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public MokutekiMasterModel()
        {
        }

        /// <summary>
        /// 来店目的マスタDTOで初期化
        /// </summary>
        /// <param name="dto">来店目的マスタDTO</param>
        public MokutekiMasterModel(MokutekiDTO dto)
        {
            CdMokuteki = dto.CdMokuteki;
            KbMokuteki = dto.KbMokuteki;
            MjMokuteki = dto.MjMokuteki;
            KbMemo = dto.KbMemo;
        }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的分類
        /// </summary>
        public string KbMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        public string MjMokuteki { get; set; }

        /// <summary>
        /// メモ区分
        /// </summary>
        public string KbMemo { get; set; }
    }
}
