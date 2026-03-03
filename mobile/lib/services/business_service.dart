import '../models/business.dart';
import 'api_client.dart';

class BusinessService {
  final ApiClient _apiClient;

  BusinessService(this._apiClient);

  Future<ApiResponse<List<Business>>> getBusinesses({
    int? memberId,
    String? city,
    String? category,
  }) async {
    try {
      final queryParams = <String, String>{};
      if (memberId != null) queryParams['memberId'] = memberId.toString();
      if (city != null) queryParams['city'] = city;
      if (category != null) queryParams['category'] = category;

      final response = await _apiClient.get<List<Business>>(
        '/businesses',
        queryParams: queryParams.isNotEmpty ? queryParams : null,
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
      return ApiResponse.error('Failed to fetch businesses: $e');
    }
  }

  Future<ApiResponse<Business>> getBusinessById(int id) async {
    try {
      final response = await _apiClient.get<Business>(
        '/businesses/$id',
        fromJson: (json) => Business.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch business: $e');
    }
  }

  Future<ApiResponse<List<Business>>> searchBusinesses(
    String query, {
    String? city,
    String? category,
  }) async {
    try {
      final queryParams = <String, String>{'q': query};
      if (city != null) queryParams['city'] = city;
      if (category != null) queryParams['category'] = category;

      final response = await _apiClient.get<List<Business>>(
        '/businesses/search',
        queryParams: queryParams,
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
      return ApiResponse.error('Failed to search businesses: $e');
    }
  }

  Future<ApiResponse<List<String>>> getBusinessCategories() async {
    try {
      final response = await _apiClient.get<List<String>>(
        '/businesses/categories',
        fromJson: (json) {
          final categoriesData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return categoriesData.map((category) => category.toString()).toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch business categories: $e');
    }
  }

  Future<ApiResponse<Business>> createBusiness(Business business) async {
    try {
      final response = await _apiClient.post<Business>(
        '/businesses',
        body: business.toJson(),
        fromJson: (json) => Business.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to create business: $e');
    }
  }

  Future<ApiResponse<Business>> updateBusiness(Business business) async {
    try {
      final response = await _apiClient.put<Business>(
        '/businesses/${business.id}',
        body: business.toJson(),
        fromJson: (json) => Business.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to update business: $e');
    }
  }

  Future<ApiResponse<void>> deleteBusiness(int id) async {
    try {
      final response = await _apiClient.delete<void>('/businesses/$id');
      return response;
    } catch (e) {
      return ApiResponse.error('Failed to delete business: $e');
    }
  }
}
