using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.TopluTasimaSistemi
{
    public class Metro : TasimaAraci, ITasimaAraci
    {
        public Metro(int kapasite, string guzergah, int ucret) : base(kapasite, guzergah, ucret)
        {
            Aracturu = "Metro";
        }

        public bool Turnike_acik { get; set; } = false;
        public string SefefBitir()
        {
            if (Yolcusayisi == 0)
            {
                int kazanc = Bakiye;
                Yolcusayisi = 0;
                Bakiye = 0;
                Turnike_acik = false;
                return "Sefer bitirildi. Seferden elde edilen kazanç " + kazanc + "TL'dir";
            }
            
            else
            {
                return "Bütün yolcular inmeden sefer bitirilemez";
            }
        }

        public string UcretTahsilEt()
        {
            if (Turnike_acik == true)
            {
                return "Bu yolcudan zaten ücret tahsil edildi";
            }
            else
            {
                Bakiye += Fiyat;
                Turnike_acik = true;
                return "Ücret tahsil edildi";
            }
        }

        public string YolcuAl()
        {
            if (Yolcusayisi == Kapasite)
            {
                return "Metro dolu.";
            }
            if (Turnike_acik == false)
            {
                return "İlk önce ücreti ödemelisiniz.";
            }

            Yolcusayisi += 1;
            Turnike_acik = false;
            return (Kapasite - Yolcusayisi) + "kişilik yer kaldı.";
        }

        public string YolcuIndir()
        {
            if (Yolcusayisi == 0)
            {
                return "Metroda yolcu yok.";
            }
            else
            {
                Yolcusayisi -= 1;
                return $"Metroda {Yolcusayisi} yolcu var.";
            }
        }
    }
}
