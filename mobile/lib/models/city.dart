class City {
  final int id;
  final String name;
  final String state;
  final String country;
  final int sequence;
  final String description;
  final bool isActive;
  final DateTime createdOn;
  final String? createdBy;

  const City({
    required this.id,
    required this.name,
    required this.state,
    required this.country,
    required this.sequence,
    required this.description,
    required this.isActive,
    required this.createdOn,
    this.createdBy,
  });

  factory City.fromJson(Map<String, dynamic> json) {
    return City(
      id: json['id'] as int,
      name: json['name'] as String,
      state: json['state'] as String,
      country: json['country'] as String,
      sequence: json['sequence'] as int? ?? 0,
      description: json['description'] as String? ?? '',
      isActive: json['isActive'] as bool? ?? true,
      createdOn: DateTime.parse(json['createdOn'] as String),
      createdBy: json['createdBy'] as String?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'name': name,
      'state': state,
      'country': country,
      'sequence': sequence,
      'description': description,
      'isActive': isActive,
      'createdOn': createdOn.toIso8601String(),
      'createdBy': createdBy,
    };
  }

  City copyWith({
    int? id,
    String? name,
    String? state,
    String? country,
    int? sequence,
    String? description,
    bool? isActive,
    DateTime? createdOn,
    String? createdBy,
  }) {
    return City(
      id: id ?? this.id,
      name: name ?? this.name,
      state: state ?? this.state,
      country: country ?? this.country,
      sequence: sequence ?? this.sequence,
      description: description ?? this.description,
      isActive: isActive ?? this.isActive,
      createdOn: createdOn ?? this.createdOn,
      createdBy: createdBy ?? this.createdBy,
    );
  }
}
