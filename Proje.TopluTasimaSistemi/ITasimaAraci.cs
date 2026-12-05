using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.TopluTasimaSistemi
{
    public interface ITasimaAraci
    {
        string YolcuAl();
        string UcretTahsilEt();
        string YolcuIndir();
        string SefefBitir();
    }
}
