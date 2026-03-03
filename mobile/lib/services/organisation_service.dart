import '../models/organisation.dart';
import '../models/member.dart';
import 'api_client.dart';

class OrganisationService {
  final ApiClient _apiClient;

  OrganisationService(this._apiClient);

  Future<ApiResponse<List<Organisation>>> getOrganisations({
    String? city,
  }) async {
    try {
      final queryParams = city != null ? {'city': city} : <String, String>{};

      final response = await _apiClient.get<List<Organisation>>(
        '/organisations',
        queryParams: queryParams,
        fromJson: (json) {
          final orgsData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return orgsData
              .map(
                (orgJson) =>
                    Organisation.fromJson(orgJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch organisations: $e');
    }
  }

  Future<ApiResponse<Organisation>> getOrganisationById(int id) async {
    try {
      final response = await _apiClient.get<Organisation>(
        '/organisations/$id',
        fromJson: (json) => Organisation.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch organisation: $e');
    }
  }

  Future<ApiResponse<List<Member>>> getOrganisationMembers(
    int organisationId,
  ) async {
    try {
      final response = await _apiClient.get<List<Member>>(
        '/organisations/$organisationId/members',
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
      return ApiResponse.error('Failed to fetch organisation members: $e');
    }
  }

  Future<ApiResponse<List<Organisation>>> searchOrganisations(
    String query, {
    String? city,
  }) async {
    try {
      final queryParams = <String, String>{'q': query};
      if (city != null) queryParams['city'] = city;

      final response = await _apiClient.get<List<Organisation>>(
        '/organisations/search',
        queryParams: queryParams,
        fromJson: (json) {
          final orgsData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return orgsData
              .map(
                (orgJson) =>
                    Organisation.fromJson(orgJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to search organisations: $e');
    }
  }

  Future<ApiResponse<Organisation>> createOrganisation(
    Organisation organisation,
  ) async {
    try {
      final response = await _apiClient.post<Organisation>(
        '/organisations',
        body: organisation.toJson(),
        fromJson: (json) => Organisation.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to create organisation: $e');
    }
  }

  Future<ApiResponse<Organisation>> updateOrganisation(
    Organisation organisation,
  ) async {
    try {
      final response = await _apiClient.put<Organisation>(
        '/organisations/${organisation.id}',
        body: organisation.toJson(),
        fromJson: (json) => Organisation.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to update organisation: $e');
    }
  }

  Future<ApiResponse<void>> deleteOrganisation(int id) async {
    try {
      final response = await _apiClient.delete<void>('/organisations/$id');
      return response;
    } catch (e) {
      return ApiResponse.error('Failed to delete organisation: $e');
    }
  }
}
