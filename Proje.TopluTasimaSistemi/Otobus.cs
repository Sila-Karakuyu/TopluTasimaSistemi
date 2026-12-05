using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.TopluTasimaSistemi
{
    public class Otobus : TasimaAraci, ITasimaAraci
    {
        public Otobus(int kapasite, string guzergah, int ucret) : base(kapasite, guzergah, ucret)
        {
            Aracturu = "Otobüs";
        }
        public bool ucret_alindi { get; set; } = false;
        public string SefefBitir()
        {
            if (Yolcusayisi == 0)
            {
                int kazanc = Bakiye;
                Yolcusayisi = 0;
                Bakiye = 0;
                return "Sefer bitirildi. Seferden elde edilen kazanç " + kazanc + "TL'dir";
            }

            else
            {
                return "Bütün yolcular inmeden sefer bitirilemez";
            }
        }

        public string UcretTahsilEt()
        {
            if (Yolcusayisi == 0)
            {
                return "Yolcu yok ücret tahsil edilemez";
            }
            else if (ucret_alindi == true)
            {
                return "Bu yolcudan zaten ücret tahsil edildi";
            }
            else
            {
                Bakiye += Fiyat;
                ucret_alindi = true;
                return "Ücret tahsil edildi";
            }
        }

        public string YolcuAl()
        {
            if (Yolcusayisi == Kapasite)
            {
                return "Otobüs dolu.";
            }
            if (Yolcusayisi == 0)
            {
                Yolcusayisi += 1;
                ucret_alindi = false;
                return (Kapasite - Yolcusayisi) + "kişilik yer kaldı.";
            }
            else if (ucret_alindi == false)
            {
                return "Önceki yolcudan ücret tahsil edilmedi. İlk önce ücreti alınız.";
            }
            Yolcusayisi += 1;
            ucret_alindi = false;
            return (Kapasite - Yolcusayisi) + "kişilik yer kaldı.";
        }

        public string YolcuIndir()
        {
            if (Yolcusayisi == 0)
            {
                return "Otobüste yolcu yok.";
            }
            else
            {
                Yolcusayisi -= 1;
                return $"Otobüste {Yolcusayisi} yolcu var.";
            }
        }
    }
}
