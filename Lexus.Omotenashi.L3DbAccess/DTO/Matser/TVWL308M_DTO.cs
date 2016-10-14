using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 駐車場カメラマスタ
    /// </summary>
    public class TVWL308M_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：駐車場カメラID</summary>
        public const string CD_CAMERA = "CD_CAMERA";

        /// <summary>カラム名：駐車エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：IPアドレス</summary>
        public const string MJ_IP_ADDRESS = "MJ_IP_ADDRESS";

        /// <summary>カラム名：駐車場カメラ名称</summary>
        public const string MJ_CNAME = "MJ_CNAME";

        /// <summary>カラム名：有効フラグ</summary>
        public const string KB_ENABLE = "KB_ENABLE";

        /// <summary>カラム名：接続先URL</summary>
        public const string MJ_CONNECT_URL = "MJ_CONNECT_URL";

        /// <summary>カラム名：移動操作単位</summary>
        public const string NU_MOVE_ACTION = "NU_MOVE_ACTION";

        /// <summary>カラム名：ズーム操作単位</summary>
        public const string NU_ZOOM_ACTION = "NU_ZOOM_ACTION";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL308M_DTO(string funcId, string user)
            : base("TVWL308M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 駐車場カメラID
        /// </summary>
        [Column(CD_CAMERA)]
        public string CdCamera { get; set; }

        /// <summary>
        /// 駐車エリアCD
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// IPアドレス
        /// </summary>
        [Column(MJ_IP_ADDRESS)]
        public string MjIpAddress { get; set; }

        /// <summary>
        /// 駐車場カメラ名称
        /// </summary>
        [Column(MJ_CNAME)]
        public string MjCname { get; set; }

        /// <summary>
        /// 有効フラグ
        /// </summary>
        [Column(KB_ENABLE)]
        public string KbEnable { get; set; }

        /// <summary>
        /// 接続先URL
        /// </summary>
        [Column(MJ_CONNECT_URL)]
        public string MjConnectUrl { get; set; }

        /// <summary>
        /// 移動操作単位
        /// </summary>
        [Column(NU_MOVE_ACTION)]
        public int NuMoveAction { get; set; }

        /// <summary>
        /// ズーム操作単位
        /// </summary>
        [Column(NU_ZOOM_ACTION)]
        public int NuZoomAction { get; set; }
        #endregion
    }
}
