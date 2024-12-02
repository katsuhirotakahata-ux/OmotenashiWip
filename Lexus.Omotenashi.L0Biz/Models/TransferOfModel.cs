using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class TransferOfModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TransferOfModel()
        {
        }

        /// <summary>
        /// 申し送りリストDTOで初期化
        /// </summary>
        /// <param name="dto">申し送りリストDTO</param>
        /// <param name="dtTaiten">退店日時</param>
        public TransferOfModel(TransferOfDTO dto, DateTime dtTaiten)
        {
            CdMsoklist = dto.CdMsoklist;
            MjValue = dto.MjValue;
            KbTuti = dto.KbTuti;
            DdTutied = dto.DdTutied;
            CdStatus = dto.CdStatus;
            CdRtuke = dto.CdRtuke;
            DtSakusei = dto.DtSakusei.ToString();
            DtKosin = dto.DtKosin.ToString();
            if (dto.DtSakusei > dtTaiten)
            {
                KbEdit = 1;
            }
            else
            {
                KbEdit = 0;
            }
            KbDelete = 0;
        }

        /// <summary>
        /// 申し送りリストID
        /// </summary>
        public decimal CdMsoklist { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string MjValue { get; set; }

        /// <summary>
        /// 通知区分
        /// </summary>
        public string KbTuti { get; set; }

        /// <summary>
        /// 通知終了日
        /// </summary>
        public string DdTutied { get; set; }

        /// <summary>
        /// ステータス
        /// </summary>
        public string CdStatus { get; set; }

        /// <summary>
        /// 完了来店受付ID
        /// </summary>
        public decimal CdRtuke { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        public string DtSakusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        public string DtKosin { get; set; }

        /// <summary>
        /// 編集フラグ
        /// </summary>
        public int KbEdit { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        public int KbDelete { get; set; }
    }
}
