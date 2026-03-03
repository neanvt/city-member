import '../models/member.dart';
import '../models/business.dart';
import 'api_client.dart';

class MemberService {
  final ApiClient _apiClient;

  MemberService(this._apiClient);

  Future<ApiResponse<List<Member>>> getMembers({
    int? organisationId,
    String? city,
  }) async {
    try {
      final queryParams = <String, String>{};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();
      if (city != null) queryParams['city'] = city;

      final response = await _apiClient.get<List<Member>>(
        '/members',
        queryParams: queryParams.isNotEmpty ? queryParams : null,
        fromJson: (json) {
          final membersData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return membersData
              .map(
                (memberJson) =>
                    Member.fromJson(memberJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch members: $e');
    }
  }

  Future<ApiResponse<Member>> getMemberById(int id) async {
    try {
      final response = await _apiClient.get<Member>(
        '/members/$id',
        fromJson: (json) => Member.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch member: $e');
    }
  }

  Future<ApiResponse<List<Business>>> getMemberBusinesses(int memberId) async {
    try {
      final response = await _apiClient.get<List<Business>>(
        '/members/$memberId/businesses',
        fromJson: (json) {
          final businessesData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return businessesData
              .map(
                (businessJson) =>
                    Business.fromJson(businessJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch member businesses: $e');
    }
  }

  Future<ApiResponse<List<Member>>> searchMembers(
    String query, {
    int? organisationId,
    String? city,
  }) async {
    try {
      final queryParams = <String, String>{'q': query};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();
      if (city != null) queryParams['city'] = city;

      final response = await _apiClient.get<List<Member>>(
        '/members/search',
        queryParams: queryParams,
        fromJson: (json) {
          final membersData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return membersData
              .map(
                (memberJson) =>
                    Member.fromJson(memberJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to search members: $e');
    }
  }

  Future<ApiResponse<Member>> createMember(Member member) async {
    try {
      final response = await _apiClient.post<Member>(
        '/members',
        body: member.toJson(),
        fromJson: (json) => Member.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to create member: $e');
    }
  }

  Future<ApiResponse<Member>> updateMember(Member member) async {
    try {
      final response = await _apiClient.put<Member>(
        '/members/${member.id}',
        body: member.toJson(),
        fromJson: (json) => Member.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to update member: $e');
    }
  }

  Future<ApiResponse<void>> deleteMember(int id) async {
    try {
      final response = await _apiClient.delete<void>('/members/$id');
      return response;
    } catch (e) {
      return ApiResponse.error('Failed to delete member: $e');
    }
  }

  // Birthday and Anniversary methods
  Future<ApiResponse<List<Member>>> getTodayBirthdays({
    int? organisationId,
  }) async {
    try {
      final queryParams = <String, String>{};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();

      final response = await _apiClient.get<List<Member>>(
        '/members/birthdays/today',
        queryParams: queryParams.isNotEmpty ? queryParams : null,
        fromJson: (json) {
          final membersData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return membersData
              .map(
                (memberJson) =>
                    Member.fromJson(memberJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch today\'s birthdays: $e');
    }
  }

  Future<ApiResponse<List<Member>>> getTodayAnniversaries({
    int? organisationId,
  }) async {
    try {
      final queryParams = <String, String>{};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();

      final response = await _apiClient.get<List<Member>>(
        '/members/anniversaries/today',
        queryParams: queryParams.isNotEmpty ? queryParams : null,
        fromJson: (json) {
          final membersData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return membersData
              .map(
                (memberJson) =>
                    Member.fromJson(memberJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch today\'s anniversaries: $e');
    }
  }
}
