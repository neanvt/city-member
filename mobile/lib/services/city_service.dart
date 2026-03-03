import '../models/city.dart';
import 'api_client.dart';

class CityService {
  final ApiClient _apiClient;

  CityService(this._apiClient);

  Future<ApiResponse<List<City>>> getCities() async {
    try {
      final response = await _apiClient.get<List<City>>(
        '/cities',
        fromJson: (json) {
          final citiesData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return citiesData
              .map(
                (cityJson) => City.fromJson(cityJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch cities: $e');
    }
  }

  Future<ApiResponse<City>> getCityById(int id) async {
    try {
      final response = await _apiClient.get<City>(
        '/cities/$id',
        fromJson: (json) => City.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch city: $e');
    }
  }

  Future<ApiResponse<List<City>>> getCitiesByState(String state) async {
    try {
      final response = await _apiClient.get<List<City>>(
        '/cities',
        queryParams: {'state': state},
        fromJson: (json) {
          final citiesData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return citiesData
              .map(
                (cityJson) => City.fromJson(cityJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch cities by state: $e');
    }
  }

  Future<ApiResponse<List<City>>> searchCities(String query) async {
    try {
      final response = await _apiClient.get<List<City>>(
        '/cities/search',
        queryParams: {'q': query},
        fromJson: (json) {
          final citiesData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return citiesData
              .map(
                (cityJson) => City.fromJson(cityJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to search cities: $e');
    }
  }
}
