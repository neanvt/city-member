class Event {
  final int id;
  final String title;
  final String description;
  final String? fileUrl1;
  final String? fileUrl2;
  final String? image;
  final DateTime fromDate;
  final DateTime toDate;
  final bool isActive;
  final DateTime createdOn;
  final String? createdBy;

  const Event({
    required this.id,
    required this.title,
    required this.description,
    this.fileUrl1,
    this.fileUrl2,
    this.image,
    required this.fromDate,
    required this.toDate,
    required this.isActive,
    required this.createdOn,
    this.createdBy,
  });

  factory Event.fromJson(Map<String, dynamic> json) {
    return Event(
      id: json['id'] as int,
      title: json['title'] as String,
      description: json['description'] as String,
      fileUrl1: json['fileUrl1'] as String?,
      fileUrl2: json['fileUrl2'] as String?,
      image: json['image'] as String?,
      fromDate: DateTime.parse(json['fromDate'] as String),
      toDate: DateTime.parse(json['toDate'] as String),
      isActive: json['isActive'] as bool? ?? true,
      createdOn: DateTime.parse(json['createdOn'] as String),
      createdBy: json['createdBy'] as String?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'title': title,
      'description': description,
      'fileUrl1': fileUrl1,
      'fileUrl2': fileUrl2,
      'image': image,
      'fromDate': fromDate.toIso8601String(),
      'toDate': toDate.toIso8601String(),
      'isActive': isActive,
      'createdOn': createdOn.toIso8601String(),
      'createdBy': createdBy,
    };
  }

  Event copyWith({
    int? id,
    String? title,
    String? description,
    String? fileUrl1,
    String? fileUrl2,
    String? image,
    DateTime? fromDate,
    DateTime? toDate,
    bool? isActive,
    DateTime? createdOn,
    String? createdBy,
  }) {
    return Event(
      id: id ?? this.id,
      title: title ?? this.title,
      description: description ?? this.description,
      fileUrl1: fileUrl1 ?? this.fileUrl1,
      fileUrl2: fileUrl2 ?? this.fileUrl2,
      image: image ?? this.image,
      fromDate: fromDate ?? this.fromDate,
      toDate: toDate ?? this.toDate,
      isActive: isActive ?? this.isActive,
      createdOn: createdOn ?? this.createdOn,
      createdBy: createdBy ?? this.createdBy,
    );
  }

  // Helper methods
  bool get isUpcoming => fromDate.isAfter(DateTime.now());
  bool get isActive_Event =>
      fromDate.isBefore(DateTime.now()) && toDate.isAfter(DateTime.now());
  bool get isPast => toDate.isBefore(DateTime.now());

  Duration get duration => toDate.difference(fromDate);

  String get formattedDateRange {
    final from = fromDate;
    final to = toDate;

    if (from.year == to.year && from.month == to.month && from.day == to.day) {
      return '${from.day}/${from.month}/${from.year}';
    } else {
      return '${from.day}/${from.month}/${from.year} - ${to.day}/${to.month}/${to.year}';
    }
  }
}
