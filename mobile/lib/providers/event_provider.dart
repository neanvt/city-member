import 'package:flutter/foundation.dart';
import '../models/event.dart';
import '../services/event_service.dart';
import '../services/api_client.dart';

class EventProvider extends ChangeNotifier {
  final EventService _eventService;

  List<Event> _events = [];
  List<Event> _searchResults = [];
  bool _isLoading = false;
  String _error = '';
  bool _hasSearched = false;

  EventProvider(this._eventService);

  List<Event> get events => _events;
  List<Event> get searchResults => _searchResults;
  bool get isLoading => _isLoading;
  String get error => _error;
  bool get hasSearched => _hasSearched;

  // Fallback data for when API is not available
  static final List<Event> _fallbackEvents = [
    Event(
      id: 1,
      title: 'Annual Business Conference 2024',
      description:
          'Join us for our annual business conference featuring keynote speakers from top industry leaders. This event will cover the latest trends in business, technology, and innovation.',
      fromDate: DateTime.now().add(const Duration(days: 15)),
      toDate: DateTime.now().add(const Duration(days: 15, hours: 8)),
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 30)),
    ),
    Event(
      id: 2,
      title: 'Tech Innovation Workshop',
      description:
          'Hands-on workshop covering the latest trends in technology and innovation for entrepreneurs. Learn about AI, blockchain, and emerging technologies.',
      fromDate: DateTime.now().add(const Duration(days: 7)),
      toDate: DateTime.now().add(const Duration(days: 7, hours: 6)),
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 20)),
    ),
    Event(
      id: 3,
      title: 'Networking Dinner',
      description:
          'An exclusive networking dinner for members and their guests. Connect with industry professionals and expand your network.',
      fromDate: DateTime.now().add(const Duration(days: 3, hours: 19)),
      toDate: DateTime.now().add(const Duration(days: 3, hours: 22)),
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 10)),
    ),
    Event(
      id: 4,
      title: 'Business Strategy Seminar',
      description:
          'Learn effective business strategies from successful entrepreneurs and industry experts.',
      fromDate: DateTime.now().subtract(const Duration(days: 5)),
      toDate: DateTime.now().subtract(const Duration(days: 5, hours: -4)),
      isActive: true,
      createdOn: DateTime.now().subtract(const Duration(days: 35)),
    ),
  ];

  List<Event> get upcomingEvents {
    final now = DateTime.now();
    return _events.where((event) => event.fromDate.isAfter(now)).toList()
      ..sort((a, b) => a.fromDate.compareTo(b.fromDate));
  }

  List<Event> get pastEvents {
    final now = DateTime.now();
    return _events.where((event) => event.toDate.isBefore(now)).toList()
      ..sort((a, b) => b.fromDate.compareTo(a.fromDate));
  }

  List<Event> get activeEvents {
    final now = DateTime.now();
    return _events
        .where(
          (event) => event.fromDate.isBefore(now) && event.toDate.isAfter(now),
        )
        .toList()
      ..sort((a, b) => a.fromDate.compareTo(b.fromDate));
  }

  Future<void> loadEvents({bool forceRefresh = false}) async {
    if (_isLoading && !forceRefresh) return;

    _isLoading = true;
    _error = '';
    notifyListeners();

    try {
      final response = await _eventService.getEvents();

      if (response.isSuccess && response.data != null) {
        _events = response.data!;
      } else {
        // Use fallback data if API fails
        _events = List.from(_fallbackEvents);
        _error =
            'Using offline data. ${response.error ?? 'Unable to connect to server.'}';
      }
    } catch (e) {
      _events = List.from(_fallbackEvents);
      _error = 'Using offline data. Network error occurred.';
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<void> searchEvents(String query) async {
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
      final response = await _eventService.searchEvents(query);

      if (response.isSuccess && response.data != null) {
        _searchResults = response.data!;
      } else {
        // Fallback to local search
        _searchResults = _fallbackEvents
            .where(
              (event) =>
                  event.title.toLowerCase().contains(query.toLowerCase()) ||
                  event.description.toLowerCase().contains(query.toLowerCase()),
            )
            .toList();
      }
    } catch (e) {
      // Fallback to local search
      _searchResults = _fallbackEvents
          .where(
            (event) =>
                event.title.toLowerCase().contains(query.toLowerCase()) ||
                event.description.toLowerCase().contains(query.toLowerCase()),
          )
          .toList();
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<Event?> getEventById(int id) async {
    try {
      final response = await _eventService.getEventById(id);

      if (response.isSuccess && response.data != null) {
        return response.data!;
      } else {
        // Fallback to local data
        return _fallbackEvents.firstWhere(
          (event) => event.id == id,
          orElse: () => _fallbackEvents.first,
        );
      }
    } catch (e) {
      // Fallback to local data
      return _fallbackEvents.firstWhere(
        (event) => event.id == id,
        orElse: () => _fallbackEvents.first,
      );
    }
  }

  Future<bool> createEvent(Event event) async {
    try {
      final response = await _eventService.createEvent(event);

      if (response.isSuccess && response.data != null) {
        _events.add(response.data!);
        notifyListeners();
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> updateEvent(Event event) async {
    try {
      final response = await _eventService.updateEvent(event);

      if (response.isSuccess && response.data != null) {
        final index = _events.indexWhere((e) => e.id == event.id);
        if (index != -1) {
          _events[index] = response.data!;
          notifyListeners();
        }
        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<bool> deleteEvent(int id) async {
    try {
      final response = await _eventService.deleteEvent(id);

      if (response.isSuccess) {
        _events.removeWhere((event) => event.id == id);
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
