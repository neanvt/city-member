import 'package:flutter/foundation.dart';
import '../models/member.dart';
import '../services/member_service.dart';
import '../services/api_client.dart';

class MemberProvider extends ChangeNotifier {
  final MemberService _memberService;

  List<Member> _members = [];
  List<Member> _searchResults = [];
  bool _isLoading = false;
  String _error = '';
  bool _hasSearched = false;

  MemberProvider(this._memberService);

  List<Member> get members => _members;
  List<Member> get searchResults => _searchResults;
  bool get isLoading => _isLoading;
  String get error => _error;
  bool get hasSearched => _hasSearched;

  // Fallback data for when API is not available
  static final List<Member> _fallbackMembers = [
    Member(
      id: 1,
      firstName: 'Rajesh',
      lastName: 'Sharma',
      name: 'Rajesh Sharma',
      email: 'rajesh.sharma@email.com',
      phone: '+91-98765-43210',
      whatsApp: '+91-98765-43210',
      dateOfBirth: DateTime(1985, 5, 15),
      address: 'A-101, Sunrise Apartments, Mumbai',
      city: 'Mumbai',
      state: 'Maharashtra',
      country: 'India',
      pincode: '400001',
      occupation: 'Software Engineer',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 300)),
    ),
    Member(
      id: 2,
      firstName: 'Priya',
      lastName: 'Patel',
      name: 'Priya Patel',
      email: 'priya.patel@email.com',
      phone: '+91-87654-32109',
      whatsApp: '+91-87654-32109',
      dateOfBirth: DateTime(1990, 8, 22),
      address: 'B-205, Tech Towers, Bangalore',
      city: 'Bangalore',
      state: 'Karnataka',
      country: 'India',
      pincode: '560001',
      occupation: 'Business Analyst',
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 250)),
    ),
    Member(
      id: 3,
      firstName: 'Amit',
      lastName: 'Kumar',
      name: 'Amit Kumar',
      email: 'amit.kumar@email.com',
      phone: '+91-76543-21098',
      whatsApp: '+91-76543-21098',
      dateOfBirth: DateTime(1988, 12, 3),
      address: 'C-15, Garden View, Delhi',
      city: 'Delhi',
      state: 'Delhi',
      country: 'India',
      pincode: '110001',
      occupation: 'Marketing Manager',
      dateOfMarriage: DateTime(2015, 6, 12),
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 280)),
    ),
  ];

  Future<void> loadMembers({
    bool forceRefresh = false,
    int? organisationId,
    String? city,
  }) async {
    if (_isLoading && !forceRefresh) return;

    _isLoading = true;
    _error = '';
    notifyListeners();

    try {
      final response = await _memberService.getMembers(
        organisationId: organisationId,
        city: city,
      );

      if (response.isSuccess && response.data != null) {
        _members = response.data!;
      } else {
        // Use fallback data if API fails
        _members = List.from(_fallbackMembers);
        _error =
            'Using offline data. ${response.error ?? 'Unable to connect to server.'}';
      }
    } catch (e) {
      _members = List.from(_fallbackMembers);
      _error = 'Using offline data. Network error occurred.';
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<void> searchMembers(
    String query, {
    int? organisationId,
    String? city,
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
      final response = await _memberService.searchMembers(
        query,
        organisationId: organisationId,
        city: city,
      );

      if (response.isSuccess && response.data != null) {
        _searchResults = response.data!;
      } else {
        // Fallback to local search
        _searchResults = _fallbackMembers
            .where(
              (member) =>
                  member.name.toLowerCase().contains(query.toLowerCase()) ||
                  member.email.toLowerCase().contains(query.toLowerCase()) ||
                  member.phone.toLowerCase().contains(query.toLowerCase()) ||
                  (member.city?.toLowerCase().contains(query.toLowerCase()) ??
                      false),
            )
            .toList();
      }
    } catch (e) {
      // Fallback to local search
      _searchResults = _fallbackMembers
          .where(
            (member) =>
                member.name.toLowerCase().contains(query.toLowerCase()) ||
                member.email.toLowerCase().contains(query.toLowerCase()) ||
                member.phone.toLowerCase().contains(query.toLowerCase()) ||
                (member.city?.toLowerCase().contains(query.toLowerCase()) ??
                    false),
          )
          .toList();
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<Member?> getMemberById(int id) async {
    try {
      final response = await _memberService.getMemberById(id);

      if (response.isSuccess && response.data != null) {
        return response.data!;
      } else {
        // Fallback to local data
        return _fallbackMembers.firstWhere(
          (member) => member.id == id,
          orElse: () => _fallbackMembers.first,
        );
      }
    } catch (e) {
      // Fallback to local data
      return _fallbackMembers.firstWhere(
        (member) => member.id == id,
        orElse: () => _fallbackMembers.first,
      );
    }
  }

  Future<List<Member>> getTodayBirthdays({int? organisationId}) async {
    try {
      final response = await _memberService.getTodayBirthdays(
        organisationId: organisationId,
      );

      if (response.isSuccess && response.data != null) {
        return response.data!;
      } else {
        // Fallback to local calculation
        final today = DateTime.now();

        return _fallbackMembers.where((member) {
          if (member.dateOfBirth == null) return false;

          return member.dateOfBirth!.day == today.day &&
              member.dateOfBirth!.month == today.month;
        }).toList();
      }
    } catch (e) {
      // Fallback to local calculation
      final today = DateTime.now();

      return _fallbackMembers.where((member) {
        if (member.dateOfBirth == null) return false;

        return member.dateOfBirth!.day == today.day &&
            member.dateOfBirth!.month == today.month;
      }).toList();
    }
  }

  Future<List<Member>> getTodayAnniversaries({int? organisationId}) async {
    try {
      final response = await _memberService.getTodayAnniversaries(
        organisationId: organisationId,
      );

      if (response.isSuccess && response.data != null) {
        return response.data!;
      } else {
        // Fallback to local calculation
        final today = DateTime.now();

        return _fallbackMembers.where((member) {
          if (member.dateOfMarriage == null) return false;

          return member.dateOfMarriage!.day == today.day &&
              member.dateOfMarriage!.month == today.month;
        }).toList();
      }
    } catch (e) {
      // Fallback to local calculation
      final today = DateTime.now();

      return _fallbackMembers.where((member) {
        if (member.dateOfMarriage == null) return false;

        return member.dateOfMarriage!.day == today.day &&
            member.dateOfMarriage!.month == today.month;
      }).toList();
    }
  }

  Future<bool> createMember(Member member) async {
    try {
      final response = await _memberService.createMember(member);

      if (response.isSuccess && response.data != null) {
        _members.add(response.data!);
        notifyListeners();
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> updateMember(Member member) async {
    try {
      final response = await _memberService.updateMember(member);

      if (response.isSuccess && response.data != null) {
        final index = _members.indexWhere((m) => m.id == member.id);
        if (index != -1) {
          _members[index] = response.data!;
          notifyListeners();
        }
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> deleteMember(int id) async {
    try {
      final response = await _memberService.deleteMember(id);

      if (response.isSuccess) {
        _members.removeWhere((member) => member.id == id);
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
