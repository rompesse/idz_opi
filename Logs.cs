using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class Logs
    {
        private static Logs? _instance;
        private List<Log> _logs;

        public static Logs Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Logs();
                }
                return _instance;
            }
        }
        public List<Log> LogsList => _logs;

        private Logs()
        {
            _logs = new List<Log>();
        }
    }
}
