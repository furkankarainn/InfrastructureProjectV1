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

        #endregion

    }
}
