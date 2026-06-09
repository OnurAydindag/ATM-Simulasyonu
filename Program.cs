bool devamEt = true;
int hataliGirisSayisi = 0;
decimal bakiye = 1000;

while (devamEt)
{
    Console.WriteLine("╔══════════════════════╗");
    Console.WriteLine("║      ATM MENÜ        ║");
    Console.WriteLine("╠══════════════════════╣");
    Console.WriteLine("║ 1 - Bakiye Görüntüle ║");
    Console.WriteLine("║ 2 - Para Yatır       ║");
    Console.WriteLine("║ 3 - Para Çek         ║");
    Console.WriteLine("║ 4 - Çıkış            ║");
    Console.WriteLine("╚══════════════════════╝");
    
    
    Console.WriteLine();
    Console.Write("Seçiminizi Giriniz: ");
    string secim = Console.ReadLine();
    

    if (secim == "1")
    {
        Console.WriteLine();
        Console.WriteLine("Mevcut Bakiyeniz: " + bakiye + " TL");
    }
    else if (secim == "2")
    {
        Console.Write("Yatırılacak Tutarı Giriniz: ");

        string girilenTutar = Console.ReadLine();

        if (decimal.TryParse(girilenTutar, out decimal yatirilacakTutar))
        {
            if (yatirilacakTutar > 0)
            {
                bakiye = bakiye + yatirilacakTutar;

                Console.WriteLine();
                Console.WriteLine("Para başarıyla yatırıldı.");
                Console.WriteLine("Güncel Bakiye: " + bakiye + " TL");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Yatırılacak tutar 0'dan büyük olmalıdır!");
            }
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Geçersiz tutar girdiniz!");
        }
    }
    else if (secim == "3")
    {
        Console.Write("Çekilecek Tutarı Giriniz: ");

        string girilenTutar = Console.ReadLine();

        if (decimal.TryParse(girilenTutar, out decimal cekilecekTutar))
        {
            if (cekilecekTutar > 0)
            {
                if (cekilecekTutar <= bakiye)
                {
                    bakiye = bakiye - cekilecekTutar;

                    Console.WriteLine();
                    Console.WriteLine("Para başarıyla çekildi.");
                    Console.WriteLine("Güncel Bakiye: " + bakiye + " TL");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Yetersiz bakiye!");
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Çekilecek tutar 0'dan büyük olmalıdır!");
            }
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Geçersiz tutar girdiniz!");
        }
    }
    else if (secim == "4")
    {
        Console.WriteLine("ATM'den Çıkılıyor...");
        devamEt = false;    }
    else
    {
        hataliGirisSayisi++;
        
        Console.WriteLine();
        Console.WriteLine("Hatalı Seçim Yaptınız!");
        Console.WriteLine("Hatalı Giriş Sayısı: " + hataliGirisSayisi);

        if (hataliGirisSayisi >= 3)
        {
            Console.WriteLine();
            Console.WriteLine("3 kez hatalı giriş yaptınız!");
            Console.WriteLine("ATM güvenlik nedeniyle kapatılıyor...");

            devamEt = false;
        }
    }
    Console.WriteLine();
    Console.WriteLine("Devam etmek için Enter'a basın...");
    Console.ReadLine();

    Console.Clear();
}


