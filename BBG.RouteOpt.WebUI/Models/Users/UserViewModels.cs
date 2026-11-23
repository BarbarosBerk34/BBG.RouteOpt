using System.ComponentModel.DataAnnotations;

namespace BBG.RouteOpt.WebUI.Models.Users;

public class UserItemViewModel
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public List<string> Roles { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class CreateUserViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(150, ErrorMessage = "Ad Soyad en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta (İsteğe Bağlı)")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Parola zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "İlk Parola")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Parola Tekrarı")]
    [Compare("Password", ErrorMessage = "Parolalar eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Hesap Aktif")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Atanacak Roller")]
    public List<string> SelectedRoles { get; set; } = new();
}

public class EditUserViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(150, ErrorMessage = "Ad Soyad en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [Display(Name = "Hesap Aktif")]
    public bool IsActive { get; set; }

    [Display(Name = "Roller")]
    public List<string> SelectedRoles { get; set; } = new();

    public bool IsLastActiveAdmin { get; set; }
}

public class AdminResetPasswordViewModel
{
    public Guid UserId { get; set; }

    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = string.Empty;

    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni parola zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Parola")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Yeni Parola Tekrarı")]
    [Compare("NewPassword", ErrorMessage = "Parolalar eşleşmiyor.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
