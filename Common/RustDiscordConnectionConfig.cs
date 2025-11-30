using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class RustDiscordConnectionConfig
    {
        public string AuthKey = "";

        public List<Server> Servers = new List<Server>();

        public List<Channel> Channels = new List<Channel>();
    }
}
