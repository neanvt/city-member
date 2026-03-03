class Business {
  final int id;
  final String name;
  final int memberId;
  final String aboutBusiness;
  final String? address;
  final String? city;
  final String? pincode;
  final String? state;
  final String? country;
  final String phone;
  final String? email;
  final String? websiteUrl;
  final String? fbUrl;
  final String? instaUrl;
  final String? linkedInUrl;
  final String? xUrl;
  final String? youTubeUrl;
  final String? logo;
  final String? photo1;
  final String? photo2;
  final String? photo3;
  final String? photo4;
  final String? photo5;
  final bool isActive;
  final DateTime createdOn;
  final String? createdBy;

  const Business({
    required this.id,
    required this.name,
    required this.memberId,
    required this.aboutBusiness,
    this.address,
    this.city,
    this.pincode,
    this.state,
    this.country,
    required this.phone,
    this.email,
    this.websiteUrl,
    this.fbUrl,
    this.instaUrl,
    this.linkedInUrl,
    this.xUrl,
    this.youTubeUrl,
    this.logo,
    this.photo1,
    this.photo2,
    this.photo3,
    this.photo4,
    this.photo5,
    required this.isActive,
    required this.createdOn,
    this.createdBy,
  });

  factory Business.fromJson(Map<String, dynamic> json) {
    return Business(
      id: json['id'] as int,
      name: json['name'] as String,
      memberId: json['memberId'] as int,
      aboutBusiness: json['aboutBusiness'] as String,
      address: json['address'] as String?,
      city: json['city'] as String?,
      pincode: json['pincode'] as String?,
      state: json['state'] as String?,
      country: json['country'] as String?,
      phone: json['phone'] as String,
      email: json['email'] as String?,
      websiteUrl: json['websiteUrl'] as String?,
      fbUrl: json['fbUrl'] as String?,
      instaUrl: json['instaUrl'] as String?,
      linkedInUrl: json['linkedInUrl'] as String?,
      xUrl: json['xUrl'] as String?,
      youTubeUrl: json['youTubeUrl'] as String?,
      logo: json['logo'] as String?,
      photo1: json['photo1'] as String?,
      photo2: json['photo2'] as String?,
      photo3: json['photo3'] as String?,
      photo4: json['photo4'] as String?,
      photo5: json['photo5'] as String?,
      isActive: json['isActive'] as bool? ?? true,
      createdOn: DateTime.parse(json['createdOn'] as String),
      createdBy: json['createdBy'] as String?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'name': name,
      'memberId': memberId,
      'aboutBusiness': aboutBusiness,
      'address': address,
      'city': city,
      'pincode': pincode,
      'state': state,
      'country': country,
      'phone': phone,
      'email': email,
      'websiteUrl': websiteUrl,
      'fbUrl': fbUrl,
      'instaUrl': instaUrl,
      'linkedInUrl': linkedInUrl,
      'xUrl': xUrl,
      'youTubeUrl': youTubeUrl,
      'logo': logo,
      'photo1': photo1,
      'photo2': photo2,
      'photo3': photo3,
      'photo4': photo4,
      'photo5': photo5,
      'isActive': isActive,
      'createdOn': createdOn.toIso8601String(),
      'createdBy': createdBy,
    };
  }

  Business copyWith({
    int? id,
    String? name,
    int? memberId,
    String? aboutBusiness,
    String? address,
    String? city,
    String? pincode,
    String? state,
    String? country,
    String? phone,
    String? email,
    String? websiteUrl,
    String? fbUrl,
    String? instaUrl,
    String? linkedInUrl,
    String? xUrl,
    String? youTubeUrl,
    String? logo,
    String? photo1,
    String? photo2,
    String? photo3,
    String? photo4,
    String? photo5,
    bool? isActive,
    DateTime? createdOn,
    String? createdBy,
  }) {
    return Business(
      id: id ?? this.id,
      name: name ?? this.name,
      memberId: memberId ?? this.memberId,
      aboutBusiness: aboutBusiness ?? this.aboutBusiness,
      address: address ?? this.address,
      city: city ?? this.city,
      pincode: pincode ?? this.pincode,
      state: state ?? this.state,
      country: country ?? this.country,
      phone: phone ?? this.phone,
      email: email ?? this.email,
      websiteUrl: websiteUrl ?? this.websiteUrl,
      fbUrl: fbUrl ?? this.fbUrl,
      instaUrl: instaUrl ?? this.instaUrl,
      linkedInUrl: linkedInUrl ?? this.linkedInUrl,
      xUrl: xUrl ?? this.xUrl,
      youTubeUrl: youTubeUrl ?? this.youTubeUrl,
      logo: logo ?? this.logo,
      photo1: photo1 ?? this.photo1,
      photo2: photo2 ?? this.photo2,
      photo3: photo3 ?? this.photo3,
      photo4: photo4 ?? this.photo4,
      photo5: photo5 ?? this.photo5,
      isActive: isActive ?? this.isActive,
      createdOn: createdOn ?? this.createdOn,
      createdBy: createdBy ?? this.createdBy,
    );
  }

  // Helper methods
  List<String> get photos {
    final List<String> photoList = [];
    if (photo1 != null && photo1!.isNotEmpty) photoList.add(photo1!);
    if (photo2 != null && photo2!.isNotEmpty) photoList.add(photo2!);
    if (photo3 != null && photo3!.isNotEmpty) photoList.add(photo3!);
    if (photo4 != null && photo4!.isNotEmpty) photoList.add(photo4!);
    if (photo5 != null && photo5!.isNotEmpty) photoList.add(photo5!);
    return photoList;
  }

  String get fullAddress {
    final parts = <String>[];
    if (address != null && address!.isNotEmpty) parts.add(address!);
    if (city != null && city!.isNotEmpty) parts.add(city!);
    if (state != null && state!.isNotEmpty) parts.add(state!);
    if (pincode != null && pincode!.isNotEmpty) parts.add(pincode!);
    if (country != null && country!.isNotEmpty) parts.add(country!);
    return parts.join(', ');
  }

  bool get hasWebsite => websiteUrl != null && websiteUrl!.isNotEmpty;
  bool get hasEmail => email != null && email!.isNotEmpty;
  bool get hasSocialMedia =>
      (fbUrl?.isNotEmpty ?? false) ||
      (instaUrl?.isNotEmpty ?? false) ||
      (linkedInUrl?.isNotEmpty ?? false) ||
      (xUrl?.isNotEmpty ?? false) ||
      (youTubeUrl?.isNotEmpty ?? false);
}
