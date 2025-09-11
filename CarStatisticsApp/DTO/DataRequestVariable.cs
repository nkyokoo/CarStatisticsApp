using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStatisticsApp.DTO
{
    class DataRequestVariable
    {
        public string Code { get; set; } = "";
        public List<string> Values { get; set; } = [];
    }
}
