using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// —ˆ“X—\’èƒŠƒXƒgDTO
    /// </summary> 
    public class TVWL101TDTO : IComparable<TVWL101TDTO>
    {
        /// <summary>
        /// —\–ñID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// ‰ïĞƒR[ƒh
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// “X•ÜƒR[ƒh
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// ‚¨‹q—lƒR[ƒh
        /// </summary>
        [Column("CD_OKYAKU")]
        public string CdOkyaku { get; set; }

        /// <summary>
        /// —\–ñ”NŒ“ú
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// SMB—\–ñID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }

        /// <summary>
        /// —\–ñŠÔ
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYotei { get; set; }

        /// <summary>
        /// ‚¨‹q—lƒJƒi©
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// ‚¨‹q—lƒJƒi–¼
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// ‚¨‹q‚³‚Ü–¼Š¿š‚P
        /// </summary>
        [Column("KJ_OKYAKUM1")]
        public string KjOkyakum1 { get; set; }

        /// <summary>
        /// ‚¨‹q‚³‚Ü–¼Š¿š‚Q
        /// </summary>
        [Column("KJ_OKYAKUM2")]
        public string KjOkyakum2 { get; set; }

        /// <summary>
        /// “o˜^‚m‚n—¤xƒR[ƒh
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CdNorikusi { get; set; }

        /// <summary>
        /// “o˜^‚m‚n—¤x–¼Ì
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// “o˜^‚m‚nÔí‹æ•ª
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// “o˜^‚m‚n‹Æ‘ÔƒR[ƒh
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// “o˜^‚m‚n®—”Ô†
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// Ô–¼
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MjSyamei { get; set; }

        /// <summary>
        /// ƒJƒ‰[
        /// </summary>
        [Column("KJ_COLOR")]
        public string KjColor { get; set; }

        /// <summary>
        /// ƒJƒ‰[ƒR[ƒh
        /// </summary>
        [Column("CD_COLOR")]
        public string CdColor { get; set; }

        /// <summary>
        /// Ô—¼ˆÊ’u
        /// </summary>
        [Column("KJ_SYARYOPOINT")]
        public string KjSyaryopoint { get; set; }

        /// <summary>
        /// —ˆ“X–Ú“IƒR[ƒh
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// —ˆ“X–Ú“I–¼Ì
        /// </summary>
        [Column("KJ_MOKUTEKI")]
        public string KjMokuteki { get; set; }

        /// <summary>
        /// ’Ê’m—p—ˆ“X–Ú“I–¼Ì
        /// </summary>
        [Column("KJ_TUTIMOKU")]
        public string KjTutimoku { get; set; }

        /// <summary>
        /// —ˆ“X–Ú“I–¼Ì(AppleWatch)
        /// </summary>
        [Column("MJ_MOKUA")]
        public string KjMokua { get; set; }

        /// <summary>
        /// —ˆ“X–Ú“I–¼Ì(PC)
        /// </summary>
        [Column("MJ_MOKUP")]
        public string KjMokup { get; set; }

        /// <summary>
        /// “üoŒÉ‹æ•ª
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// ‘ãÔÔ–¼
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// ‘ãÔ“o˜^‚m‚n—¤xƒR[ƒh
        /// </summary>
        [Column("CD_DNORIKUSI")]
        public string CdDnorikusi { get; set; }

        /// <summary>
        /// ‘ãÔ“o˜^‚m‚n—¤x–¼Ì
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDrikusim { get; set; }

        /// <summary>
        /// ‘ãÔ“o˜^‚m‚nÔí‹æ•ª
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDnosyasyu { get; set; }

        /// <summary>
        /// ‘ãÔ“o˜^‚m‚n‹Æ‘ÔƒR[ƒh
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CdDnogyotai { get; set; }

        /// <summary>
        /// ‘ãÔ“o˜^‚m‚n®—”Ô†
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDnoseiri { get; set; }

        /// <summary>
        /// ŒÚ‹q•ª—Ş
        /// </summary>
        [Column("KJ_BUNRUI")]
        public string KjBunrui { get; set; }

        /// <summary>
        /// w“ü“X•Ü
        /// </summary>
        [Column("KJ_HANTENPO")]
        public string KjHantenpo { get; set; }

        /// <summary>
        /// ’S“–SC
        /// </summary>
        [Column("KJ_TANTO")]
        public string KjTanto { get; set; }

        /// <summary>
        /// “–“úƒƒJ
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }

        /// <summary>
        /// ƒƒCƒ„ƒŠƒeƒBiŒq‚ª‚è“xj
        /// </summary>
        [Column("KB_ROYAL")]
        public string KbRoyal { get; set; }

        /// <summary>
        /// ƒtƒŠ[ƒ`ƒFƒbƒN
        /// </summary>
        [Column("KB_FREECHK")]
        public string KbFreechk { get; set; }

        /// <summary>
        /// ÔŒŸ–—¹“ú
        /// </summary>
        [Column("DD_SYKNMANR")]
        public DateTime DdSyknmanr { get; set; }

        /// <summary>
        /// ‰“x“o˜^“ú
        /// </summary>
        [Column("DD_SYODOTOR")]
        public DateTime DdSyodotor { get; set; }

        /// <summary>
        /// ‘–sƒLƒ
        /// </summary>
        [Column("NU_SOUKOUKM")]
        public decimal NuSoukoukm { get; set; }

        /// <summary>
        /// ƒƒ‚
        /// </summary>
        [Column("MJ_MEM")]
        public string MjMem { get; set; }

        /// <summary>
        /// g—pÒ–¼
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string MjSiyosya { get; set; }

        /// <summary>
        /// ƒXƒe[ƒ^ƒXƒR[ƒh
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// Ô—¼ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// ŒÚ‹qID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// ToDoID
        /// </summary>
        [Column("CD_TODOID")]
        public decimal CdTodoid { get; set; }

        /// <summary>
        /// ’S“–SCĞˆõƒR[ƒh
        /// </summary>
        [Column("CD_TNTSC")]
        public string CdTntsc { get; set; }

        /// <summary>
        /// “d˜b”Ô†
        /// </summary>
        [Column("NO_TEL")]
        public string NoTel { get; set; }

        /// <summary>
        /// ˆø“n”NŒ“ú
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// ˆø“nŠÔ
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyotei { get; set; }

        /// <summary>
        /// SMB‚»‚Ì‘¼‚²—p–½
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntagyme { get; set; }

        /// <summary>
        /// ƒf[ƒ^ì¬“ú
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// ƒf[ƒ^XV“ú
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// ì¬ƒ†[ƒU‚h‚c
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// XVƒ†[ƒU‚h‚c
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// ì¬ƒAƒvƒŠ‚h‚c
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// XVƒAƒvƒŠ‚h‚c
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

        /// <summary>
        /// ‰¼ƒtƒ‰ƒO
        /// </summary>
        [Column("KB_TEMP")]
        public string KbTemp { get; set; }


        public int CompareTo(TVWL101TDTO other)
        {
            if (this.CdMokuteki.CompareTo(other.CdMokuteki) > 0) {
                return 1;
            }
            else if (this.CdMokuteki.CompareTo(other.CdMokuteki) < 0)
            {
                return -1;
            }
            else {
                if (this.CdYoyaku > other.CdYoyaku)
                {
                    return 1;
                }
                else if (this.CdYoyaku < other.CdYoyaku)
                {
                    return -1;
                }
                else {
                    return 0;
                }
            }
        }
    }
}

