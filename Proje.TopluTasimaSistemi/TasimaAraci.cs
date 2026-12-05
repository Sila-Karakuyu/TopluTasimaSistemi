using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.TopluTasimaSistemi
{
    public abstract class TasimaAraci
    {
        public int Kapasite { get; set; }
        public string Guzergah_numarasi { get; set; }
        public int Fiyat { get; set; }
        public string Aracturu {  get; set; }
        public int Bakiye { get; set; } = 0;
        public int Yolcusayisi { get; set; } = 0;

        public TasimaAraci(int kapasite, string guzergah, int ucret)
        {
            this.Kapasite = kapasite;
            this.Guzergah_numarasi = guzergah;
            this.Fiyat = ucret;
        }

        public override string ToString()
        {
            return Aracturu + " " + Guzergah_numarasi + " Kapasite: " + Kapasite + " Ücret: " + Fiyat;
        }
    }
}
