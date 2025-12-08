using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal enum ChangesType
    {
        Added,
        Removed
    }
    internal class Log
    {
        private DateTime _time;
        private int _lineNumber;
        private int _charNumber;
        private ChangesType _type;

        public DateTime Time => _time;
        public int LineNumber => _lineNumber;
        public int CharNumber => _charNumber;
        public ChangesType Type => _type;

        public Log(DateTime time, int lineNumber, int charNumber, ChangesType type)
        {
            _time = time;
            _lineNumber = lineNumber;
            _charNumber = charNumber;
            _type = type;
        }
    }
}
