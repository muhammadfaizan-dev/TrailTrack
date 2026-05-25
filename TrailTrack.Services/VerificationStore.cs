namespace TrailTrack.Services
{
    // ── VERIFICATION STORE ────────────────────────────────────────────
    // Email verification codes ko memory mein store karta hai.
    // Code 10 minute baad expire ho jata hai automatically.
    // Singleton service hai — poori app mein ek hi instance hota hai.
    // ─────────────────────────────────────────────────────────────────
    public class VerificationStore
    {
        // Key = email, Value = (code, expiry time)
        private readonly Dictionary<string, (string Code, DateTime Expiry)> _store = new();
        private readonly object _lock = new();

        // ── Code generate aur save karo ───────────────────────────────
        public string GenerateCode(string email)
        {
            // 6-digit random code
            var code = new Random().Next(100000, 999999).ToString();
            var expiry = DateTime.UtcNow.AddMinutes(10);

            lock (_lock)
            {
                _store[email.ToLower()] = (code, expiry);
            }
            return code;
        }

        // ── Code verify karo ─────────────────────────────────────────
        public bool Verify(string email, string code)
        {
            lock (_lock)
            {
                var key = email.ToLower();

                if (!_store.ContainsKey(key))
                    return false;

                var (storedCode, expiry) = _store[key];

                // Expired check
                if (DateTime.UtcNow > expiry)
                {
                    _store.Remove(key);
                    return false;
                }

                // Code match check
                if (storedCode != code)
                    return false;

                // ✅ Verified — code delete karo (single use)
                _store.Remove(key);
                return true;
            }
        }

        // ── Pending registration data store ──────────────────────────
        // Verification se pehle user data temporarily save karta hai
        private readonly Dictionary<string, PendingUser> _pending = new();

        public void SavePendingUser(string email, PendingUser user)
        {
            lock (_lock)
            {
                _pending[email.ToLower()] = user;
            }
        }

        public PendingUser? GetPendingUser(string email)
        {
            lock (_lock)
            {
                _pending.TryGetValue(email.ToLower(), out var user);
                return user;
            }
        }

        public void RemovePendingUser(string email)
        {
            lock (_lock)
            {
                _pending.Remove(email.ToLower());
            }
        }
    }

    // ── Pending user ka data ──────────────────────────────────────────
    public class PendingUser
    {
        public string FullName { get; set; } = "";
        public string Email    { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
