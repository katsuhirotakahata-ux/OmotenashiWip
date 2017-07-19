using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// その他目的入力補助マスタ
    /// </summary>
    public class OtherMokutekiMasterModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OtherMokutekiMasterModel()
        {
        }

        /// <summary>
        /// その他目的入力補助マスタDTOで初期化
        /// </summary>
        /// <param name="dto"></param>
        public OtherMokutekiMasterModel(OtherMokutekiMasterDTO dto)
        {
            MjText = dto.MjText;
            MjValue = dto.MjValue;
        }

        /// <summary>
        /// ボタン名称
        /// </summary>
        public string MjText { get; set; }

        /// <summary>
        /// 登録文字列
        /// </summary>
        public string MjValue { get; set; }
    }
}
