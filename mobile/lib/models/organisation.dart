class Organisation {
  final int id;
  final String? registrationNumber;
  final String name;
  final String address;
  final String city;
  final String state;
  final String country;
  final String pincode;
  final String phone;
  final String email;
  final String? websiteUrl;
  final String? logo;
  final String? fbUrl;
  final String? instaUrl;
  final String? youTubeUrl;
  final bool isActive;
  final DateTime createdOn;
  final String? createdBy;

  const Organisation({
    required this.id,
    this.registrationNumber,
    required this.name,
    required this.address,
    required this.city,
    required this.state,
    required this.country,
    required this.pincode,
    required this.phone,
    required this.email,
    this.websiteUrl,
    this.logo,
    this.fbUrl,
    this.instaUrl,
    this.youTubeUrl,
    required this.isActive,
    required this.createdOn,
    this.createdBy,
  });

  factory Organisation.fromJson(Map<String, dynamic> json) {
    return Organisation(
      id: json['id'] as int,
      registrationNumber: json['registrationNumber'] as String?,
      name: json['name'] as String,
      address: json['address'] as String? ?? '',
      city: json['city'] as String? ?? '',
      state: json['state'] as String? ?? '',
      country: json['country'] as String? ?? '',
      pincode: json['pincode'] as String? ?? '',
      phone: json['phone'] as String? ?? '',
      email: json['email'] as String? ?? '',
      websiteUrl: json['websiteUrl'] as String?,
      logo: json['logo'] as String?,
      fbUrl: json['fbUrl'] as String?,
      instaUrl: json['instaUrl'] as String?,
      youTubeUrl: json['youTubeUrl'] as String?,
      isActive: json['isActive'] as bool? ?? true,
      createdOn: DateTime.parse(json['createdOn'] as String),
      createdBy: json['createdBy'] as String?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'registrationNumber': registrationNumber,
      'name': name,
      'address': address,
      'city': city,
      'state': state,
      'country': country,
      'pincode': pincode,
      'phone': phone,
      'email': email,
      'websiteUrl': websiteUrl,
      'logo': logo,
      'fbUrl': fbUrl,
      'instaUrl': instaUrl,
      'youTubeUrl': youTubeUrl,
      'isActive': isActive,
      'createdOn': createdOn.toIso8601String(),
      'createdBy': createdBy,
    };
  }

  Organisation copyWith({
    int? id,
    String? registrationNumber,
    String? name,
    String? address,
    String? city,
    String? state,
    String? country,
    String? pincode,
    String? phone,
    String? email,
    String? websiteUrl,
    String? logo,
    String? fbUrl,
    String? instaUrl,
    String? youTubeUrl,
    bool? isActive,
    DateTime? createdOn,
    String? createdBy,
  }) {
    return Organisation(
      id: id ?? this.id,
      registrationNumber: registrationNumber ?? this.registrationNumber,
      name: name ?? this.name,
      address: address ?? this.address,
      city: city ?? this.city,
      state: state ?? this.state,
      country: country ?? this.country,
      pincode: pincode ?? this.pincode,
      phone: phone ?? this.phone,
      email: email ?? this.email,
      websiteUrl: websiteUrl ?? this.websiteUrl,
      logo: logo ?? this.logo,
      fbUrl: fbUrl ?? this.fbUrl,
      instaUrl: instaUrl ?? this.instaUrl,
      youTubeUrl: youTubeUrl ?? this.youTubeUrl,
      isActive: isActive ?? this.isActive,
      createdOn: createdOn ?? this.createdOn,
      createdBy: createdBy ?? this.createdBy,
    );
  }
}
