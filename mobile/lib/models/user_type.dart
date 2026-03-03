class UserType {
  final int id;
  final String name;
  final String description;
  final bool isActive;
  final DateTime createdOn;

  const UserType({
    required this.id,
    required this.name,
    required this.description,
    required this.isActive,
    required this.createdOn,
  });

  factory UserType.fromJson(Map<String, dynamic> json) {
    return UserType(
      id: json['id'] as int,
      name: json['name'] as String,
      description: json['description'] as String,
      isActive: json['isActive'] as bool? ?? true,
      createdOn: DateTime.parse(json['createdOn'] as String),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'name': name,
      'description': description,
      'isActive': isActive,
      'createdOn': createdOn.toIso8601String(),
    };
  }

  UserType copyWith({
    int? id,
    String? name,
    String? description,
    bool? isActive,
    DateTime? createdOn,
  }) {
    return UserType(
      id: id ?? this.id,
      name: name ?? this.name,
      description: description ?? this.description,
      isActive: isActive ?? this.isActive,
      createdOn: createdOn ?? this.createdOn,
    );
  }
}
