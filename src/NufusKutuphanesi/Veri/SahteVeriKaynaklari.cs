namespace Nufus.Veri
{
    /// <summary>
    /// Hafta 4: sahte veri üretiminde kullanılan diziler. Ilceler düzensiz (jagged) bir dizidir:
    /// Ilceler[i], Iller[i] ilinin ilçelerini tutar.
    /// Buradaki adlar rastgele seçilir; gerçek kişilerle ilgisi yoktur.
    /// </summary>
    public static class SahteVeriKaynaklari
    {
        public static readonly string[] ErkekAdlari =
        {
            "Ahmet", "Mehmet", "Mustafa", "Ali", "Hüseyin", "Hasan", "İbrahim", "İsmail", "Osman", "Yusuf",
            "Murat", "Ömer", "Ramazan", "Halil", "Süleyman", "Abdullah", "Mahmut", "Recep", "Emre", "Burak",
            "Kemal", "Serkan", "Fatih", "Kadir", "Orhan", "Can", "Mert", "Eren", "Yiğit", "Kerem",
            "Furkan", "Enes", "Onur", "Tolga", "Volkan", "Selim", "Cem", "Baran", "Arda", "Deniz"
        };

        public static readonly string[] KadinAdlari =
        {
            "Fatma", "Ayşe", "Emine", "Hatice", "Zeynep", "Elif", "Meryem", "Şerife", "Sultan", "Zehra",
            "Hanife", "Merve", "Havva", "Zeliha", "Esra", "Fadime", "Özlem", "Hacer", "Melek", "Yasemin",
            "Hülya", "Leyla", "Büşra", "Gül", "Sevgi", "Derya", "Ebru", "Selin", "Ecem", "İrem",
            "Nur", "Defne", "Asya", "Ela", "Duru", "Gizem", "Sibel", "Tuğba", "Aslı", "Ceren"
        };

        public static readonly string[] Soyadlar =
        {
            "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Yıldırım", "Öztürk", "Aydın", "Özdemir",
            "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt", "Özkan", "Şimşek",
            "Polat", "Korkmaz", "Erdoğan", "Güneş", "Aksoy", "Tekin", "Bulut", "Keskin", "Ünal", "Güler",
            "Turan", "Kaplan", "Avcı", "Taş", "Sarı", "Bozkurt", "Akın", "Uçar", "Ateş", "Bayram"
        };

        public static readonly string[] Iller =
        {
            "Elazığ", "Malatya", "Ankara", "İstanbul", "İzmir", "Bursa", "Konya", "Trabzon", "Diyarbakır", "Antalya"
        };

        public static readonly string[][] Ilceler =
        {
            new[] { "Merkez", "Kovancılar", "Karakoçan", "Palu", "Baskil" },
            new[] { "Battalgazi", "Yeşilyurt", "Darende", "Akçadağ" },
            new[] { "Çankaya", "Keçiören", "Yenimahalle", "Mamak", "Etimesgut" },
            new[] { "Kadıköy", "Üsküdar", "Beşiktaş", "Bakırköy", "Pendik", "Fatih" },
            new[] { "Karşıyaka", "Bornova", "Buca", "Konak" },
            new[] { "Osmangazi", "Nilüfer", "Yıldırım", "İnegöl" },
            new[] { "Selçuklu", "Meram", "Karatay", "Ereğli" },
            new[] { "Ortahisar", "Akçaabat", "Of", "Yomra" },
            new[] { "Bağlar", "Kayapınar", "Sur", "Yenişehir" },
            new[] { "Muratpaşa", "Konyaaltı", "Kepez", "Alanya" }
        };

        public static readonly string[] Mahalleler =
        {
            "Cumhuriyet", "Atatürk", "Yeni", "Fatih", "Hürriyet", "İstiklal", "Bahçelievler", "Yıldıztepe",
            "Sanayi", "Gazi", "Esentepe", "Çarşı", "Kültür", "Mimar Sinan", "Barbaros", "Güzelyurt"
        };

        public static readonly string[] Sokaklar =
        {
            "Lale Sok.", "Gül Sok.", "Menekşe Sok.", "Çınar Sok.", "Akasya Sok.", "Papatya Sok.",
            "Zambak Sok.", "Ihlamur Sok.", "Okul Cad.", "İstasyon Cad.", "Cami Sok.", "Pınar Sok."
        };

        public static readonly string[] Meslekler =
        {
            "Öğretmen", "Mühendis", "Hemşire", "Doktor", "Memur", "Esnaf", "Çiftçi", "Şoför", "Aşçı",
            "Muhasebeci", "Teknisyen", "Avukat", "Eczacı", "Polis", "İşçi", "Mimar", "Satış Temsilcisi", "Ev Hanımı"
        };
    }
}
