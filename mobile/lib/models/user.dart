import 'member.dart';
import 'user_type.dart';

class User {
  final int id;
  final String name;
  final String username;
  final String phone;
  final String email;
  final int memberId;
  final int userTypeId;
  final bool isActive;
  final DateTime createdOn;
  final DateTime lastActive;
  final Member? member;
  final UserType? userType;

  const User({
    required this.id,
    required this.name,
    required this.username,
    required this.phone,
    required this.email,
    required this.memberId,
    required this.userTypeId,
    required this.isActive,
    required this.createdOn,
    required this.lastActive,
    this.member,
    this.userType,
  });

  factory User.fromJson(Map<String, dynamic> json) {
    return User(
      id: json['id'] as int,
      name: json['name'] as String,
      username: json['username'] as String,
      phone: json['phone'] as String,
      email: json['email'] as String,
      memberId: json['memberId'] as int,
      userTypeId: json['userTypeId'] as int,
      isActive: json['isActive'] as bool? ?? true,
      createdOn: DateTime.parse(json['createdOn'] as String),
      lastActive: DateTime.parse(json['lastActive'] as String),
      member: json['member'] != null ? Member.fromJson(json['member']) : null,
      userType: json['userType'] != null
          ? UserType.fromJson(json['userType'])
          : null,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'name': name,
      'username': username,
      'phone': phone,
      'email': email,
      'memberId': memberId,
      'userTypeId': userTypeId,
      'isActive': isActive,
      'createdOn': createdOn.toIso8601String(),
      'lastActive': lastActive.toIso8601String(),
      'member': member?.toJson(),
      'userType': userType?.toJson(),
    };
  }

  User copyWith({
    int? id,
    String? name,
    String? username,
    String? phone,
    String? email,
    int? memberId,
    int? userTypeId,
    bool? isActive,
    DateTime? createdOn,
    DateTime? lastActive,
    Member? member,
    UserType? userType,
  }) {
    return User(
      id: id ?? this.id,
      name: name ?? this.name,
      username: username ?? this.username,
      phone: phone ?? this.phone,
      email: email ?? this.email,
      memberId: memberId ?? this.memberId,
      userTypeId: userTypeId ?? this.userTypeId,
      isActive: isActive ?? this.isActive,
      createdOn: createdOn ?? this.createdOn,
      lastActive: lastActive ?? this.lastActive,
      member: member ?? this.member,
      userType: userType ?? this.userType,
    );
  }
}
