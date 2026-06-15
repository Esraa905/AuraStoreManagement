using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private string _username;
        private string _password;
        private string _confirmPassword;
        private string _selectedRole;
        private string _errorMessage;
        private bool _isLoading;

        public RegisterViewModel()
        {
            SelectedRole = "Cashier";
            RegisterCommand = new RelayCommand(_ => Register(), _ => CanRegister);
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string SelectedRole
        {
            get => _selectedRole;
            set => SetProperty(ref _selectedRole, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public bool CanRegister => !string.IsNullOrWhiteSpace(Username) &&
                                    !string.IsNullOrWhiteSpace(Password) &&
                                    Password == ConfirmPassword &&
                                    IsValidPassword(Password) &&
                                    !IsLoading;

        public event Action RegistrationSuccess;
        public event Action Cancelled;

        /// <summary>
        /// التحقق من قوة الباسورد
        /// المتطلبات:
        /// - على الأقل 8 حروف
        /// - حرف كبير واحد على الأقل (A-Z)
        /// - حرف صغير واحد على الأقل (a-z)
        /// - رقم واحد على الأقل (0-9)
        /// - رمز خاص واحد على الأقل (!@#$%^&*)
        /// </summary>
        private bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 8)
                return false;

            bool hasUpperCase = password.Any(char.IsUpper);
            bool hasLowerCase = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecialChar = Regex.IsMatch(password, @"[!@#$%^&*(),.?"":{}|<>]");

            return hasUpperCase && hasLowerCase && hasDigit && hasSpecialChar;
        }

        /// <summary>
        /// الحصول على رسالة توضيحية لمتطلبات الباسورد
        /// </summary>
        public string GetPasswordRequirementsMessage()
        {
            return "Password must contain:\n" +
                   "• At least 8 characters\n" +
                   "• At least one uppercase letter (A-Z)\n" +
                   "• At least one lowercase letter (a-z)\n" +
                   "• At least one number (0-9)\n" +
                   "• At least one special character (!@#$%^&*)";
        }

        public void Register()
        {
            if (!CanRegister) return;

            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                if (!IsValidPassword(Password))
                {
                    ErrorMessage = GetPasswordRequirementsMessage();
                    return;
                }

                using (var context = new AppDbContext())
                {
                    // التحقق من وجود اسم المستخدم
                    var existingUser = context.Users
                        .FirstOrDefault(u => u.Username == Username);

                    if (existingUser != null)
                    {
                        ErrorMessage = "Username already exists";
                        return;
                    }

                    // ✅ منع إنشاء Admin جديد إذا كان موجود Admin بالفعل
                    if (SelectedRole == "Admin")
                    {
                        var existingAdmin = context.Users
                            .FirstOrDefault(u => u.Role == "Admin");

                        if (existingAdmin != null)
                        {
                            ErrorMessage = "❌ Admin user already exists! Only one Admin is allowed.";
                            return;
                        }
                    }

                    // إنشاء مستخدم جديد
                    var newUser = new User
                    {
                        Username = Username,
                        PasswordHash = Password,
                        Role = SelectedRole
                    };

                    context.Users.Add(newUser);
                    int result = context.SaveChanges();

                    if (result > 0)
                    {
                        RegistrationSuccess?.Invoke();
                    }
                    else
                    {
                        ErrorMessage = "Failed to create account. Please try again.";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Registration error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Cancel()
        {
            Cancelled?.Invoke();
        }
    }
}