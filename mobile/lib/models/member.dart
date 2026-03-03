class Member {
  final int id;
  final String firstName;
  final String? middleName;
  final String lastName;
  final String name;
  final String? gender;
  final String? spouseName;
  final String email;
  final String phone;
  final String whatsApp;
  final DateTime? dateOfBirth;
  final DateTime? dateOfMarriage;
  final DateTime? spouseDOB;
  final String? address;
  final String? city;
  final String? state;
  final String? country;
  final String? pincode;
  final String occupation;
  final String? businessName;
  final String? type;
  final String? hobby;
  final String? skill;
  final String? memberPhoto;
  final String? spousePhoto;
  final String? fbUrl;
  final String? instaUrl;
  final String? linkedInUrl;
  final String? xUrl;
  final bool isActive;
  final DateTime createdOn;
  final String? createdBy;

  const Member({
    required this.id,
    required this.firstName,
    this.middleName,
    required this.lastName,
    required this.name,
    this.gender,
    this.spouseName,
    required this.email,
    required this.phone,
    required this.whatsApp,
    this.dateOfBirth,
    this.dateOfMarriage,
    this.spouseDOB,
    this.address,
    this.city,
    this.state,
    this.country,
    this.pincode,
    required this.occupation,
    this.businessName,
    this.type,
    this.hobby,
    this.skill,
    this.memberPhoto,
    this.spousePhoto,
    this.fbUrl,
    this.instaUrl,
    this.linkedInUrl,
    this.xUrl,
    required this.isActive,
    required this.createdOn,
    this.createdBy,
  });

  factory Member.fromJson(Map<String, dynamic> json) {
    return Member(
      id: json['id'] as int,
      firstName: json['firstName'] as String,
      middleName: json['middleName'] as String?,
      lastName: json['lastName'] as String,
      name: json['name'] as String,
      gender: json['gender'] as String?,
      spouseName: json['spouseName'] as String?,
      email: json['email'] as String,
      phone: json['phone'] as String,
      whatsApp: json['whatsApp'] as String,
      dateOfBirth: json['dateOfBirth'] != null
          ? DateTime.parse(json['dateOfBirth'] as String)
          : null,
      dateOfMarriage: json['dateOfMarriage'] != null
          ? DateTime.parse(json['dateOfMarriage'] as String)
          : null,
      spouseDOB: json['spouseDOB'] != null
          ? DateTime.parse(json['spouseDOB'] as String)
          : null,
      address: json['address'] as String?,
      city: json['city'] as String?,
      state: json['state'] as String?,
      country: json['country'] as String?,
      pincode: json['pincode'] as String?,
      occupation: json['occupation'] as String,
      businessName: json['businessName'] as String?,
      type: json['type'] as String?,
      hobby: json['hobby'] as String?,
      skill: json['skill'] as String?,
      memberPhoto: json['memberPhoto'] as String?,
      spousePhoto: json['spousePhoto'] as String?,
      fbUrl: json['fbUrl'] as String?,
      instaUrl: json['instaUrl'] as String?,
      linkedInUrl: json['linkedInUrl'] as String?,
      xUrl: json['xUrl'] as String?,
      isActive: json['isActive'] as bool? ?? true,
      createdOn: DateTime.parse(json['createdOn'] as String),
      createdBy: json['createdBy'] as String?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'firstName': firstName,
      'middleName': middleName,
      'lastName': lastName,
      'name': name,
      'gender': gender,
      'spouseName': spouseName,
      'email': email,
      'phone': phone,
      'whatsApp': whatsApp,
      'dateOfBirth': dateOfBirth?.toIso8601String(),
      'dateOfMarriage': dateOfMarriage?.toIso8601String(),
      'spouseDOB': spouseDOB?.toIso8601String(),
      'address': address,
      'city': city,
      'state': state,
      'country': country,
      'pincode': pincode,
      'occupation': occupation,
      'businessName': businessName,
      'type': type,
      'hobby': hobby,
      'skill': skill,
      'memberPhoto': memberPhoto,
      'spousePhoto': spousePhoto,
      'fbUrl': fbUrl,
      'instaUrl': instaUrl,
      'linkedInUrl': linkedInUrl,
      'xUrl': xUrl,
      'isActive': isActive,
      'createdOn': createdOn.toIso8601String(),
      'createdBy': createdBy,
    };
  }

  Member copyWith({
    int? id,
    String? firstName,
    String? middleName,
    String? lastName,
    String? name,
    String? gender,
    String? spouseName,
    String? email,
    String? phone,
    String? whatsApp,
    DateTime? dateOfBirth,
    DateTime? dateOfMarriage,
    DateTime? spouseDOB,
    String? address,
    String? city,
    String? state,
    String? country,
    String? pincode,
    String? occupation,
    String? businessName,
    String? type,
    String? hobby,
    String? skill,
    String? memberPhoto,
    String? spousePhoto,
    String? fbUrl,
    String? instaUrl,
    String? linkedInUrl,
    String? xUrl,
    bool? isActive,
    DateTime? createdOn,
    String? createdBy,
  }) {
    return Member(
      id: id ?? this.id,
      firstName: firstName ?? this.firstName,
      middleName: middleName ?? this.middleName,
      lastName: lastName ?? this.lastName,
      name: name ?? this.name,
      gender: gender ?? this.gender,
      spouseName: spouseName ?? this.spouseName,
      email: email ?? this.email,
      phone: phone ?? this.phone,
      whatsApp: whatsApp ?? this.whatsApp,
      dateOfBirth: dateOfBirth ?? this.dateOfBirth,
      dateOfMarriage: dateOfMarriage ?? this.dateOfMarriage,
      spouseDOB: spouseDOB ?? this.spouseDOB,
      address: address ?? this.address,
      city: city ?? this.city,
      state: state ?? this.state,
      country: country ?? this.country,
      pincode: pincode ?? this.pincode,
      occupation: occupation ?? this.occupation,
      businessName: businessName ?? this.businessName,
      type: type ?? this.type,
      hobby: hobby ?? this.hobby,
      skill: skill ?? this.skill,
      memberPhoto: memberPhoto ?? this.memberPhoto,
      spousePhoto: spousePhoto ?? this.spousePhoto,
      fbUrl: fbUrl ?? this.fbUrl,
      instaUrl: instaUrl ?? this.instaUrl,
      linkedInUrl: linkedInUrl ?? this.linkedInUrl,
      xUrl: xUrl ?? this.xUrl,
      isActive: isActive ?? this.isActive,
      createdOn: createdOn ?? this.createdOn,
      createdBy: createdBy ?? this.createdBy,
    );
  }
}
