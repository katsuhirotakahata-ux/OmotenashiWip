using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L3Biz.Common.Enums
{
    /// <summary>
    /// チップ種別
    /// </summary>
    public enum ChipType
    {
        /// <summary>
        /// メインチップ
        /// </summary>
        Main,
        /// <summary>
        /// 子チップ
        /// </summary>
        Child
    }

    public enum AreaKbn
    {
        /// <summary>
        /// 入店
        /// </summary>
        Enter,
        /// <summary>
        /// 外出
        /// </summary>
        Outside,
        /// <summary>
        /// 商談
        /// </summary>
        Nego,
        /// <summary>
        /// 通常
        /// </summary>
        Normal
    }

    public static class EnumEx
    {
        public static string ToDbValue(this ChipType type)
        {
            switch (type)
            {
                case ChipType.Main:
                    return L3Constant.DB.KB_RCHIP.PARENT;
                case ChipType.Child:
                    return L3Constant.DB.KB_RCHIP.CHILD;
                default:
                    return L3Constant.DB.KB_RCHIP.PARENT;
            }
        }

        public static string ToDbValue(this AreaKbn kbn)
        {
            switch (kbn)
            {
                case AreaKbn.Enter:
                    return L3Constant.DB.KB_TAREA.RAITEN;
                case AreaKbn.Outside:
                    return L3Constant.DB.KB_TAREA.TENPO_OUT;
                case AreaKbn.Nego:
                    return L3Constant.DB.KB_TAREA.NEGOTIATION;
                case AreaKbn.Normal:
                    return L3Constant.DB.KB_TAREA.TENPO_AREA;
                default:
                    return L3Constant.DB.KB_TAREA.TENPO_AREA;
            }
        }
    }
}

