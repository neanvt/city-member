import '../user.dart';
import '../organisation.dart';

class LoginResponse {
  final String token;
  final String refreshToken;
  final DateTime expiresAt;
  final User user;
  final List<Organisation> organizations;

  const LoginResponse({
    required this.token,
    required this.refreshToken,
    required this.expiresAt,
    required this.user,
    required this.organizations,
  });

  factory LoginResponse.fromJson(Map<String, dynamic> json) {
    return LoginResponse(
      token: json['token'] as String,
      refreshToken: json['refreshToken'] as String,
      expiresAt: DateTime.parse(json['expiresAt'] as String),
      user: User.fromJson(json['user'] as Map<String, dynamic>),
      organizations: (json['organizations'] as List<dynamic>)
          .map((org) => Organisation.fromJson(org as Map<String, dynamic>))
          .toList(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'token': token,
      'refreshToken': refreshToken,
      'expiresAt': expiresAt.toIso8601String(),
      'user': user.toJson(),
      'organizations': organizations.map((org) => org.toJson()).toList(),
    };
  }

  LoginResponse copyWith({
    String? token,
    String? refreshToken,
    DateTime? expiresAt,
    User? user,
    List<Organisation>? organizations,
  }) {
    return LoginResponse(
      token: token ?? this.token,
      refreshToken: refreshToken ?? this.refreshToken,
      expiresAt: expiresAt ?? this.expiresAt,
      user: user ?? this.user,
      organizations: organizations ?? this.organizations,
    );
  }
}
