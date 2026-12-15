using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKR.MIS.Core.Entitys
{
    public class MessageBoxData
    {
        public string Text { get; set; }

        public string Caption { get; set; }

        public int Buttons { get; set; }

        public int Icon { get; set; }

        public int DefaultButton { get; set; }
    }


    public class ApiMsg
    {
        public bool Success { get; init; }
        public string Msg { get; set; }
    }
}
