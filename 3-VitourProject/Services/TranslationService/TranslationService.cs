using System.Globalization;

namespace _3_VitourProject.Services.TranslationServices
{
    public class TranslationService
    {
        private static readonly Dictionary<string, Dictionary<string, string>> _translations = new()
        {
            ["Nav_Home"] = new() { ["tr"] = "Ana Sayfa", ["en"] = "Home", ["fr"] = "Accueil" },

            ["Go_Nav_Home"] = new() { ["tr"] = "Ana Sayfaya Dön", ["en"] = "Return to Home Page", ["fr"] = "Retour à la page d'accueil" },

            ["Check_Other_Tour"] = new() { ["tr"] = "Diğer Turlara Bak", ["en"] = "Check Out Other Tours", ["fr"] = "Voir les autres circuits" },

            ["Nav_Tours"] = new() { ["tr"] = "Turlar", ["en"] = "Tours", ["fr"] = "Voyages" },
            ["Nav_Reservation"] = new() { ["tr"] = "Rezervasyon", ["en"] = "Reservation", ["fr"] = "Réservation" },
            ["Nav_Contact"] = new() { ["tr"] = "İletişim", ["en"] = "Contact", ["fr"] = "Contact" },
            ["Nav_Login"] = new() { ["tr"] = "Giriş Yap", ["en"] = "Login", ["fr"] = "Connexion" },
            ["Nav_FollowUs"] = new() { ["tr"] = "Bizi Takip Edin", ["en"] = "Follow Us", ["fr"] = "Suivez-nous" },
            ["Nav_CultureTours"] = new() { ["tr"] = "Kültür Turları", ["en"] = "Culture Tours", ["fr"] = "Tours Culturels" },
            ["Nav_VisaFreeTours"] = new() { ["tr"] = "Vizesiz Turlar", ["en"] = "Visa Free Tours", ["fr"] = "Tours Sans Visa" },
            ["Nav_CyprusTours"] = new() { ["tr"] = "Kıbrıs Turları", ["en"] = "Cyprus Tours", ["fr"] = "Tours de Chypre" },
            ["Nav_Guides"] = new() { ["tr"] = "Rehberlerimiz", ["en"] = "Our Guides", ["fr"] = "Nos Guides" },
            ["Nav_WriteUs"] = new() { ["tr"] = "Bize Yazın", ["en"] = "Write Us", ["fr"] = "Écrivez-nous" },
            ["Tour_Book"] = new() { ["tr"] = "Rezervasyon Yap", ["en"] = "Book Now", ["fr"] = "Réserver" },
            
            ["Tour_Book_Confirm"] = new() { ["tr"] = "Rezervasyon Onayı", ["en"] = "Reservation Confirmation", ["fr"] = "Confirmation de réservation" },

            ["Tour_Price"] = new() { ["tr"] = "Fiyat", ["en"] = "Price", ["fr"] = "Prix" },

            ["Reservation_Code_Remember"] = new() { ["Bu kodu saklayınız. Rezervasyon durumunuzu sorgulamak için kullanabilirsiniz."] = "Fiyat", ["en"] = "Please keep this code. You can use it to check your reservation status.", ["fr"] = "Conservez ce code. Vous pouvez l'utiliser pour vérifier l'état de votre réservation." },
            
            ["Reservation_Confirmed_Message"] = new() { ["tr"] = "Talebiniz başarıyla oluşturuldu.", ["en"] = "Your request has been successfully created.", ["fr"] = "Votre demande a été créée avec succès." },

            ["Reservation_Confirmed_Messagee"] = new() { ["tr"] = "Ekibimiz en kısa sürede sizinle iletişime geçecek.", ["en"] = "Our team will contact you shortly.", ["fr"] = "Notre équipe vous contactera dans les plus brefs délais." },

            ["Tour_Days"] = new() { ["tr"] = "Gün", ["en"] = "Days", ["fr"] = "Jours" },
            ["Tour_Nights"] = new() { ["tr"] = "Gece", ["en"] = "Nights", ["fr"] = "Nuits" },
            ["Tour_Capacity"] = new() { ["tr"] = "Kapasite", ["en"] = "Capacity", ["fr"] = "Capacité" },
            ["Tour_Reviews"] = new() { ["tr"] = "Değerlendirme", ["en"] = "Reviews", ["fr"] = "Avis" },
            ["Tour_Info"] = new() { ["tr"] = "Bilgi", ["en"] = "Info", ["fr"] = "Info" },
            ["Tour_Plan"] = new() { ["tr"] = "Tur Planı", ["en"] = "Tour Plan", ["fr"] = "Plan de Voyage" },
            ["Tour_Location"] = new() { ["tr"] = "Konum Bilgisi", ["en"] = "Location", ["fr"] = "Localisation" },
            ["Tour_Comments"] = new() { ["tr"] = "Yorumlar", ["en"] = "Reviews", ["fr"] = "Commentaires" },
            ["Res_Title"] = new() { ["tr"] = "Rezervasyon Yap", ["en"] = "Make a Reservation", ["fr"] = "Faire une Réservation" },
            ["Res_SelectTour"] = new() { ["tr"] = "Tur Seçin", ["en"] = "Select a Tour", ["fr"] = "Choisir un Voyage" },
            ["Res_NameSurname"] = new() { ["tr"] = "Ad Soyad", ["en"] = "Full Name", ["fr"] = "Nom Prénom" },
            ["Res_Phone"] = new() { ["tr"] = "Telefon", ["en"] = "Phone", ["fr"] = "Téléphone" },
            ["Res_Email"] = new() { ["tr"] = "E-posta", ["en"] = "Email", ["fr"] = "E-mail" },
            ["Res_City"] = new() { ["tr"] = "Şehir", ["en"] = "City", ["fr"] = "Ville" },
            ["Res_Country"] = new() { ["tr"] = "Ülke", ["en"] = "Country", ["fr"] = "Pays" },
            ["Res_PersonCount"] = new() { ["tr"] = "Kişi Sayısı", ["en"] = "Number of Persons", ["fr"] = "Nombre de Personnes" },
            ["Res_Total"] = new() { ["tr"] = "Toplam", ["en"] = "Total", ["fr"] = "Total" },
            ["Res_Submit"] = new() { ["tr"] = "Rezervasyonu Tamamla", ["en"] = "Complete Reservation", ["fr"] = "Confirmer" },
            ["Res_Confirmed"] = new() { ["tr"] = "Rezervasyonunuz Alındı!", ["en"] = "Reservation Confirmed!", ["fr"] = "Réservation Confirmée!" },
            ["Res_Code"] = new() { ["tr"] = "Rezervasyon Kodunuz", ["en"] = "Your Reservation Code", ["fr"] = "Votre Code" },
            ["Res_Support247"] = new() { ["tr"] = "7/24 Destek", ["en"] = "24/7 Support", ["fr"] = "Support 24h/24" },
            ["Res_FreeCancel"] = new() { ["tr"] = "Ücretsiz İptal", ["en"] = "Free Cancellation", ["fr"] = "Annulation Gratuite" },
            ["Res_BestPrice"] = new() { ["tr"] = "En İyi Fiyat Garantisi", ["en"] = "Best Price Guarantee", ["fr"] = "Meilleur Prix Garanti" },
            ["Res_SecurePayment"] = new() { ["tr"] = "Güvenli Ödeme", ["en"] = "Secure Payment", ["fr"] = "Paiement Sécurisé" },
            ["Res_Back"] = new() { ["tr"] = "Geri Dön", ["en"] = "Go Back", ["fr"] = "Retour" },
            ["Res_FormDescription"] = new() { ["tr"] = "Aşağıdaki formu doldurarak yerinizi ayırtın.", ["en"] = "Fill in the form below to reserve your spot.", ["fr"] = "Remplissez le formulaire ci-dessous." },
            ["Feature_SecureReservation"] = new() { ["tr"] = "Güvenle Rezervasyon Yapın", ["en"] = "Book with Confidence", ["fr"] = "Réservez en Toute Confiance" },
            ["Feature_Support247"] = new() { ["tr"] = "7/24 Kesintisiz Müşteri Desteği", ["en"] = "24/7 Customer Support", ["fr"] = "Support Client 24h/24" },
            ["Feature_SelectedTours"] = new() { ["tr"] = "Özenle Seçilmiş Tur ve Aktiviteler", ["en"] = "Carefully Selected Tours", ["fr"] = "Voyages Soigneusement Sélectionnés" },
            ["Feature_FreeInsurance"] = new() { ["tr"] = "Ücretsiz Seyahat Sigortası", ["en"] = "Free Travel Insurance", ["fr"] = "Assurance Voyage Gratuite" },
            ["Feature_BestPrice"] = new() { ["tr"] = "Zahmetsiz En İyi Fiyat Garantisi", ["en"] = "Effortless Best Price Guarantee", ["fr"] = "Garantie Meilleur Prix" },
            ["Footer_Rights"] = new() { ["tr"] = "Tüm hakları saklıdır", ["en"] = "All rights reserved", ["fr"] = "Tous droits réservés" },
            ["Footer_Subscribe"] = new() { ["tr"] = "Bülten Aboneliği", ["en"] = "Newsletter", ["fr"] = "Newsletter" },
            ["Footer_Description"] = new() { ["tr"] = "Dünyayı keşfetmeniz için güvenli, konforlu ve profesyonel tur hizmetleri sunuyoruz.", ["en"] = "We provide safe, comfortable and professional tour services for you to explore the world.", ["fr"] = "Nous offrons des services de voyage sûrs, confortables et professionnels." },
            ["Home_CurrentTours"] = new() { ["tr"] = "Güncel Turlar", ["en"] = "Current Tours", ["fr"] = "Voyages Actuels" },
            ["Home_TourPackages"] = new() { ["tr"] = "Tur Paketleri", ["en"] = "Tour Packages", ["fr"] = "Forfaits Voyage" },
            ["Search_SearchTour"] = new() { ["tr"] = "Tur Ara", ["en"] = "Search Tour", ["fr"] = "Rechercher" },
            ["Filter_Clear"] = new() { ["tr"] = "Temizle", ["en"] = "Clear", ["fr"] = "Effacer" },
            ["Filter_SortByPrice"] = new() { ["tr"] = "Fiyat Sırala", ["en"] = "Sort by Price", ["fr"] = "Trier par Prix" },
            ["Filter_PriceAsc"] = new() { ["tr"] = "Artan Fiyat", ["en"] = "Price: Low to High", ["fr"] = "Prix Croissant" },
            ["Filter_PriceDesc"] = new() { ["tr"] = "Azalan Fiyat", ["en"] = "Price: High to Low", ["fr"] = "Prix Décroissant" },
            // Mevcut olanlar zaten var, bunları ekleyin:
            ["Search_Placeholder"] = new() { ["tr"] = "Tur adı yazın...", ["en"] = "Type tour name...", ["fr"] = "Tapez le nom du voyage..." },
            ["Search_Duration"] = new() { ["tr"] = "Süre", ["en"] = "Duration", ["fr"] = "Durée" },
            ["Last"] = new() { ["tr"] = "Son", ["en"] = "Last", ["fr"] = "Fin" },
            ["Person_Out"] = new() { ["tr"] = "kişilik yer kaldı", ["en"] = "there's room for one more", ["fr"] = "Il reste une place pour une personne." },
            
            ["Tour_Limit_Full"] = new() { ["tr"] = "Bu tur tamamen dolmuştur.", ["en"] = "This tour is fully booked.", ["fr"] = "Ce circuit est complet." },

            ["Filter_Showing"] = new() { ["tr"] = "Gösteriliyor", ["en"] = "Showing", ["fr"] = "Affichage" },
            ["Filter_Result"] = new() { ["tr"] = "Sonuç", ["en"] = "Result", ["fr"] = "Résultat" },
            ["Footer_Corporate"] = new() { ["tr"] = "Kurumsal", ["en"] = "Corporate", ["fr"] = "Corporatif" },
            ["Footer_About"] = new() { ["tr"] = "Hakkımızda", ["en"] = "About Us", ["fr"] = "À Propos" },
            ["Footer_Gallery"] = new() { ["tr"] = "Galeri", ["en"] = "Gallery", ["fr"] = "Galerie" },
            ["Footer_Team"] = new() { ["tr"] = "Ekibimiz", ["en"] = "Our Team", ["fr"] = "Notre Équipe" },
            ["Footer_Blog"] = new() { ["tr"] = "Blog Yazıları", ["en"] = "Blog Posts", ["fr"] = "Articles de Blog" },
            ["Footer_Contact"] = new() { ["tr"] = "İletişim", ["en"] = "Contact", ["fr"] = "Contact" },
            ["Footer_EmailPlaceholder"] = new() { ["tr"] = "E-posta Adresinizi Giriniz", ["en"] = "Enter Your Email", ["fr"] = "Entrez Votre E-mail" },
            ["Footer_AcceptPolicy"] = new() { ["tr"] = "Tüm şartlar ve gizlilik politikamızı kabul ediyorum.", ["en"] = "I accept all terms and privacy policy.", ["fr"] = "J'accepte les conditions et la politique de confidentialité." },
            ["Tour_ParticipantCount"] = new() { ["tr"] = "Katılımcı Sayısı", ["en"] = "Participant Count", ["fr"] = "Nombre de Participants" },
            ["Tour_Comment"] = new() { ["tr"] = "Yorum", ["en"] = "Review", ["fr"] = "Commentaire" },
            ["Tour_PerPersonPrice"] = new() { ["tr"] = "Tur Fiyatı(kişi başı)", ["en"] = "Tour Price (per person)", ["fr"] = "Prix du Voyage (par personne)" },
            ["Tour_AvailableSeat"] = new() { ["tr"] = "kişilik yer mevcut", ["en"] = "seats available", ["fr"] = "places disponibles" },
            ["Tour_Selected"] = new() { ["tr"] = "Seçilen Tur", ["en"] = "Selected Tour", ["fr"] = "Voyage Sélectionné" },
            ["Home_StartNow"] = new() { ["tr"] = "Hadi Başlayalım", ["en"] = "Let's Start", ["fr"] = "Commençons" },
            ["Home_JoinAdventure"] = new() { ["tr"] = "Bu maceraya katılmaya hazır mısınız?", ["en"] = "Ready to join this adventure?", ["fr"] = "Prêt à rejoindre cette aventure?" },
            ["Home_ReserveNow"] = new() { ["tr"] = "Hemen rezervasyon yapın, yerinizi alın.", ["en"] = "Book now and secure your spot.", ["fr"] = "Réservez maintenant et assurez votre place." },
            ["Info_SupportDesc"] = new() { ["tr"] = "Sorularınız için her zaman yanınızdayız.", ["en"] = "We are always here for your questions.", ["fr"] = "Nous sommes toujours là pour vos questions." },
            ["Info_FreeCancelDesc"] = new() { ["tr"] = "Tur başlangıcından 48 saat öncesine kadar.", ["en"] = "Up to 48 hours before the tour starts.", ["fr"] = "Jusqu'à 48 heures avant le début du voyage." },
            ["Info_BestPriceDesc"] = new() { ["tr"] = "Daha ucuzunu bulursanız farkı iade ederiz.", ["en"] = "If you find it cheaper, we refund the difference.", ["fr"] = "Si vous trouvez moins cher, nous remboursons la différence." },
            ["Info_SecurePaymentDesc"] = new() { ["tr"] = "256-bit SSL şifreleme ile güvende.", ["en"] = "Secured with 256-bit SSL encryption.", ["fr"] = "Sécurisé avec un chiffrement SSL 256 bits." },
            ["Res_NamePlaceholder"] = new() { ["tr"] = "Adınız Soyadınız", ["en"] = "Your Full Name", ["fr"] = "Votre Nom Prénom" },
            ["Res_TourPrice"] = new() { ["tr"] = "Tur Fiyatı(kişi başı)", ["en"] = "Tour Price (per person)", ["fr"] = "Prix (par personne)" },
            ["Res_AvailableSeat"] = new() { ["tr"] = "kişilik yer mevcut", ["en"] = "seats available", ["fr"] = "places disponibles" },
            ["Res_FormDescription"] = new() { ["tr"] = "Aşağıdaki formu doldurarak yerinizi ayırtın.", ["en"] = "Fill in the form below to reserve your spot.", ["fr"] = "Remplissez le formulaire ci-dessous pour réserver." },
            ["Review_LeaveComment"] = new() { ["tr"] = "Bir Yorum Bırakın", ["en"] = "Leave a Review", ["fr"] = "Laisser un Commentaire" },
            ["Review_YourScore"] = new() { ["tr"] = "Puanınız", ["en"] = "Your Score", ["fr"] = "Votre Note" },
            ["Review_AcceptPolicy"] = new() { ["tr"] = "Gizlilik politikasını okudum, kabul ediyorum.", ["en"] = "I have read and accept the privacy policy.", ["fr"] = "J'ai lu et j'accepte la politique de confidentialité." },
            ["Review_Submit"] = new() { ["tr"] = "Yorumu Gönder", ["en"] = "Submit Review", ["fr"] = "Envoyer le Commentaire" },
            ["Review_Placeholder"] = new() { ["tr"] = "Yorumunuzu giriniz...", ["en"] = "Enter your review...", ["fr"] = "Saisissez votre commentaire..." },
            ["Review_AverageScore"] = new() { ["tr"] = "Ortalama Puan", ["en"] = "Average Score", ["fr"] = "Note Moyenne" },
            ["Review_Over"] = new() { ["tr"] = "üzerinden", ["en"] = "out of", ["fr"] = "sur" },
            ["Review_Comfort"] = new() { ["tr"] = "Konfor", ["en"] = "Comfort", ["fr"] = "Confort" },
            ["Review_Score"] = new() { ["tr"] = "Puan", ["en"] = "Score", ["fr"] = "Note" },
            ["Review_Cleanliness"] = new() { ["tr"] = "Temizlik", ["en"] = "Cleanliness", ["fr"] = "Propreté" },
            ["Review_Location"] = new() { ["tr"] = "Konum", ["en"] = "Location", ["fr"] = "Emplacement" },
            ["Review_ValueForMoney"] = new() { ["tr"] = "Fiyat/Performans", ["en"] = "Value for Money", ["fr"] = "Rapport Qualité/Prix" },
            ["Review_Summary"] = new() { ["tr"] = "Müşteri Yorumları Özeti", ["en"] = "Customer Reviews Summary", ["fr"] = "Résumé des Avis Clients" },
            ["Review_NoReview"] = new() { ["tr"] = "Henüz bu tura yorum yapılmamıştır.", ["en"] = "No reviews yet for this tour.", ["fr"] = "Aucun avis pour ce voyage." },
            ["Review_BeFirst"] = new() { ["tr"] = "İlk yorumu sen yap!", ["en"] = "Be the first to review!", ["fr"] = "Soyez le premier à donner votre avis!" },
            ["Tour_LastTours"] = new() { ["tr"] = "Son Turlar", ["en"] = "Latest Tours", ["fr"] = "Derniers Voyages" },
            ["Tour_StartingFrom"] = new() { ["tr"] = "başlayan", ["en"] = "starting from", ["fr"] = "à partir de" },
            ["Tour_NoPlan"] = new() { ["tr"] = "Henüz bu tura ait bir plan eklenmemiştir.", ["en"] = "No plan has been added for this tour yet.", ["fr"] = "Aucun plan n'a encore été ajouté pour ce voyage." },
        };

        public string Get(string key)
        {
            var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            if (_translations.TryGetValue(key, out var langs))
                if (langs.TryGetValue(culture, out var val))
                    return val;
                else if (langs.TryGetValue("tr", out var fallback))
                    return fallback;
            return key;
        }

        public string this[string key] => Get(key);
    }
}