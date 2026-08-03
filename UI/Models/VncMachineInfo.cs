using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOIManager.UI.Models
{
    public class VncMachineInfo
    {
        public string MachineName { get; set; }
        public string IP { get; set; }
        public int Port { get; set; } = 5900;
        public string Password { get; set; }
    }
}
