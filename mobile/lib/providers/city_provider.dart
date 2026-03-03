import 'package:flutter/foundation.dart';
import '../models/city.dart';
import '../services/city_service.dart';
import '../services/api_client.dart';

class CityProvider with ChangeNotifier {
  final CityService _cityService = CityService(ApiClient());

  List<City> _cities = [];
  List<City> _filteredCities = [];
  bool _isLoading = false;
  String? _error;
  City? _selectedCity;

  // Getters
  List<City> get cities => _cities;
  List<City> get filteredCities => _filteredCities;
  bool get isLoading => _isLoading;
  String? get error => _error;
  City? get selectedCity => _selectedCity;

  // Hardcoded cities as fallback (matching existing data)
  final List<Map<String, dynamic>> _fallbackCities = [
    {
      'id': 1,
      'name': 'Mathura',
      'state': 'Uttar Pradesh',
      'country': 'India',
      'sequence': 1,
      'description': 'City of Lord Krishna',
      'isActive': true,
      'createdOn': DateTime.now().toIso8601String(),
    },
    {
      'id': 2,
      'name': 'Agra',
      'state': 'Uttar Pradesh',
      'country': 'India',
      'sequence': 2,
      'description': 'Home of Taj Mahal',
      'isActive': true,
      'createdOn': DateTime.now().toIso8601String(),
    },
    {
      'id': 3,
      'name': 'Aligarh',
      'state': 'Uttar Pradesh',
      'country': 'India',
      'sequence': 3,
      'description': 'Lock City of India',
      'isActive': true,
      'createdOn': DateTime.now().toIso8601String(),
    },
    {
      'id': 4,
      'name': 'Noida',
      'state': 'Uttar Pradesh',
      'country': 'India',
      'sequence': 4,
      'description': 'IT Hub of North India',
      'isActive': true,
      'createdOn': DateTime.now().toIso8601String(),
    },
  ];

  Future<void> loadCities() async {
    _setLoading(true);
    _clearError();

    try {
      final response = await _cityService.getCities();

      if (response.isSuccess && response.data != null) {
        _cities = response.data!;
        _filteredCities = List.from(_cities);
      } else {
        // Use fallback data if API fails
        _cities = _fallbackCities
            .map((cityData) => City.fromJson(cityData))
            .toList();
        _filteredCities = List.from(_cities);
        _setError('Using offline data: ${response.error ?? 'API unavailable'}');
      }
    } catch (e) {
      // Use fallback data on error
      _cities = _fallbackCities
          .map((cityData) => City.fromJson(cityData))
          .toList();
      _filteredCities = List.from(_cities);
      _setError('Using offline data: Failed to connect to server');
    } finally {
      _setLoading(false);
    }
  }

  void searchCities(String query) {
    if (query.isEmpty) {
      _filteredCities = List.from(_cities);
    } else {
      _filteredCities = _cities
          .where(
            (city) =>
                city.name.toLowerCase().contains(query.toLowerCase()) ||
                city.description.toLowerCase().contains(query.toLowerCase()),
          )
          .toList();
    }
    notifyListeners();
  }

  void selectCity(City city) {
    _selectedCity = city;
    notifyListeners();
  }

  void clearSelection() {
    _selectedCity = null;
    notifyListeners();
  }

  int getOrganizationCount(String cityName) {
    // Return hardcoded counts for demo - in real app this would come from API
    switch (cityName.toLowerCase()) {
      case 'mathura':
        return 6;
      case 'agra':
        return 8;
      case 'aligarh':
        return 4;
      case 'noida':
        return 12;
      default:
        return 0;
    }
  }

  void _setLoading(bool loading) {
    if (_isLoading != loading) {
      _isLoading = loading;
      notifyListeners();
    }
  }

  void _setError(String? error) {
    if (_error != error) {
      _error = error;
      notifyListeners();
    }
  }

  void _clearError() {
    if (_error != null) {
      _error = null;
      notifyListeners();
    }
  }

  void clearError() {
    _clearError();
  }
}
