using System.ComponentModel.DataAnnotations;

namespace BBG.RouteOpt.WebUI.Models.Account;

public class LoginViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parola zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Beni Hatırla")]
    public bool RememberMe { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Mevcut parolanızı girmelisiniz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut Parola")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni parola zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Parola")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Yeni Parola Tekrarı")]
    [Compare("NewPassword", ErrorMessage = "Yeni parola ve tekrarı eşleşmiyor.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
