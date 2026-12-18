using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuv
{
    public partial class ShoeSalesEntities
    {
        private static ShoeSalesEntities _context;

        public static ShoeSalesEntities GetContext()
        {
            if (_context == null)
                _context = new ShoeSalesEntities();
            return _context;
        }
    }
}