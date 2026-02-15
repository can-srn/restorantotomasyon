using System;
using System.Collections.Generic;

namespace RestaurantOtomasyon
{
    class Yemek
    {
        public int No;
        public string Ad;
        public double Fiyat;

        public Yemek(int no, string ad, double fiyat)
        {
            No = no;
            Ad = ad;
            Fiyat = fiyat;
        }
    }

    class Musteri
    {
        public List<Yemek> Siparisler = new List<Yemek>();

        public double Hesapla()
        {
            double toplam = 0;
            foreach (var yemek in Siparisler)
                toplam += yemek.Fiyat;
            return toplam;
        }
    }

    class Masa
    {
        public int No;
        public bool Dolu = false;
        public List<Musteri> Musteriler = new List<Musteri>();

        public Masa(int no)
        {
            No = no;
        }

        public double MasaHesap()
        {
            double toplam = 0;
            foreach (var m in Musteriler)
                toplam += m.Hesapla();
            return toplam;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Masa> masalar = new List<Masa>();
            for (int i = 1; i <= 5; i++)
                masalar.Add(new Masa(i));

            List<Yemek> menu = new List<Yemek>()
            {
                new Yemek(1,"Mercimek",40),
                new Yemek(2,"Yayla",45),
                new Yemek(3,"Ezogelin",54.5),
                new Yemek(4,"Domates",50),
                new Yemek(5,"Tavuk Suyu",60)
            };

            double toplamSatis = 0;

            while (true)
            {
                Console.WriteLine("\n========= RESTAURANT OTOMASYONU =========");
                Console.WriteLine("1- Yeni Müşteri");
                Console.WriteLine("2- Hesap Al");
                Console.WriteLine("3- Masa Durumu");
                Console.WriteLine("4- Z Raporu ve Çıkış");
                Console.Write("Seçim: ");

                int secim;
                if (!int.TryParse(Console.ReadLine(), out secim))
                {
                    Console.WriteLine("Hatalı giriş!");
                    continue;
                }


                if (secim == 1)
                {
                    Masa bosMasa = null;

                    for (int i = 0; i < masalar.Count; i++)
                    {
                        if (!masalar[i].Dolu)
                        {
                            bosMasa = masalar[i];
                            break;
                        }
                    }

                    if (bosMasa == null)
                    {
                        Console.WriteLine("\nTüm masalar dolu!");
                        Console.WriteLine("Lütfen önce hesap alınız.\n");
                        continue;
                    }

                    Console.WriteLine($"\n>>> Masa {bosMasa.No} boş. Yönlendiriliyor...");
                    bosMasa.Dolu = true;

                    Console.Write("Kaç kişisiniz: ");
                    int kisi;

                    if (!int.TryParse(Console.ReadLine(), out kisi))
                    {
                        Console.WriteLine("Hatalı giriş!");
                        bosMasa.Dolu = false;
                        continue;
                    }

                    for (int i = 1; i <= kisi; i++)
                    {
                        Musteri musteri = new Musteri();
                        Console.WriteLine($"\n{i}. Müşteri Siparişi");

                        while (true)
                        {
                            Console.WriteLine("\n--- MENU ---");
                            foreach (var yemek in menu)
                                Console.WriteLine($"{yemek.No}- {yemek.Ad} : {yemek.Fiyat} TL");

                            Console.Write("Seçim: ");
                            int yemekSecim;

                            if (!int.TryParse(Console.ReadLine(), out yemekSecim))
                            {
                                Console.WriteLine("Hatalı giriş!");
                                continue;
                            }

                            Yemek secilen = menu.Find(x => x.No == yemekSecim);

                            if (secilen != null)
                            {
                                musteri.Siparisler.Add(secilen);
                                Console.WriteLine($"{secilen.Ad} eklendi.");
                            }
                            else
                            {
                                Console.WriteLine("Geçersiz seçim!");
                                continue;
                            }

                            Console.Write("Başka arzunuz var mı? (E/H): ");
                            string cevap = Console.ReadLine().ToUpper();

                            if (cevap == "H")
                                break;
                        }

                        bosMasa.Musteriler.Add(musteri);
                    }
                }


                else if (secim == 2)
                {
                    Console.Write("Hangi masa hesap alacak (1-5): ");
                    int masaNo;

                    if (!int.TryParse(Console.ReadLine(), out masaNo))
                    {
                        Console.WriteLine("Hatalı giriş!");
                        continue;
                    }

                    Masa masa = masalar.Find(m => m.No == masaNo);

                    if (masa == null || !masa.Dolu)
                    {
                        Console.WriteLine("Bu masa boş veya geçersiz!");
                        continue;
                    }

                    double hesap = masa.MasaHesap();
                    Console.WriteLine($"\nMasa {masa.No} Hesap: {hesap} TL");

                    toplamSatis += hesap;

                    masa.Musteriler.Clear();
                    masa.Dolu = false;

                    Console.WriteLine("Masa boşaltıldı.");
                }


                else if (secim == 3)
                {
                    Console.WriteLine("\n--- MASA DURUMU ---");
                    foreach (var masa in masalar)
                        Console.WriteLine($"Masa {masa.No} - {(masa.Dolu ? "Dolu" : "Boş")}");
                }

                else if (secim == 4)
                {
                    bool acikMasaVar = false;

                    foreach (var masa in masalar)
                    {
                        if (masa.Dolu)
                        {
                            acikMasaVar = true;
                            break;
                        }
                    }

                    if (acikMasaVar)
                    {
                        Console.WriteLine("\nZ raporu alınamadı!");
                        Console.WriteLine("Önce açık masa hesaplarını alınız.\n");
                        continue;
                    }

                    Console.WriteLine("\n--- Z RAPORU ---");
                    Console.WriteLine("Gün Sonu Toplam Satış: " + toplamSatis + " TL");

                    Console.Write("\nYeni güne başlansın mı? (E/H): ");
                    string cevap = Console.ReadLine().ToUpper();

                    if (cevap == "E")
                    {
                        toplamSatis = 0;
                        Console.WriteLine("\nYeni gün başlatıldı.\n");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Program kapatılıyor...");
                        break;
                    }
                }


            }
        }
    }
}
