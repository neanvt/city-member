import 'package:flutter/foundation.dart';
import '../models/auth/login_request.dart';
import '../models/auth/login_response.dart';
import '../models/user.dart';
import '../models/organisation.dart';
import '../services/auth_service.dart';

class AuthProvider with ChangeNotifier {
  final AuthService _authService;

  User? _currentUser;
  List<Organisation> _organizations = [];
  bool _isLoading = false;
  String? _error;
  bool _isInitialized = false;

  AuthProvider(this._authService) {
    _initializeAuth();
  }

  // Getters
  User? get currentUser => _currentUser;
  List<Organisation> get organizations => _organizations;
  bool get isAuthenticated => _currentUser != null;
  bool get isLoading => _isLoading;
  String? get error => _error;
  bool get isInitialized => _isInitialized;

  Future<void> _initializeAuth() async {
    _setLoading(true);

    try {
      final hasStoredAuth = await _authService.loadStoredAuth();
      if (hasStoredAuth) {
        _currentUser = _authService.currentUser;
        _organizations = _authService.organizations;
      }
    } catch (e) {
      _setError('Failed to load stored authentication: $e');
    } finally {
      _isInitialized = true;
      _setLoading(false);
    }
  }

  Future<bool> login(String username, String password) async {
    _setLoading(true);
    _clearError();

    try {
      final request = LoginRequest(username: username, password: password);
      final response = await _authService.login(request);

      if (response.isSuccess && response.data != null) {
        _currentUser = response.data!.user;
        _organizations = response.data!.organizations;
        _setLoading(false);
        return true;
      } else {
        _setError(response.error ?? 'Login failed');
        _setLoading(false);
        return false;
      }
    } catch (e) {
      _setError('Login failed: $e');
      _setLoading(false);
      return false;
    }
  }

  Future<bool> loginWithOtp(String whatsappNumber, String otpCode) async {
    _setLoading(true);
    _clearError();

    try {
      final response = await _authService.loginWithOtp(whatsappNumber, otpCode);

      if (response.isSuccess && response.data != null) {
        _currentUser = response.data!.user;
        _organizations = response.data!.organizations;
        _setLoading(false);
        return true;
      } else {
        _setError(response.error ?? 'OTP login failed');
        _setLoading(false);
        return false;
      }
    } catch (e) {
      _setError('OTP login failed: $e');
      _setLoading(false);
      return false;
    }
  }

  Future<bool> requestOtp(String whatsappNumber) async {
    _setLoading(true);
    _clearError();

    try {
      final response = await _authService.requestOtp(whatsappNumber);

      if (response.isSuccess) {
        _setLoading(false);
        return true;
      } else {
        _setError(response.error ?? 'Failed to send OTP');
        _setLoading(false);
        return false;
      }
    } catch (e) {
      _setError('Failed to send OTP: $e');
      _setLoading(false);
      return false;
    }
  }

  Future<void> logout() async {
    _setLoading(true);

    try {
      await _authService.logout();
      _currentUser = null;
      _organizations = [];
    } catch (e) {
      _setError('Logout failed: $e');
    } finally {
      _setLoading(false);
    }
  }

  Future<bool> refreshToken() async {
    try {
      final response = await _authService.refreshToken();

      if (response.isSuccess && response.data != null) {
        _currentUser = response.data!.user;
        _organizations = response.data!.organizations;
        notifyListeners();
        return true;
      } else {
        // If refresh fails, logout
        await logout();
        return false;
      }
    } catch (e) {
      await logout();
      return false;
    }
  }

  void _setLoading(bool loading) {
    if (_isLoading != loading) {
      _isLoading = loading;
      notifyListeners();
    }
  }

  void _setError(String? error) {
    if (_error != error) {
      _error = error;
      notifyListeners();
    }
  }

  void _clearError() {
    if (_error != null) {
      _error = null;
      notifyListeners();
    }
  }

  void clearError() {
    _clearError();
  }
}
