using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    public interface IIC9L20201Service
    {
        IC9L20201ResponseXmlData CreateResponseXml(IC9L20201ResponseXmlData.Common creCommon, List<TVWL020TDTO> dtoList, DateTime rcvDate);
    }
}
