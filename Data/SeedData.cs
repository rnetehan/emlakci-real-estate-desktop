using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace emlakci.Data
{
    public static class SeedData
    {
        public static void Run()
        {
            using (var conn = Database.GetConnection())
            {
                // Varsayılan kullanıcılar
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Users";
                    if ((long)cmd.ExecuteScalar() == 0)
                    {
                        cmd.CommandText = "INSERT INTO Users (Username, Password, Role) VALUES ('admin','1234','admin'),('user','1234','user')";
                        cmd.ExecuteNonQuery();
                    }
                }

                // Ankara'nın 25 İlçesi
                var districts = new[] {
                    "Akyurt", "Altındağ", "Ayaş", "Bâlâ", "Beypazarı",
                    "Çamlıdere", "Çankaya", "Çubuk", "Elmadağ", "Etimesgut",
                    "Evren", "Gölbaşı", "Güdül", "Haymana", "Kahramankazan",
                    "Kalecik", "Keçiören", "Kızılcahamam", "Mamak", "Nallıhan",
                    "Polatlı", "Pursaklar", "Sincan", "Şereflikoçhisar", "Yenimahalle"
                };

                foreach (var d in districts)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM Districts WHERE Name=@n";
                        cmd.Parameters.AddWithValue("@n", d);
                        if ((long)cmd.ExecuteScalar() == 0)
                        {
                            cmd.CommandText = "INSERT INTO Districts (Name) VALUES (@n)";
                            cmd.Parameters.AddWithValue("@n", d);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                // --- LİNKTEN ALINAN MAHALLELER (Nüfusa Göre Sıralı) ---
                // Merkez İlçeler
                AddNeighborhoods(conn, "Altındağ", new[] {
                    "Karapürçek Mahallesi", "Beşikkaya Mahallesi", "Güneşevler Mahallesi", "Örnek Mahallesi", "Zübeyde Hanım Mahallesi",
                    "Başpınar Mahallesi", "Doğantepe Mahallesi", "Yıldıztepe Mahallesi", "Plevne Mahallesi", "Karacaören Mahallesi",
                    "Gültepe Mahallesi", "Aktaş Mahallesi", "Feridun Çelik Mahallesi", "Ulubey Mahallesi", "Kale Mahallesi",
                    "Baraj Mahallesi", "Hacettepe Mahallesi", "Atıfbey Mahallesi", "Önder Mahallesi", "Solfasol Mahallesi",
                    "Kavaklı Mahallesi", "Gicik Mahallesi", "Aydıncık Mahallesi"
                });

                AddNeighborhoods(conn, "Çankaya", new[] {
                    "Birlik Mahallesi", "Alacaatlı Mahallesi", "Emek Mahallesi", "Harbiye Mahallesi", "Yaşamkent Mahallesi",
                    "Mutlukent Mahallesi", "İşçi Blokları Mahallesi", "Mürsel Uluç Mahallesi", "Ayrancı Mahallesi", "Kırkkonaklar Mahallesi",
                    "Huzur Mahallesi", "Yukarı Bahçelievler Mahallesi", "Koru Mahallesi", "Keklik Pınarı Mahallesi", "Ümit Mahallesi",
                    "Cevizlidere Mahallesi", "Çukurambar Mahallesi", "Yıldızevler Mahallesi", "Akpınar Mahallesi", "Oran Mahallesi",
                    "Ata Mahallesi", "Aziziye Mahallesi", "Bahçelievler Mahallesi", "Aşağı Dikmen Mahallesi", "Sancak Mahallesi",
                    "Osman Temiz Mahallesi", "Naci Çakır Mahallesi", "Güvenevler Mahallesi", "Devlet Mahallesi", "Beytepe Mahallesi",
                    "Karapınar Mahallesi", "Maltepe Mahallesi", "Dodurga Mahallesi", "Sokullu Mehmet Paşa Mahallesi", "Öveçler Mahallesi",
                    "Yukarı Dikmen Mahallesi", "Şehit Cevdet Özdemir Mahallesi", "Aşıkpaşa Mahallesi", "Büyükesat Mahallesi", "Gökkuşağı Mahallesi",
                    "Aşağı Öveçler Mahallesi", "Çankaya Mahallesi", "Konutkent Mahallesi", "Şehit Cengiz Karaca Mahallesi", "Umut Mahallesi",
                    "Oğuzlar Mahallesi", "Mustafa Kemal Mahallesi", "Seyranbağları Mahallesi", "Ertuğrulgazi Mahallesi", "Kavaklıdere Mahallesi",
                    "Hilal Mahallesi", "İlkbahar Mahallesi", "Kızılırmak Mahallesi", "Çamlıtepe Mahallesi", "Güzeltepe Mahallesi",
                    "Aydınlar Mahallesi", "Barbaros Mahallesi", "Malazgirt Mahallesi", "Söğütözü Mahallesi", "Tınaztepe Mahallesi",
                    "Yücetepe Mahallesi", "Remzi Oğuz Arık Mahallesi", "Çayyolu Mahallesi", "Kazım Özalp Mahallesi", "Cebeci Mahallesi",
                    "Anıttepe Mahallesi", "Yakupabdal Mahallesi", "Metin Oktay Mahallesi", "Ön Cebeci Mahallesi", "Bayraktar Mahallesi",
                    "Mebusevleri Mahallesi", "İleri Mahallesi", "Kültür Mahallesi", "Yukarı Öveçler Mahallesi", "Göktürk Mahallesi",
                    "Nasuh Akar Mahallesi", "Gaziosmanpaşa Mahallesi", "Balgat Mahallesi", "Murat Mahallesi", "Esatoğlu Mahallesi",
                    "İncesu Mahallesi", "İlker Mahallesi", "Muhsin Ertuğrul Mahallesi", "Mimar Sinan Mahallesi", "Metin Akkuş Mahallesi",
                    "Ehlibeyt Mahallesi", "Erzurum Mahallesi", "Doğuş Mahallesi", "Küçükesat Mahallesi", "Zafertepe Mahallesi",
                    "Arka Topraklık Mahallesi", "Bağcılar Mahallesi", "Bademlidere Mahallesi", "Eti Mahallesi", "Boztepe Mahallesi",
                    "Topraklık Mahallesi", "Kızılay Mahallesi", "Fidanlık Mahallesi", "Korkutreis Mahallesi", "Meşrutiyet Mahallesi",
                    "Dilekler Mahallesi", "Karataş Mahallesi", "Sağlık Mahallesi", "Yeşilkent Mahallesi", "Kocatepe Mahallesi",
                    "Orta İmrahor Mahallesi", "Aşağı İmrahor Mahallesi", "Namık Kemal Mahallesi", "Cumhuriyet Mahallesi"
                });

                AddNeighborhoods(conn, "Keçiören", new[] {
                    "Kuşcağız Mahallesi", "Atapark Mahallesi", "Yayla Mahallesi", "Ayvalı Mahallesi", "Bağlarbaşı Mahallesi",
                    "Etlik Mahallesi", "Pınarbaşı Mahallesi", "Esertepe Mahallesi", "İncirli Mahallesi", "Kanuni Mahallesi",
                    "19 Mayıs Mahallesi", "Şehit Kubilay Mahallesi", "Şenlik Mahallesi", "Aşağı Eğlence Mahallesi", "Bademlik Mahallesi",
                    "Tepebaşı Mahallesi", "Osmangazi Mahallesi", "Güçlükaya Mahallesi", "Uyanış Mahallesi", "Kavacık Subayevleri Mahallesi",
                    "Ufuktepe Mahallesi", "Şefkat Mahallesi", "Sancaktepe Mahallesi", "Yükseltepe Mahallesi", "Basınevleri Mahallesi",
                    "Adnan Menderes Mahallesi", "Kamil Ocak Mahallesi", "Çaldıran Mahallesi", "Yeşiltepe Mahallesi", "Yakacık Mahallesi",
                    "Karargahtepe Mahallesi", "Kalaba Mahallesi", "Çiçekli Mahallesi", "Köşk Mahallesi", "Emrah Mahallesi",
                    "Aktepe Mahallesi", "23 Nisan Mahallesi", "Şenyuva Mahallesi", "Karşıyaka Mahallesi", "Hasköy Mahallesi",
                    "Yeşilöz Mahallesi", "Ovacık Mahallesi", "Gümüşdere Mahallesi", "Kösrelik Mahallesi", "Sarıbeyler Mahallesi",
                    "Çalseki Mahallesi"
                });

                AddNeighborhoods(conn, "Yenimahalle", new[] {
                    "Turgut Özal Mahallesi", "Kardelen Mahallesi", "Kentkoop Mahallesi", "Demetevler Mahallesi", "Yeni Batı Mahallesi",
                    "Serhat Mahallesi", "Demetgül Mahallesi", "Uğur Mumcu Mahallesi", "İlkyerleşim Mahallesi", "Demetlale Mahallesi",
                    "İnönü Mahallesi", "Çiğdemtepe Mahallesi", "Pamuklar Mahallesi", "Ergenekon Mahallesi", "Yeşilevler Mahallesi",
                    "Ergazi Mahallesi", "Mehmet Akif Ersoy Mahallesi", "Beştepe Mahallesi", "Özevler Mahallesi", "Barıştepe Mahallesi",
                    "Karşıyaka Mahallesi", "Gayret Mahallesi", "Güventepe Mahallesi", "Burç Mahallesi", "Yunus Emre Mahallesi",
                    "Kaletepe Mahallesi", "Işınlar Mahallesi", "Yakacık Mahallesi", "Esentepe Mahallesi", "Avcılar Mahallesi",
                    "Çamlıca Mahallesi", "Kayalar Mahallesi", "Aşağı Yahyalar Mahallesi", "Anadolu Mahallesi", "Güzelyaka Mahallesi",
                    "25 Mart Mahallesi", "Gazi Mahallesi", "Tepealtı Mahallesi", "Ostim Mahallesi", "Varlık Mahallesi",
                    "Yeniçağ Mahallesi", "Çarşı Mahallesi", "Ragıp Tüzün Mahallesi", "Yukarı Yahyalar Mahallesi", "Barış Mahallesi",
                    "Macun Mahallesi", "Susuz Mahallesi", "Memlik Mahallesi", "Yuvaköy Mahallesi", "Karacakaya Mahallesi",
                    "Ostim Osb Mahallesi"
                });

                AddNeighborhoods(conn, "Etimesgut", new[] {
                    "Eryaman Mahallesi", "Süvari Mahallesi", "Piyade Mahallesi", "Topçu Mahallesi", "Alsancak Mahallesi",
                    "Elvan Mahallesi", "İstasyon Mahallesi", "Bağlıca Mahallesi", "30 Ağustos Mahallesi", "Yukarıyurtçu Mahallesi",
                    "Göksu Mahallesi", "Tunahan Mahallesi", "Kazım Karabekir Mahallesi", "Şehit Osman Avcı Mahallesi", "Atakent Mahallesi",
                    "Oğuzlar Mahallesi", "Güzelkent Mahallesi", "Ayyıldız Mahallesi", "Altay Mahallesi", "Erler Mahallesi",
                    "Şeker Mahallesi", "Etiler Mahallesi", "Bahçekapı Mahallesi", "Yapracık Mahallesi", "Aşağıyurtçu Mahallesi",
                    "Yeşilova Mahallesi", "Fatih Sultan Mahallesi", "Şehitali Mahallesi", "Fevziye Mahallesi"
                });

                AddNeighborhoods(conn, "Mamak", new[] {
                    "Başak Mahallesi", "General Zeki Doğan Mahallesi", "Durali Alıç Mahallesi", "Şahintepe Mahallesi", "Mutlu Mahallesi",
                    "Yeşilbayır Mahallesi", "Kutlu Mahallesi", "Cengizhan Mahallesi", "Peyami Sefa Mahallesi", "Küçük Kayaş Mahallesi",
                    "Aşık Veysel Mahallesi", "Akşemsettin Mahallesi", "Demirlibahçe Mahallesi", "Fahri Korutürk Mahallesi", "Tuzluçayır Mahallesi",
                    "Abidinpaşa Mahallesi", "Türközü Mahallesi", "Bahçelerüstü Mahallesi", "Misket Mahallesi", "Yeni Bayındır Mahallesi",
                    "Kazım Orbay Mahallesi", "Şafaktepe Mahallesi", "Balkiraz Mahallesi", "Akdere Mahallesi", "Ege Mahallesi",
                    "Saimekadın Mahallesi", "Hürel Mahallesi", "Şahap Gürler Mahallesi", "Gülveren Mahallesi", "Şirintepe Mahallesi",
                    "Bahçeleriçi Mahallesi", "Harman Mahallesi", "Çağlayan Mahallesi", "Mehtap Mahallesi", "Kayaş Mahallesi",
                    "Kartaltepe Mahallesi", "Üreğil Mahallesi", "Boğaziçi Mahallesi", "Karaağaç Mahallesi", "Altıağaç Mahallesi",
                    "Kutludüğün Mahallesi", "Hüseyingazi Mahallesi", "Bostancık Mahallesi", "Lalahan Mahallesi", "Çiğiltepe Mahallesi",
                    "Karşıyaka Mahallesi", "Şehit Cengiz Topel Mahallesi", "Anayurt Mahallesi", "Dostlar Mahallesi", "Derbent Mahallesi",
                    "Tepecik Mahallesi", "Araplar Mahallesi", "Gökçeyurt Mahallesi", "Köstence Mahallesi", "Kızılca Mahallesi",
                    "Ortaköy Mahallesi", "Bayındır Mahallesi", "Kusunlar Mahallesi", "Dutluk Mahallesi"
                });

                AddNeighborhoods(conn, "Sincan", new[] {
                    "Pınarbaşı Mahallesi", "Malazgirt Mahallesi", "Selçuklu Mahallesi", "Tandoğan Mahallesi", "Plevne Mahallesi",
                    "Akşemsettin Mahallesi", "Mustafa Kemal Mahallesi", "Atatürk Mahallesi", "Osmanlı Mahallesi", "Andiçen Mahallesi",
                    "Gazi Osmanpaşa Mahallesi", "Ertuğrulgazi Mahallesi", "29 Ekim Mahallesi", "Ulubatlı Hasan Mahallesi", "Fatih Mahallesi",
                    "Gökçek Mahallesi", "İstasyon Mahallesi", "Ahi Evran Mahallesi", "Menderes Mahallesi", "Fevzi Çakmak Mahallesi",
                    "Adalet Mahallesi", "Törekent Mahallesi", "Yunus Emre Mahallesi", "Mevlana Mahallesi", "Saraycık Mahallesi",
                    "Çoğlu Mahallesi", "Cumhuriyet Mahallesi", "Gazi Mahallesi", "Yeniçimşit Mahallesi", "İstiklal Mahallesi",
                    "Çokören Mahallesi", "Osmaniye Mahallesi", "Türkobası Mahallesi", "Mülk Mahallesi", "Hisarlıkaya Mahallesi",
                    "Ücret Mahallesi", "İlyakut Mahallesi", "Anayurt Mahallesi", "Alagöz Mahallesi", "Yenihisar Mahallesi",
                    "Yenikayı Mahallesi", "Polatlar Mahallesi", "Bacı Mahallesi", "Akçaören Mahallesi", "Esenler Mahallesi",
                    "Kesiktaş Mahallesi", "Erkeksu Mahallesi", "İncirlik Mahallesi"
                });

                AddNeighborhoods(conn, "Gölbaşı", new[] {
                    "Eymir Mahallesi", "Bahçelievler Mahallesi", "Seğmenler Mahallesi", "Karşıyaka Mahallesi", "Şafak Mahallesi",
                    "Gaziosmanpaşa Mahallesi", "İncek Mahallesi", "Kızılcaşar Mahallesi", "Hacılar Mahallesi", "Tulumtaş Mahallesi",
                    "Taşpınar Mahallesi", "Oğulbey Mahallesi", "Örencik Mahallesi", "Ballıkpınar Mahallesi", "Selametli Şehit Emrah Mahallesi",
                    "Yurtbeyi Mahallesi", "Karaoğlan Mahallesi", "Bezirhane Mahallesi", "Emirler Mahallesi", "Velihimmetli Mahallesi",
                    "Hacıhasan Mahallesi", "Topaklı Mahallesi", "Yaylabağ Mahallesi", "Yavrucuk Mahallesi", "Koparan Mahallesi",
                    "Yağlıpınar Mahallesi", "Çimşit Mahallesi", "Mahmatlı Mahallesi", "Ahiboz Mahallesi", "Subaşı Mahallesi",
                    "Karacaören Mahallesi", "Hacımuratlı Mahallesi", "Çayırlı Mahallesi", "Tepeyurt Mahallesi", "Günalan Mahallesi",
                    "Soğulcak Mahallesi", "Mahmatlıbahçe Mahallesi", "Kırıklı Mahallesi", "Altunçanak Mahallesi", "Çeltek Mahallesi"
                });

                AddNeighborhoods(conn, "Pursaklar", new[] {
                    "Fatih Mahallesi", "Yunus Emre Mahallesi", "Tevfik İleri Mahallesi", "Altınova Mahallesi", "Ayyıldız Mahallesi",
                    "Karşıyaka Mahallesi", "Yeni Karaköy Mahallesi", "Yuva Mahallesi", "Karaköy Mahallesi"
                });

                // --- LİNKTE OLMAYAN DİĞER İLÇELER İÇİN ÖRNEK MAHALLELER ---
                // (Uygulamanın çalışması için her ilçeye en az birkaç mahalle ekliyoruz)
                AddNeighborhoods(conn, "Akyurt", new[] { "Tepeköy Mahallesi", "Balıkhisar Mahallesi", "Büğdüz Mahallesi" });
                AddNeighborhoods(conn, "Ayaş", new[] { "Hükümet Mahallesi", "Şeyh Muhiddin Mahallesi", "Uğur Mumcu Mahallesi" });
                AddNeighborhoods(conn, "Bâlâ", new[] { "Kartalkaya Mahallesi", "Büyükbey Mahallesi", "Hüseyinli Mahallesi" });
                AddNeighborhoods(conn, "Beypazarı", new[] { "Kurtuluş Mahallesi", "Zafer Mahallesi", "Hacılar Mahallesi" });
                AddNeighborhoods(conn, "Çamlıdere", new[] { "Yayla Mahallesi", "Yahyalar Mahallesi", "Özmüş Mahallesi" });
                AddNeighborhoods(conn, "Çubuk", new[] { "Cumhuriyet Mahallesi", "Yavuz Selim Mahallesi", "Atatürk Mahallesi" });
                AddNeighborhoods(conn, "Elmadağ", new[] { "Hasanoğlan Mahallesi", "Lalahan Mahallesi", "Kayadibi Mahallesi" });
                AddNeighborhoods(conn, "Evren", new[] { "Cumhuriyet Mahallesi", "İstiklal Mahallesi", "Altınova Mahallesi" });
                AddNeighborhoods(conn, "Güdül", new[] { "Yeni Mahallesi", "Aşağı Mahallesi", "Yukarı Mahallesi" });
                AddNeighborhoods(conn, "Haymana", new[] { "Yeni Mahallesi", "Medrese Mahallesi", "Atatürk Mahallesi" });
                AddNeighborhoods(conn, "Kahramankazan", new[] { "Atatürk Mahallesi", "Cumhuriyet Mahallesi", "Yeni Mahallesi" });
                AddNeighborhoods(conn, "Kalecik", new[] { "Cumhuriyet Mahallesi", "Yeni Mahallesi", "Hacıköy Mahallesi" });
                AddNeighborhoods(conn, "Kızılcahamam", new[] { "Yeni Mahallesi", "Aşağı Mahallesi", "İsmetpaşa Mahallesi" });
                AddNeighborhoods(conn, "Nallıhan", new[] { "Yeni Mahallesi", "Cumhuriyet Mahallesi", "Nasuhpaşa Mahallesi" });
                AddNeighborhoods(conn, "Polatlı", new[] { "Cumhuriyet Mahallesi", "Yeni Mahallesi", "Esentepe Mahallesi" });
                AddNeighborhoods(conn, "Şereflikoçhisar", new[] { "Cumhuriyet Mahallesi", "Yeni Mahallesi", "Kale Mahallesi" });
            }
        }

        private static void AddNeighborhoods(SQLiteConnection conn, string district, string[] neighborhoods)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id FROM Districts WHERE Name=@d";
                cmd.Parameters.AddWithValue("@d", district);
                var distId = (long)cmd.ExecuteScalar();

                foreach (var n in neighborhoods)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT COUNT(*) FROM Neighborhoods WHERE DistrictId=@d AND Name=@n";
                    cmd.Parameters.AddWithValue("@d", distId);
                    cmd.Parameters.AddWithValue("@n", n);
                    if ((long)cmd.ExecuteScalar() == 0)
                    {
                        cmd.CommandText = "INSERT INTO Neighborhoods (DistrictId, Name) VALUES (@d,@n)";
                        cmd.Parameters.AddWithValue("@d", distId);
                        cmd.Parameters.AddWithValue("@n", n);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}