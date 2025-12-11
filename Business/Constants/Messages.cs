using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Constants
{
    public static class Messages
    {
        #region General CRUD
        public const string AddSuccessful = "Kayıt işlemi başarılı";
        public const string DeleteSuccessful = "Silme işlemi başarılı";
        public const string UpdateSuccessful = "Güncelleme işlemi başarılı";
        public const string ListedSuccessful = "Kayıtlar listelendi";
        #endregion

        #region Auth / User
        public const string UserNotFound = "Kullanıcı bulunamadı";
        public const string PasswordError = "Şifre hatalı";
        public const string SuccessfulLogin = "Sisteme giriş başarılı";
        public const string UserAlreadyExists = "Bu kullanıcı zaten mevcut";
        public const string UserRegistered = "Kullanıcı başarıyla kaydedildi";
        public const string AccessTokenCreated = "Access token başarıyla oluşturuldu";
        public const string AuthorizationDenied = "Yetkiniz yok";
        #endregion

        #region System
        public const string MaintenanceTime = "Sistem bakımda";
        #endregion

        #region Validation
        public static class Tenant
        {
            public const string NameRequired = "Tenant adı boş olamaz.";
            public const string NameMaxLength = "Tenant adı en fazla 100 karakter olabilir.";

            public const string SubdomainRequired = "Subdomain boş olamaz.";
            public const string SubdomainMaxLength = "Subdomain en fazla 50 karakter olabilir.";
            public const string SubdomainInvalid = "Subdomain sadece küçük harf, rakam ve tire içerebilir.";

            public const string LogoUrlMaxLength = "Logo URL en fazla 250 karakter olabilir.";
            public const string LogoUrlInvalid = "Logo URL geçerli bir adres olmalıdır.";

            public const string MaxUserMinValue = "Maksimum kullanıcı sayısı 0 veya daha büyük bir sayı olmalıdır.";

            public const string MaxListingMinValue = "Maksimum ilan sayısı 0 veya daha büyük bir sayı olmalıdır.";

            public const string PlanTypeRequired = "Plan bilgisi seçilmelidir.";
        }

        public static class Notification
        {
            public const string UserIdRequired = "Kullanıcı ID'si boş olamaz.";
            public const string TenantIdRequired = "Tenant ID'si boş olamaz.";
            public const string TypeIdRequired = "Bildirim tipi boş olamaz.";
            public const string TitleRequired = "Bildirim başlığı boş olamaz.";
            public const string TitleMaxLength = "Bildirim başlığı en fazla 200 karakter olabilir.";
            public const string MessageRequired = "Bildirim mesajı boş olamaz.";
            public const string MessageMaxLength = "Bildirim mesajı en fazla 1000 karakter olabilir.";
        }

        public static class DefLookup
        {
            public const string FieldNameRequired = "Alan adı boş olamaz.";
            public const string FieldNameMaxLength = "Alan adı en fazla 100 karakter olabilir.";
            public const string FieldValueMaxLength = "Alan değeri en fazla 250 karakter olabilir.";
        }

        public static class Listing
        {
            public const string UserIdRequired = "Kullanıcı ID'si boş olamaz.";
            public const string TenantIdRequired = "Tenant ID'si boş olamaz.";
            public const string ListingTypeRequired = "İlan tipi boş olamaz.";
            public const string PropertyTypeRequired = "Mülk tipi boş olamaz.";
            public const string TitleRequired = "İlan başlığı boş olamaz.";
            public const string TitleMaxLength = "İlan başlığı en fazla 200 karakter olabilir.";
            public const string PriceMinValue = "Fiyat 0 veya daha büyük bir değer olmalıdır.";
            public const string LocationMaxLength = "Konum en fazla 100 karakter olabilir.";
            public const string AddressMaxLength = "Adres en fazla 500 karakter olabilir.";
        }

        public static class Message
        {
            public const string ConversationKeyRequired = "Konuşma anahtarı boş olamaz.";
            public const string UserIdRequired = "Kullanıcı ID'si boş olamaz.";
            public const string TenantIdRequired = "Tenant ID'si boş olamaz.";
        }
        #endregion

    }
}
