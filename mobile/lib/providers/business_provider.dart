import 'package:flutter/foundation.dart';
import '../models/business.dart';
import '../services/business_service.dart';
import '../services/api_client.dart';

class BusinessProvider extends ChangeNotifier {
  final BusinessService _businessService;

  List<Business> _businesses = [];
  List<Business> _searchResults = [];
  List<String> _categories = [];
  bool _isLoading = false;
  String _error = '';
  bool _hasSearched = false;

  BusinessProvider(this._businessService);

  List<Business> get businesses => _businesses;
  List<Business> get searchResults => _searchResults;
  List<String> get categories => _categories;
  bool get isLoading => _isLoading;
  String get error => _error;
  bool get hasSearched => _hasSearched;

  // Fallback data for when API is not available
  static final List<Business> _fallbackBusinesses = [
    Business(
      id: 1,
      name: 'Tech Solutions India',
      memberId: 1,
      aboutBusiness:
          'Leading software development and IT consulting company providing innovative solutions for businesses.',
      address: '123 Tech Park, Electronic City',
      city: 'Bangalore',
      state: 'Karnataka',
      country: 'India',
      pincode: '560100',
      phone: '+91-80-1234-5678',
      email: 'contact@techsolutions.in',
      websiteUrl: 'https://techsolutions.in',
      photo1: 'https://example.com/photo1.jpg',
      photo2: 'https://example.com/photo2.jpg',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 180)),
    ),
    Business(
      id: 2,
      name: 'Artisan Handicrafts',
      memberId: 3,
      aboutBusiness:
          'Traditional handicrafts and handmade items showcasing the rich cultural heritage of India.',
      address: '456 Cultural Street, Old Delhi',
      city: 'Delhi',
      state: 'Delhi',
      country: 'India',
      pincode: '110006',
      phone: '+91-11-9876-5432',
      email: 'info@artisanhandicrafts.com',
      websiteUrl: 'https://artisanhandicrafts.com',
      photo1: 'https://example.com/craft1.jpg',
      fbUrl: 'https://facebook.com/artisanhandicrafts',
      instaUrl: 'https://instagram.com/artisanhandicrafts',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 90)),
    ),
    Business(
      id: 3,
      name: 'Green Energy Solutions',
      memberId: 2,
      aboutBusiness:
          'Renewable energy solutions including solar panels, wind energy systems, and energy consulting.',
      address: '789 Green Plaza, Powai',
      city: 'Mumbai',
      state: 'Maharashtra',
      country: 'India',
      pincode: '400076',
      phone: '+91-22-5555-7777',
      email: 'sales@greenenergy.in',
      websiteUrl: 'https://greenenergy.in',
      photo1: 'https://example.com/solar1.jpg',
      photo2: 'https://example.com/wind1.jpg',
      linkedInUrl: 'https://linkedin.com/company/greenenergy',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 45)),
    ),
  ];

  static final List<String> _fallbackCategories = [
    'Technology',
    'Healthcare',
    'Education',
    'Finance',
    'Real Estate',
    'Manufacturing',
    'Retail',
    'Food & Beverage',
    'Arts & Crafts',
    'Energy',
    'Transportation',
    'Construction',
    'Consulting',
    'Marketing',
    'Agriculture',
  ];

  Future<void> loadBusinesses({
    bool forceRefresh = false,
    int? memberId,
    String? city,
    String? category,
  }) async {
    if (_isLoading && !forceRefresh) return;

    _isLoading = true;
    _error = '';
    notifyListeners();

    try {
      final response = await _businessService.getBusinesses(
        memberId: memberId,
        city: city,
        category: category,
      );

      if (response.isSuccess && response.data != null) {
        _businesses = response.data!;
      } else {
        // Use fallback data if API fails
        _businesses = List.from(_fallbackBusinesses);
        if (city != null) {
          _businesses = _businesses
              .where((b) => b.city?.toLowerCase() == city.toLowerCase())
              .toList();
        }
        if (memberId != null) {
          _businesses = _businesses
              .where((b) => b.memberId == memberId)
              .toList();
        }
        _error =
            'Using offline data. ${response.error ?? 'Unable to connect to server.'}';
      }
    } catch (e) {
      _businesses = List.from(_fallbackBusinesses);
      if (city != null) {
        _businesses = _businesses
            .where((b) => b.city?.toLowerCase() == city.toLowerCase())
            .toList();
      }
      if (memberId != null) {
        _businesses = _businesses.where((b) => b.memberId == memberId).toList();
      }
      _error = 'Using offline data. Network error occurred.';
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<void> loadCategories() async {
    try {
      final response = await _businessService.getBusinessCategories();

      if (response.isSuccess && response.data != null) {
        _categories = response.data!;
      } else {
        _categories = List.from(_fallbackCategories);
      }
    } catch (e) {
      _categories = List.from(_fallbackCategories);
    }
    notifyListeners();
  }

  Future<void> searchBusinesses(
    String query, {
    String? city,
    String? category,
  }) async {
    if (query.trim().isEmpty) {
      _searchResults = [];
      _hasSearched = false;
      notifyListeners();
      return;
    }

    _isLoading = true;
    _hasSearched = true;
    notifyListeners();

    try {
      final response = await _businessService.searchBusinesses(
        query,
        city: city,
        category: category,
      );

      if (response.isSuccess && response.data != null) {
        _searchResults = response.data!;
      } else {
        // Fallback to local search
        _searchResults = _fallbackBusinesses
            .where(
              (business) =>
                  business.name.toLowerCase().contains(query.toLowerCase()) ||
                  business.aboutBusiness.toLowerCase().contains(
                    query.toLowerCase(),
                  ) ||
                  (business.city?.toLowerCase().contains(query.toLowerCase()) ??
                      false) ||
                  business.phone.toLowerCase().contains(query.toLowerCase()),
            )
            .toList();

        if (city != null) {
          _searchResults = _searchResults
              .where((b) => b.city?.toLowerCase() == city.toLowerCase())
              .toList();
        }
      }
    } catch (e) {
      // Fallback to local search
      _searchResults = _fallbackBusinesses
          .where(
            (business) =>
                business.name.toLowerCase().contains(query.toLowerCase()) ||
                business.aboutBusiness.toLowerCase().contains(
                  query.toLowerCase(),
                ) ||
                (business.city?.toLowerCase().contains(query.toLowerCase()) ??
                    false) ||
                business.phone.toLowerCase().contains(query.toLowerCase()),
          )
          .toList();

      if (city != null) {
        _searchResults = _searchResults
            .where((b) => b.city?.toLowerCase() == city.toLowerCase())
            .toList();
      }
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<Business?> getBusinessById(int id) async {
    try {
      final response = await _businessService.getBusinessById(id);

      if (response.isSuccess && response.data != null) {
        return response.data!;
      } else {
        // Fallback to local data
        return _fallbackBusinesses.firstWhere(
          (business) => business.id == id,
          orElse: () => _fallbackBusinesses.first,
        );
      }
    } catch (e) {
      // Fallback to local data
      return _fallbackBusinesses.firstWhere(
        (business) => business.id == id,
        orElse: () => _fallbackBusinesses.first,
      );
    }
  }

  List<Business> getBusinessesByMember(int memberId) {
    return _businesses
        .where((business) => business.memberId == memberId)
        .toList();
  }

  List<Business> getBusinessesByCity(String city) {
    return _businesses
        .where((business) => business.city?.toLowerCase() == city.toLowerCase())
        .toList();
  }

  Future<bool> createBusiness(Business business) async {
    try {
      final response = await _businessService.createBusiness(business);

      if (response.isSuccess && response.data != null) {
        _businesses.add(response.data!);
        notifyListeners();
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> updateBusiness(Business business) async {
    try {
      final response = await _businessService.updateBusiness(business);

      if (response.isSuccess && response.data != null) {
        final index = _businesses.indexWhere((b) => b.id == business.id);
        if (index != -1) {
          _businesses[index] = response.data!;
          notifyListeners();
        }
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> deleteBusiness(int id) async {
    try {
      final response = await _businessService.deleteBusiness(id);

      if (response.isSuccess) {
        _businesses.removeWhere((business) => business.id == id);
        notifyListeners();
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  void clearSearch() {
    _searchResults = [];
    _hasSearched = false;
    notifyListeners();
  }

  void clearError() {
    _error = '';
    notifyListeners();
  }
}
