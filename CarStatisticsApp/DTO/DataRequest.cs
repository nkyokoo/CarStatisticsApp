using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CarStatisticsApp.DTO
{
    class DataRequest
    {
        public string Table { get; set; } = "";
        public string Format { get; set; } = "CSV";
        public List<DataRequestVariable> Variables { get; set; } = [];

        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }

    }
}
