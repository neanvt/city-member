import 'dart:convert';
import 'package:shared_preferences/shared_preferences.dart';
import '../models/auth/login_request.dart';
import '../models/auth/login_response.dart';
import '../models/user.dart';
import '../models/organisation.dart';
import 'api_client.dart';

class AuthService {
  static const String _tokenKey = 'auth_token';
  static const String _refreshTokenKey = 'refresh_token';
  static const String _userKey = 'user_data';
  static const String _organizationsKey = 'organizations_data';

  final ApiClient _apiClient;

  AuthService(this._apiClient);

  User? _currentUser;
  List<Organisation> _organizations = [];

  User? get currentUser => _currentUser;
  List<Organisation> get organizations => _organizations;
  bool get isAuthenticated => _currentUser != null;

  Future<ApiResponse<LoginResponse>> login(LoginRequest request) async {
    try {
      final response = await _apiClient.post<LoginResponse>(
        '/auth/login',
        body: request.toJson(),
        fromJson: (json) => LoginResponse.fromJson(json),
      );

      if (response.isSuccess && response.data != null) {
        final loginResponse = response.data!;
        await _storeAuthData(loginResponse);
        _apiClient.setAuthToken(loginResponse.token);
        _currentUser = loginResponse.user;
        _organizations = loginResponse.organizations;
      }

      return response;
    } catch (e) {
      return ApiResponse.error('Login failed: $e');
    }
  }

  Future<ApiResponse<LoginResponse>> loginWithOtp(
    String whatsappNumber,
    String otpCode,
  ) async {
    try {
      final response = await _apiClient.post<LoginResponse>(
        '/auth/verify-otp',
        body: {'whatsAppNumber': whatsappNumber, 'otpCode': otpCode},
        fromJson: (json) => LoginResponse.fromJson(json),
      );

      if (response.isSuccess && response.data != null) {
        final loginResponse = response.data!;
        await _storeAuthData(loginResponse);
        _apiClient.setAuthToken(loginResponse.token);
        _currentUser = loginResponse.user;
        _organizations = loginResponse.organizations;
      }

      return response;
    } catch (e) {
      return ApiResponse.error('OTP login failed: $e');
    }
  }

  Future<ApiResponse<Map<String, dynamic>>> requestOtp(
    String whatsappNumber,
  ) async {
    try {
      final response = await _apiClient.post<Map<String, dynamic>>(
        '/auth/request-otp',
        body: {'whatsAppNumber': whatsappNumber},
      );

      return response;
    } catch (e) {
      return ApiResponse.error('OTP request failed: $e');
    }
  }

  Future<void> logout() async {
    try {
      final prefs = await SharedPreferences.getInstance();
      await prefs.remove(_tokenKey);
      await prefs.remove(_refreshTokenKey);
      await prefs.remove(_userKey);
      await prefs.remove(_organizationsKey);

      _apiClient.setAuthToken(null);
      _currentUser = null;
      _organizations = [];
    } catch (e) {
      // Handle logout error silently, we still want to clear local data
      _apiClient.setAuthToken(null);
      _currentUser = null;
      _organizations = [];
    }
  }

  Future<bool> loadStoredAuth() async {
    try {
      final prefs = await SharedPreferences.getInstance();
      final token = prefs.getString(_tokenKey);
      final userData = prefs.getString(_userKey);
      final organizationsData = prefs.getString(_organizationsKey);

      if (token != null && userData != null) {
        _apiClient.setAuthToken(token);

        // Parse stored user data
        final userJson = json.decode(userData) as Map<String, dynamic>;
        _currentUser = User.fromJson(userJson);

        // Parse stored organizations data
        if (organizationsData != null) {
          final orgsList = json.decode(organizationsData) as List<dynamic>;
          _organizations = orgsList
              .map((org) => Organisation.fromJson(org as Map<String, dynamic>))
              .toList();
        }

        return true;
      }

      return false;
    } catch (e) {
      return false;
    }
  }

  Future<void> _storeAuthData(LoginResponse response) async {
    try {
      final prefs = await SharedPreferences.getInstance();

      await prefs.setString(_tokenKey, response.token);
      await prefs.setString(_refreshTokenKey, response.refreshToken);
      await prefs.setString(_userKey, json.encode(response.user.toJson()));
      await prefs.setString(
        _organizationsKey,
        json.encode(response.organizations.map((org) => org.toJson()).toList()),
      );
    } catch (e) {
      // Handle storage error
      throw Exception('Failed to store auth data: $e');
    }
  }

  Future<ApiResponse<LoginResponse>> refreshToken() async {
    try {
      final prefs = await SharedPreferences.getInstance();
      final refreshToken = prefs.getString(_refreshTokenKey);

      if (refreshToken == null) {
        return ApiResponse.error('No refresh token available');
      }

      final response = await _apiClient.post<LoginResponse>(
        '/auth/refresh',
        body: {'refreshToken': refreshToken},
        fromJson: (json) => LoginResponse.fromJson(json),
      );

      if (response.isSuccess && response.data != null) {
        final loginResponse = response.data!;
        await _storeAuthData(loginResponse);
        _apiClient.setAuthToken(loginResponse.token);
        _currentUser = loginResponse.user;
        _organizations = loginResponse.organizations;
      }

      return response;
    } catch (e) {
      return ApiResponse.error('Token refresh failed: $e');
    }
  }
}
