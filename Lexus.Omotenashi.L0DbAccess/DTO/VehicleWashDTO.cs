using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{

    public class TVWL315T_DTO {

        public string CD_KAISYA { get; set;}
        public string CD_TENPO { get; set;}
        public string DD_WASHPLAN { get; set;}
        public string NO_WASH { get; set;}
        public decimal CD_VCL { get; set; }
        public decimal? CD_YOYAKU { get; set; }
        public decimal? CD_RTT { get; set;}
        public string KB_RESERV { get; set;}
        public string KB_LINK { get; set;}
        public string KB_SCSUPPORT { get; set;}
        public DateTime? DT_WORKCOMP { get; set; }
        public string KB_DELETE { get; set;}
        public DateTime? DT_SAKUSEI { get; set;}
        public DateTime? DT_KOSIN { get; set; }
        public string CD_SKSISYA { get; set;}
        public string CD_KSNSYA { get; set;}
        public string CD_SKSIKINO { get; set;}
        public string CD_KSNKINO  { get; set;}

    }

    public class TVWL314M_DTO 
    {
        [Column("CD_KAISYA")]
        public string CD_KAISYA { get; set; }
        [Column("CD_TENPO")]
        public string CD_TENPO { get; set; }
        [Column("DD_WASHPLAN")]
        public string DD_WASHPLAN { get; set; }
        [Column("TM_WASHHOUR")]
        public int TM_WASHHOUR { get; set; }
        [Column("NO_HOURSPEC")]
        public int NO_HOURSPEC { get; set; }
        [Column("DT_SAKUSEI")]
        public DateTime? DT_SAKUSEI { get; set; }
        [Column("DT_KOSIN")]
        public DateTime? DT_KOSIN { get; set; }
        [Column("CD_SKSISYA")]
        public string CD_SKSISYA { get; set; }
        [Column("CD_KSNSYA")]
        public string CD_KSNSYA { get; set; }
        [Column("CD_SKSIKINO")]
        public string CD_SKSIKINO { get; set; }
        [Column("CD_KSNKINO")]
        public string CD_KSNKINO { get; set; }
    }

}

