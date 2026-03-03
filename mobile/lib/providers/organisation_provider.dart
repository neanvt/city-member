import 'package:flutter/foundation.dart';
import '../models/organisation.dart';
import '../services/organisation_service.dart';
import '../services/api_client.dart';

class OrganisationProvider extends ChangeNotifier {
  final OrganisationService _organisationService;

  List<Organisation> _organisations = [];
  List<Organisation> _searchResults = [];
  bool _isLoading = false;
  String _error = '';
  bool _hasSearched = false;

  OrganisationProvider(this._organisationService);

  List<Organisation> get organisations => _organisations;
  List<Organisation> get searchResults => _searchResults;
  bool get isLoading => _isLoading;
  String get error => _error;
  bool get hasSearched => _hasSearched;

  // Fallback data for when API is not available
  static final List<Organisation> _fallbackOrganisations = [
    Organisation(
      id: 1,
      name: 'Business Chamber of Commerce',
      address: '123 Business District, City Center',
      city: 'Mumbai',
      state: 'Maharashtra',
      country: 'India',
      pincode: '400001',
      phone: '+91-22-1234-5678',
      email: 'info@businesschamber.org',
      websiteUrl: 'https://businesschamber.org',
      fbUrl: 'https://facebook.com/businesschamber',
      instaUrl: 'https://instagram.com/businesschamber',
      youTubeUrl: 'https://youtube.com/businesschamber',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 365)),
    ),
    Organisation(
      id: 2,
      name: 'Tech Entrepreneurs Network',
      address: '456 Innovation Hub, Tech Park',
      city: 'Bangalore',
      state: 'Karnataka',
      country: 'India',
      pincode: '560001',
      phone: '+91-80-9876-5432',
      email: 'contact@techentrepreneurs.net',
      websiteUrl: 'https://techentrepreneurs.net',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 200)),
    ),
    Organisation(
      id: 3,
      name: 'Local Artisans Guild',
      address: '789 Art District, Cultural Quarter',
      city: 'Delhi',
      state: 'Delhi',
      country: 'India',
      pincode: '110001',
      phone: '+91-11-5555-6666',
      email: 'guild@localartisans.org',
      websiteUrl: 'https://localartisans.org',
      fbUrl: 'https://facebook.com/localartisans',
      instaUrl: 'https://instagram.com/localartisans',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 150)),
    ),
  ];

  Future<void> loadOrganisations({bool forceRefresh = false}) async {
    if (_isLoading && !forceRefresh) return;

    _isLoading = true;
    _error = '';
    notifyListeners();

    try {
      final response = await _organisationService.getOrganisations();

      if (response.isSuccess && response.data != null) {
        _organisations = response.data!;
      } else {
        // Use fallback data if API fails
        _organisations = List.from(_fallbackOrganisations);
        _error =
            'Using offline data. ${response.error ?? 'Unable to connect to server.'}';
      }
    } catch (e) {
      _organisations = List.from(_fallbackOrganisations);
      _error = 'Using offline data. Network error occurred.';
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<void> searchOrganisations(String query) async {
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
      final response = await _organisationService.searchOrganisations(query);

      if (response.isSuccess && response.data != null) {
        _searchResults = response.data!;
      } else {
        // Fallback to local search
        _searchResults = _fallbackOrganisations
            .where(
              (org) =>
                  org.name.toLowerCase().contains(query.toLowerCase()) ||
                  org.email.toLowerCase().contains(query.toLowerCase()) ||
                  org.address.toLowerCase().contains(query.toLowerCase()) ||
                  org.city.toLowerCase().contains(query.toLowerCase()),
            )
            .toList();
      }
    } catch (e) {
      // Fallback to local search
      _searchResults = _fallbackOrganisations
          .where(
            (org) =>
                org.name.toLowerCase().contains(query.toLowerCase()) ||
                org.email.toLowerCase().contains(query.toLowerCase()) ||
                org.address.toLowerCase().contains(query.toLowerCase()) ||
                org.city.toLowerCase().contains(query.toLowerCase()),
          )
          .toList();
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<Organisation?> getOrganisationById(int id) async {
    try {
      final response = await _organisationService.getOrganisationById(id);

      if (response.isSuccess && response.data != null) {
        return response.data!;
      } else {
        // Fallback to local data
        return _fallbackOrganisations.firstWhere(
          (org) => org.id == id,
          orElse: () => _fallbackOrganisations.first,
        );
      }
    } catch (e) {
      // Fallback to local data
      return _fallbackOrganisations.firstWhere(
        (org) => org.id == id,
        orElse: () => _fallbackOrganisations.first,
      );
    }
  }

  Future<bool> createOrganisation(Organisation organisation) async {
    try {
      final response = await _organisationService.createOrganisation(
        organisation,
      );

      if (response.isSuccess && response.data != null) {
        _organisations.add(response.data!);
        notifyListeners();
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> updateOrganisation(Organisation organisation) async {
    try {
      final response = await _organisationService.updateOrganisation(
        organisation,
      );

      if (response.isSuccess && response.data != null) {
        final index = _organisations.indexWhere(
          (org) => org.id == organisation.id,
        );
        if (index != -1) {
          _organisations[index] = response.data!;
          notifyListeners();
        }
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> deleteOrganisation(int id) async {
    try {
      final response = await _organisationService.deleteOrganisation(id);

      if (response.isSuccess) {
        _organisations.removeWhere((org) => org.id == id);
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
