import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../providers/auth_provider.dart';
import '../screens/splash_screen.dart';
import '../screens/auth/login_screen.dart';
import '../screens/user/user_profile_screen.dart';
import '../main_tabs.dart';
import '../city_selection_page.dart';
import '../organizations_page.dart';
import '../member_list_page.dart';

class AppRouter {
  static const String splash = '/';
  static const String login = '/login';
  static const String citySelection = '/city-selection';
  static const String mainTabs = '/main-tabs';
  static const String organizations = '/organizations';
  static const String members = '/members';
  static const String profile = '/profile';

  static Route<dynamic> generateRoute(RouteSettings settings) {
    switch (settings.name) {
      case splash:
        return MaterialPageRoute(
          builder: (_) => const SplashScreen(),
          settings: settings,
        );

      case login:
        return MaterialPageRoute(
          builder: (_) => const LoginScreen(),
          settings: settings,
        );

      case citySelection:
        return MaterialPageRoute(
          builder: (_) => const AuthenticatedRoute(child: CitySelectionPage()),
          settings: settings,
        );

      case mainTabs:
        return MaterialPageRoute(
          builder: (_) => const AuthenticatedRoute(child: MainTabs()),
          settings: settings,
        );

      case organizations:
        final args = settings.arguments as Map<String, dynamic>?;
        return MaterialPageRoute(
          builder: (_) => AuthenticatedRoute(
            child: OrganizationsPage(
              selectedCity: args?['selectedCity'] as String?,
            ),
          ),
          settings: settings,
        );

      case members:
        return MaterialPageRoute(
          builder: (_) =>
              const AuthenticatedRoute(child: Scaffold(body: MemberListPage())),
          settings: settings,
        );

      case profile:
        return MaterialPageRoute(
          builder: (_) => const AuthenticatedRoute(child: UserProfileScreen()),
          settings: settings,
        );

      default:
        return MaterialPageRoute(
          builder: (_) => Scaffold(
            body: Center(child: Text('Route not found: ${settings.name}')),
          ),
        );
    }
  }
}

class AuthenticatedRoute extends StatelessWidget {
  final Widget child;
  final bool requireAuth;

  const AuthenticatedRoute({
    super.key,
    required this.child,
    this.requireAuth = true,
  });

  @override
  Widget build(BuildContext context) {
    return Consumer<AuthProvider>(
      builder: (context, authProvider, _) {
        // Show loading while initializing
        if (!authProvider.isInitialized) {
          return const Scaffold(
            body: Center(child: CircularProgressIndicator()),
          );
        }

        // Check authentication requirement
        if (requireAuth && !authProvider.isAuthenticated) {
          // Redirect to login if authentication required but user not logged in
          WidgetsBinding.instance.addPostFrameCallback((_) {
            Navigator.of(
              context,
            ).pushNamedAndRemoveUntil(AppRouter.login, (route) => false);
          });

          return const Scaffold(
            body: Center(child: CircularProgressIndicator()),
          );
        }

        return child;
      },
    );
  }
}

class PublicRoute extends StatelessWidget {
  final Widget child;

  const PublicRoute({super.key, required this.child});

  @override
  Widget build(BuildContext context) {
    return Consumer<AuthProvider>(
      builder: (context, authProvider, _) {
        // Show loading while initializing
        if (!authProvider.isInitialized) {
          return const Scaffold(
            body: Center(child: CircularProgressIndicator()),
          );
        }

        // If already authenticated, redirect to main app
        if (authProvider.isAuthenticated) {
          WidgetsBinding.instance.addPostFrameCallback((_) {
            Navigator.of(context).pushNamedAndRemoveUntil(
              AppRouter.citySelection,
              (route) => false,
            );
          });

          return const Scaffold(
            body: Center(child: CircularProgressIndicator()),
          );
        }

        return child;
      },
    );
  }
}
