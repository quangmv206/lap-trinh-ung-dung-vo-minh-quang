using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Lớp tĩnh lưu trữ phiên làm việc (Token và Vai trò) dùng chung cho toàn bộ các Form.
    /// </summary>
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentFullName { get; set; } = string.Empty;

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            ApiClientService.SyncBearerToken();
        }
    }

    /// <summary>
    /// Lớp dịch vụ hỗ trợ gọi API đăng nhập và tạo HttpClient có gắn kèm Bearer Token.
    /// </summary>
    public static class ApiClientService
    {
        public const string ApiBaseUrl = "https://localhost:7251/api/";

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri(ApiBaseUrl)
        };

        /// <summary>
        /// HttpClient dùng chung đã tự động gắn Bearer Token theo phiên đăng nhập hiện tại.
        /// </summary>
        public static HttpClient Client
        {
            get
            {
                SyncBearerToken();
                return _client;
            }
        }

        public static void SyncBearerToken()
        {
            _client.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(SessionManager.JwtToken)
                ? null
                : new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        }

        /// <summary>
        /// Tạo HttpClient mới đã gắn Header Authorization: Bearer {JwtToken}.
        /// </summary>
        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(ApiBaseUrl)
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        /// <summary>
        /// Gọi API đăng nhập lấy Token và lưu vào SessionManager.
        /// </summary>
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = doc.RootElement.TryGetProperty("username", out var u)
                    ? (u.GetString() ?? username)
                    : username;
                SessionManager.CurrentFullName = doc.RootElement.TryGetProperty("fullName", out var fn)
                    ? (fn.GetString() ?? string.Empty)
                    : string.Empty;
                SyncBearerToken();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gọi API GET bất kỳ có gắn kèm Bearer Token bảo mật.
        /// </summary>
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var client = CreateAuthenticatedClient();
            var response = await client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new Exception("401 Unauthorized: Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new Exception("403 Forbidden: Tài khoản của bạn không đủ quyền truy cập chức năng này!");
            }

            throw new Exception($"Lỗi khi gọi dữ liệu từ Server (HTTP {(int)response.StatusCode}).");
        }

        /// <summary>
        /// Đọc thông báo lỗi chi tiết từ response API (400/401/403/409).
        /// </summary>
        public static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return "Phiên đăng nhập không hợp lệ hoặc đã hết hạn (401 Unauthorized).";
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return "Bạn không có quyền thực hiện thao tác này (403 Forbidden).";
            }

            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body))
            {
                return $"Thao tác thất bại (HTTP {(int)response.StatusCode}).";
            }

            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                {
                    return msg.GetString() ?? body;
                }
                if (doc.RootElement.TryGetProperty("errors", out var errors))
                {
                    var messages = new List<string>();
                    foreach (var prop in errors.EnumerateObject())
                    {
                        foreach (var err in prop.Value.EnumerateArray())
                        {
                            var text = err.GetString();
                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                messages.Add(text);
                            }
                        }
                    }
                    if (messages.Count > 0)
                    {
                        return string.Join(Environment.NewLine, messages);
                    }
                }
            }
            catch
            {
                // Giữ nguyên body nếu không phải JSON chuẩn
            }

            return body;
        }
    }
}
