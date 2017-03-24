using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    /// <summary>
    /// お客様行先管理画面(統合管理タブ)
    /// </summary>
    public interface ISC9L30332Repository : IL3BaseRepository
    {

        /// <summary>
        /// レイアウト設定を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="LayoutId"></param>
        /// <returns></returns>
        List<LAYOUT_DTO> GetLayout(string cdKaisya, string cdTenpo, string LayoutId);

        /// <summary>
        /// フロア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<TFLOOR_DTO> GetTFloorInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// エリア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<TAREA_DTO> GetTAreaInfo(string cdKaisya, string cdTenpo);
    }
}
