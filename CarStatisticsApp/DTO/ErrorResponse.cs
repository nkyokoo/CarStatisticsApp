using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStatisticsApp.DTO
{
    public class ErrorResponse
    {
        public string errorTypeCode { get; set; } = "";
        public string message { get; set; } = "";
    }
}
