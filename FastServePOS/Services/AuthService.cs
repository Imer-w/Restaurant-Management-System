using System;
using FastServePOS.Helpers;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Services
{
    public sealed class AuthService
    {
        private readonly AuthRepository _authRepository;

        public AuthService(AuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public UserSession LoginWithPassword(string username, string password)
        {
            var storedHash = _authRepository.GetPasswordHash(username);
            if (string.IsNullOrWhiteSpace(storedHash) || !SecurityHelper.VerifyPassword(password, storedHash))
            {
                return null;
            }

            var session = _authRepository.LoginByUsername(username);
            AppSession.Current = session;
            if (session != null)
            {
                AppLogger.Log("Login", "User logged in with username/password: " + username);
            }

            return session;
        }

        public UserSession LoginWithPin(string username, string pin)
        {
            var storedHash = _authRepository.GetPinHash(username);
            if (string.IsNullOrWhiteSpace(storedHash) || !SecurityHelper.VerifyPassword(pin, storedHash))
            {
                return null;
            }

            var session = _authRepository.LoginByUsername(username);
            AppSession.Current = session;
            if (session != null)
            {
                AppLogger.Log("Login", "User logged in with PIN: " + username);
            }

            return session;
        }

        public UserSession LoginWithRfid(string rfidCardId)
        {
            var session = _authRepository.LoginByRfid(rfidCardId);
            AppSession.Current = session;
            if (session != null)
            {
                AppLogger.Log("Login", "User logged in with RFID");
            }

            return session;
        }
    }
}
