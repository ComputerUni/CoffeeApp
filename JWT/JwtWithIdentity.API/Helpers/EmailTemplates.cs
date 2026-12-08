namespace JwtWithIdentity.API.Helpers
{
    public static class EmailTemplates
    {
        private static string WrapLayout(string subtitle, string innerHtml)
        {
            return $@"
            <div style='background-color:#FFFBF2; padding:30px; font-family:Arial, sans-serif;'>
              <div style='max-width:600px; margin:0 auto; background:#ffffff; border-radius:8px; overflow:hidden; border:1px solid #e6dcc8;'>
                <div style='background-color:#33211D; padding:24px; text-align:center;'>
                  <h1 style='color:#DA9F5B; margin:0; letter-spacing:4px;'>KOPPEE</h1>
                  <p style='color:#ffffff; margin:6px 0 0; font-size:13px;'>{subtitle}</p>
                </div>
                <div style='padding:28px; color:#33211D; line-height:1.6;'>
                  {innerHtml}
                </div>
                <div style='background-color:#33211D; color:#cccccc; text-align:center; padding:14px; font-size:12px;'>
                  © 2026 KOPPEE Coffee Shop • Taze Kavrulmuş Kahve Deneyimi
                </div>
              </div>
            </div>";
        }

        public static string ReservationReceived(string name, DateTime date, string time, int guestCount, string? message)
        {
            var messageRow = !string.IsNullOrWhiteSpace(message)
                ? $"<tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Notunuz:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{message}</td></tr>"
                : string.Empty;

            return WrapLayout("Rezervasyon Talebiniz Alındı", $@"
                <h2 style='margin-top:0;'>Merhaba {name},</h2>
                <p>Rezervasyon talebiniz başarıyla alınmış olup onay sırasına alınmıştır. En kısa sürede size bilgi vereceğiz.</p>
                <table style='width:100%; border-collapse:collapse; margin:16px 0; background:#FFFBF2;'>
                  <tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Tarih:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{date:dd.MM.yyyy}</td></tr>
                  <tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Saat:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{time}</td></tr>
                  <tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Kişi Sayısı:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{guestCount} Kişi</td></tr>
                  {messageRow}
                  <tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Durum:</b></td><td style='padding:10px; border:1px solid #e6dcc8; color:#d9822b;'><b>Onay Bekliyor</b></td></tr>
                </table>");
        }

        public static string ReservationApproved(string name, DateTime date, string time, int guestCount, string? message)
        {
            var messageRow = !string.IsNullOrWhiteSpace(message)
                ? $"<tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Notunuz:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{message}</td></tr>"
                : string.Empty;

            return WrapLayout("Rezervasyonunuz Onaylandı", $@"
                <h2 style='margin-top:0;'>Merhaba {name},</h2>
                <p>Masa rezervasyonunuz <b style='color:#2e7d32;'>onaylanmıştır</b>. Sizi ağırlamak için sabırsızlanıyoruz!</p>
                <table style='width:100%; border-collapse:collapse; margin:16px 0; background:#FFFBF2;'>
                  <tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Tarih:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{date:dd.MM.yyyy}</td></tr>
                  <tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Saat:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{time}</td></tr>
                  <tr><td style='padding:10px; border:1px solid #e6dcc8;'><b>Kişi Sayısı:</b></td><td style='padding:10px; border:1px solid #e6dcc8;'>{guestCount} Kişi</td></tr>
                  {messageRow}
                </table>
                <p style='font-size:13px; color:#6c6c6c;'>Online rezervasyona özel %30 indiriminiz girişte tanımlanacaktır.</p>");
        }

        public static string ReservationCancelled(string name, DateTime date, string time) =>
            WrapLayout("Rezervasyon Bilgilendirmesi", $@"
                <h2 style='margin-top:0;'>Merhaba {name},</h2>
                <p><b>{date:dd.MM.yyyy}</b> tarihli saat <b>{time}</b> için oluşturduğunuz rezervasyon talebi, yoğunluk veya uygunluk durumu nedeniyle <b style='color:#c62828;'>iptal edilmiştir</b>.</p>
                <p>Farklı bir tarih veya saat için web sitemiz üzerinden yeniden rezervasyon oluşturabilirsiniz.</p>");

        public static string ContactReceived(string name, string subject) =>
            WrapLayout("Mesajınız Bize Ulaştı", $@"
                <h2 style='margin-top:0;'>Merhaba {name},</h2>
                <p><b>""{subject}""</b> konulu mesajınız ekibimize ulaşmıştır. En kısa sürede incelenerek tarafınıza dönüş yapılacaktır.</p>");

        public static string ContactReply(string name, string originalSubject, string adminReply) =>
            WrapLayout("Mesajınıza Yanıt Var", $@"
                <h2 style='margin-top:0;'>Merhaba {name},</h2>
                <p><b>""{originalSubject}""</b> konulu mesajınıza ekibimizin yanıtı aşağıdadır:</p>
                <div style='background:#FFFBF2; border-left:4px solid #DA9F5B; padding:15px; margin:16px 0;'>
                  {adminReply}
                </div>
                <p style='font-size:13px; color:#6c6c6c;'>Başka bir sorunuz olursa bizimle her zaman iletişime geçebilirsiniz.</p>");

        public static string SpecialOfferJoined() =>
            WrapLayout("Pazar Özel Teklifi Tanımlandı", $@"
                <h2 style='margin-top:0;'>Hoş Geldiniz!</h2>
                <p>Pazar günlerine özel <b>%50 İndirim</b> kampanyamıza kaydınız tamamlandı.</p>
                <div style='background:#FFFBF2; border:1px dashed #DA9F5B; padding:16px; text-align:center; margin:16px 0;'>
                  <span style='font-size:12px; color:#6c6c6c;'>KAMPANYA KODUNUZ</span><br/>
                  <strong style='font-size:22px; color:#33211D; letter-spacing:3px;'>KOPPEE50</strong>
                </div>
                <p style='font-size:13px; color:#6c6c6c;'>Bu kodu Pazar günleri kasada göstererek indiriminizden yararlanabilirsiniz.</p>");

        public static string NewsletterSubscribed() =>
            WrapLayout("Bülten Aboneliğiniz Onaylandı", $@"
                <h2 style='margin-top:0;'>Aramıza Hoş Geldiniz!</h2>
                <p>KOPPEE e-bültenine abone olduğunuz için teşekkür ederiz. Yeni kahve çekirdeklerimiz, mevsimlik menülerimiz ve özel etkinliklerimizden ilk siz haberdar olacaksınız.</p>");
    }
}

