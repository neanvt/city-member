import '../models/event.dart';
import 'api_client.dart';

class EventService {
  final ApiClient _apiClient;

  EventService(this._apiClient);

  Future<ApiResponse<List<Event>>> getEvents({
    int? organisationId,
    String? city,
  }) async {
    try {
      final queryParams = <String, String>{};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();
      if (city != null) queryParams['city'] = city;

      final response = await _apiClient.get<List<Event>>(
        '/events',
        queryParams: queryParams.isNotEmpty ? queryParams : null,
        fromJson: (json) {
          final eventsData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return eventsData
              .map(
                (eventJson) =>
                    Event.fromJson(eventJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch events: $e');
    }
  }

  Future<ApiResponse<Event>> getEventById(int id) async {
    try {
      final response = await _apiClient.get<Event>(
        '/events/$id',
        fromJson: (json) => Event.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch event: $e');
    }
  }

  Future<ApiResponse<List<Event>>> getUpcomingEvents({
    int? organisationId,
    String? city,
  }) async {
    try {
      final queryParams = <String, String>{'status': 'upcoming'};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();
      if (city != null) queryParams['city'] = city;

      final response = await _apiClient.get<List<Event>>(
        '/events',
        queryParams: queryParams,
        fromJson: (json) {
          final eventsData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return eventsData
              .map(
                (eventJson) =>
                    Event.fromJson(eventJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch upcoming events: $e');
    }
  }

  Future<ApiResponse<List<Event>>> getPastEvents({
    int? organisationId,
    String? city,
  }) async {
    try {
      final queryParams = <String, String>{'status': 'past'};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();
      if (city != null) queryParams['city'] = city;

      final response = await _apiClient.get<List<Event>>(
        '/events',
        queryParams: queryParams,
        fromJson: (json) {
          final eventsData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return eventsData
              .map(
                (eventJson) =>
                    Event.fromJson(eventJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to fetch past events: $e');
    }
  }

  Future<ApiResponse<List<Event>>> searchEvents(
    String query, {
    int? organisationId,
    String? city,
  }) async {
    try {
      final queryParams = <String, String>{'q': query};
      if (organisationId != null)
        queryParams['organisationId'] = organisationId.toString();
      if (city != null) queryParams['city'] = city;

      final response = await _apiClient.get<List<Event>>(
        '/events/search',
        queryParams: queryParams,
        fromJson: (json) {
          final eventsData =
              json['data'] as List<dynamic>? ?? json as List<dynamic>;
          return eventsData
              .map(
                (eventJson) =>
                    Event.fromJson(eventJson as Map<String, dynamic>),
              )
              .toList();
        },
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to search events: $e');
    }
  }

  Future<ApiResponse<Event>> createEvent(Event event) async {
    try {
      final response = await _apiClient.post<Event>(
        '/events',
        body: event.toJson(),
        fromJson: (json) => Event.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to create event: $e');
    }
  }

  Future<ApiResponse<Event>> updateEvent(Event event) async {
    try {
      final response = await _apiClient.put<Event>(
        '/events/${event.id}',
        body: event.toJson(),
        fromJson: (json) => Event.fromJson(json),
      );

      return response;
    } catch (e) {
      return ApiResponse.error('Failed to update event: $e');
    }
  }

  Future<ApiResponse<void>> deleteEvent(int id) async {
    try {
      final response = await _apiClient.delete<void>('/events/$id');
      return response;
    } catch (e) {
      return ApiResponse.error('Failed to delete event: $e');
    }
  }
}
